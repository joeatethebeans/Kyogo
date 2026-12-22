using Kyogo.Domain.Characters;
using Kyogo.Domain.Dictionary;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kyogo.Infrastructure.Persistence.Configurations;

public sealed class KanjiConfiguration : IEntityTypeConfiguration<Kanji>
{
    public void Configure(EntityTypeBuilder<Kanji> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new KanjiId(x));
        
        builder.Property(x => x.OnyoumiReadings)
            .HasConversion(
                x => x.ToArray(),
                x => x.ToList(),
                SequenceValueComparer.Create<IReadOnlyList<string>, string>()
            );
        
        builder.Property(x => x.KunyoumiReadings)
            .HasConversion(
                x => x.ToArray(),
                x => x.ToList(),
                SequenceValueComparer.Create<IReadOnlyList<string>, string>()
            );
        
        builder.Property(x => x.Meanings)
            .HasConversion(
                x => x.ToArray(),
                x => x.ToList(),
                SequenceValueComparer.Create<IReadOnlyList<string>, string>()
            );

        builder.Property(x => x.RetiredInReleaseId)
            .HasConversion(
                x => x.HasValue ? x.Value.Value : (Guid?)null,
                x => x.HasValue ? new DictionaryReleaseId(x.Value) : null
            );
        builder.HasOne<DictionaryRelease>().WithMany().HasForeignKey(x => x.RetiredInReleaseId);
    }
}