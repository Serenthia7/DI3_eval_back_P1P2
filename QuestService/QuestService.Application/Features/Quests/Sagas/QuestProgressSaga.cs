using MassTransit;
using Microsoft.Extensions.Logging;
using QuestService.Domain.Events;

namespace QuestService.Application.Features.Quests.Sagas;

public class QuestProgressSaga : MassTransitStateMachine<QuestProgressSagaState>
{
    private readonly ILogger<QuestProgressSaga> _logger;

    public QuestProgressSaga(ILogger<QuestProgressSaga> logger)
    {
        _logger = logger;
        InstanceState(x => x.CurrentState);

        Event(() => CompleteDungeon, x => x.CorrelateById(e => e.Message.EventId));
        Event(() => CompleteDungeonSuccess, x => x.CorrelateById(e => e.Message.CorrelationId));
        Event(() => CompleteDungeonFailed, x => x.CorrelateById(e => e.Message.CorrelationId));

        Initially(When(CompleteDungeon).Then(ctx =>
            {
                ctx.Saga.PlayerId = ctx.Message.PlayerId;
                ctx.Saga.EventType = (int)ctx.Message.EventType;

                _logger.LogInformation("Received QuestProgressSaga State {@State}", ctx.Saga);
            }).TransitionTo(UpdateQuest)
        );

        During(UpdateQuest, When(CompleteDungeonSuccess).Then(ctx =>
                {
                    ctx.Saga.PlayerId = ctx.Message.PlayerId;
                    ctx.Saga.QuestsUpdated = ctx.Message.QuestsUpdated;
                    ctx.Saga.QuestsCompleted = ctx.Message.QuestsCompleted;
                    _logger.LogInformation("Completed QuestProgressSaga State {@State}", ctx.Saga);
                }
            ).TransitionTo(Completed)
            .Finalize(),
        
        When(CompleteDungeonFailed).Then(ctx =>
            {
                ctx.Saga.PlayerId = ctx.Message.PlayerId;
                ctx.Saga.FailureReason = ctx.Message.Reason;
                _logger.LogInformation("Failed QuestProgressSaga State {@State}", ctx.Saga);
            }).TransitionTo(Failed)
            .Finalize()
        );
        
        SetCompletedWhenFinalized();
    }

    public State UpdateQuest { get; private set; }
    public State Completed { get; private set; }
    public State Failed { get; private set; }

    public Event<CompleteDungeonEvent> CompleteDungeon { get; private set; }
    public Event<CompleteDungeonSuccessEvent> CompleteDungeonSuccess { get; private set; }
    public Event<CompleteDungeonFailedEvent> CompleteDungeonFailed { get; private set; }
}