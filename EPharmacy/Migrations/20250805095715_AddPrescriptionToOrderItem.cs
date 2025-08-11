using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EPharmacy.Migrations
{
    /// <inheritdoc />
    public partial class AddPrescriptionToOrderItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__Medicines__Categ__4F7CD00D",
                table: "Medicines");

            migrationBuilder.DropForeignKey(
                name: "FK__Medicines__Compa__5070F446",
                table: "Medicines");

            migrationBuilder.DropColumn(
                name: "CategoryName",
                table: "Medicines");

            migrationBuilder.DropColumn(
                name: "CompanyName",
                table: "Medicines");

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "Users",
                newName: "Password");

            migrationBuilder.AddColumn<string>(
                name: "PrescriptionFilePath",
                table: "OrderItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CompanyFId",
                table: "Medicines",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CategoryFId",
                table: "Medicines",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK__Medicines__Categ__4F7CD00D",
                table: "Medicines",
                column: "CategoryFId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK__Medicines__Compa__5070F446",
                table: "Medicines",
                column: "CompanyFId",
                principalTable: "Companies",
                principalColumn: "CompanyId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__Medicines__Categ__4F7CD00D",
                table: "Medicines");

            migrationBuilder.DropForeignKey(
                name: "FK__Medicines__Compa__5070F446",
                table: "Medicines");

            migrationBuilder.DropColumn(
                name: "PrescriptionFilePath",
                table: "OrderItems");

            migrationBuilder.RenameColumn(
                name: "Password",
                table: "Users",
                newName: "PasswordHash");

            migrationBuilder.AlterColumn<int>(
                name: "CompanyFId",
                table: "Medicines",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryFId",
                table: "Medicines",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "CategoryName",
                table: "Medicines",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyName",
                table: "Medicines",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK__Medicines__Categ__4F7CD00D",
                table: "Medicines",
                column: "CategoryFId",
                principalTable: "Categories",
                principalColumn: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK__Medicines__Compa__5070F446",
                table: "Medicines",
                column: "CompanyFId",
                principalTable: "Companies",
                principalColumn: "CompanyId");
        }
    }
}
