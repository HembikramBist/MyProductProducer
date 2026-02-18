using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Producer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updatesaless : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Costumers_CostumerId",
                table: "Sales");

            migrationBuilder.AlterColumn<int>(
                name: "CostumerId",
                table: "Sales",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Costumers_CostumerId",
                table: "Sales",
                column: "CostumerId",
                principalTable: "Costumers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Costumers_CostumerId",
                table: "Sales");

            migrationBuilder.AlterColumn<int>(
                name: "CostumerId",
                table: "Sales",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Costumers_CostumerId",
                table: "Sales",
                column: "CostumerId",
                principalTable: "Costumers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
