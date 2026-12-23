using Kyogo.Application.Vocabulary.Modifications.Glosses;
using Kyogo.Domain.Vocabulary.Senses;

namespace Kyogo.Application.Vocabulary.Modifications.Senses;

public sealed class SenseModification
{
    public required SenseId SenseId { get; init; }
    
    public PartOfSpeech? PartOfSpeechOverride { get; set; }
    
    public ICollection<GlossRemoval> GlossRemovals { get; } = [];

    public ICollection<GlossModification> GlossModifications { get; } = [];

    public ICollection<GlossAddition> GlossAdditions { get; } = [];
    
    public bool? CommonOverride { get; set; }

    public IList<SenseTag>? TagsOverride { get; set; }
    
    public bool IsUnmatched { get; set; }
}