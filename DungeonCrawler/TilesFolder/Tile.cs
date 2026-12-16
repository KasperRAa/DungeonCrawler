using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.TilesFolder
{
    internal class Tile
    {
        public TileTypes TileType { get; }
        public Image Image { get; private set; }

        public bool IsTraversable { get; private set; }
        public int Distance { get; set; }

        public int X;
        public int Y;

        public Tile(TileTypes tileType)
        {
            TileType = tileType;
            switch (tileType)
            {
                case TileTypes.Floor:
                    Image = Images.Floor;
                    IsTraversable = true;
                    break;
                case TileTypes.Wall:
                    Image = Images.Wall;
                    IsTraversable = false;
                    break;
                case TileTypes.Door:
                    Image = Images.DoorClosed;
                    IsTraversable = false;
                    break;
                case TileTypes.Start:
                    Image = Images.Start;
                    IsTraversable = true;
                    break;
                case TileTypes.End:
                    Image = Images.End;
                    IsTraversable = true;
                    break;
                default:
                    throw new Exception();
            }
        }

        public bool Interact()
        {
            if (TileType == TileTypes.Door && !IsTraversable)
            {
                IsTraversable = true;
                Image = Images.DoorOpen;
                return true;
            }
            return false;
        }
    }
}
