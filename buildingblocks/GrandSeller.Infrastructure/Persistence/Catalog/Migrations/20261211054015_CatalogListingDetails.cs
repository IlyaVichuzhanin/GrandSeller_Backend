using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GrandSeller.Infrastructure.Persistence.Catalog.Migrations
{
    /// <inheritdoc />
    public partial class CatalogListingDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "description_category_id",
                schema: "catalog",
                table: "market_listings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "errors_json",
                schema: "catalog",
                table: "market_listings",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "external_created_at",
                schema: "catalog",
                table: "market_listings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "external_name",
                schema: "catalog",
                table: "market_listings",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "external_updated_at",
                schema: "catalog",
                table: "market_listings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "has_price",
                schema: "catalog",
                table: "market_listings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "has_stock",
                schema: "catalog",
                table: "market_listings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_archived",
                schema: "catalog",
                table: "market_listings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_auto_archived",
                schema: "catalog",
                table: "market_listings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_created",
                schema: "catalog",
                table: "market_listings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_discounted",
                schema: "catalog",
                table: "market_listings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_kgt",
                schema: "catalog",
                table: "market_listings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_super",
                schema: "catalog",
                table: "market_listings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "model_count",
                schema: "catalog",
                table: "market_listings",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<long>(
                name: "model_id",
                schema: "catalog",
                table: "market_listings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "moderate_status",
                schema: "catalog",
                table: "market_listings",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status",
                schema: "catalog",
                table: "market_listings",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status_description",
                schema: "catalog",
                table: "market_listings",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status_failed",
                schema: "catalog",
                table: "market_listings",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "status_updated_at",
                schema: "catalog",
                table: "market_listings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "type_id",
                schema: "catalog",
                table: "market_listings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "validation_status",
                schema: "catalog",
                table: "market_listings",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "volume_weight_kg",
                schema: "catalog",
                table: "market_listings",
                type: "numeric(10,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "listing_skus",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    listing_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sku = table.Column<long>(type: "bigint", nullable: false),
                    scheme = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    source = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    quant_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    external_created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_listing_skus", x => x.id);
                    table.ForeignKey(
                        name: "fk_listing_skus_market_listings_listing_id",
                        column: x => x.listing_id,
                        principalSchema: "catalog",
                        principalTable: "market_listings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_barcodes",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    barcode = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    is_primary = table.Column<bool>(type: "boolean", nullable: false),
                    source = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_barcodes", x => x.id);
                    table.ForeignKey(
                        name: "fk_product_barcodes_products_product_id",
                        column: x => x.product_id,
                        principalSchema: "catalog",
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_market_listings_status",
                schema: "catalog",
                table: "market_listings",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_listing_skus_listing_id_sku",
                schema: "catalog",
                table: "listing_skus",
                columns: new[] { "listing_id", "sku" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_listing_skus_sku",
                schema: "catalog",
                table: "listing_skus",
                column: "sku");

            migrationBuilder.CreateIndex(
                name: "ix_product_barcodes_barcode",
                schema: "catalog",
                table: "product_barcodes",
                column: "barcode");

            migrationBuilder.CreateIndex(
                name: "ix_product_barcodes_product_id_barcode",
                schema: "catalog",
                table: "product_barcodes",
                columns: new[] { "product_id", "barcode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "listing_skus",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "product_barcodes",
                schema: "catalog");

            migrationBuilder.DropIndex(
                name: "ix_market_listings_status",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "description_category_id",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "errors_json",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "external_created_at",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "external_name",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "external_updated_at",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "has_price",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "has_stock",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "is_archived",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "is_auto_archived",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "is_created",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "is_discounted",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "is_kgt",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "is_super",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "model_count",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "model_id",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "moderate_status",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "status",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "status_description",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "status_failed",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "status_updated_at",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "type_id",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "validation_status",
                schema: "catalog",
                table: "market_listings");

            migrationBuilder.DropColumn(
                name: "volume_weight_kg",
                schema: "catalog",
                table: "market_listings");
        }
    }
}
