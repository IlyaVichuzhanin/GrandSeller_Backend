using GrandSeller.Core.Modules.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GrandSeller.Infrastructure.Persistence.Catalog;

public sealed class MarketListingConfig : IEntityTypeConfiguration<MarketListing>
{
    public void Configure(EntityTypeBuilder<MarketListing> b)
    {
        b.ToTable("market_listings", "catalog");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();

        b.Property(x => x.Marketplace).HasConversion<string>().HasMaxLength(32);
        b.Property(x => x.ExternalOfferId).HasMaxLength(128).IsRequired();
        b.Property(x => x.ExternalSku).HasMaxLength(128);
        b.Property(x => x.ExternalBarcode).HasMaxLength(64);
        b.Property(x => x.ExternalName).HasMaxLength(500);

        b.Property(x => x.VolumeWeightKg).HasColumnType("numeric(10,3)");

        b.Property(x => x.Status).HasMaxLength(64);
        b.Property(x => x.ModerateStatus).HasMaxLength(64);
        b.Property(x => x.ValidationStatus).HasMaxLength(64);
        b.Property(x => x.StatusFailed).HasMaxLength(64);
        b.Property(x => x.StatusDescription).HasMaxLength(1000);
        b.Property(x => x.ErrorsJson).HasColumnType("jsonb");

        b.HasIndex(x => new { x.Marketplace, x.StoreId, x.ExternalOfferId }).IsUnique();
        b.HasIndex(x => new { x.Marketplace, x.StoreId, x.ExternalSku })
            .HasFilter("external_sku IS NOT NULL");
        b.HasIndex(x => new { x.Marketplace, x.StoreId, x.ExternalProductId });
        b.HasIndex(x => x.ProductId);
        b.HasIndex(x => x.Status);

        b.HasMany(x => x.Skus).WithOne(x => x.Listing)
            .HasForeignKey(x => x.ListingId).OnDelete(DeleteBehavior.Cascade);
    }
}