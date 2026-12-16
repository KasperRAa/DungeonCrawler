using DungeonCrawler.Characters;
using DungeonCrawler.Instructions;
using DungeonCrawler.TilesFolder;
using RoomLibrary;
using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.DungeonRoomLibrary
{
    internal class Chamber : RoomPlacement<Drawing>
    {
        public bool IsKnown { get; set; }

        public string Name { get => Blueprint.Name; }

        public Chamber(Drawing blueprint, Point location, Direction rotation) : base(blueprint, location, rotation)
        {
        }

        public Tile GetTile(int x, int y)
        {
            var point = GetPointFromRotation(new Point(x, y));

            return new Tile(Blueprint.Tiles[point.X, point.Y]);
        }
        public IReadOnlyList<NPC> GetNPCs()
        {
            List<NPC> result = new();
            foreach (var npc in Blueprint.GetNPCs())
            {
                var p = GetRotatePoint(npc.Position);
                npc.Position = new(RoomSpace.X * 12 + p.X, RoomSpace.Y * 12 + p.Y);
                result.Add(npc);
            }
            return result;
        }
        public IReadOnlyList<WeaponPlacement> GetWeapons()
        {
            List<WeaponPlacement> result = new();
            foreach (var weapon in Blueprint.GetWeapons())
            {
                var p = GetRotatePoint(weapon.Location);
                result.Add(new(weapon.Weapon, new(RoomSpace.X * 12 + p.X, RoomSpace.Y * 12 + p.Y)));
            }
            return result;
        }

        private Point GetPointFromRotation(Point point)
        {
            var area = RoomSpace;
            int height = area.Height * 12 + 1;
            int width = area.Width * 12 + 1;

            switch (Rotation)
            {
                case Direction.North:
                    return new Point(point.X, point.Y);
                case Direction.East:
                    return new Point(point.Y, width - point.X - 1);
                case Direction.South:
                    return new Point(width - point.X - 1, height - point.Y - 1);
                case Direction.West:
                    return new Point(height - point.Y - 1, point.X);
                default:
                    throw new Exception();
            }
        }
        private Point GetRotatePoint(Point point)
        {
            var area = RoomSpace;
            int height = area.Height * 12 + 1;
            int width = area.Width * 12 + 1;

            switch (Rotation)
            {
                case Direction.North:
                    return new Point(point.X, point.Y);
                case Direction.East:
                    return new Point(height - point.Y - 1, point.X);
                case Direction.South:
                    return new Point(width - point.X - 1, height - point.Y - 1);
                case Direction.West:
                    return new Point(point.Y, width - point.X - 1);
                default:
                    throw new Exception();
            }
        }
    }
}
