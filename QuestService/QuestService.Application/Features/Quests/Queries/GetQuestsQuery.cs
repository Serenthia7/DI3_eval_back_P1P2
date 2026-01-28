using MediatR;
using QuestService.Domain.Entities;

namespace QuestService.Application.Features.Quests.Queries;

public record GetQuestsQuery(
    bool? IsActive = null,
    string? Search = null
) : IRequest<List<Quest>>;