using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Human : Character
    {
        public int RunSpeed { get; set; }

        public virtual List<Item> Inventory { get; set; } = new List<Item>();

        public Human() : base("", 0)
        {

        }
        public Human(string name, int health, int runSpeed) : base(name, health)
        {
            RunSpeed = runSpeed;
        }
        public override void AttackPower(ICharacter target)
        {

            Console.WriteLine($"{Name} can not attack {target.Name} and starts running!");
        }
    }
}
