using MassTransit;
using Microsoft.AspNetCore.Mvc;
using QuestService.Domain.Events;
using QuestService.Models;

namespace QuestService.Controllers;

public class GameController(IPublishEndpoint publishEndpoint) : ControllerBase
{
    [HttpPost("gameservice/completedungeon")]
    public async Task<IActionResult> PublishGameEvent([FromBody] CompleteDungeonRequest request,
        CancellationToken cancellationToken = default)
    {
        var gameEvent = new CompleteDungeonEvent
        {
            EventId = request.EventId,
            PlayerId = request.PlayerId,
            EventType = request.EventType,
            OccurredAt = DateTime.UtcNow,
        };
        await publishEndpoint.Publish(gameEvent, cancellationToken);
        
        return Accepted(new
        {
            Message = "Event published successfully",
            EventId = gameEvent.EventId,
            PublishedAt = gameEvent.OccurredAt
        });
        
    }
}