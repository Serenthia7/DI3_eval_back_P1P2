using MediatR;
using QuestService.Domain.Entities;
using QuestService.Infrastructure.Interfaces;

namespace QuestService.Application.Features.Quests.Commands;

public class UpdateQuestCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateQuestCommand, Quest>
{
    private readonly IGenericRepository<Quest> _questRepository = unitOfWork.GetRepository<Quest>();

    public async Task<Quest> Handle(UpdateQuestCommand request, CancellationToken cancellationToken)
    {
        var quest = await _questRepository.GetByIdAsync(cancellationToken: cancellationToken, request.Id);

        // Update propriétés
        quest.Code = request.Code;
        quest.Title = request.Title;
        quest.Description = request.Description;
        quest.Type = request.Type;
        quest.TargetCount = request.TargetCount;
        quest.IsActive = request.IsActive;
        quest.Reward = request.Reward;

        _questRepository.Update(quest);
        await unitOfWork.SaveAsync(cancellationToken);

        return quest;
    }
}