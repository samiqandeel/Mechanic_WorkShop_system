using MechanicShop.domain.Common.Results;
using MechanicShop.domain.Workorders.Enums;

using MediatR;

namespace MechanicShop.Application.Features.WorkOrders.Commands.UpdateOrderState;

public sealed record UpdateWorkOrderStateCommand(
    Guid WorkOrderId,
    WorkOrderState State) : IRequest<Result<Updated>>;