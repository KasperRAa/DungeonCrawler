using RoomLibrary;
using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.DungeonRoomLibrary
{
    internal class ChamberFactory : IPlacementFactory<Drawing, Chamber>
    {
        public Chamber CreatePlacement(Drawing blueprint, Point location, Direction rotation)
        {
            return new Chamber(blueprint, location, rotation);
        }
    }
}
