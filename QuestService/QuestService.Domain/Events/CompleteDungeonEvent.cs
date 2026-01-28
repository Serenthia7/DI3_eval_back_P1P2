using QuestService.Domain.Entities;

namespace QuestService.Domain.Events;

public class CompleteDungeonEvent
{
    public Guid EventId { get; init; }
    
    public int PlayerId { get; init; }
    
    public QuestType EventType { get; init; }
    
    public DateTime OccurredAt { get; init; }
}