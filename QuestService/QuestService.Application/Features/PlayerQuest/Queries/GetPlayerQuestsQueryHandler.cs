using MediatR;
using Microsoft.EntityFrameworkCore;
using QuestService.Domain.Entities;
using QuestService.Infrastructure.Interfaces;


namespace QuestService.Application.Features.PlayerQuest.Queries;

public class GetPlayerQuestsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetPlayerQuestsQuery, List<Domain.Entities.PlayerQuest>>
{
    private readonly IGenericRepository<Domain.Entities.PlayerQuest> _playerQuestRepo = unitOfWork.GetRepository<Domain.Entities.PlayerQuest>();
    
    public async Task<List<Domain.Entities.PlayerQuest>> Handle(GetPlayerQuestsQuery request, CancellationToken ct)
    {
        var quests = await _playerQuestRepo.GetMultipleAsync(
            include: i => i.Include(e => e.Quest),
            predicate: pq => pq.PlayerId == request.PlayerId,
            orderBy: q => q.OrderBy(pq => pq.Quest!.Code),
            disableTracking: true, cancellationToken: ct);

        return quests;
    }
}