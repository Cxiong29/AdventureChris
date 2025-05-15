using AdventureChris.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AdventureChris.Services
{
    public class RoomMenu
    {
        private readonly GameContext _gameContext;

        public RoomMenu(GameContext gameContext)
        {
            _gameContext = gameContext;
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("\nRoom Menu");
                Console.WriteLine("1. Display Rooms");
                Console.WriteLine("2. Back to Main Menu");
                Console.Write("Enter your choice: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        DisplayRooms();
                        break;
                    case "2":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
        public void DisplayRooms()
        {
            var rooms = _gameContext.Rooms.Include(r => r.Characters).ToList();

            foreach (var room in rooms)
            {
                Console.WriteLine($"Room: {room.Name} - {room.Description}");
                foreach (var character in room.Characters)
                {
                    Console.WriteLine($"Character: {character.Name}, Level: {character.Level}");
                }
            }
        }
    }
}
