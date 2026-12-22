namespace Kyogo.Domain.Vocabulary;

public sealed class TermForm
{
    public required short Position { get; init; }
    
    public required string Written { get; init; }
    
    public required string Reading { get; init; }
}