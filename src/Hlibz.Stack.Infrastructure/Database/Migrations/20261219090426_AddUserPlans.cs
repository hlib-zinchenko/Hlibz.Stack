using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hlibz.Stack.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261219090426_AddUserPlans : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "plan",
            table: "users",
            type: "TEXT",
            maxLength: 20,
            nullable: false,
            // Users from before plans start on the Free plan.
            defaultValue: "Free");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "plan",
            table: "users");
    }
}
