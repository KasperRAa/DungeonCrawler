using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DungeonCrawler.Characters;
using DungeonCrawler.Instructions;
using DungeonCrawler.TilesFolder;
using RoomLibrary;
using RoomLibrary.Enums;

namespace DungeonCrawler.DungeonRoomLibrary
{
    internal class Drawing : RoomBlueprint
    {
        private List<PlacementNPC> _npcs = new();
        private List<WeaponPlacement> _weapons = new();

        public int Width { get; }
        public int Height { get; }

        public string Name { get; }

        public TileTypes[,] Tiles;

        public Drawing(int width, int height, string name) : base(width, height)
        {
            Width = width * 12 + 1;
            Height = height * 12 + 1;

            Name = name;

            Tiles = new TileTypes[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                Tiles[x, 0] = TileTypes.Wall;
                Tiles[x, Height - 1] = TileTypes.Wall;
            }
            for (int y = 0; y < Height; y++)
            {
                Tiles[0, y] = TileTypes.Wall;
                Tiles[Width - 1, y] = TileTypes.Wall;
            }
        }

        public IReadOnlyList<NPC> GetNPCs() => _npcs.ConvertAll(NPC.GetFromPlacement);
        public IReadOnlyList<WeaponPlacement> GetWeapons() => _weapons;

        protected void SetDoor(Direction direction, int segment)
        {
            SetWall(direction, segment, true);

            switch (direction)
            {
                case Direction.North:
                    Tiles[segment * 12 + 6, 0               ] = TileTypes.Door;
                    break;
                case Direction.East:
                    Tiles[Width - 1       , segment * 12 + 6] = TileTypes.Door;
                    break;
                case Direction.South:
                    Tiles[segment * 12 + 6, Height - 1      ] = TileTypes.Door;
                    break;
                case Direction.West:
                    Tiles[0               , segment * 12 + 6] = TileTypes.Door;
                    break;
                default:
                    throw new Exception();
            }
        }
        protected void AddNPC(PlacementNPC instruction) => _npcs.Add(instruction);
        protected void AddWeapon(WeaponPlacement weapon) => _weapons.Add(weapon);

        public static Drawing GetFromInstructions(RoomInstructions instructions)
        {
            var drawing = new Drawing(instructions.Width, instructions.Height, instructions.Name);

            foreach (var segment in instructions.NorthDoors) drawing.SetDoor(Direction.North, segment);
            foreach (var segment in instructions.EastDoors) drawing.SetDoor(Direction.East, segment);
            foreach (var segment in instructions.SouthDoors) drawing.SetDoor(Direction.South, segment);
            foreach (var segment in instructions.WestDoors) drawing.SetDoor(Direction.West, segment);

            foreach (var pos in instructions.Walls) drawing.Tiles[pos.X, pos.Y] = TileTypes.Wall;
            foreach (var pos in instructions.Doors) drawing.Tiles[pos.X, pos.Y] = TileTypes.Door;

            if (instructions.Start.HasValue)
            {
                var pos = instructions.Start.Value;
                drawing.Tiles[pos.X, pos.Y] = TileTypes.Start;
            }
            if (instructions.End.HasValue)
            {
                var pos = instructions.End.Value;
                drawing.Tiles[pos.X, pos.Y] = TileTypes.End;
            }

            foreach (var npcs in instructions.NPCs)
            {
                foreach (var pos in npcs.Value)
                {
                    drawing.AddNPC(new PlacementNPC(npcs.Key, pos));
                }
            }
            foreach (var weapon in instructions.Weapons)
            {
                drawing.AddWeapon(weapon.Value);
            }

            return drawing;
        }
    }
}
