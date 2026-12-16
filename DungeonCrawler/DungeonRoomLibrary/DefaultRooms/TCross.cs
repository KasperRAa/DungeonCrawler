using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.DungeonRoomLibrary.DefaultRooms
{
    internal class TCross : Drawing
    {
        public TCross() : base(1, 1, "Default T-Cross")
        {
            SetDoor(Direction.South, 0);
            SetDoor(Direction.East, 0);
            SetDoor(Direction.West, 0);
        }
    }
}
