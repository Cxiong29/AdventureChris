using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Armor : Item
    {
        public int Defense { get; set; }
        public Armor() { }
        public Armor(string name, string Type, int characterId) : base(name, Type, characterId) { }

    }
}
