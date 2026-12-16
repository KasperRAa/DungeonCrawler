using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.Characters
{
    internal class PlacementNPC
    {
        public string Name { get; set; }
        public Point Position { get; set; }

        public PlacementNPC(string name, Point position)
        {
            Name = name;
            Position = position;
        }
    }
}
