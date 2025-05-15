using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdventureChris.Migrations
{
    /// <inheritdoc />
    public partial class AddAbilitiesToCharacters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MoreInfo",
                table: "Characters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "MoreInfo", "Name" },
                values: new object[] { "Cover your ears when you come across Screech.", "Screech" });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "MoreInfo", "Name" },
                values: new object[] { "Cover your ears when you come across Hawk.", "Hawk" });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 3,
                column: "MoreInfo",
                value: "Freddy waits for you to fall asleep.");

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 4,
                column: "MoreInfo",
                value: "Chris can't do much, but try to survive.");

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "MoreInfo", "Name" },
                values: new object[] { "Celine will draw you closer with her voice", "Celine" });

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 6,
                column: "MoreInfo",
                value: "Eddy has a thirst for human blood.");

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 7,
                column: "MoreInfo",
                value: "Ella has a thirst for human blood.");

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 8,
                column: "MoreInfo",
                value: "Lucius will turn back to his human form during a full moon.");

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 9,
                column: "MoreInfo",
                value: "Scarlet has the DarkHold.");

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 10,
                column: "MoreInfo",
                value: "Agatha is looking for the DarkHold.");

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 11,
                column: "MoreInfo",
                value: "Glenn wants your brain (or Negan's).");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MoreInfo",
                table: "Characters");

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Banjo");

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Banter");

            migrationBuilder.UpdateData(
                table: "Characters",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Tilly");
        }
    }
}
