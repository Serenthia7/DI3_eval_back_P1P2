using MediatR;

namespace QuestService.Application.Features.Quests.Commands;

public record DeleteQuestCommand(int Id) : IRequest;