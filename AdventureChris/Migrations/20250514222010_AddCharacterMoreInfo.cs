using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AdventureChris.Migrations
{
    /// <inheritdoc />
    public partial class AddCharacterMoreInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "CharacterId", "IsEquipped", "Name", "Sort", "Type" },
                values: new object[,]
                {
                    { 1, 1, true, "Silver Comb", 1, "Weapon" },
                    { 2, 2, true, "Megaphone", 1, "Weapon" },
                    { 3, 2, true, "Harry's Cloak", 2, "Armor" },
                    { 4, 3, true, "Darkness Orb", 1, "Weapon" },
                    { 5, 3, true, "Blanket", 2, "Armor" },
                    { 6, 4, true, "Flashlight", 1, "Weapon" },
                    { 7, 4, true, "Wooden Stake", 1, "Weapon" },
                    { 8, 5, true, "Music Note", 1, "Weapon" },
                    { 9, 5, true, "CrownOfProtection", 2, "Armor" },
                    { 10, 6, true, "Fangs", 1, "Weapon" },
                    { 11, 6, true, "Daylight Ring", 2, "Armor" },
                    { 12, 7, true, "BloodFlask", 1, "Weapon" },
                    { 13, 8, true, "Claw", 1, "Weapon" },
                    { 14, 8, true, "Shock Collar", 2, "Armor" },
                    { 15, 9, true, "Cauldron", 1, "Weapon" },
                    { 16, 10, true, "Potion", 1, "Weapon" },
                    { 17, 10, true, "Witch's Hat", 2, "Armor" },
                    { 18, 11, true, "Brain", 1, "Weapon" },
                    { 19, 11, true, "Cadaverine Aerosol", 2, "Armor" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 19);
        }
    }
}
