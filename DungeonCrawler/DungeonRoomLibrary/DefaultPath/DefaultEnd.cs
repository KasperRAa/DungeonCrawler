using DungeonCrawler.TilesFolder;
using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.DungeonRoomLibrary.DefaultPath
{
    internal class DefaultEnd : Drawing
    {
        public DefaultEnd() : base(1, 1, "Default End")
        {
            SetDoor(Direction.South, 0);

            Tiles[6, 6] = TileTypes.End;
        }
    }
}
