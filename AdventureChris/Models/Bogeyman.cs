using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Bogeyman : Character
    {
        public int ScareLevel { get; set; }

        public virtual List<Item> Inventory { get; set; } = new List<Item>();

        public Bogeyman() : base("", 0)
        {

        }
        public Bogeyman(string name, int health, int scareLevel) : base(name, health)
        {
            ScareLevel = scareLevel;
        }
        
        public override void AttackPower(ICharacter target)
        {

            Console.WriteLine($"{Name} attacks {target.Name} with spook!");
        }
    }
}
