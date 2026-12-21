using MechanicShop.domain.Common.Results;

using MediatR;

namespace MechanicShop.Application.Features.Identity.Queries.RefreshTokens;

public record RefreshTokenQuery(string RefreshToken, string ExpiredAccessToken) : IRequest<Result<TokenResponse>>;