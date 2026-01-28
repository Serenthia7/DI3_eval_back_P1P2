using MediatR;
using QuestService.Domain.Entities;
using QuestService.Infrastructure.Interfaces;

namespace QuestService.Application.Features.Quests.Commands;

public class DeleteQuestCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteQuestCommand>
{
    private readonly IGenericRepository<Quest> _questRepository = unitOfWork.GetRepository<Quest>();

    public async Task Handle(DeleteQuestCommand request, CancellationToken cancellationToken)
    {
        var quest = await _questRepository.GetByIdAsync(cancellationToken: cancellationToken, request.Id);

         _questRepository.Delete(quest);
        await unitOfWork.SaveAsync(cancellationToken);
    }
}