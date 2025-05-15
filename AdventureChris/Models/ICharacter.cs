using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Models;

public interface ICharacter
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Level { get; set; }
    void Damage (int damage);
    void Defense(int defense);

    void Attack(ICharacter target);
    
}

