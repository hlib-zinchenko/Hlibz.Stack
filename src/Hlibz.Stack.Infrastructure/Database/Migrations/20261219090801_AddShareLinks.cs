using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hlibz.Stack.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261219090801_AddShareLinks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "share_links",
            columns: table => new
            {
                id = table.Column<Guid>(type: "TEXT", nullable: false),
                todo_list_id = table.Column<Guid>(type: "TEXT", nullable: false),
                token = table.Column<string>(type: "TEXT", maxLength: 43, nullable: false),
                expires_at = table.Column<long>(type: "INTEGER", nullable: false),
                revoked_at = table.Column<long>(type: "INTEGER", nullable: true),
                created_at = table.Column<long>(type: "INTEGER", nullable: false),
                updated_at = table.Column<long>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_share_links", x => x.id);
                table.ForeignKey(
                    name: "fk_share_links_todo_lists_todo_list_id",
                    column: x => x.todo_list_id,
                    principalTable: "todo_lists",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_share_links_todo_list_id",
            table: "share_links",
            column: "todo_list_id");

        migrationBuilder.CreateIndex(
            name: "ix_share_links_token",
            table: "share_links",
            column: "token",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "share_links");
    }
}
