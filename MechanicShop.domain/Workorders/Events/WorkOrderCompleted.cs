using MechanicShop.domain.Common;

namespace MechanicShop.domain.Workorders.Events;

public sealed class WorkOrderCompleted : DomainEvent
{
    public Guid WorkOrderId { get; set; }
}