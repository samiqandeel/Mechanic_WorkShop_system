using MechanicShop.Application.Features.Billing.Dtos;
using MechanicShop.domain.Common.Results;

using MediatR;

namespace MechanicShop.Application.Features.Billing.Queries.GetInvoicePdf;

public sealed record GetInvoicePdfQuery(Guid InvoiceId) : IRequest<Result<InvoicePdfDto>>
{
}