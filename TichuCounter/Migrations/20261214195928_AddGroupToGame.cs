using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TichuCounter.Migrations;

/// <inheritdoc />
public partial class _20261214195928_AddGroupToGame : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "group_id",
            table: "game",
            type: "char(36)",
            nullable: true,
            collation: "ascii_general_ci");

        migrationBuilder.CreateIndex(
            name: "IX_game_group_id",
            table: "game",
            column: "group_id");

        migrationBuilder.AddForeignKey(
            name: "FK_game_group_group_id",
            table: "game",
            column: "group_id",
            principalTable: "group",
            principalColumn: "id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_game_group_group_id",
            table: "game");

        migrationBuilder.DropIndex(
            name: "IX_game_group_id",
            table: "game");

        migrationBuilder.DropColumn(
            name: "group_id",
            table: "game");
    }
}
