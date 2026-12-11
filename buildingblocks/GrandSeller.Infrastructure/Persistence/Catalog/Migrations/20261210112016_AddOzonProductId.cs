using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GrandSeller.Infrastructure.Persistence.Catalog.Migrations
{
    /// <inheritdoc />
    public partial class AddOzonProductId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "external_product_id",
                schema: "catalog",
                table: "market_listings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "ix_market_listings_marketplace_store_id_external_product_id",
                schema: "catalog",
                table: "market_listings",
                columns: new[] { "marketplace", "store_id", "external_product_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_market_listings_marketplace_store_id_external_product_id",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "external_product_id",
                schema: "catalog",
                table: "market_listings");
        }
    }
}
