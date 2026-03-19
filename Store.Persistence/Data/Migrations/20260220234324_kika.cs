using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Store.Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class kika : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_DeliveryMethods_deliveryMethodId",
                table: "Orders");

            migrationBuilder.AlterColumn<int>(
                name: "deliveryMethodId",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_DeliveryMethods_deliveryMethodId",
                table: "Orders",
                column: "deliveryMethodId",
                principalTable: "DeliveryMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_DeliveryMethods_deliveryMethodId",
                table: "Orders");

            migrationBuilder.AlterColumn<int>(
                name: "deliveryMethodId",
                table: "Orders",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_DeliveryMethods_deliveryMethodId",
                table: "Orders",
                column: "deliveryMethodId",
                principalTable: "DeliveryMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
