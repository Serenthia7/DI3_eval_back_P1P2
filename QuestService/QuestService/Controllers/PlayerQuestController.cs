using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using QuestService.Application.Features.PlayerQuest.Queries;
using QuestService.Domain.Entities;

namespace QuestService.Controllers;

public class PlayerQuestController(IMediator mediator, IMapper mapper): ControllerBase
{

    [HttpGet("api/players/{playerId:int}")]
    public async Task<ActionResult<List<PlayerQuest>>> GetPlayerQuests(int playerId)
    {
        var query = new GetPlayerQuestsQuery(playerId);
        var result = await mediator.Send(query);
        return Ok(result);
    }

}