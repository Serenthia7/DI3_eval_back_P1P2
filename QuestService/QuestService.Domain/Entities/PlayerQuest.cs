using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuestService.Domain.Entities;

/// <summary>
/// Une quête d'un joueur
/// </summary>
public class PlayerQuest
{
    public int Id { get; set; }
    
    [Required]
    public int PlayerId { get; set; }
    
    [Required]
    public int QuestId { get; set; }
    
    [ForeignKey(nameof(QuestId))]
    public Quest Quest { get; set; } = null!;
    
    [Required]
    public required StatusQuest Status { get; set; }

    [Required] 
    public int ProgressCount { get; set; }

    public DateTime? CompletedAt { get; set; }
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public enum StatusQuest
{
    NotStarted,
    InProgress,
    Completed,
    Claimed
}