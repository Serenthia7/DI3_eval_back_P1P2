using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.JavaScript;

namespace QuestService.Domain.Entities;

/// <summary>
/// Une quête
/// </summary>
public class Quest
{
    public int Id { get; set; }
    
    [Required]
    public string Code { get; set; } = string.Empty;
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    public required QuestType Type {get; set; }
    
    [Required]
    public int TargetCount { get; set; }
    
    [Required]
    public bool IsActive { get; set; }
    
    [Required]
    public string Reward { get; set; } = string.Empty; 
}

public enum QuestType
{
    DungeonFinish,
    BossFight
}

