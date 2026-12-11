using GrandSeller.Core.Modules.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GrandSeller.Infrastructure.Persistence.Catalog;

public sealed class ProductBarcodeConfig : IEntityTypeConfiguration<ProductBarcode>
{
    public void Configure(EntityTypeBuilder<ProductBarcode> b)
    {
        b.ToTable("product_barcodes", "catalog");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).ValueGeneratedNever();

        b.Property(x => x.Barcode).HasMaxLength(64).IsRequired();
        b.Property(x => x.Source).HasMaxLength(32);

        b.HasIndex(x => new { x.ProductId, x.Barcode }).IsUnique();
        b.HasIndex(x => x.Barcode);   // матчинг товаров между МП
    }
}