using Kyogo.Domain.Dictionary;

namespace Kyogo.Domain.Characters;

public sealed class Kanji
{
    public required KanjiId Id { get; init; }

    public string Character => Id.ToString();

    public IReadOnlyList<string> OnyoumiReadings { get; set; } = [];

    public IReadOnlyList<string> KunyoumiReadings { get; set; } = [];
    
    public required IReadOnlyList<string> Meanings { get; set; }
    
    public bool HasDictionaryEntry { get; set; } = true;
    
    public DictionaryReleaseId? RetiredInReleaseId { get; set; }
}