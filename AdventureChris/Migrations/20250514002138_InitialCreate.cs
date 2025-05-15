using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AdventureChris.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Characters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    ScreamPower = table.Column<int>(type: "int", nullable: true),
                    ScareLevel = table.Column<int>(type: "int", nullable: true),
                    RunSpeed = table.Column<int>(type: "int", nullable: true),
                    Experience = table.Column<int>(type: "int", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SongPower = table.Column<int>(type: "int", nullable: true),
                    StrengthLevel = table.Column<int>(type: "int", nullable: true),
                    ScratchPower = table.Column<int>(type: "int", nullable: true),
                    CastLevel = table.Column<int>(type: "int", nullable: true),
                    BitePower = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Characters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Characters_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CharacterId = table.Column<int>(type: "int", nullable: false),
                    IsEquipped = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sort = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Items_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "A local pub where all monsters can rest before they start their journey.", "Paddy's Pub" },
                    { 2, "North of the pub is the Town Square. In the center of the Town Square is a huge fountain wrapped in ivy vines.", "Town Square Fountain " },
                    { 3, "Located east of the Town Square stands a dark, stone castle. Someone resides there, but no one knows who.", "Stone Castle" },
                    { 4, "To the west of Town Square is Fenley's Cave. A tunnel of darkness with stalagmites protruding from the ground.", "Fenley's Cave" },
                    { 5, "North of the Town Square lies the Transylvania Forest, its looming, towering trees casting a constant shadow over the small town.", "Transylvania Forest" },
                    { 6, "North beyond the Transylvania Forest, stood a tiny, crooked hut. A jagged wooden fence enclosed the yard, strung with animal bones and doll heads that swayed in the wind.", "Witch's Hut" }
                });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "Discriminator", "Level", "Name", "RoomId", "ScreamPower" },
                values: new object[,]
                {
                    { 1, "Banshee", 1, "Banjo", 1, 2 },
                    { 2, "Banshee", 2, "Banter", 1, 5 }
                });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "Discriminator", "Level", "Name", "RoomId", "ScareLevel" },
                values: new object[] { 3, "Bogeyman", 5, "FreddyK", 1, 8 });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "Discriminator", "Level", "Name", "RoomId", "RunSpeed" },
                values: new object[] { 4, "Human", 8, "Chris", 1, 4 });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "Discriminator", "Level", "Name", "RoomId", "SongPower" },
                values: new object[] { 5, "Siren", 2, "Tilly", 2, 4 });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "Discriminator", "Level", "Name", "RoomId", "StrengthLevel" },
                values: new object[,]
                {
                    { 6, "Vampire", 7, "Eddy", 3, 9 },
                    { 7, "Vampire", 2, "Ella", 3, 5 }
                });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "Discriminator", "Level", "Name", "RoomId", "ScratchPower" },
                values: new object[] { 8, "Werewolf", 7, "Lucius", 4, 9 });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "CastLevel", "Discriminator", "Level", "Name", "RoomId" },
                values: new object[,]
                {
                    { 9, 9, "Witch", 6, "Scarlet", 6 },
                    { 10, 6, "Witch", 4, "Agatha", 6 }
                });

            migrationBuilder.InsertData(
                table: "Characters",
                columns: new[] { "Id", "BitePower", "Discriminator", "Level", "Name", "RoomId" },
                values: new object[] { 11, 5, "Zombie", 2, "Glenn", 5 });

            migrationBuilder.CreateIndex(
                name: "IX_Characters_RoomId",
                table: "Characters",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_CharacterId",
                table: "Items",
                column: "CharacterId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Characters");

            migrationBuilder.DropTable(
                name: "Rooms");
        }
    }
}
