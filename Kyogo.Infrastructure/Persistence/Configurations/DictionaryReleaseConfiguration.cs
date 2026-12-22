using Kyogo.Domain.Dictionary;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kyogo.Infrastructure.Persistence.Configurations;

public sealed class DictionaryReleaseConfiguration : IEntityTypeConfiguration<DictionaryRelease>
{
    public void Configure(EntityTypeBuilder<DictionaryRelease> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new DictionaryReleaseId(x));

        builder.HasIndex(x => x.JmdictDate).IsUnique();

        builder.Property(x => x.ImportedAt).HasDefaultValueSql("now()");
    }
}