namespace Kyogo.Application.Authentication.Tokens;

public record TokenExchangeResult(TokenExchangeResultState State, IssuedRefreshToken? RefreshToken, Token? Token);