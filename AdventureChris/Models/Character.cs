using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models;

public abstract class Character : ICharacter
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Level { get; set; }
    public int Health { get; set; }

    public int RoomId { get; set; } 
    public virtual Room Room { get; set; }
    public string? MoreInfo { get; set; }
    public int Attack { get; set; } = 4;
    public virtual List<Item> Inventory { get; set; } = new List<Item>();

    public virtual ICollection<Ability> Abilities { get; set; } = new List<Ability>();
    
    public Character(string name, int health)
    {
        Name = name;
        Health = health;
        Abilities = new List<Ability>();
    }
    public virtual void AttackPower(ICharacter target)
    {
        Console.WriteLine($"{Name} attacks {target.Name}!");
        
        foreach (var ability in Abilities)
        {
            Console.WriteLine($"{Name} uses {ability.Name}!");
            target.Damage(ability.Attack);
        }

    }

    public void Damage(int damage)
    {
        Health -= damage;
        if (Health < 0)
        {
            Health = 0;
        }
        Console.WriteLine($"{Name} takes {damage} damage! Remaining health: {Health}");
    }
    public void Defense(int value)
    { 
        Console.WriteLine($"{Name} defends against {value} damage!");
    }

    void ICharacter.Attack(ICharacter target)
    {
        throw new NotImplementedException();
    }
}
