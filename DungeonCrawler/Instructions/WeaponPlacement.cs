using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.Instructions
{
    internal class WeaponPlacement
    {
        public Weapon Weapon { get; }
        public Point Location { get; }

        public WeaponPlacement(Weapon weapon, Point location)
        {
            Weapon = weapon;
            Location = location;
        }
    }
}
