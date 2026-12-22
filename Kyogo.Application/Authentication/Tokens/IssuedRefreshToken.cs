namespace Kyogo.Application.Authentication.Tokens;

public sealed record IssuedRefreshToken(RefreshToken RefreshToken, string RawRefreshToken);