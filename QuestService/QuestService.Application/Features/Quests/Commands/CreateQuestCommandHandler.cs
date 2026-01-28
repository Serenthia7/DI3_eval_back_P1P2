using MediatR;
using QuestService.Domain.Entities;
using QuestService.Infrastructure.Interfaces;

namespace QuestService.Application.Features.Quests.Commands;

public class CreateQuestCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateQuestCommand, Quest>
{
    private readonly IGenericRepository<Quest> _questRepository = unitOfWork.GetRepository<Quest>();

    public async Task<Quest> Handle(CreateQuestCommand request, CancellationToken cancellationToken)
    {
        var quest = new Quest
        {
            Code = request.Code,
            Title = request.Title,
            Description = request.Description,
            Reward = request.Reward,
            IsActive = request.IsActive,
            Type = request.Type
        };

        _questRepository.Add(quest);
        await unitOfWork.SaveAsync(cancellationToken);

        return quest;
    }
}