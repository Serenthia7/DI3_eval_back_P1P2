using MediatR;
using QuestService.Domain.Entities;
using QuestService.Infrastructure.Interfaces;

namespace QuestService.Application.Features.Quests.Queries;

public class GetQuestsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetQuestsQuery, List<Quest>>
{
    private readonly IGenericRepository<Quest> _questRepository = unitOfWork.GetRepository<Quest>();
        
    public async Task<List<Quest>> Handle(GetQuestsQuery request, CancellationToken cancellationToken)
    {
        var query = _questRepository.Queryable.AsQueryable();
        
        if (request.IsActive.HasValue)
            query = query.Where(q => q.IsActive == request.IsActive.Value);

        // Recherche Title/Code (insensible casse)
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLowerInvariant();
            query = query.Where(q => 
                q.Title.ToLower().Contains(search) || 
                q.Code.ToLower().Contains(search));
        }
        
        var quests = await _questRepository.GetMultipleAsync<Quest>(
            query: query,
            orderBy: q => q.OrderBy(qq => qq.Code),
            cancellationToken: cancellationToken
        );
        return quests;
    }
}