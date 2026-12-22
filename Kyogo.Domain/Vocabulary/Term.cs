using System.Text;
using Kyogo.Domain.Characters;
using Kyogo.Domain.Dictionary;
using Kyogo.Domain.Vocabulary.Components;
using Kyogo.Domain.Vocabulary.Senses;

namespace Kyogo.Domain.Vocabulary;

public sealed class Term
{
    public required TermId Id { get; init; }
    
    public required int EntrySequenceNumber { get; init; }
    
    public required byte[] ContentHash { get; set; }
    
    public required DictionaryReleaseId DictionaryReleaseId { get; set; }
    
    public DictionaryReleaseId? RetiredInReleaseId { get; set; }

    public required IReadOnlyList<IComponent> Components { get; set; }
    
    public required IReadOnlyList<TermForm> Forms { get; set; }

    public required IReadOnlyList<Sense> Senses { get; set; }

    public static IReadOnlySet<KanjiId> ExtractKanji(IEnumerable<IComponent> components)
    {
        HashSet<KanjiId> kanji = [];
        foreach (IComponent component in components)
        {
            string? characters = component switch
            {
                KanjiComponent kanjiComponent => kanjiComponent.Kanji,
                JukujikunComponent jukujikunComponent => jukujikunComponent.KanjiCharacters,
                _ => null
            };
            if (characters is null)
                continue;
            foreach (Rune rune in characters.EnumerateRunes())
                if (KanjiId.IsKanji(rune))
                    kanji.Add(new KanjiId(rune.ToString()));
        }
        return kanji;
    }
}