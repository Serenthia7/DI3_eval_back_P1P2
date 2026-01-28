using QuestService.Domain.Entities;

namespace QuestService.Models;

public class CompleteDungeonRequest
{
    public int PlayerId { get; set; }

    public QuestType EventType { get; set; }
    
    public Guid EventId { get; set; }
}