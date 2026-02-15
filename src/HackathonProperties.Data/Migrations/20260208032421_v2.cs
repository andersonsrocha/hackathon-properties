using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HackathonProperties.Data.Migrations
{
    /// <inheritdoc />
    public partial class v2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Plot_Properties_PropertyId",
                table: "Plot");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Plot",
                table: "Plot");

            migrationBuilder.RenameTable(
                name: "Plot",
                newName: "Plots");

            migrationBuilder.RenameIndex(
                name: "IX_Plot_PropertyId",
                table: "Plots",
                newName: "IX_Plots_PropertyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Plots",
                table: "Plots",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Plots_Properties_PropertyId",
                table: "Plots",
                column: "PropertyId",
                principalTable: "Properties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Plots_Properties_PropertyId",
                table: "Plots");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Plots",
                table: "Plots");

            migrationBuilder.RenameTable(
                name: "Plots",
                newName: "Plot");

            migrationBuilder.RenameIndex(
                name: "IX_Plots_PropertyId",
                table: "Plot",
                newName: "IX_Plot_PropertyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Plot",
                table: "Plot",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Plot_Properties_PropertyId",
                table: "Plot",
                column: "PropertyId",
                principalTable: "Properties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
