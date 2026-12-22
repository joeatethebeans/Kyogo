using Kyogo.Domain.Users;

namespace Kyogo.Application.Authentication.Tokens;

public sealed class RefreshToken
{
    public required RefreshTokenId Id { get; init; }
    public required byte[] TokenHash { get; init; }
    public required UserId UserId { get; init; }
    public required DateTimeOffset Created  { get; init; }
    public required DateTimeOffset Expires { get; init; }
    public required bool Revoked { get; init; }
}