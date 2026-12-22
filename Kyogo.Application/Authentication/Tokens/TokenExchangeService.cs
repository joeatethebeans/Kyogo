using Kyogo.Application.Persistence;
using Kyogo.Domain.Users;

namespace Kyogo.Application.Authentication.Tokens;

public sealed class TokenExchangeService(IUserRepository userRepository, ITokenGeneratorService tokenGeneratorService, IRefreshTokenRepository refreshTokenRepository, IUnitOfWork unitOfWork)
{
    public async Task<TokenExchangeResult> ExchangeByRawTokenAsync(string rawRefreshToken, CancellationToken cancellationToken = default)
    {
        RefreshToken? refreshToken = await refreshTokenRepository.GetByTokenHashAsync(RefreshTokenHasher.Hash(rawRefreshToken), cancellationToken);
        return refreshToken is null
            ? new TokenExchangeResult(TokenExchangeResultState.RefreshTokenNotFound, null, null)
            : await ExchangeTokenAsync(refreshToken, cancellationToken);
    }
    
    public async Task<TokenExchangeResult> ExchangeTokenAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        if (refreshToken.Revoked)
            return new TokenExchangeResult(TokenExchangeResultState.Revoked, null, null);
        if (DateTime.UtcNow > refreshToken.Expires)
            return new TokenExchangeResult(TokenExchangeResultState.Expired, null, null);
        await refreshTokenRepository.RevokeAsync(refreshToken, cancellationToken);
        User? user = await userRepository.GetByIdAsync(refreshToken.UserId, cancellationToken);
        if (user is null)
            return new TokenExchangeResult(TokenExchangeResultState.UserNotFound, null, null);
        IssuedRefreshToken newRefreshToken = tokenGeneratorService.GenerateRefreshToken(user);
        await refreshTokenRepository.AddAsync(newRefreshToken.RefreshToken, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new TokenExchangeResult(TokenExchangeResultState.Exchanged, newRefreshToken, tokenGeneratorService.GenerateToken(user));
    }
}