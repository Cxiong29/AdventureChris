using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdventureChris.Models;
using Microsoft.EntityFrameworkCore;
using AdventureChris.Data;

namespace AdventureChris.Services
{
    public class InventoryMenu
    {
        private readonly GameContext _gameContext;
        public InventoryMenu(GameContext gameContext)
        {
            _gameContext = gameContext;
        }
        public void Show()
        {
            while (true)
            {
                Console.WriteLine("   \nInventory Menu");
                Console.WriteLine("1. View Weapons");
                Console.WriteLine("2. View Armor");
                Console.WriteLine("3. View Inventory");
                Console.WriteLine("4. Return to Main Menu");
                Console.Write("Enter your choice: ");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        ViewWeapons();
                        break;
                    case "2":
                        ViewArmor();
                        break;
                    case "3":
                        ViewInventory();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        private IEnumerable<Item> SortItemsBy(string sortBy)
        {
            var items = _gameContext.Items.ToList();

            return sortBy switch
            {
                "name" => items.OrderBy(i => i.Name),
                "attack" => items.OrderByDescending(i => (i as Weapon)?.Attack ?? 0),
                "defense" => items.OrderByDescending(i => (i as Armor)?.Defense ?? 0),
                _ => items
            };
        }

        private void ViewWeapons()
        {
            var weapons = _gameContext.Items
                .Where(i => i.Type.ToLower() == "weapon")
                .ToList();


            Console.WriteLine("\nWeapons:");
            foreach (var item in weapons)
            {
                DisplayItem(item);
            }
        }

        private void ViewArmor()
        {
            var armor = _gameContext.Items
                .Where(i => i.Type.ToLower() == "armor")
                .ToList();


            Console.WriteLine("\nArmor:");
            foreach (var item in armor)
            {
                DisplayItem(item);
            }
        }

        private void ViewInventory()
        {
            var items = _gameContext.Items.ToList();
            Console.WriteLine("\nAll Inventory Items:");
            foreach (var item in items)
            {
                DisplayItem(item);
            }
        }

        private void DisplayItem(Item item)
        {
            if (item is Weapon weapon)
            {
                Console.WriteLine($"[Weapon] ID: {weapon.Id}, Name: {weapon.Name}, Attack: {weapon.Attack}");
            }
            else if (item is Armor armor)
            {
                Console.WriteLine($"[Armor]  ID: {armor.Id}, Name: {armor.Name}, Defense: {armor.Defense}");
            }
            else
            {
                Console.WriteLine($"[Item]   ID: {item.Id}, Name: {item.Name}");
            }
        }
    }
}
