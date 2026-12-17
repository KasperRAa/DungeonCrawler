using DungeonCrawler.Characters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.Instructions
{
    internal class RoomInstructions
    {
        public string Name { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public HashSet<int> NorthDoors { get; set; }
        public HashSet<int> EastDoors { get; set; }
        public HashSet<int> SouthDoors { get; set; }
        public HashSet<int> WestDoors { get; set; }

        public HashSet<Point> Walls { get; set; }
        public HashSet<Point> Doors { get; set; }

        public Point? Start { get; set; }
        public Point? End { get; set; }

        public Dictionary<string, HashSet<Point>> NPCs { get; set; }
        public Dictionary<int, WeaponPlacement> Weapons { get; set; }

        public bool IsLimited { get; set; }

        public RoomInstructions() : this(1, 1, string.Empty) { }
        public RoomInstructions(int width, int height, string name)
        {
            Name = name;
            Width = width;
            Height = height;

            NorthDoors = new();
            EastDoors = new();
            SouthDoors = new();
            WestDoors = new();

            Walls = new();
            Doors = new();

            Start = null;
            End = null;

            NPCs = new();
            Weapons = new();

            IsLimited = false;
        }
    }
}
