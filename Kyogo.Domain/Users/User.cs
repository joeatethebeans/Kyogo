namespace Kyogo.Domain.Users;

public sealed class User
{
    public required UserId Id { get; init; }
    
    public required string Username { get; init; }
    
    public required string Email { get; init; }
    
    public required string PasswordHash { get; init; }
    
    public required DateTimeOffset CreatedAt { get; init; }
    
    public DateTimeOffset? PrivacyNoticeAcceptedAt { get; init; }
}