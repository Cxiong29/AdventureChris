using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdventureChris.Models;

namespace AdventureChris.Models;

    public class Room
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }


    public virtual ICollection<Character> Characters { get; set; } = new List<Character>();

    public int? NorthRoomId { get; set; }
    public int? SouthRoomId { get; set; }
    public int? EastRoomId { get; set; }
    public int? WestRoomId { get; set; }

    public virtual Room NorthRoom { get; set; }
    public virtual Room SouthRoom { get; set; }
    public virtual Room EastRoom { get; set; }
    public virtual Room WestRoom { get; set; }

    public override string ToString()
    {
        return $"{Name}\n{Description}";
    }


}

