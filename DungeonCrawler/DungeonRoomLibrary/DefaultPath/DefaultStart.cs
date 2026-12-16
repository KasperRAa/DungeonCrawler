using DungeonCrawler.TilesFolder;
using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.DungeonRoomLibrary.DefaultPath
{
    internal class DefaultStart : Drawing
    {
        public DefaultStart() : base(1, 1, "Default Start")
        {
            SetDoor(Direction.South, 0);

            Tiles[6, 6] = TileTypes.Start;

            AddWeapon(new Instructions.WeaponPlacement(new Weapon("Cleaver", 6), new Point(6, 7)));
        }
    }
}
