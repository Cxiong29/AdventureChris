using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Vampire : Character
    {
        public int StrengthLevel { get; set; }

        public virtual List<Item> Inventory { get; set; } = new List<Item>();

        public Vampire() : base("", 0)
        {

        }
        public Vampire(string name, int health, int strengthLevel) : base(name, health)
        {
            StrengthLevel = strengthLevel;
        }
        public override void AttackPower(ICharacter target)
        {

            Console.WriteLine($"{Name} bites {target.Name} and drains health!");
        }
    }
}
