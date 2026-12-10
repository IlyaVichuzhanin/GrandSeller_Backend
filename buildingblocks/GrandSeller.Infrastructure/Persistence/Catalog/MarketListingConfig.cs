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

        b.Property(x => x.ProductId).IsRequired();
        b.Property(x => x.StoreId).IsRequired();
        b.Property(x => x.Marketplace).HasConversion<string>().HasMaxLength(32);

        b.Property(x => x.ExternalOfferId).HasMaxLength(128).IsRequired();
        b.Property(x => x.ExternalSku).HasMaxLength(128);
        b.Property(x => x.ExternalBarcode).HasMaxLength(64);

        // Уникальность "один листинг на (магазин, МП, offer_id)".
        b.HasIndex(x => new { x.Marketplace, x.StoreId, x.ExternalOfferId }).IsUnique();

        // Partial index по SKU: NULL-значения не мешают уникальности.
        b.HasIndex(x => new { x.Marketplace, x.StoreId, x.ExternalSku })
            .HasFilter("external_sku IS NOT NULL");

        b.HasIndex(x => x.ProductId);
    }
}