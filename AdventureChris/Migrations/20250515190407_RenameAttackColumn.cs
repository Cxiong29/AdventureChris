using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdventureChris.Migrations
{
    /// <inheritdoc />
    public partial class RenameAttackColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DefenseBonus",
                table: "Abilities",
                newName: "Defense");

            migrationBuilder.RenameColumn(
                name: "AttackBonus",
                table: "Abilities",
                newName: "Attack");

            migrationBuilder.AddColumn<int>(
                name: "Attack",
                table: "Characters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Health",
                table: "Characters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Abilities",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Attack", "Health" },
                values: new object[] { 4, 0 });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Attack", "Health" },
                values: new object[] { 4, 0 });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Attack", "Health" },
                values: new object[] { 4, 0 });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Attack", "Health" },
                values: new object[] { 4, 0 });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Attack", "Health" },
                values: new object[] { 4, 0 });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Attack", "Health" },
                values: new object[] { 4, 0 });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Attack", "Health" },
                values: new object[] { 4, 0 });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Attack", "Health" },
                values: new object[] { 4, 0 });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Attack", "Health" },
                values: new object[] { 4, 0 });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Attack", "Health" },
                values: new object[] { 4, 0 });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Attack", "Health" },
                values: new object[] { 4, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Attack",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "Health",
                table: "Characters");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Abilities");

            migrationBuilder.RenameColumn(
                name: "Defense",
                table: "Abilities",
                newName: "DefenseBonus");

            migrationBuilder.RenameColumn(
                name: "Attack",
                table: "Abilities",
                newName: "AttackBonus");
        }
    }
}
