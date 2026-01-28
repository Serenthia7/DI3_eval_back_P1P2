using MassTransit;
using Microsoft.Extensions.Logging;
using QuestService.Domain.Events;

namespace QuestService.Application.Features.Quests.Sagas;

public class QuestProgressSaga : MassTransitStateMachine<QuestProgressSagaState>
{
    private readonly ILogger<QuestProgressSaga> _logger;

    public QuestProgressSaga(ILogger<QuestProgressSaga> logger)
    {
        _logger = logger;
        InstanceState(x => x.CurrentState);

        Event(() => CompleteDungeon, x => x.CorrelateById(e => e.Message.EventId));

    }
    
    public State UpdateQuest { get; private set; }
    public State Completed { get; private set; }
    public State Failed { get; private set; }

    public Event<CompleteDungeonEvent> CompleteDungeon { get; private set; }
}