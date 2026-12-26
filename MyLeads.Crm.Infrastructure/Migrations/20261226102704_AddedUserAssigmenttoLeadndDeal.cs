using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLeads.Crm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedUserAssigmenttoLeadndDeal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AssignedToUserId",
                table: "Leads",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedToUserId",
                table: "Deals",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedToUserId",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "AssignedToUserId",
                table: "Deals");
        }
    }
}
