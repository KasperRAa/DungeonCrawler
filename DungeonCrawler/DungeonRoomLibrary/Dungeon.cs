using DungeonCrawler.Characters;
using DungeonCrawler.DungeonRoomLibrary.DefaultPath;
using DungeonCrawler.DungeonRoomLibrary.DefaultRooms;
using DungeonCrawler.Instructions;
using DungeonCrawler.Regulations;
using DungeonCrawler.TilesFolder;
using RoomLibrary;
using RoomLibrary.Segmenters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.DungeonRoomLibrary
{
    internal class Dungeon : Floor<Drawing, Chamber, Dungeon>
    {
        public const int ImageSize = 64;

        private Point[] _directions = { new Point(1, 0), new Point(0, 1), new Point(-1, 0), new Point(0, -1) };

        private Tile[,] _tiles = new Tile[157, 157];
        private PC _player = new(Point.Empty, 10);
        private List<NPC> _npcs = new();
        private IEnumerable<NPC> _aliveNPCs { get => _npcs.Where(npc => npc.IsAlive); }
        private List<WeaponPlacement> _weapons = new();

        private List<string> _log = new();

        private int _turns = 0;
        private bool _gameWon = false;

        private bool _gameOver { get => _gameWon || !_player.IsAlive; }

        public Rectangle DungeonSpace = new Rectangle(0, 0, 157, 157);
        public IReadOnlyList<string> Log {  get => _log; }

        public Dungeon() : base(13, 13, new NoneSegmenter(), new ChamberFactory(), null)
        {
            AddDefaultBlueprint(new BlindEnd());
            AddDefaultBlueprint(new Hallway());
            AddDefaultBlueprint(new Corner());
            AddDefaultBlueprint(new TCross());
            AddDefaultBlueprint(new Cross());

            var instructions = InstructionsIO.GetAllRooms();

            List<Drawing> starts = new();
            List<Drawing> ends = new();
            foreach (var instruction in instructions)
            {
                var drawing = Drawing.GetFromInstructions(instruction);

                if (instruction.Start.HasValue) starts.Add(drawing);
                else if (instruction.End.HasValue) ends.Add(drawing);
                else if (instruction.IsLimited) AddImportantBlueprint(drawing, new(), 1);
                else AddStandardBlueprint(drawing, new());
            }

            Drawing start;
            if (starts.Count > 0) start = starts[Random.Next(starts.Count)];
            else start = new DefaultStart();

            Drawing end;
            if (ends.Count > 0) end = ends[Random.Next(ends.Count)];
            else end = new DefaultEnd();

            AddCriticalBlueprint(start, new StartRegulation(), 1);
            AddCriticalBlueprint(end, new EndRegulation(), 1);
        }

        public Tile GetTile(Point position) => _tiles[position.X, position.Y];

        public void MakeMove(Keys key)
        {
            if (_gameOver) return;

            Point delta;
            switch (key)
            {
                case Keys.W:
                    delta = new(0, -1);
                    break;
                case Keys.A:
                    delta = new(-1, 0);
                    break;
                case Keys.S:
                    delta = new(0, 1);
                    break;
                case Keys.D:
                    delta = new(1, 0);
                    break;
                case Keys.Space:
                    if (_weapons.Any(weapon => weapon.Location == _player.Position))
                    {
                        WeaponPlacement wp = _weapons.First(weapon => weapon.Location == _player.Position);
                        _log.Add($"You have abandoned your {_player.Weapon.Name} for a {wp.Weapon.Name}, with a change of {wp.Weapon.Damage - _player.Weapon.Damage} in damage.");
                        _player.Weapon = wp.Weapon;
                        _weapons.Remove(wp);
                    }
                    TakeTurn();
                    return;
                default:
                    throw new NotImplementedException();
            }

            var nextPoint = Point.Add(_player.Position, new Size(delta));
            Tile t = GetTile(nextPoint);
            if (t.IsTraversable)
            {
                var npc = _aliveNPCs.FirstOrDefault(npc => npc.Position == nextPoint);
                if (npc is not null)
                {
                    int damage = _player.Damage;
                    npc.Hurt(damage);
                    _log.Add($"You have hurt {npc.Name} for {damage} damage!\n{npc.Name}'s HP is now {npc.HP}.");
                    if (!npc.IsAlive)
                    {
                        _player.ConfirmKill();
                        _log.Add($"{npc.Name} is dead!\nYour MaxHP has been raised to {_player.MaxHP} and you have been healed.");
                    }
                }
                else
                {
                    _player.Move(delta);
                    var wp = _weapons.FirstOrDefault(weapon => weapon.Location == _player.Position);
                    if (wp is not null) _log.Add($"At your feet lies a {wp.Weapon.Name} ({wp.Weapon.Damage} damage).");
                    UpdateDistances();
                }

                if (_tiles[_player.Position.X, _player.Position.Y].TileType == TileTypes.End)
                {
                    _gameWon = true;
                    _log.Add($"!!!You won!!!");
                }
                else
                {
                    TakeTurn();
                }

                return;
            }
            else if (t.TileType == TileTypes.Door)
            {
                if (t.Interact())
                {
                    _log.Add("You have opened a Door.");
                    UpdateDistances();
                    TakeTurn();

                    foreach (var dif in _directions)
                    {
                        var chamber = GetChamber(t.X + dif.X, t.Y + dif.Y);
                        if (!chamber.IsKnown)
                        {
                            chamber.IsKnown = true;
                            _log.Add($"You discovered a new room!\nIt is a {chamber.Name}.");
                        }
                    }
                    return;
                }
                else
                {
                    return;
                }
            }
            else
            {
                return;
            }
        }

        public void DrawDungeon(Graphics g)
        {
            int width = (int)g.ClipBounds.Width;
            int height = (int)g.ClipBounds.Height;
            int halfWidth = width / 2;
            int halfHeight = height / 2;

            int displayWidth = (int)MathF.Ceiling((float)halfWidth / ImageSize);
            int displayHeight = (int)MathF.Ceiling((float)halfHeight / ImageSize);

            Image image;
            Point playerOffset = new Point(halfWidth - ImageSize / 2, halfHeight - ImageSize / 2);

            for (int x = -displayWidth; x <= displayWidth; x++)
            {
                for (int y = -displayHeight; y <= displayHeight; y++)
                {
                    Point p = new Point(x + _player.Position.X, y + _player.Position.Y);
                    if (!DungeonSpace.Contains(p)) continue;
                    if (!PointIsKnown(p)) continue;

                    image = GetTile(p).Image;
                    g.DrawImage(
                        image,
                        x * ImageSize + playerOffset.X,
                        y * ImageSize + playerOffset.Y,
                        ImageSize, ImageSize
                    );
                }
            }

            g.DrawImage(_player.Image, playerOffset.X, playerOffset.Y, ImageSize, ImageSize);

            foreach (NPC npc in _aliveNPCs)
            {
                var p = npc.Position;
                if (!PointIsKnown(p)) continue;
                g.DrawImage(
                    npc.Image,
                    (p.X - _player.Position.X) * ImageSize + playerOffset.X,
                    (p.Y - _player.Position.Y) * ImageSize + playerOffset.Y,
                    ImageSize, ImageSize);
            }

            foreach (WeaponPlacement weapon in _weapons)
            {
                var p = weapon.Location;
                if (!PointIsKnown(p)) continue;
                g.DrawImage(
                    Images.WeaponPackage,
                    (p.X - _player.Position.X) * ImageSize + playerOffset.X,
                    (p.Y - _player.Position.Y) * ImageSize + playerOffset.Y,
                    ImageSize, ImageSize);
            }

            g.FillRectangle(new SolidBrush(Color.FromArgb(0, 255, 255, 255)), g.ClipBounds);

            if (_gameOver)
            {
                List<string> texts;
                if (!_player.IsAlive)
                {
                    texts = new()
                    {
                        $"You have died\n",
                        $"The game lasted {_turns} turns, and you killed {_player.Kills} enemies\n",
                        $"In the end, your MaxHP was {_player.MaxHP} and you wielded a {_player.Weapon.Name}, which did {_player.Weapon.Damage} damage",
                        $"Press [ESC] to quit"
                    };
                }
                else
                {
                    texts = new()
                    {
                        $"You have won\n",
                        $"The game lasted {_turns} turns, and you killed {_player.Kills} enemies\n",
                        $"In the end, your HP was {_player.HP} out of {_player.MaxHP} and you wielded a {_player.Weapon.Name}, which did {_player.Weapon.Damage} damage",
                        $"Press [ESC] to quit"
                    };
                }

                Font font = new Font(FontFamily.GenericMonospace, 10, FontStyle.Bold);
                float offsetX = 0;
                float offsetY = 0;
                foreach (string text in texts)
                {
                    var size = g.MeasureString(text, font);
                    offsetX = MathF.Max(offsetX, size.Width);
                    offsetY += size.Height;
                }

                font = new Font(font.FontFamily, font.Size * g.ClipBounds.Width / offsetX / 2, font.Style);

                offsetX = 0;
                offsetY = 0;
                foreach (string text in texts)
                {
                    var size = g.MeasureString(text, font);
                    offsetX = MathF.Max(offsetX, size.Width);
                    offsetY += size.Height;
                }

                g.FillRectangle(Brushes.Black,
                    (g.ClipBounds.Width - offsetX) / 2 - font.Size,
                    (g.ClipBounds.Height - offsetY) / 2 - font.Size,
                    offsetX + font.Size * 2,
                    offsetY + font.Size * 2
                    );

                Brush brush = _player.IsAlive ? Brushes.LightGreen : Brushes.Red;

                offsetY = (g.ClipBounds.Height - offsetY) / 2;
                foreach (string text in texts)
                {
                    var size = g.MeasureString(text, font);
                    g.DrawString(text, font, brush, (g.ClipBounds.Width - size.Width) / 2, offsetY);
                    offsetY += size.Height;
                }
            }
        }
        public bool PointIsKnown(Point p)
        {
            if (GetChamber(p.X, p.Y).IsKnown) return true;
            if (DungeonSpace.Contains(new Point(p.X + 1, p.Y)) && GetChamber(p.X + 1, p.Y).IsKnown) return true;
            if (DungeonSpace.Contains(new Point(p.X, p.Y + 1)) && GetChamber(p.X, p.Y + 1).IsKnown) return true;
            if (DungeonSpace.Contains(new Point(p.X + 1, p.Y + 1)) && GetChamber(p.X + 1, p.Y + 1).IsKnown) return true;

            return false;
        }

        public void DrawPlayer(Graphics g)
        {
            int width = (int)g.ClipBounds.Width;
            int height = (int)g.ClipBounds.Height;
            string weapong = $"Weapon\nName: {_player.Weapon.Name}\nDamage: {_player.Weapon.Damage}";

            g.FillRectangle(Brushes.Gray, g.ClipBounds);

            float fontSize = 1;
            SizeF textSize;
            float offsetX = 0;
            float offsetY = 0;
            Font font;

            font = new(FontFamily.GenericMonospace, fontSize, FontStyle.Bold);
            textSize = g.MeasureString(_player.Name, font);
            offsetX = MathF.Max(textSize.Width, offsetX); ;
            offsetY += textSize.Height;
            offsetX = MathF.Max(fontSize * (_player.MaxHP / 2), offsetX); ;
            offsetY += fontSize * 2;
            textSize = g.MeasureString(weapong, font);
            offsetX = MathF.Max(textSize.Width, offsetX); ;
            offsetY += textSize.Height;

            fontSize *= MathF.Min((g.ClipBounds.Height - 10f) / offsetY, (g.ClipBounds.Width - 10f) / offsetX);

            font = new(FontFamily.GenericMonospace, fontSize, FontStyle.Bold);

            float offset = 5;
            Brush brush = Brushes.Black;
            g.DrawString(_player.Name, font, brush, 5, offset);
            offset += g.MeasureString(_player.Name, font).Height;
            for (int hp = 0; hp < _player.MaxHP; hp++)
            {
                bool hasHP = hp < _player.HP;
                Brush fill = hasHP ? Brushes.LightGreen : Brushes.Red;
                Pen line = hasHP ? Pens.Green : Pens.DarkRed;
                g.FillRectangle(fill, new RectangleF(5 + fontSize * (hp / 2), offset + fontSize * (hp % 2), fontSize, fontSize));
                g.DrawRectangle(line, new RectangleF(5 + fontSize * (hp / 2), offset + fontSize * (hp % 2), fontSize, fontSize));
            }
            offset += fontSize * 2;
            g.DrawString(weapong, font, brush, 5, offset);
        }

        public NPC? GetNPC(Point point)
        {
            var p = new Point(point.X + _player.Position.X, point.Y + _player.Position.Y);
            if (!PointIsKnown(p)) return null;
            return _aliveNPCs.FirstOrDefault(npc => npc.Position == p);
        }

        protected override void RoomAdded(Chamber placement)
        {
            var roomspace = placement.RoomSpace;
            Point offset = new(roomspace.Left * 12, roomspace.Top * 12);
            Size area = new(roomspace.Width * 12 + 1, roomspace.Height * 12 + 1);

            for (int x = 0; x < area.Width; x++)
            {
                for (int y = 0; y < area.Height; y++)
                {
                    int posX = offset.X + x;
                    int posY = offset.Y + y;
                    var t = placement.GetTile(x, y);
                    if (t.TileType == TileTypes.Start)
                    {
                        _player.Position = new Point(posX, posY);
                        placement.IsKnown = true;
                    }
                    _tiles[posX, posY] = t;
                    _tiles[posX, posY].X = posX;
                    _tiles[posX, posY].Y = posY;
                }
            }

            foreach (var npc in placement.GetNPCs())
            {
                _npcs.Add(npc);
            }

            foreach (var weapon in placement.GetWeapons())
            {
                _weapons.Add(weapon);
            }
        }

        private void UpdateDistances()
        {
            for (int x = 0; x < 157; x++)
            {
                for (int y = 0; y < 157; y++)
                {
                    _tiles[x, y].Distance = -1;
                }
            }

            Queue<Tile> tiles = new();

            tiles.Enqueue(_tiles[_player.Position.X, _player.Position.Y]);
            tiles.Peek().Distance = 0;

            while (tiles.Count > 0)
            {
                var tile = tiles.Dequeue();
                foreach (var dir in _directions)
                {
                    var newTile = _tiles[dir.X + tile.X, dir.Y + tile.Y];
                    if (newTile.IsTraversable && newTile.Distance == -1)
                    {
                        newTile.Distance = tile.Distance + 1;
                        tiles.Enqueue(newTile);
                    }
                }
            }
        }
        private void TakeTurn()
        {
            var npcs = _aliveNPCs.ToList();
            npcs.Sort((n1, n2) => _tiles[n1.Position.X, n1.Position.Y].Distance.CompareTo(_tiles[n2.Position.X, n2.Position.Y].Distance));

            foreach (var npc in npcs)
            {
                MoveNPC(npc);
            }

            _turns++;

            if (!_player.IsAlive) _log.Add("!!!You have died!!!");
        }
        private void MoveNPC(NPC npc)
        {
            int currentDistance = _tiles[npc.Position.X, npc.Position.Y].Distance;

            List<Point> options = new();
            foreach (var dir in _directions)
            {
                int x = dir.X + npc.Position.X;
                int y = dir.Y + npc.Position.Y;
                if (_player.Position == new Point(x, y))
                {
                    int damage = npc.Damage;
                    _player.Hurt(damage);
                    _log.Add($"{npc.Name} has hurt you, {_player.Name}, for {damage} damage!\nYour HP is now {_player.HP}.");
                    return;
                }
                if (_tiles[x, y].IsTraversable && _tiles[x, y].Distance <= currentDistance && !_aliveNPCs.Any(npc => npc.Position == new Point(x, y)))
                {
                    options.Add(dir);
                }
            }

            if (options.Count > 0)
            {
                npc.Move(options[new Random().Next(options.Count)]);
            }
        }

        private Chamber GetChamber(int x, int y) => GetRoomAt((x - 1) / 12, (y - 1) / 12);
    }
}
