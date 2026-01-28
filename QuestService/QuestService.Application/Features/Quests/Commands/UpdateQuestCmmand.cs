using MediatR;
using QuestService.Domain.Entities;

namespace QuestService.Application.Features.Quests.Commands;

public class UpdateQuestCommand : IRequest<Quest>
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public QuestType Type { get; set; }
    public int TargetCount { get; set; }
    public bool IsActive { get; set; }
    public string Reward { get; set; } = string.Empty;
}