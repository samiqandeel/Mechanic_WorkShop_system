using MechanicShop.domain.Common.Results;

using MediatR;

namespace MechanicShop.Application.Features.WorkOrders.Commands.AssignLabor;

public sealed record AssignLaborCommand(Guid WorkOrderId, Guid LaborId) : IRequest<Result<Updated>>;