using AdventureChris.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AdventureChris.Models
{
    public class CharacterManager
    {
        private readonly GameContext _context;

        public CharacterManager(GameContext context)
        {
            _context = context;
        }

        public async Task DisplayCharacterAbilitiesAsync()
        {
            Console.Write("Enter the Character ID: ");
            if (!int.TryParse(Console.ReadLine(), out int characterId))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var character = await _context.Characters
                .Include(c => c.Abilities)
                .FirstOrDefaultAsync(c => c.Id == characterId);

            if (character == null)
            {
                Console.WriteLine("Character not found.");
                return;
            }

            Console.WriteLine($"\nCharacter: {character.Name} (Level {character.Level})");

            if (character.Abilities == null || !character.Abilities.Any())
            {
                Console.WriteLine("No abilities found for this character.");
                return;
            }

            Console.WriteLine("Abilities:");
            foreach (var ability in character.Abilities)
            {
                Console.WriteLine($"- {ability.Name} | Attack Bonus: {ability.Attack}, Defense Bonus: {ability.Defense}");
            }
        }
    }

}

