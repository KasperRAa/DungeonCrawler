using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.DungeonRoomLibrary.DefaultRooms
{
    internal class Cross : Drawing
    {
        public Cross() : base(1, 1, "Default Cross")
        {
            SetDoor(Direction.South, 0);
            SetDoor(Direction.East, 0);
            SetDoor(Direction.West, 0);
            SetDoor(Direction.North, 0);
        }
    }
}
