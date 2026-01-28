using MediatR;
using QuestService.Domain.Entities;

namespace QuestService.Application.Features.Quests.Queries;

public record GetQuestByIdQuery(int IdQuest) : IRequest<Quest>;