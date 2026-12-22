using Kyogo.Domain.Characters;

namespace Kyogo.Domain.Vocabulary;

public sealed class TermKanji
{
    public required TermId TermId { get; init; }
    
    public required KanjiId KanjiId { get; init; }
}