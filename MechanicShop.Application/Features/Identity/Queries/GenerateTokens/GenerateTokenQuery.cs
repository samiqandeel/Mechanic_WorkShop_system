using MechanicShop.domain.Common.Results;

using MediatR;

namespace MechanicShop.Application.Features.Identity.Queries.GenerateTokens;

public record GenerateTokenQuery(
    string Email,
    string Password) : IRequest<Result<TokenResponse>>;