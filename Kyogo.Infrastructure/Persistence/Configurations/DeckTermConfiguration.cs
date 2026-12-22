using Kyogo.Domain.Decks;
using Kyogo.Domain.Vocabulary;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kyogo.Infrastructure.Persistence.Configurations;

public sealed class DeckTermConfiguration : IEntityTypeConfiguration<DeckTerm>
{
    public void Configure(EntityTypeBuilder<DeckTerm> builder)
    {
        builder.ToTable("deck_terms");
        builder.HasKey(x => new { x.DeckId, x.TermId });
        
        builder.Property(x => x.DeckId).HasConversion(x => x.Value, x => new DeckId(x));
        builder.Property(x => x.TermId).HasConversion(x => x.Value, x => new TermId(x));
        
        builder.HasOne<Deck>().WithMany().HasForeignKey(x => x.DeckId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Term>().WithMany().HasForeignKey(x => x.TermId).OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(x => x.TermId);
    }
}