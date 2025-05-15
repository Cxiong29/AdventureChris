using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdventureChris.Migrations
{
    /// <inheritdoc />
    public partial class AddRoomNavigationProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EastRoomId",
                table: "Rooms",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NorthRoomId",
                table: "Rooms",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SouthRoomId",
                table: "Rooms",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WestRoomId",
                table: "Rooms",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Abilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AttackBonus = table.Column<int>(type: "int", nullable: false),
                    DefenseBonus = table.Column<int>(type: "int", nullable: false),
                    CharacterId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Abilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Abilities_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EastRoomId", "NorthRoomId", "SouthRoomId", "WestRoomId" },
                values: new object[] { null, 2, null, null });

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EastRoomId", "NorthRoomId", "SouthRoomId", "WestRoomId" },
                values: new object[] { 3, 5, 1, 4 });

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EastRoomId", "NorthRoomId", "SouthRoomId", "WestRoomId" },
                values: new object[] { null, null, null, 2 });

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "EastRoomId", "NorthRoomId", "SouthRoomId", "WestRoomId" },
                values: new object[] { 2, null, null, null });

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "EastRoomId", "NorthRoomId", "SouthRoomId", "WestRoomId" },
                values: new object[] { null, 6, 2, null });

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "EastRoomId", "NorthRoomId", "SouthRoomId", "WestRoomId" },
                values: new object[] { null, null, 5, null });

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_EastRoomId",
                table: "Rooms",
                column: "EastRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_NorthRoomId",
                table: "Rooms",
                column: "NorthRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_SouthRoomId",
                table: "Rooms",
                column: "SouthRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_WestRoomId",
                table: "Rooms",
                column: "WestRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Abilities_CharacterId",
                table: "Abilities",
                column: "CharacterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_Rooms_EastRoomId",
                table: "Rooms",
                column: "EastRoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_Rooms_NorthRoomId",
                table: "Rooms",
                column: "NorthRoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_Rooms_SouthRoomId",
                table: "Rooms",
                column: "SouthRoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_Rooms_WestRoomId",
                table: "Rooms",
                column: "WestRoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_Rooms_EastRoomId",
                table: "Rooms");

            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_Rooms_NorthRoomId",
                table: "Rooms");

            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_Rooms_SouthRoomId",
                table: "Rooms");

            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_Rooms_WestRoomId",
                table: "Rooms");

            migrationBuilder.DropTable(
                name: "Abilities");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_EastRoomId",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_NorthRoomId",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_SouthRoomId",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_WestRoomId",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "EastRoomId",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "NorthRoomId",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "SouthRoomId",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "WestRoomId",
                table: "Rooms");
        }
    }
}
