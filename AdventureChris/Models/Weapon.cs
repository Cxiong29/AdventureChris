using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Weapon : Item
    {
        public int Attack { get; set; }
        public Weapon() { }
        public Weapon(string name, string Type, int characterId) : base(name, Type, characterId) { }
    }
}

