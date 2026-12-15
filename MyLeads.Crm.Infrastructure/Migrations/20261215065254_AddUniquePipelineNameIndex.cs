using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLeads.Crm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniquePipelineNameIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pipelines_CompanyId_Type",
                table: "Pipelines");

            migrationBuilder.CreateIndex(
                name: "IX_Pipelines_CompanyId_Type_Name",
                table: "Pipelines",
                columns: new[] { "CompanyId", "Type", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pipelines_CompanyId_Type_Name",
                table: "Pipelines");

            migrationBuilder.CreateIndex(
                name: "IX_Pipelines_CompanyId_Type",
                table: "Pipelines",
                columns: new[] { "CompanyId", "Type" });
        }
    }
}
