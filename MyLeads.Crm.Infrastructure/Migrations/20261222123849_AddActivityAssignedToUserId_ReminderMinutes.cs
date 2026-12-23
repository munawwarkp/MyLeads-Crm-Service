using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLeads.Crm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddActivityAssignedToUserId_ReminderMinutes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AssignedToUserId",
                table: "Activities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReminderMinutesBefore",
                table: "Activities",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedToUserId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "ReminderMinutesBefore",
                table: "Activities");
        }
    }
}
