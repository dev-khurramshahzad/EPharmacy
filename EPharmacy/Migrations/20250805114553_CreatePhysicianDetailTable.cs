using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EPharmacy.Migrations
{
    /// <inheritdoc />
    public partial class CreatePhysicianDetailTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__OrderItem__Order__59063A47",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "PrescriptionFilePath",
                table: "OrderItems");

            migrationBuilder.AlterColumn<int>(
                name: "OrderFId",
                table: "OrderItems",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK__OrderItem__Order__59063A47",
                table: "OrderItems",
                column: "OrderFId",
                principalTable: "Orders",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__OrderItem__Order__59063A47",
                table: "OrderItems");

            migrationBuilder.AlterColumn<int>(
                name: "OrderFId",
                table: "OrderItems",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "PrescriptionFilePath",
                table: "OrderItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK__OrderItem__Order__59063A47",
                table: "OrderItems",
                column: "OrderFId",
                principalTable: "Orders",
                principalColumn: "OrderId");
        }
    }
}
