using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Store.Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class AlterPriceColumnName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Cost",
                table: "DeliveryMethods",
                newName: "Price");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Price",
                table: "DeliveryMethods",
                newName: "Cost");
        }
    }
}
