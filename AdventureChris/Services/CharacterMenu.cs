using AdventureChris.Data;
using AdventureChris.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AdventureChris.Services
{
    public class CharacterMenu
    {
        private readonly GameContext _gameContext;
        private readonly CharacterManager _characterManager;
        private object selectedChar;

        public CharacterMenu(GameContext gameContext)
        {
            _gameContext = gameContext;
            _characterManager = new CharacterManager(gameContext);
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("   \nCharacter Menu");
                Console.WriteLine("1. Display Characters");
                Console.WriteLine("2. Search Character by Name");
                Console.WriteLine("3. Add New Character");
                Console.WriteLine("4. Edit Character");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Enter your choice: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        DisplayCharacters();
                        break;
                    case "2":
                        SearchForCharacter();
                        break;
                    case "3":
                        AddNewCharacter();
                        break;
                    case "4":
                        EditCharacter();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid Selection");
                        break;
                }
            }
        }
        public void DisplayCharacters()
        {
            var characters = _gameContext.Characters
                .Include(c => c.Abilities)
                .ToList();

            if (characters.Any())
            {
                Console.WriteLine("\nCharacters:");
                foreach (var character in characters)
                {
                    Console.WriteLine($"\nCharacter ID: {character.Id}, Name: {character.Name}, Level: {character.Level}, Room ID: {character.RoomId}");

                    switch (character)
                    {
                        case Vampire v:
                            Console.WriteLine($"Type: Vampire, Strength Level: {v.StrengthLevel}");
                            break;
                        case Zombie z:
                            Console.WriteLine($"Type: Zombie, Bite Power: {z.BitePower}");
                            break;
                        case Witch w:
                            Console.WriteLine($"Type: Witch, Cast Level: {w.CastLevel}");
                            break;
                        case Banshee b:
                            Console.WriteLine($"Type: Banshee, Scream Power: {b.ScreamPower}");
                            break;
                        case Bogeyman bo:
                            Console.WriteLine($"Type: Bogeyman, Scare Level: {bo.ScareLevel}");
                            break;
                        case Human h:
                            Console.WriteLine($"Type: Human, Run Speed: {h.RunSpeed}");
                            break;
                        case Siren s:
                            Console.WriteLine($"Type: Siren, Song Power: {s.SongPower}");
                            break;
                        case Werewolf ww:
                            Console.WriteLine($"Type: Werewolf, Scratch Power: {ww.ScratchPower}");
                            break;
                        default:
                            Console.WriteLine("Type: Unknown");
                            break;
                    }
                    if (character.Abilities != null && character.Abilities.Any())
                    {
                        Console.WriteLine("Abilities:");
                        foreach (var ability in character.Abilities)
                        {
                            Console.WriteLine($"  - {ability.Name} (Attack Bonus: {ability.Attack}, Defense Bonus: {ability.Defense})");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Abilities: None");
                    }
                }
            }
            else
            {
                Console.WriteLine("No characters available.");
            }
        }

        public void SearchForCharacter()
        {
            Console.Write("\nEnter character name to search: ");
            string inputName = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(inputName))
            {
                Console.WriteLine("Invalid input. Please enter a name.");
                return;
            }

            var character = _gameContext.Characters
                .FirstOrDefault(c => c.Name.ToLower() == inputName.ToLower());

            if (character == null)
            {
                Console.WriteLine("Character not found.");
                return;
            }

            Console.WriteLine($"\nCharacter found:");
            Console.WriteLine($"ID: {character.Id}, Name: {character.Name}, Level: {character.Level}, Room ID: {character.RoomId}, Type: {character.GetType().Name}");

            switch (character)
            {
                case Vampire v:
                    Console.WriteLine($"Strength Level: {v.StrengthLevel}");
                    break;
                case Zombie z:
                    Console.WriteLine($"Bite Power: {z.BitePower}");
                    break;
                case Witch w:
                    Console.WriteLine($"Cast Level: {w.CastLevel}");
                    break;
                case Banshee b:
                    Console.WriteLine($"Scream Power: {b.ScreamPower}");
                    break;
                case Bogeyman bo:
                    Console.WriteLine($"Scare Level: {bo.ScareLevel}");
                    break;
                case Human h:
                    Console.WriteLine($"Run Speed: {h.RunSpeed}");
                    break;
                case Siren s:
                    Console.WriteLine($"Song Power: {s.SongPower}");
                    break;
                case Werewolf ww:
                    Console.WriteLine($"Scratch Power: {ww.ScratchPower}");
                    break;
                default:
                    Console.WriteLine("No additional stats available.");
                    break;
            }

            Console.WriteLine();
        }

        public void AddNewCharacter()
        {
            Console.WriteLine("\n-- Create a New Character --");

            Console.Write("Enter character name: ");
            string name = Console.ReadLine();

            Console.Write("Enter level (number): ");
            int level = int.Parse(Console.ReadLine());

            Console.Write("Enter room ID: ");
            int roomId = int.Parse(Console.ReadLine());

            Console.Write("Enter character type (Vampire, Zombie, Witch, etc.): ");
            string type = Console.ReadLine();

            Character newCharacter = type.ToLower() switch
            {
                "vampire" => new Vampire { Name = name, Level = level, RoomId = roomId, StrengthLevel = 5 },
                "zombie" => new Zombie { Name = name, Level = level, RoomId = roomId, BitePower = 3 },
                "witch" => new Witch { Name = name, Level = level, RoomId = roomId, CastLevel = 4 },
                "banshee" => new Banshee { Name = name, Level = level, RoomId = roomId, ScreamPower = 4 },
                "bogeyman" => new Bogeyman { Name = name, Level = level, RoomId = roomId, ScareLevel = 5 },
                "human" => new Human { Name = name, Level = level, RoomId = roomId, RunSpeed = 3 },
                "siren" => new Siren { Name = name, Level = level, RoomId = roomId, SongPower = 4 },
                "werewolf" => new Werewolf { Name = name, Level = level, RoomId = roomId, ScratchPower = 4 },
                _ => throw new Exception("Invalid character type."),
            };

            _gameContext.Characters.Add(newCharacter);
            _gameContext.SaveChanges();

            Console.WriteLine($"Character '{name}' created and saved successfully!\n");
        }
        public void EditCharacter()
        {
            Console.WriteLine("\n-- Edit a Character --");

            var characters = _gameContext.Characters.ToList();
            if (!characters.Any())
            {
                Console.WriteLine("No characters found.");
                return;
            }

            foreach (var character in characters)
            {
                Console.WriteLine($"ID: {character.Id}, Name: {character.Name}, Level: {character.Level}, Type: {character.GetType().Name}");
            }

            Console.Write("Enter the ID of the character you want to edit: ");
            if (!int.TryParse(Console.ReadLine(), out int characterId))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var selectedCharacter = _gameContext.Characters.FirstOrDefault(c => c.Id == characterId);
            if (selectedCharacter == null)
            {
                Console.WriteLine("Character not found.");
                return;
            }

            Console.WriteLine($"Editing {selectedCharacter.Name} ({selectedCharacter.GetType().Name})");

            Console.Write("New Level: ");
            if (int.TryParse(Console.ReadLine(), out int newLevel))
                selectedCharacter.Level = newLevel;

            switch (selectedCharacter)
            {
                case Vampire v:
                    Console.Write("New Strength Level: ");
                    if (int.TryParse(Console.ReadLine(), out int strength))
                        v.StrengthLevel = strength;
                    break;

                case Zombie z:
                    Console.Write("New Bite Power: ");
                    if (int.TryParse(Console.ReadLine(), out int bite))
                        z.BitePower = bite;
                    break;

                case Witch w:
                    Console.Write("New Cast Level: ");
                    if (int.TryParse(Console.ReadLine(), out int cast))
                        w.CastLevel = cast;
                    break;

                case Banshee b:
                    Console.Write("New Scream Power: ");
                    if (int.TryParse(Console.ReadLine(), out int scream))
                        b.ScreamPower = scream;
                    break;

                case Bogeyman bo:
                    Console.Write("New Scare Level: ");
                    if (int.TryParse(Console.ReadLine(), out int scare))
                        bo.ScareLevel = scare;
                    break;

                case Human h:
                    Console.Write("New Run Speed: ");
                    if (int.TryParse(Console.ReadLine(), out int speed))
                        h.RunSpeed = speed;
                    break;

                case Siren s:
                    Console.Write("New Song Power: ");
                    if (int.TryParse(Console.ReadLine(), out int song))
                        s.SongPower = song;
                    break;

                case Werewolf wwf:
                    Console.Write("New Scratch Power: ");
                    if (int.TryParse(Console.ReadLine(), out int scratch))
                        wwf.ScratchPower = scratch;
                    break;

                default:
                    Console.WriteLine("Unknown character type.");
                    break;
            }

            _gameContext.SaveChanges();
            Console.WriteLine("Character updated successfully.\n");

        }

        public void AssignToRoom()
        {
            Console.WriteLine("\n-- Assign Character to Room --");

            var rooms = _gameContext.Rooms.ToList();
            foreach (var room in rooms)
            {
                Console.WriteLine($"Room ID: {room.Id}, Name: {room.Name}");
            }

            Console.Write("Enter the ID of the room to assign character to: ");
            if (!int.TryParse(Console.ReadLine(), out int roomId))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var selectedRoom = _gameContext.Rooms.FirstOrDefault(r => r.Id == roomId);
            if (selectedRoom == null)
            {
                Console.WriteLine("Room not found.");
                return;
            }

            var characters = _gameContext.Characters.ToList();
            foreach (var character in characters)
            {
                Console.WriteLine($"Character ID: {character.Id}, Name: {character.Name}");
            }

            Console.Write("Enter the ID of the character to assign to the room: ");
            if (!int.TryParse(Console.ReadLine(), out int characterId))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var selectedCharacter = _gameContext.Characters.FirstOrDefault(c => c.Id == characterId);
            if (selectedCharacter == null)
            {
                Console.WriteLine("Character not found.");
                return;
            }

            selectedCharacter.RoomId = selectedRoom.Id;
            _gameContext.SaveChanges();

            Console.WriteLine($"Character '{selectedCharacter.Name}' assigned to room '{selectedRoom.Name}' successfully!\n");
        }
    }
}
