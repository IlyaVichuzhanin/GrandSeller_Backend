using GrandSeller.Core.Modules.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GrandSeller.Infrastructure.Persistence.Catalog;

public sealed class ListingSkuConfig : IEntityTypeConfiguration<ListingSku>
{
    public void Configure(EntityTypeBuilder<ListingSku> b)
    {
        b.ToTable("listing_skus", "catalog");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();

        b.Property(x => x.Scheme).HasMaxLength(16).IsRequired();
        b.Property(x => x.Source).HasMaxLength(64);
        b.Property(x => x.QuantCode).HasMaxLength(64);

        b.HasIndex(x => new { x.ListingId, x.Sku }).IsUnique();
        b.HasIndex(x => x.Sku);   // поиск листинга по SKU из остатков/заказов
    }
}