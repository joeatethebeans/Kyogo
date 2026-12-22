using Kyogo.Application.SpacedRepetition;
using Kyogo.Domain.Users;
using Kyogo.Domain.Vocabulary;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kyogo.Infrastructure.Persistence.Configurations;

public sealed class ProgressConfiguration : IEntityTypeConfiguration<Progress>
{
    public void Configure(EntityTypeBuilder<Progress> builder)
    {
        builder.ToTable(x =>
        {
            x.HasCheckConstraint("ck_progress_records_card_type", "card_type IN ('VocabProduction', 'VocabRecognition', 'KanjiProduction', 'KanjiRecognition')");
            x.HasCheckConstraint("ck_progress_records_stage", "stage IN ('Learning', 'Reviewing', 'Relearning')");
            x.HasCheckConstraint("ck_progress_records_ease", "ease >= 1.30");
        });
        
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new ProgressId(x));

        builder.Property(x => x.TermId).HasConversion(x => x.Value, x => new TermId(x));
        builder.HasOne<Term>().WithMany().HasForeignKey(x => x.TermId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.TermId);

        builder.Property(x => x.OwnerId).HasConversion(x => x.Value, x => new UserId(x));
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.OwnerId, x.DueDate });
        builder.HasIndex(x => new { x.OwnerId, x.TermId, x.CardType }).IsUnique();

        builder.Property(x => x.CardType).HasConversion<string>();

        builder.Property(x => x.Stage).HasConversion<string>();

        builder.Property(x => x.Ease).HasPrecision(4, 2).HasDefaultValue(Progress.DefaultEase);
    }
}