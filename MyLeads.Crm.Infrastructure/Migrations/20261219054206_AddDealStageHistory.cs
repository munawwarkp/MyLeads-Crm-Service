using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLeads.Crm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDealStageHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DealStageHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DealId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreviousStageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NewStageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChangedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DealStageHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DealStageHistories_Deals_DealId",
                        column: x => x.DealId,
                        principalTable: "Deals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DealStageHistories_PipelineStages_NewStageId",
                        column: x => x.NewStageId,
                        principalTable: "PipelineStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DealStageHistories_PipelineStages_PreviousStageId",
                        column: x => x.PreviousStageId,
                        principalTable: "PipelineStages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DealStageHistories_DealId",
                table: "DealStageHistories",
                column: "DealId");

            migrationBuilder.CreateIndex(
                name: "IX_DealStageHistories_NewStageId",
                table: "DealStageHistories",
                column: "NewStageId");

            migrationBuilder.CreateIndex(
                name: "IX_DealStageHistories_PreviousStageId",
                table: "DealStageHistories",
                column: "PreviousStageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DealStageHistories");
        }
    }
}
