using Kyogo.Domain.Users;

namespace Kyogo.Domain.Decks;

public class Deck
{
    public required DeckId Id { get; init; }
    
    public UserId? OwnerId { get; init; }
    
    public required string Name { get; init; }
    
    public string? Description { get; init; }
    
    public string? ArtworkPath { get; init; }
}