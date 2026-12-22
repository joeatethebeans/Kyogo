using Kyogo.Application.SpacedRepetition;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kyogo.Infrastructure.Persistence.Configurations;

public sealed class ReviewLogConfiguration : IEntityTypeConfiguration<ReviewLog>
{
    public void Configure(EntityTypeBuilder<ReviewLog> builder)
    {
        builder.ToTable(x =>
        {
            x.HasCheckConstraint("ck_review_logs_grade", "grade IN ('Nothing', 'Something', 'VeryHard', 'Hard', 'Good', 'Easy')");
            x.HasCheckConstraint("ck_review_logs_stage_before", "stage_before IN ('Learning', 'Reviewing', 'Relearning')");
        });
        
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new ReviewLogId(x));
        
        builder.Property(x => x.ProgressRecordId).HasConversion(x => x.Value, x => new ProgressId(x));
        builder.HasOne<Progress>().WithMany().HasForeignKey(x => x.ProgressRecordId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.ProgressRecordId, x.ReviewedAt });
        
        builder.Property(x => x.Grade).HasConversion<string>();
        
        builder.Property(x => x.StageBefore).HasConversion<string>();
        
        builder.Property(x => x.EaseBefore).HasPrecision(4, 2);
        
        builder.Property(x => x.EaseAfter).HasPrecision(4, 2);
    }
}