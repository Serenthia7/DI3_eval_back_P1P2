using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuestService.Domain.Entities;
using QuestService.Domain.Events;
using QuestService.Infrastructure.Persistence;

namespace QuestService.Application.Features.Consumers;

public class CompleteDungeonConsumer(QuestDbContext questDbContext, ILogger<CompleteDungeonConsumer> _logger) : IConsumer<CompleteDungeonEvent>
{
    public async Task Consume(ConsumeContext<CompleteDungeonEvent> context)
    {
        var message = context.Message;
        const string consumerType = nameof(CompleteDungeonConsumer);

        _logger.LogInformation(
            "[Consumer] Received event {EventId} - Player {PlayerId} completed {EventType}",
            message.EventId,
            message.PlayerId,
            message.EventType);

        // === IDEMPOTENCE CHECK (Inbox Pattern) ===
        var alreadyProcessed = await questDbContext.InboxStates
            .AnyAsync(x => x.EventId == message.EventId && x.ConsumerType == consumerType);

        if (alreadyProcessed)
        {
            _logger.LogWarning(
                "[Consumer] Event {EventId} already processed - skipping (idempotence)",
                message.EventId);
            return;
        }

        // === START TRANSACTION ===
        await using var transaction = await questDbContext.Database.BeginTransactionAsync();

        try
        {
            var inboxEntry = new InboxState
            {
                EventId = message.EventId,
                EventType = nameof(CompleteDungeonEvent),
                ConsumerType = consumerType,
                ProcessedAt = DateTime.UtcNow
            };
            questDbContext.InboxStates.Add(inboxEntry);

            var questsUpdated = 0;
            var questsCompleted = 0;
            (questsUpdated, questsCompleted) = await UpdatePlayerQuestProgress(message);

            await questDbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation(
                "[Consumer] Event {EventId} processed successfully - Player {PlayerId} quest progress updated",
                message.EventId,
                message.PlayerId);

            await context.Publish(new CompleteDungeonSuccessEvent()
            {
                CorrelationId = message.EventId,
                PlayerId = message.PlayerId,
                QuestsUpdated = questsUpdated,
                QuestsCompleted = questsCompleted,
            });

            _logger.LogInformation(
                "[Consumer] Published QuestProgressUpdatedEvent for CorrelationId {CorrelationId}",
                message.EventId);
        }
        catch (Exception ex)
        {
            // === COMPENSATION / ROLLBACK ===
            await transaction.RollbackAsync();

            _logger.LogError(ex,
                "[Consumer] Error processing event {EventId} - Transaction rolled back (compensation)",
                message.EventId);

            // Publier l'événement d'échec pour la Saga (compensation côté GameService)
            await context.Publish(new CompleteDungeonFailedEvent()
            {
                CorrelationId = message.EventId,
                PlayerId = message.PlayerId,
                Reason = ex.Message,
            });

            _logger.LogInformation(
                "[Consumer] Published QuestProgressFailedEvent for CorrelationId {CorrelationId}",
                message.EventId);

            throw; // Re-throw pour que MassTransit gère le retry
        }
        
        
    }
      private async Task<(int questsUpdated, int questsCompleted)> UpdatePlayerQuestProgress(CompleteDungeonEvent message)
    {
        var questsUpdated = 0;
        var questsCompleted = 0;

        // Récupérer les quêtes actives du joueur qui correspondent au type d'événement
        var playerQuests = await questDbContext.Set<Domain.Entities.PlayerQuest>()
            .Include(pq => pq.Quest)
            .Where(pq => pq.PlayerId == message.PlayerId
                         && pq.Quest.Type == message.EventType
                         && pq.Quest.IsActive
                         && pq.Status != StatusQuest.Completed
                         && pq.Status != StatusQuest.Claimed)
            .ToListAsync();

        if (playerQuests.Count == 0)
        {
            _logger.LogInformation(
                "[Consumer] No matching active quests found for Player {PlayerId} with type {EventType}",
                message.PlayerId,
                message.EventType);
            return (0, 0);
        }

        foreach (var playerQuest in playerQuests)
        {
            playerQuest.ProgressCount++;
            playerQuest.UpdatedAt = DateTime.UtcNow;
            questsUpdated++;

            // Vérifier si la quête est complétée
            if (playerQuest.ProgressCount >= playerQuest.Quest.TargetCount)
            {
                playerQuest.Status = StatusQuest.Completed;
                playerQuest.CompletedAt = DateTime.UtcNow;
                questsCompleted++;

                _logger.LogInformation(
                    "[Consumer] Quest {QuestId} completed for Player {PlayerId}!",
                    playerQuest.QuestId,
                    playerQuest.PlayerId);
            }
            else
            {
                playerQuest.Status = StatusQuest.InProgress;

                _logger.LogInformation(
                    "[Consumer] Quest {QuestId} progress updated for Player {PlayerId}: {Progress}/{Target}",
                    playerQuest.QuestId,
                    playerQuest.PlayerId,
                    playerQuest.ProgressCount,
                    playerQuest.Quest.TargetCount);
            }
        }

        return (questsUpdated, questsCompleted);
    }
}