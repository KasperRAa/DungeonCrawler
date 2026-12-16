using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.DungeonRoomLibrary.DefaultRooms
{
    internal class Corner : Drawing
    {
        public Corner() : base(1, 1, "Default Corner")
        {
            SetDoor(Direction.South, 0);
            SetDoor(Direction.East, 0);
        }
    }
}
