using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CharacterId { get; set; }
        public bool IsEquipped { get; set; }
        public string Type { get; set; }
        public int Sort { get; set; }
        public virtual Character Character { get; set; }

        public Item() { }   
        public Item(string name, string Type, int CharacterId)
        {
            Name = name;
            Type = Type;
            CharacterId = CharacterId;
            IsEquipped = false;
        }
        public void Equip()
        {
            IsEquipped = true;
        }
        public void Unequip()
        {
            IsEquipped = false;
        }
    }
}
