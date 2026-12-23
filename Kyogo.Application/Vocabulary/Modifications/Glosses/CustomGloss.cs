using Kyogo.Domain.Vocabulary.Glosses;

namespace Kyogo.Application.Vocabulary.Modifications.Glosses;

public sealed class CustomGloss
{
    public required GlossId Id { get; init; } 
    
    public required string Text { get; set; }
    
    public bool Primary { get; set; }
    
    public required short Position { get; set; }
}