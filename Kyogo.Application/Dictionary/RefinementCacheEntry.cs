namespace Kyogo.Application.Dictionary;

public sealed class RefinementCacheEntry
{
    public required int EntrySequenceNumber { get; init; }
    
    public required byte[] ContentHash { get; init; }
    
    public required string ModelId { get; init; }
    
    public required string PromptVersion { get; init; }
    
    public required string Output { get; init; }
    
    public DateTimeOffset CreatedAt { get; init; }
}