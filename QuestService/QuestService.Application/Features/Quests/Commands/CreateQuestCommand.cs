using MediatR;
using QuestService.Domain.Entities;

namespace QuestService.Application.Features.Quests.Commands;

public class CreateQuestCommand: IRequest<Quest>
{
    public required string Code { get; set; } 
    public  required string Title { get; set; }
    public required string Description { get; set; }
    public required QuestType Type {get; set; }
    public required int TargetCount { get; set; }
    public required bool IsActive { get; set; }
    public required string Reward { get; set; } = string.Empty; 
}