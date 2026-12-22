using Kyogo.Domain.Characters;
using Kyogo.Domain.Vocabulary;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kyogo.Infrastructure.Persistence.Configurations;

public sealed class TermKanjiConfiguration : IEntityTypeConfiguration<TermKanji>
{
    public void Configure(EntityTypeBuilder<TermKanji> builder)
    {
        builder.ToTable("term_kanji");
        builder.HasKey(x => new { x.TermId, x.KanjiId });
        
        builder.Property(x => x.TermId).HasConversion(x => x.Value, x => new TermId(x));
        builder.Property(x => x.KanjiId).HasConversion(x => x.Value, x => new KanjiId(x));

        builder.HasOne<Term>().WithMany().HasForeignKey(x => x.TermId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Kanji>().WithMany().HasForeignKey(x => x.KanjiId).OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(x => x.KanjiId);
    }
}