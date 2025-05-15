using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Zombie : Character
    {
        public int BitePower { get; set; }

        public virtual List<Item> Inventory { get; set; } = new List<Item>();

        public Zombie() : base("", 0)
        {
        }
        public Zombie(string name, int health, int bitePower) : base(name, health)
        {
            BitePower = bitePower;
        }
        public override void AttackPower(ICharacter target)
        {

            Console.WriteLine($"{Name} attacks {target.Name} with a bite!");
        }
    }
}
