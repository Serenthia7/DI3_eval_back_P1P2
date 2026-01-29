namespace QuestService.Domain.Events;

public class CompleteDungeonFailedEvent
{
    public Guid CorrelationId { get; init; }
    
    public int PlayerId { get; init; }
    
    public string Reason { get; init; } = string.Empty;
    
}