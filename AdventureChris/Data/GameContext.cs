using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using AdventureChris.Models;
using System.Collections.Generic;
using System.Reflection.Emit;
using AdventureChris.Services;


namespace AdventureChris.Data
{
    public class GameContext : DbContext
    {
        public GameContext(DbContextOptions<GameContext> options) : base(options) { }

        public DbSet<Room> Rooms { get; set; }
        public DbSet<Character> Characters { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Ability> Abilities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Room>().HasData(

                new Room
                {
                    Id = 1,
                    Name = "Paddy's Pub",
                    Description = "A local pub where all monsters can rest before they start their journey.",
                    NorthRoomId = 2
                },
                new Room
                {
                    Id = 2,
                    Name = "Town Square Fountain ",
                    Description = "North of the pub is the Town Square. In the center of the Town Square is a huge fountain wrapped in ivy vines.",
                    SouthRoomId = 1,
                    NorthRoomId = 5,
                    EastRoomId = 3,
                    WestRoomId = 4
                },
                new Room
                {
                    Id = 3,
                    Name = "Stone Castle",
                    Description = "Located east of the Town Square stands a dark, stone castle. Someone resides there, but no one knows who.",
                    WestRoomId = 2
                },
                new Room
                {
                    Id = 4,
                    Name = "Fenley's Cave",
                    Description = "To the west of Town Square is Fenley's Cave. A tunnel of darkness with stalagmites protruding from the ground.",
                    EastRoomId = 2
                },
                new Room
                {
                    Id = 5,
                    Name = "Transylvania Forest",
                    Description = "North of the Town Square lies the Transylvania Forest, its looming, towering trees casting a constant shadow over the small town.",
                    SouthRoomId = 2,
                    NorthRoomId = 6
                },
                new Room
                {
                    Id = 6,
                    Name = "Witch's Hut",
                    Description = "North beyond the Transylvania Forest, stood a tiny, crooked hut. A jagged wooden fence enclosed the yard, strung with animal bones and doll heads that swayed in the wind.",
                    SouthRoomId = 5
                }
            );

            modelBuilder.Entity<Item>()
                .HasOne(i => i.Character)
                .WithMany(c => c.Inventory)
                .HasForeignKey(i => i.CharacterId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Ability>()
                .HasOne(a => a.Character)
                .WithMany(c => c.Abilities)
                .HasForeignKey(a => a.CharacterId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Character>()
                .HasOne(c => c.Room)
                .WithMany(r => r.Characters)
                .HasForeignKey(c => c.RoomId);

            modelBuilder.Entity<Room>()
                .HasOne(r => r.NorthRoom)
                .WithMany()
                .HasForeignKey(r => r.NorthRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Room>()
                .HasOne(r => r.SouthRoom)
                .WithMany()
                .HasForeignKey(r => r.SouthRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Room>()
                .HasOne(r => r.EastRoom)
                .WithMany()
                .HasForeignKey(r => r.EastRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Room>()
                .HasOne(r => r.WestRoom)
                .WithMany()
                .HasForeignKey(r => r.WestRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Room>()
                .HasMany(r => r.Characters)
                .WithOne(c => c.Room)
                .HasForeignKey(c => c.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Character>()
                .HasDiscriminator<string>("Discriminator")
                .HasValue<Vampire>("Vampire")
                .HasValue<Zombie>("Zombie")
                .HasValue<Witch>("Witch")
                .HasValue<Banshee>("Banshee")
                .HasValue<Bogeyman>("Bogeyman")
                .HasValue<Human>("Human")
                .HasValue<Siren>("Siren")
                .HasValue<Werewolf>("Werewolf")
                .HasValue<Player>("Player");

            modelBuilder.Entity<Banshee>().HasData(
                new Banshee { Id = 1, Name = "Screech", Level = 1, RoomId = 1, ScreamPower = 2, MoreInfo = "Cover your ears when you come across Screech." },
                new Banshee { Id = 2, Name = "Hawk", Level = 2, RoomId = 1, ScreamPower = 5, MoreInfo = "Cover your ears when you come across Hawk." }
            );

            modelBuilder.Entity<Bogeyman>().HasData(
                new Bogeyman { Id = 3, Name = "FreddyK", Level = 5, RoomId = 1, ScareLevel = 8, MoreInfo = "Freddy waits for you to fall asleep." }
            );

            modelBuilder.Entity<Human>().HasData(
                new Human { Id = 4, Name = "Chris", Level = 8, RoomId = 1, RunSpeed = 4, MoreInfo = "Chris can't do much, but try to survive." }
            );

            modelBuilder.Entity<Siren>().HasData(
                new Siren { Id = 5, Name = "Celine", Level = 2, RoomId = 2, SongPower = 4, MoreInfo = "Celine will draw you closer with her voice" }
            );

            modelBuilder.Entity<Vampire>().HasData(
                new Vampire { Id = 6, Name = "Eddy", Level = 7, RoomId = 3, StrengthLevel = 9, MoreInfo = "Eddy has a thirst for human blood." },
                new Vampire { Id = 7, Name = "Ella", Level = 2, RoomId = 3, StrengthLevel = 5, MoreInfo = "Ella has a thirst for human blood." }
            );

            modelBuilder.Entity<Werewolf>().HasData(
                new Werewolf { Id = 8, Name = "Lucius", Level = 7, RoomId = 4, ScratchPower = 9, MoreInfo = "Lucius will turn back to his human form during a full moon." }
            );

            modelBuilder.Entity<Witch>().HasData(
                new Witch { Id = 9, Name = "Scarlet", Level = 6, RoomId = 6, CastLevel = 9, MoreInfo = "Scarlet has the DarkHold." },
                new Witch { Id = 10, Name = "Agatha", Level = 4, RoomId = 6, CastLevel = 6, MoreInfo = "Agatha is looking for the DarkHold." }
            );

            modelBuilder.Entity<Zombie>().HasData(
                new Zombie { Id = 11, Name = "Glenn", Level = 2, RoomId = 5, BitePower = 5, MoreInfo = "Glenn wants your brain (or Negan's)." }
            );

            modelBuilder.Entity<Item>().HasData(
                new Item { Id = 1, Name = "Silver Comb", CharacterId = 1, IsEquipped = true, Type = "Weapon", Sort = 1 },
                new Item { Id = 2, Name = "Megaphone", CharacterId = 2, IsEquipped = true, Type = "Weapon", Sort = 1 },
                new Item { Id = 3, Name = "Harry's Cloak", CharacterId = 2, IsEquipped = true, Type = "Armor", Sort = 2 },
                new Item { Id = 4, Name = "Darkness Orb", CharacterId = 3, IsEquipped = true, Type = "Weapon", Sort = 1 },
                new Item { Id = 5, Name = "Blanket", CharacterId = 3, IsEquipped = true, Type = "Armor", Sort = 2 },
                new Item { Id = 6, Name = "Flashlight", CharacterId = 4, IsEquipped = true, Type = "Weapon", Sort = 1 },
                new Item { Id = 7, Name = "Wooden Stake", CharacterId = 4, IsEquipped = true, Type = "Weapon", Sort = 1 },
                new Item { Id = 8, Name = "Music Note", CharacterId = 5, IsEquipped = true, Type = "Weapon", Sort = 1 },
                new Item { Id = 9, Name = "CrownOfProtection", CharacterId = 5, IsEquipped = true, Type = "Armor", Sort = 2 },
                new Item { Id = 10, Name = "Fangs", CharacterId = 6, IsEquipped = true, Type = "Weapon", Sort = 1 },
                new Item { Id = 11, Name = "Daylight Ring", CharacterId = 6, IsEquipped = true, Type = "Armor", Sort = 2 },
                new Item { Id = 12, Name = "BloodFlask", CharacterId = 7, IsEquipped = true, Type = "Weapon", Sort = 1 },
                new Item { Id = 13, Name = "Claw", CharacterId = 8, IsEquipped = true, Type = "Weapon", Sort = 1 },
                new Item { Id = 14, Name = "Shock Collar", CharacterId = 8, IsEquipped = true, Type = "Armor", Sort = 2 },
                new Item { Id = 15, Name = "Cauldron", CharacterId = 9, IsEquipped = true, Type = "Weapon", Sort = 1 },
                new Item { Id = 16, Name = "Potion", CharacterId = 10, IsEquipped = true, Type = "Weapon", Sort = 1 },
                new Item { Id = 17, Name = "Witch's Hat", CharacterId = 10, IsEquipped = true, Type = "Armor", Sort = 2 },
                new Item { Id = 18, Name = "Brain", CharacterId = 11, IsEquipped = true, Type = "Weapon", Sort = 1 },
                new Item { Id = 19, Name = "Cadaverine Aerosol", CharacterId = 11, IsEquipped = true, Type = "Armor", Sort = 2 }
            );

            base.OnModelCreating(modelBuilder);
        }
    }

}


