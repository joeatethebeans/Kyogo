using Kyogo.Application.Dictionary;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kyogo.Infrastructure.Persistence.Configurations;

public sealed class RefinementCacheEntryConfiguration : IEntityTypeConfiguration<RefinementCacheEntry>
{
    public void Configure(EntityTypeBuilder<RefinementCacheEntry> builder)
    {
        builder.ToTable("refinement_cache");
        
        builder.HasKey(x => new { x.EntrySequenceNumber, x.ContentHash, x.ModelId, x.PromptVersion });

        builder.Property(x => x.Output).HasColumnType("jsonb");
        
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
    }
}