using Kyogo.Domain.Characters;
using Kyogo.Domain.Decks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kyogo.Infrastructure.Persistence.Configurations;

public sealed class DeckKanjiConfiguration : IEntityTypeConfiguration<DeckKanji>
{
    public void Configure(EntityTypeBuilder<DeckKanji> builder)
    {
        builder.ToTable("deck_kanji");
        builder.HasKey(x => new { x.DeckId, x.KanjiId });
        
        builder.Property(x => x.DeckId).HasConversion(x => x.Value, x => new DeckId(x));
        builder.Property(x => x.KanjiId).HasConversion(x => x.Value, x => new KanjiId(x));
        
        builder.HasOne<Deck>().WithMany().HasForeignKey(x => x.DeckId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Kanji>().WithMany().HasForeignKey(x => x.KanjiId).OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(x => x.KanjiId);
    }
}