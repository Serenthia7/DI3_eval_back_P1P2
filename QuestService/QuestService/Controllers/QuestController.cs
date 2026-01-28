using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using QuestService.Application.Features.Quests.Commands;
using QuestService.Application.Features.Quests.Queries;
using QuestService.Domain.Entities;
using QuestService.Models;

namespace QuestService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestController(IMediator mediator, IMapper mapper) : ControllerBase
{

    
    /// <summary>
    /// Liste des quêtes (filtres active/recherche)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Quest>>> GetQuests(
        [FromQuery] bool? isActive = null,
        [FromQuery] string? search = null)
    {
        var query = new GetQuestsQuery(isActive, search);
        var result = await mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Détail d'une quête
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Quest>> GetById([FromRoute] int id)
    {
        var query = new GetQuestByIdQuery(id);
        var result = await mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Créer une quête
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Quest>> Create([FromBody] CreateQuestRequest request,
        CancellationToken cancellationToken = default)
    {
        var response = await mediator.Send(mapper.Map<CreateQuestRequest, CreateQuestCommand>(request),
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// Modifier une quête
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Quest>> Update([FromRoute] int id, [FromBody] UpdateQuestRequest request,
    CancellationToken cancellationToken = default)
    {
        var command = mapper.Map<UpdateQuestRequest, UpdateQuestCommand>(request);
        
        command.Id = id;

        var result = await mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Supprimer une quête (soft delete)
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await mediator.Send(new DeleteQuestCommand(id));
        return NoContent();
    }
/*
    /// <summary>
    /// État des quêtes d'un joueur
    /// </summary>
    [HttpGet("players/{playerId:int}")]
    public async Task<ActionResult<List<PlayerQuest>>> GetPlayerQuests(int playerId)
    {
        var query = new GetPlayerQuestsQuery(playerId);
        var result = await mediator.Send(query);
        return Ok(result);
    }*/
}
