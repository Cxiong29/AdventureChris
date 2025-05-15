using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdventureChris.Data;
using AdventureChris.Models;
using Microsoft.EntityFrameworkCore;

    public class AdventureChrisGame
    {
        private Room currentRoom;
        private readonly GameContext db;
        private readonly RoomManager roomManager;
        private readonly Player player;

    public AdventureChrisGame(GameContext context)
        {

        db = context ?? throw new ArgumentNullException(nameof(context), "GameContext was not injected.");

        roomManager = new RoomManager(db);

        player = new Player("You", 8);

        currentRoom = db.Rooms
                .Include(r => r.NorthRoom)
                .Include(r => r.SouthRoom)
                .Include(r => r.EastRoom)
                .Include(r => r.WestRoom)
                .First(r => r.Id == 1);

    }

        public void Run()
        {
            bool playing = true;

            while (playing)
            {
                Console.WriteLine();
            Console.WriteLine($"You are in {currentRoom.Name}");
            Console.WriteLine("\nWhat would you like to do?");
                Console.WriteLine("1. Move");
                Console.WriteLine("2. Exit");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Move(); 
                        break;
                    case "2":
                        playing = false;
                        Console.WriteLine("Thanks for playing!");
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        private void Move()
        {
            Console.WriteLine("\nWhere would you like to go?");
            if (currentRoom.NorthRoom != null) Console.WriteLine("N. North");
            if (currentRoom.SouthRoom != null) Console.WriteLine("S. South");
            if (currentRoom.EastRoom != null) Console.WriteLine("E. East");
            if (currentRoom.WestRoom != null) Console.WriteLine("W. West");

            var input = Console.ReadLine()?.ToUpper();

            switch (input)
            {
                case "N":
                    if (currentRoom.NorthRoom != null)
                    {
                        LoadRoom(currentRoom.NorthRoomId.Value);
                    }
                    else Console.WriteLine("You can't go that way.");
                    break;

                case "S":
                    if (currentRoom.SouthRoom != null)
                    {
                        LoadRoom(currentRoom.SouthRoomId.Value);
                    }
                    else Console.WriteLine("You can not proceed.");
                    break;

                case "E":
                    if (currentRoom.EastRoom != null)
                    {
                        LoadRoom(currentRoom.EastRoomId.Value);
                    }
                    else Console.WriteLine("You can not proceed.");
                    break;

                case "W":
                    if (currentRoom.WestRoom != null)
                    {
                        LoadRoom(currentRoom.WestRoomId.Value);
                    }
                    else Console.WriteLine("You can not proceed.");
                    break;

                default:
                    Console.WriteLine("Invalid direction.");
                    break;
            }
        }

    private void LoadRoom(int roomId)
        {
            currentRoom = db.Rooms
                .Include(r => r.NorthRoom)
                .Include(r => r.SouthRoom)
                .Include(r => r.EastRoom)
                .Include(r => r.WestRoom)
                .First(r => r.Id == roomId);

            roomManager.EnterRoom(currentRoom.Id, player);
            Console.WriteLine($"\nYou are now in {currentRoom.Name}");
            Console.WriteLine(currentRoom.Description);
            PrintRoom(currentRoom);
    }

    public void PrintRoom(Room room)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Room: {room.Name}");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Description: {room.Description}");
        Console.ResetColor();
    }
}


