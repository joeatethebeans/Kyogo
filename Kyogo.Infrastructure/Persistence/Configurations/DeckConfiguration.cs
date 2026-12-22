using Kyogo.Domain.Decks;
using Kyogo.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kyogo.Infrastructure.Persistence.Configurations;

public sealed class DeckConfiguration : IEntityTypeConfiguration<Deck>
{
    public void Configure(EntityTypeBuilder<Deck> builder)
    {
        builder.ToTable(x =>
        {
            x.HasCheckConstraint("ck_decks_type", "deck_type IN ('deck', 'sub_deck')");
            x.HasCheckConstraint("ck_decks_parent_matches_type", "(deck_type = 'deck' AND parent_id IS NULL) OR (deck_type = 'sub_deck' AND parent_id IS NOT NULL)");
        });
        
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new DeckId(x));

        builder.Property(x => x.OwnerId)
            .HasConversion(
                x => x.HasValue ? x.Value.Value : (Guid?)null, 
                x => x.HasValue ? new UserId(x.Value) : null
            );
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => x.OwnerId);
        
        builder.Property(x => x.Name).HasMaxLength(128);
        
        builder.Property(x => x.Description).HasMaxLength(5000);
        
        builder.HasDiscriminator<string>("deck_type")
            .HasValue<Deck>("deck")
            .HasValue<SubDeck>("sub_deck");
        builder.Property<string>("deck_type").HasMaxLength(8);
    }
}