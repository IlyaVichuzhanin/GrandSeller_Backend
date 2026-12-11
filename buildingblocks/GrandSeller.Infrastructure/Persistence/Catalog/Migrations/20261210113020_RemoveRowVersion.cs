using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GrandSeller.Infrastructure.Persistence.Catalog.Migrations
{
    /// <inheritdoc />
    public partial class RemoveRowVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "row_version",
                schema: "catalog",
                table: "products");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                schema: "catalog",
                table: "products",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "xmin",
                schema: "catalog",
                table: "products");

            migrationBuilder.AddColumn<byte[]>(
                name: "row_version",
                schema: "catalog",
                table: "products",
                type: "bytea",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);
        }
    }
}
