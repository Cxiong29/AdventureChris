using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Witch : Character
    {
        public int CastLevel { get; set; }

        public virtual List<Item> Inventory { get; set; } = new List<Item>();

        public Witch() : base("", 0)
        {
        }
        public Witch(string name, int health, int castLevel) : base(name, health)
        {
            CastLevel = castLevel;
        }
        public override void AttackPower(ICharacter target)
        {

            Console.WriteLine($"{Name} attacks {target.Name} with a spell!");
        }
    }
}
