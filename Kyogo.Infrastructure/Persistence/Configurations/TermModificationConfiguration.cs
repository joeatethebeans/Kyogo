using Kyogo.Application.Vocabulary.Modifications;
using Kyogo.Application.Vocabulary.Modifications.Glosses;
using Kyogo.Application.Vocabulary.Modifications.Senses;
using Kyogo.Domain.Users;
using Kyogo.Domain.Vocabulary;
using Kyogo.Domain.Vocabulary.Glosses;
using Kyogo.Domain.Vocabulary.Senses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kyogo.Infrastructure.Persistence.Configurations;

public sealed class TermModificationConfiguration : IEntityTypeConfiguration<TermModification>
{
    public void Configure(EntityTypeBuilder<TermModification> builder)
    {
        builder.HasKey(x => new {x.TermId, x.OwnerId});
        
        builder.Property(x => x.TermId).HasConversion(x => x.Value, x => new TermId(x));
        builder.HasOne<Term>().WithMany().HasForeignKey(x => x.TermId).OnDelete(DeleteBehavior.Cascade);
        
        builder.Property(x => x.OwnerId).HasConversion(x => x.Value, x => new UserId(x));
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => x.OwnerId);

        builder.OwnsMany(x => x.SenseAdditions, additionBuilder =>
        {
            additionBuilder.ToTable("sense_additions");
            additionBuilder.WithOwner().HasForeignKey("TermId", "OwnerId");
            
            additionBuilder.HasKey(x => x.Id);
            additionBuilder.Property(x => x.Id).HasConversion(x => x.Value, x => new SenseId(x));
            
            additionBuilder.Property(x => x.PartOfSpeech).HasConversion<string>();

            additionBuilder.Property(x => x.Tags)
                .HasConversion(
                    x => x.Select(y => y.ToString()).ToArray(),
                    x => x.Select(Enum.Parse<SenseTag>).ToList(),
                    SequenceValueComparer.Create<IList<SenseTag>, SenseTag>()
                );
            
            additionBuilder.OwnsMany(x => x.Glosses, glossBuilder =>
            {
                glossBuilder.ToTable("custom_glosses");
                
                glossBuilder.HasKey(x => x.Id);
                glossBuilder.Property(x => x.Id).HasConversion(x  => x.Value, x => new GlossId(x));
        
                glossBuilder.Property(x => x.Text).HasMaxLength(64);
            });
        });

        builder.OwnsMany(x => x.SenseModifications, modificationBuilder =>
        {
            modificationBuilder.ToTable("sense_modifications");
            modificationBuilder.WithOwner().HasForeignKey("TermId", "OwnerId");
            
            modificationBuilder.HasKey("TermId", "OwnerId", nameof(SenseModification.SenseId));
            modificationBuilder.Property(x => x.SenseId).HasConversion(x => x.Value, x => new SenseId(x));
            modificationBuilder.HasIndex(x => x.SenseId);
            
            modificationBuilder.Property(x => x.PartOfSpeechOverride).HasConversion<string?>();

            modificationBuilder.Property(x => x.TagsOverride)
                .HasConversion(
                    x => x == null ? null : x.Select(y => y.ToString()).ToArray(),
                    x => x == null ? null : x.Select(Enum.Parse<SenseTag>).ToList(),
                    SequenceValueComparer.Create<IList<SenseTag>, SenseTag>()
                );

            modificationBuilder.Property(x => x.IsUnmatched).HasDefaultValue(false);
            
            modificationBuilder.OwnsMany(x => x.GlossAdditions, glossAdditionBuilder =>
            {
                glossAdditionBuilder.ToTable("gloss_additions");
                glossAdditionBuilder.WithOwner().HasForeignKey("TermId", "OwnerId", "SenseId");
                
                glossAdditionBuilder.HasKey(x => x.Id);
                glossAdditionBuilder.Property(x => x.Id).HasConversion(x  => x.Value, x => new GlossId(x));
        
                glossAdditionBuilder.Property(x => x.Text).HasMaxLength(64);
            });
            
            modificationBuilder.OwnsMany(x => x.GlossModifications, glossModificationBuilder =>
            {
                glossModificationBuilder.ToTable("gloss_modifications");
                glossModificationBuilder.WithOwner().HasForeignKey("TermId", "OwnerId", "SenseId");
                
                glossModificationBuilder.HasKey("TermId", "OwnerId", "SenseId", nameof(GlossModification.ModifyGlossId));
                glossModificationBuilder.Property(x => x.ModifyGlossId).HasConversion(x  => x.Value, x => new GlossId(x));
        
                glossModificationBuilder.Property(x => x.TextOverride).HasMaxLength(64);
                glossModificationBuilder.Property(x => x.IsUnmatched).HasDefaultValue(false);
            });
            
            modificationBuilder.OwnsMany(x => x.GlossRemovals, glossRemovalBuilder =>
            {
                glossRemovalBuilder.ToTable("gloss_removals");
                glossRemovalBuilder.WithOwner().HasForeignKey("TermId", "OwnerId", "SenseId");
                
                glossRemovalBuilder.HasKey("TermId", "OwnerId", "SenseId", nameof(GlossRemoval.RemoveGlossId));
                glossRemovalBuilder.Property(x => x.RemoveGlossId).HasConversion(x  => x.Value, x => new GlossId(x));
                glossRemovalBuilder.Property(x => x.IsUnmatched).HasDefaultValue(false);
            });
        });

        builder.OwnsMany(x => x.SenseRemovals, removalBuilder =>
        {
            removalBuilder.ToTable("sense_removals");
            removalBuilder.WithOwner().HasForeignKey("TermId", "OwnerId");
            
            removalBuilder.HasKey("TermId", "OwnerId", nameof(SenseRemoval.RemoveSenseId));
            removalBuilder.Property(x => x.RemoveSenseId).HasConversion(x => x.Value, x => new SenseId(x));
            removalBuilder.Property(x => x.IsUnmatched).HasDefaultValue(false);
        });
    }
}