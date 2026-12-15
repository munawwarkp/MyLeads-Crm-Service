using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLeads.Crm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLeadEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_PipelineStages_Id_PipelineId",
                table: "PipelineStages",
                columns: new[] { "Id", "PipelineId" });

            migrationBuilder.CreateTable(
                name: "Leads",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PipelineId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PipelineStageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leads", x => x.Id);
                    table.UniqueConstraint("AK_Leads_Id_PipelineId", x => new { x.Id, x.PipelineId });
                    table.ForeignKey(
                        name: "FK_Leads_PipelineStages_PipelineStageId_PipelineId",
                        columns: x => new { x.PipelineStageId, x.PipelineId },
                        principalTable: "PipelineStages",
                        principalColumns: new[] { "Id", "PipelineId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Leads_Pipelines_PipelineId",
                        column: x => x.PipelineId,
                        principalTable: "Pipelines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Leads_CompanyId_PipelineId",
                table: "Leads",
                columns: new[] { "CompanyId", "PipelineId" });

            migrationBuilder.CreateIndex(
                name: "IX_Leads_CompanyId_PipelineStageId",
                table: "Leads",
                columns: new[] { "CompanyId", "PipelineStageId" });

            migrationBuilder.CreateIndex(
                name: "IX_Leads_PipelineId",
                table: "Leads",
                column: "PipelineId");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_PipelineStageId_PipelineId",
                table: "Leads",
                columns: new[] { "PipelineStageId", "PipelineId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Leads");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_PipelineStages_Id_PipelineId",
                table: "PipelineStages");
        }
    }
}
