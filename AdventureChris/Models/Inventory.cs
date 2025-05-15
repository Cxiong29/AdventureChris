using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Inventory
    {
        public void ItemByName(Character character, string searchName)
        {
            if (character?.Inventory == null || !character.Inventory.Any())
            {
                Console.WriteLine($"{character?.Name} has no inventory.");
                return;
            }

            var matchedItems = character.Inventory
                .Where(item => item.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine($"{character.Name}'s matching items:");
            foreach (var item in matchedItems)
            {
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Type: {item.Type}");
            }
        }
        public void ItemByType(Character character, string searchType)
        {
            if (character?.Inventory == null || !character.Inventory.Any())
            {
                Console.WriteLine($"{character?.Name} has no inventory.");
                return;
            }

            var matchedItems = character.Inventory
                .Where(item => item.Type.Contains(searchType, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine($"{character.Name}'s matching items:");
            foreach (var item in matchedItems)
            {
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Type: {item.Type}");
            }
        }
        public void SortItem(Character character, string sortOption)
        {
            if (character?.Inventory == null || !character.Inventory.Any())
            {
                Console.WriteLine($"{character?.Name} has no inventory.");
                return;
            }

            IEnumerable<Item> sortedItems = sortOption.ToLower() switch
            {
                "name" => character.Inventory.OrderBy(item => item.Name),
                "type" => character.Inventory.OrderBy(item => item.Type),
                "sort" => character.Inventory.OrderBy(item => item.Sort),
                _ => character.Inventory
            };

            Console.WriteLine($"Sorted Items by {sortOption}:");
            foreach (var item in sortedItems)
            {
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Type: {item.Type}");
            }
        }
    }


}
