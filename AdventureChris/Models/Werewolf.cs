using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Werewolf : Character
    {
        public int ScratchPower { get; set; }

        public virtual List<Item> Inventory { get; set; } = new List<Item>();

        public Werewolf() : base("", 0)
        {

        }
        public Werewolf(string name, int health, int castLevel) : base(name, health)
        {
            ScratchPower = ScratchPower;
        }
        public override void AttackPower(ICharacter target)
        {

            Console.WriteLine($"{Name} attacks {target.Name} with its claws!");
        }
    }
}
