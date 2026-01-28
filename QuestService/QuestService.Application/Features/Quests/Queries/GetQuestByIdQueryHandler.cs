using MediatR;
using QuestService.Domain.Entities;
using QuestService.Infrastructure.Interfaces;

namespace QuestService.Application.Features.Quests.Queries;

public class GetQuestByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetQuestByIdQuery, Quest>
{
    private readonly IGenericRepository<Quest> _questRepository = unitOfWork.GetRepository<Quest>();

    public async Task<Quest> Handle(GetQuestByIdQuery request, CancellationToken cancellationToken)
    {
        var quest = await _questRepository.GetByIdAsync(cancellationToken: cancellationToken, request.IdQuest);

        return quest;
    }

    
}