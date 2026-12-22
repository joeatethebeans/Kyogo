using Kyogo.Domain.Characters;

namespace Kyogo.Domain.Decks;

public sealed class DeckKanji
{
    public required DeckId DeckId { get; init; }
    
    public required KanjiId KanjiId { get; init; }
    
    public required int Position { get; set; }
}