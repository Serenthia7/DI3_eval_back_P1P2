using MediatR;
using QuestService.Domain.Entities;

namespace QuestService.Application.Features.PlayerQuest.Queries;

public record GetPlayerQuestsQuery(int PlayerId) : IRequest<List<Domain.Entities.PlayerQuest>>;