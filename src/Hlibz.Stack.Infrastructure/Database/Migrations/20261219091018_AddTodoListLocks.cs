using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hlibz.Stack.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261219091018_AddTodoListLocks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "locked_at",
            table: "todo_lists",
            type: "INTEGER",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "locked_at",
            table: "todo_lists");
    }
}
