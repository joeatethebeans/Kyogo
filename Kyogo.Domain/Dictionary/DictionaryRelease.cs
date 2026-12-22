namespace Kyogo.Domain.Dictionary;

public sealed class DictionaryRelease
{
    public required DictionaryReleaseId Id { get; init; }
    
    public required DateOnly JmdictDate { get; init; }
    
    public required DateOnly KanjidicDate { get; init; }
    
    public DateTimeOffset ImportedAt { get; init; }
    
    public required string ModelId { get; init; }
    
    public required string PromptVersion { get; init; }
}