using AdventureChris.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.IdentityModel.Tokens;


namespace AdventureChris.Models
{
    public class RoomManager
    {
        private readonly GameContext _context;

        public RoomManager(GameContext context)
        {
            _context = context;
        }

       
        public void EnterRoom(int roomId, Player player)
        {
            var room = _context.Rooms
                .Include(r => r.Characters)
                .FirstOrDefault(r => r.Id == roomId);

            if (room == null)
            {
                Console.WriteLine("Room not found.");
                return;
            }

            if (room.Characters.Any())
            {
                Console.WriteLine("You see the following characters:");
                foreach (var character in room.Characters)
                {
                    SetCharacterColor(character);
                    Console.WriteLine($"- {character.Name}");
                    Console.WriteLine(character.MoreInfo);
                    Console.ResetColor();
                }

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Do you want to fight? (yes/no)");
                Console.ResetColor();
                string input = Console.ReadLine().ToLower() ?? "";

                if (input == "yes")
                {
                    Console.WriteLine("You will fight!");

                    foreach (var character in room.Characters.ToList()) 
                    {
                        Console.WriteLine($"\nYou have encountered {character.Name}!");
                        Console.WriteLine($"Health: {character.Health}");
                        Console.WriteLine($"Attack: {character.Attack}");

                        Fight(player, character, room);
                        if (player.Health <= 0)
                        {
                            Console.WriteLine("Game Over!");
                            return;
                        }
                    }
                }
                else if (input == "no")
                {
                    Console.WriteLine("You have chosen to run away!");
                }
                else
                {
                    Console.WriteLine("Invalid input.");
                }
            }
            else
            {
                Console.WriteLine("No one to fight here.");
            }
        }

        private void Fight(Player player, Character character, Room room)
        {
            Console.WriteLine($"You attack {character.Name}!");
            character.Health -= player.Attack;
            Console.WriteLine($"{character.Name} has {character.Health} health left.");

            if (character.Health <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"You defeated {character.Name}!");
                Console.ResetColor();
                room.Characters.Remove(character);
                _context.SaveChanges();
                return;
            }

            Console.WriteLine($"{character.Name} attacks you!");
            player.Health -= character.Attack;
            Console.WriteLine($"You have {player.Health} health left.");

            if (player.Health <= 0)
            {
                Console.WriteLine("You have been defeated!");
            }
        }
        private void SetCharacterColor(Character character)
        {
            switch (character)
            {
                case Vampire:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case Zombie:
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case Banshee:
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    break;
                case Siren:
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    break;
                case Witch:
                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    break;
                case Werewolf:
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;
                case Bogeyman:
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    break;
                case Human:
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Gray;
                    break;
            }
        }
        public Room GetRoomById(int roomId)
        {
            return _context.Rooms
                .Include(r => r.Characters)
                .FirstOrDefault(r => r.Id == roomId);
        }
    }


}
