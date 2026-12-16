using DungeonCrawler.Characters;
using DungeonCrawler.Instructions;
using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.DungeonRoomLibrary.DefaultRooms
{
    internal class BlindEnd : Drawing
    {
        public BlindEnd() : base(1, 1, "Default Blind End")
        {
            SetDoor(Direction.South, 0);

            AddNPC(new PlacementNPC("DefaultNPC", new(6, 6)));
        }
    }
}
