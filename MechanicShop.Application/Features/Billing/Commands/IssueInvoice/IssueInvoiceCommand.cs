using MechanicShop.Application.Features.Billing.Dtos;
using MechanicShop.domain.Common.Results;

using MediatR;

namespace MechanicShop.Application.Features.Billing.Commands.IssueInvoice;

public sealed record IssueInvoiceCommand(Guid WorkOrderId) : IRequest<Result<InvoiceDto>>;