namespace QuestService.Domain.Events;

public class CompleteDungeonSuccessEvent
{
    public Guid CorrelationId { get; init; }

    public int PlayerId { get; init; }

    public int QuestsUpdated { get; init; }
    
    public int QuestsCompleted { get; init; }
}