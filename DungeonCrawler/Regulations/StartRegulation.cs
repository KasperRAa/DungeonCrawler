using DungeonCrawler.DungeonRoomLibrary;
using RoomLibrary.Regulations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.Regulations
{
    internal class StartRegulation : Regulation<Drawing, Chamber, Dungeon>
    {
        public StartRegulation()
        {
            AddScale(new StartScale());
        }

        private class StartScale : Scale<Drawing, Chamber, Dungeon>
        {
            public override int CheckWeight(Chamber placement, Dungeon building)
            {
                var placementSpace = placement.RoomSpace;

                int dx1, dx2, dy1, dy2;
                dx1 = building.FloorSpace.Left - placementSpace.Left;
                dx2 = placementSpace.Right - building.FloorSpace.Right;
                dy1 = building.FloorSpace.Top - placementSpace.Top;
                dy2 = placementSpace.Bottom - building.FloorSpace.Bottom;

                int dx, dy;
                dx = Math.Max(dx1, dx2);
                dy = Math.Max(dy1, dy2);

                return Math.Max(dx, dy);
            }
        }
    }

}
