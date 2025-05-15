using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Banshee : Character
    {
        public int ScreamPower { get; set; }

        public virtual List<Item> Inventory { get; set; } = new List<Item>();

        public Banshee() : base("", 0)
        {
            
        }
        public Banshee(string name, int health, int screamPower) : base(name, health)
        {
            ScreamPower = screamPower;
        }
        public override void AttackPower(ICharacter target)
        {

            Console.WriteLine($"{Name} attacks {target.Name} with a SCREAM!");
        }
    }
}
