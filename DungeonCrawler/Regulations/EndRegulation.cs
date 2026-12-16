using DungeonCrawler.DungeonRoomLibrary;
using RoomLibrary.Regulations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.Regulations
{
    internal class EndRegulation : Regulation<Drawing, Chamber, Dungeon>
    {
        public EndRegulation()
        {
            AddRule(new EndRule());
            AddScale(new EndScale());
        }

        private class EndRule : Rule<Drawing, Chamber, Dungeon>
        {
            public override bool CheckLegality(Chamber placement, Dungeon building)
            {
                foreach (var chamber in building.GetAllPlacedRooms())
                {
                    var space = chamber.RoomSpace;
                    for (int x = space.Left * 12; x <= space.Right * 12; x++)
                    {
                        for (int y = space.Top * 12; y <= space.Bottom * 12; y++)
                        {
                            if (building.GetTile(new(x, y)).TileType == TilesFolder.TileTypes.Start) return true;
                        }
                    }
                }
                return false;
            }
        }
        private class EndScale : Scale<Drawing, Chamber, Dungeon>
        {
            public override int CheckWeight(Chamber placement, Dungeon building)
            {
                Vector2 end = new(-1, -1);
                for (int x = 0; x < placement.RoomSpace.Width * 12 + 1; x++)
                {
                    for (int y = 0; y < placement.RoomSpace.Height * 12 + 1; y++)
                    {
                        if (placement.GetTile(x, y).TileType == TilesFolder.TileTypes.End)
                        {
                            end = new Vector2(x + placement.RoomSpace.X * 12, y + placement.RoomSpace.Y * 12);
                            break;
                        }
                    }
                    if (end.X != -1) break;
                }

                Vector2 start = new(-1, -1);
                foreach (var chamber in building.GetAllPlacedRooms())
                {
                    var space = chamber.RoomSpace;
                    for (int x = space.Left * 12; x <= space.Right * 12; x++)
                    {
                        for (int y = space.Top * 12; y <= space.Bottom * 12; y++)
                        {
                            if (building.GetTile(new(x, y)).TileType == TilesFolder.TileTypes.Start)
                            {
                                start = new Vector2(x, y);
                                break;
                            }
                        }
                    }
                    if (start.X != -1) break;
                }

                return (int)Vector2.Distance(start, end);
            }
        }
    }
}
