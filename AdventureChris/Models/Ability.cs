using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models
{
    public class Ability
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }

        public int CharacterId { get; set; }  
        public virtual Character Character { get; set; } = null!;

        public Ability() { }
        public Ability(string name, string description, int attack)
        {
            Name = name;
            Description = description;
            Attack = attack;
        }

        
        public void Execute()
        {
            Console.WriteLine($"{Name} has been executed! {Description}");
            
        }
    }
}
