using MassTransit;

namespace QuestService.Application.Features.Quests.Sagas;

public class QuestProgressSagaState : SagaStateMachineInstance
{

    public Guid CorrelationId { get; set; }

    public string CurrentState { get; set; } = string.Empty;

    public int PlayerId { get; set; }

    public int EventType { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int QuestsUpdated { get; set; }
 
    public int QuestsCompleted { get; set; }

    public string? FailureReason { get; set; }
}