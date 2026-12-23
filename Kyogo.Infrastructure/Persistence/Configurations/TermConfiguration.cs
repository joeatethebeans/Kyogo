using System.Text.Json;
using Kyogo.Domain.Dictionary;
using Kyogo.Domain.Vocabulary;
using Kyogo.Domain.Vocabulary.Components;
using Kyogo.Domain.Vocabulary.Glosses;
using Kyogo.Domain.Vocabulary.Senses;
using Kyogo.Infrastructure.Serialisation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kyogo.Infrastructure.Persistence.Configurations;

public sealed class TermConfiguration : IEntityTypeConfiguration<Term>
{
    public void Configure(EntityTypeBuilder<Term> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new TermId(x));

        builder.HasIndex(x => x.EntrySequenceNumber).IsUnique();

        builder.Property(x => x.DictionaryReleaseId)
            .HasConversion(x => x.Value, x => new DictionaryReleaseId(x));
        builder.HasOne<DictionaryRelease>().WithMany().HasForeignKey(x => x.DictionaryReleaseId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.RetiredInReleaseId)
            .HasConversion(
                x => x.HasValue ? x.Value.Value : (Guid?)null,
                x => x.HasValue ? new DictionaryReleaseId(x.Value) : null
            );
        builder.HasOne<DictionaryRelease>().WithMany().HasForeignKey(x => x.RetiredInReleaseId);
        
        var jsonOptions = new JsonSerializerOptions();
        jsonOptions.Converters.Add(new ComponentJsonConverter());
        builder.Property(x => x.Components)
            .HasColumnType("jsonb")
            .HasConversion(
                x => JsonSerializer.Serialize(x, jsonOptions),
                x => JsonSerializer.Deserialize<IReadOnlyList<IComponent>>(x, jsonOptions)!,
                SequenceValueComparer.Create<IReadOnlyList<IComponent>, IComponent>()
            );

        builder.OwnsMany(x => x.Forms, formBuilder =>
        {
            formBuilder.ToTable("term_forms");
            formBuilder.WithOwner().HasForeignKey("TermId");
            formBuilder.HasKey("TermId", nameof(TermForm.Position));
            formBuilder.Property(x => x.Position).ValueGeneratedNever();
            formBuilder.HasIndex(x => new { x.Written, x.Reading });
        });
        
        builder.OwnsMany(x => x.Senses, senseBuilder =>
        {
            senseBuilder.ToTable("senses");
            senseBuilder.HasKey(x => x.Id);
            senseBuilder.Property(x => x.Id).HasConversion(x => x.Value, x => new SenseId(x));
            
            senseBuilder.Property(x => x.PartOfSpeech).HasConversion<string>();

            senseBuilder.Property(x => x.Tags)
                .HasConversion(
                    x => x.Select(y => y.ToString()).ToArray(),
                    x => x.Select(Enum.Parse<SenseTag>).ToList(),
                    SequenceValueComparer.Create<IReadOnlyCollection<SenseTag>, SenseTag>()
                );

            senseBuilder.OwnsMany(x => x.Glosses, glossBuilder =>
            {
                glossBuilder.ToTable("glosses");
                glossBuilder.HasKey(x => x.Id);
                glossBuilder.Property(x => x.Id).HasConversion(x  => x.Value, x => new GlossId(x));
            });
        });
    }
}