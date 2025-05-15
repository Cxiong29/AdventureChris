using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Siren : Character
    {
        public int SongPower { get; set; }

        public virtual List<Item> Inventory { get; set; } = new List<Item>();

        public Siren() : base("", 0)
        {

        }
        public override void AttackPower(ICharacter target)
        {
            Console.WriteLine($"{Name} attacks {target.Name} with a power ballad!");
        }
        public Siren(string name, int health, int songPower) : base(name, health)
        {
            SongPower = songPower;
        }
    }
}
