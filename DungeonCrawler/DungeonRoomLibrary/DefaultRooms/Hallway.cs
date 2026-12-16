using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.DungeonRoomLibrary.DefaultRooms
{
    internal class Hallway : Drawing
    {
        public Hallway() : base(1, 1, "Default Hallway")
        {
            SetDoor(Direction.South, 0);
            SetDoor(Direction.North, 0);
        }
    }
}
