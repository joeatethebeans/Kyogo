using Kyogo.Domain.Vocabulary;

namespace Kyogo.Domain.Decks;

public sealed class DeckTerm
{
    public required DeckId DeckId { get; init; }
    
    public required TermId TermId { get; init; }
    
    public required int Position { get; set; }
}