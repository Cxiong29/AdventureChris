using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{

    public class Player : Character
    {
        public int Experience { get; set; }

        public string UserName { get; set; }

        public virtual List<Item> Inventory { get; set; } = new List<Item>();

        public Player (string name, int health) : base(name, health)
        {
            Attack = 6;
        }
        public override void AttackPower(ICharacter target)
        {

            Console.WriteLine($"{Name} attacks {target.Name}!");
        }

        public void AddItem(Item item)
        {
            Inventory.Add(item);
            Console.WriteLine($"{Name} added {item.Name} to inventory.");
        }

        public void RemoveItem(Item item)
        {
            Inventory.Remove(item);
            Console.WriteLine($"{Name} removed {item.Name} from inventory.");
        }
        public void UseItem(string itemName)
        {
            var item = Inventory.FirstOrDefault(i => i.Name == itemName);
            if (item != null)
            {
                Console.WriteLine($"{Name} used {item.Name}.");
                Inventory.Remove(item);
            }
            else
            {
                Console.WriteLine($"{Name} does not have {itemName} in inventory.");
            }
        }

        public void EquipItem(string itemName)
        {
            var item = Inventory.FirstOrDefault(i => i.Name == itemName);
            if (item != null)
            {
                Console.WriteLine($"{Name} equipped {item.Name}.");
            }
            else
            {
                Console.WriteLine($"{Name} does not have {itemName} in inventory.");
            }
        }
        public void RemoveItem(string itemName)
        {
            var item = Inventory.FirstOrDefault(i => i.Name == itemName);
            if (item != null)
            {
                Console.WriteLine($"{Name} removed {item.Name} from inventory.");
                Inventory.Remove(item);
            }
            else
            {
                Console.WriteLine($"{Name} does not have {itemName} in inventory.");
            }
        }
    }
}
