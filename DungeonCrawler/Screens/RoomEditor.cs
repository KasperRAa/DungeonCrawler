using DungeonCrawler.Characters;
using DungeonCrawler.DungeonRoomLibrary;
using DungeonCrawler.Instructions;
using DungeonCrawler.TilesFolder;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DungeonCrawler.Screens
{
    public partial class RoomEditor : UserControl
    {
        private PaintPanel _roomDisplay;

        private Label _name_Header;
        private TextBox _name_Selector;
        private Label _limit_Header;
        private CheckBox _limit_Selector;

        private NumericUpDown _width_Selector;
        private Label _width_Header;
        private NumericUpDown _height_Selector;
        private Label _height_Header;

        private PaintPanel _doors;

        private PaintPanel _types;
        private NPCSelectionPanel _npcs;
        private WeaponSelectionPanel _weapons;

        private Button _typesButton;
        private Button _npcButton;
        private Button _weaponButton;

        private Button _createButton;

        private RoomInstructions _instructions = new();

        private PaintPanel _errorLog;

        private Action _escAction;

        private TileTypes _selectedType = TileTypes.Floor;

        private List<string> _errors = new();

        public RoomEditor(Action escAction)
        {
            InitializeComponent();
            _escAction = escAction;

            _roomDisplay = new((e) =>
            {
                Graphics g = e.Graphics;

                g.FillRectangle(Brushes.White, g.ClipBounds);

                var drawing = Drawing.GetFromInstructions(_instructions);
                var chamber = new Chamber(drawing, Point.Empty, RoomLibrary.Enums.Direction.North);
                int roomWidth = chamber.RoomSpace.Width * 12 + 1;
                int roomHeight = chamber.RoomSpace.Height * 12 + 1;

                int dimensions = Math.Min((int)g.ClipBounds.Width / roomWidth, (int)g.ClipBounds.Height / roomHeight);

                int offsetX = (int)(g.ClipBounds.Width - dimensions * roomWidth) / 2;
                int offsetY = (int)(g.ClipBounds.Height - dimensions * roomHeight) / 2;

                for (int x = 0; x < roomWidth; x++)
                {
                    for (int y = 0; y < roomHeight; y++)
                    {
                        g.DrawImage(chamber.GetTile(x, y).Image,
                            offsetX + x * dimensions,
                            offsetY + y * dimensions,
                            dimensions, dimensions);
                    }
                }

                foreach (var npc in chamber.GetNPCs())
                    g.DrawImage(npc.Image,
                        offsetX + npc.Position.X * dimensions,
                        offsetY + npc.Position.Y * dimensions,
                        dimensions, dimensions);

                foreach (var weapon in chamber.GetWeapons())
                    g.DrawImage(Images.WeaponPackage,
                        offsetX + weapon.Location.X * dimensions,
                        offsetY + weapon.Location.Y * dimensions,
                        dimensions, dimensions);
            });

            _name_Header = new();
            _name_Header.Text = "Name:";
            _name_Header.BackColor = Color.Black;
            _name_Header.ForeColor = Color.White;

            _name_Selector = new();

            _limit_Header = new();
            _limit_Header.Text = "Limit to 1:";
            _limit_Header.BackColor = Color.Black;
            _limit_Header.ForeColor = Color.White;

            _limit_Selector = new();
            _limit_Selector.AutoSize = false;
            _limit_Selector.BackColor = Color.Red;
            _limit_Selector.Text = "No";
            _limit_Selector.Appearance = Appearance.Button;
            _limit_Selector.TextAlign = ContentAlignment.MiddleCenter;
            _limit_Selector.CheckedChanged += (_, _) =>
            {
                _instructions.IsLimited = _limit_Selector.Checked;

                if (_limit_Selector.Checked)
                {
                    _limit_Selector.BackColor = Color.Blue;
                    _limit_Selector.Text = "Yes";
                }
                else
                {
                    _limit_Selector.BackColor = Color.Red;
                    _limit_Selector.Text = "No";
                }
            };

            _width_Header = new();
            _width_Header.Text = "Width:";
            _width_Header.BackColor = Color.Black;
            _width_Header.ForeColor = Color.White;

            _width_Selector = new();
            _width_Selector.Minimum = 1;
            _width_Selector.Maximum = 3;
            _width_Selector.Increment = 1;

            _height_Header = new();
            _height_Header.Text = "Height:";
            _height_Header.BackColor = Color.Black;
            _height_Header.ForeColor = Color.White;

            _height_Selector = new();
            _height_Selector.Minimum = 1;
            _height_Selector.Maximum = 3;
            _height_Selector.Increment = 1;

            _doors = new((e) =>
            {
                Graphics g = e.Graphics;

                g.FillRectangle(Brushes.White, g.ClipBounds);

                int width = _instructions.Width;
                int height = _instructions.Height;

                int dimensions = Math.Min((int)g.ClipBounds.Width / (width + 3), (int)g.ClipBounds.Height / (height + 3));
                int offsetX = ((int)g.ClipBounds.Width - dimensions * width) / 2;
                int offsetY = ((int)g.ClipBounds.Height - dimensions * height) / 2;

                g.FillRectangle(Brushes.DarkGray,
                    offsetX, offsetY,
                    width * dimensions, height * dimensions);

                for (int x = 0; x < width; x++)
                {
                    g.FillRectangle(_instructions.NorthDoors.Contains(x) ? Brushes.DarkGreen : Brushes.Black,
                        offsetX + dimensions * x, offsetY - dimensions,
                        dimensions, dimensions
                    );
                    g.FillRectangle(_instructions.SouthDoors.Contains(x) ? Brushes.DarkGreen : Brushes.Black,
                        offsetX + dimensions * x, offsetY + dimensions * height,
                        dimensions, dimensions
                    );
                }
                for (int y = 0; y < height; y++)
                {
                    g.FillRectangle(_instructions.WestDoors.Contains(y) ? Brushes.DarkGreen : Brushes.Black,
                        offsetX - dimensions, offsetY + dimensions * y,
                        dimensions, dimensions
                    );
                    g.FillRectangle(_instructions.EastDoors.Contains(y) ? Brushes.DarkGreen : Brushes.Black,
                        offsetX + dimensions * width, offsetY + dimensions * y,
                        dimensions, dimensions
                    );
                }
            });
            _doors.MouseClick += (_, mouse) =>
            {
                var bounds = _doors.Bounds;

                int width = _instructions.Width;
                int height = _instructions.Height;

                int dimensions = Math.Min(bounds.Width / (width + 3), bounds.Height / (height + 3));
                int offsetX = (bounds.Width - dimensions * width) / 2;
                int offsetY = (bounds.Height - dimensions * height) / 2;

                int mouseX = (mouse.Location.X - offsetX + dimensions) / dimensions;
                int mouseY = (mouse.Location.Y - offsetY + dimensions) / dimensions;

                var point = new Point(mouseX, mouseY);

                for (int x = 0; x < width; x++)
                {
                    if (point == new Point(x + 1, 0))
                        if (_instructions.NorthDoors.Contains(x)) _instructions.NorthDoors.Remove(x);
                        else _instructions.NorthDoors.Add(x);

                    if (point == new Point(x + 1, height + 1))
                        if (_instructions.SouthDoors.Contains(x)) _instructions.SouthDoors.Remove(x);
                        else _instructions.SouthDoors.Add(x);
                }
                for (int y = 0; y < height; y++)
                {
                    if (point == new Point(0, y + 1))
                        if (_instructions.WestDoors.Contains(y)) _instructions.WestDoors.Remove(y);
                        else _instructions.WestDoors.Add(y);

                    if (point == new Point(width + 1, y + 1))
                        if (_instructions.EastDoors.Contains(y)) _instructions.EastDoors.Remove(y);
                        else _instructions.EastDoors.Add(y);
                }

                this.Invalidate();
                UpdateErrors();
            };

            _types = new((e) =>
            {
                Graphics g = e.Graphics;

                g.FillRectangle(Brushes.LightGray, g.ClipBounds);

                var types = Enum.GetValues<TileTypes>();

                int dimensions = (int)g.ClipBounds.Height / (types.Length + 1);

                int offset = ((int)g.ClipBounds.Height - dimensions * types.Length) / 2;

                for (int i = 0; i < types.Length; i++)
                {
                    g.DrawImage(new Tile(types[i]).Image, offset, offset + i * dimensions, dimensions, dimensions);
                }

                g.DrawImage(new Tile(_selectedType).Image,
                    g.ClipBounds.Width - offset - dimensions * 2.5f, (g.ClipBounds.Height - dimensions * 2) / 2,
                    dimensions * 2, dimensions * 2);
            });
            _types.MouseClick += (_, mouse) =>
            {
                var types = Enum.GetValues<TileTypes>();

                var bounds = _types.Bounds;

                int dimensions = bounds.Height / (types.Length + 1);

                int offset = (bounds.Height - dimensions * types.Length) / 2;

                int mouseX = mouse.Location.X - offset;
                int mouseY = mouse.Location.Y - offset;

                if (mouseX < 0 || mouseY < 0) return;
                mouseX /= dimensions;
                mouseY /= dimensions;

                if (mouseX > 0) return;
                if (mouseY >= types.Length) return;

                _selectedType = types[mouseY];

                _types.Invalidate();
                _types.Update();
            };
            _npcs = new();
            _weapons = new();

            _typesButton = new();
            _typesButton.Text = "Draw Tiles";

            _npcButton = new();
            _npcButton.Text = "Place NPCs";

            _weaponButton = new();
            _weaponButton.Text = "Place Weapons";

            _createButton = new();
            _createButton.Text = $"Create Room";
            _createButton.Font = new Font(Font.FontFamily, Font.Size * 2);
            _createButton.Click += (_, _) =>
            {
                UpdateErrors();

                if (_errors.Count > 0) return;

                InstructionsIO.SaveRoom(_instructions);

                _escAction.Invoke();
            };

            _errorLog = new((e) =>
            {
                Graphics g = e.Graphics;

                g.FillRectangle(Brushes.Black, g.ClipBounds);

                Font font = new Font(FontFamily.GenericMonospace, Font.Size, FontStyle.Bold);

                float offsetY = 0;
                string text = $"Error Count: {_errors.Count}";
                g.DrawString(text, font, Brushes.Red, 0, offsetY);
                offsetY += g.MeasureString(text, font).Height;
                g.DrawLine(Pens.Red, new PointF(0, offsetY), new PointF(g.ClipBounds.Width, offsetY));
                offsetY += 1;

                int n = 0;
                foreach (var txt in _errors)
                {
                    text = $"#{++n}: {txt}";
                    g.DrawString(text, font, Brushes.Red, 0, offsetY);
                    offsetY += g.MeasureString(text, font).Height;
                    g.DrawLine(Pens.Red, new PointF(0, offsetY), new PointF(g.ClipBounds.Width, offsetY));
                    offsetY += 1;
                }
            });

            _typesButton.Click += (_, _) =>
            {
                _typesButton.Enabled = false;
                _npcButton.Enabled = true;
                _weaponButton.Enabled = true;

                this.Controls.Add(_types);
                this.Controls.Remove(_npcs);
                this.Controls.Remove(_weapons);

                this.Invalidate();
                this.Update();
            };
            _npcButton.Click += (_, _) =>
            {
                _typesButton.Enabled = true;
                _npcButton.Enabled = false;
                _weaponButton.Enabled = true;

                this.Controls.Remove(_types);
                this.Controls.Add(_npcs);
                this.Controls.Remove(_weapons);

                this.Invalidate();
                this.Update();
            };
            _weaponButton.Click += (_, _) =>
            {
                _typesButton.Enabled = true;
                _npcButton.Enabled = true;
                _weaponButton.Enabled = false;

                this.Controls.Remove(_types);
                this.Controls.Remove(_npcs);
                this.Controls.Add(_weapons);

                this.Invalidate();
                this.Update();
            };
            _typesButton.PerformClick();

            _name_Selector.TextChanged += (_, _) =>
            {
                _instructions.Name = _name_Selector.Text;
                UpdateErrors();
            };
            _width_Selector.ValueChanged += (_, _) =>
            {
                _instructions = new((int)_width_Selector.Value, (int)_height_Selector.Value, _name_Selector.Text);
                _instructions.IsLimited = _limit_Selector.Checked;
                this.Invalidate();
                this.Update();
                UpdateErrors();
            };
            _height_Selector.ValueChanged += (_, _) =>
            {
                _instructions = new((int)_width_Selector.Value, (int)_height_Selector.Value, _name_Selector.Text);
                _instructions.IsLimited = _limit_Selector.Checked;
                this.Invalidate();
                this.Update();
                UpdateErrors();
            };

            _roomDisplay.MouseDown += OnClickRoom;
            _roomDisplay.MouseMove += OnClickRoom;

            this.Controls.Add(_roomDisplay);
            this.Controls.Add(_name_Header);
            this.Controls.Add(_name_Selector);
            this.Controls.Add(_limit_Header);
            this.Controls.Add(_limit_Selector);
            this.Controls.Add(_width_Header);
            this.Controls.Add(_width_Selector);
            this.Controls.Add(_height_Header);
            this.Controls.Add(_height_Selector);
            this.Controls.Add(_doors);
            this.Controls.Add(_types);
            this.Controls.Add(_npcs);
            this.Controls.Add(_weapons);
            this.Controls.Add(_typesButton);
            this.Controls.Add(_npcButton);
            this.Controls.Add(_weaponButton);
            this.Controls.Add(_createButton);
            this.Controls.Add(_errorLog);

            this.Resize += (_, _) =>
            {
                int displaySize = Bounds.Height;

                int rightWidth = Bounds.Width - displaySize;

                int headerWidth = rightWidth / 8;
                int selectorPositionX = displaySize + headerWidth;
                int dimensionsSelectorWidth = rightWidth / 2 - headerWidth;

                _roomDisplay.Location = new Point(0, 0);
                _roomDisplay.Size = new Size(displaySize, displaySize);

                _name_Header.Location = new Point(displaySize, 0);
                _name_Header.Size = new Size(headerWidth, _name_Selector.Height);
                _name_Selector.Location = new Point(selectorPositionX, 0);
                _name_Selector.Size = new Size(rightWidth * 4 / 5 - headerWidth, _name_Selector.Height);

                _limit_Header.Location = new Point(_name_Selector.Right, 0);
                _limit_Header.Size = new Size(headerWidth, _name_Selector.Height);
                _limit_Selector.Location = new Point(_limit_Header.Right, 0);
                _limit_Selector.Size = new Size(Bounds.Width - _limit_Header.Right, _limit_Header.Height);

                _width_Header.Location = new Point(displaySize, _name_Selector.Bottom);
                _width_Header.Size = new Size(headerWidth, _width_Selector.Height);
                _width_Selector.Location = new Point(selectorPositionX, _name_Selector.Bottom);
                _width_Selector.Size = new Size(dimensionsSelectorWidth, _width_Selector.Height);

                _height_Header.Location = new Point(_width_Selector.Right, _width_Selector.Top);
                _height_Header.Size = new Size(headerWidth, _height_Selector.Height);
                _height_Selector.Location = new Point(_height_Header.Right, _width_Selector.Top);
                _height_Selector.Size = new Size(dimensionsSelectorWidth, _height_Selector.Height);

                _doors.Location = new Point(displaySize, _height_Header.Bottom);
                _doors.Size = new Size(rightWidth / 2, rightWidth / 2);

                _types.Location = new Point(_doors.Right, _height_Header.Bottom);
                _types.Size = new Size(rightWidth / 2, rightWidth / 2);
                _npcs.Bounds = _types.Bounds;
                _weapons.Bounds = _types.Bounds;

                int buttonHeight = Bounds.Height / 16;
                _typesButton.Location = new Point(_doors.Left, _doors.Bottom);
                _typesButton.Size = new Size(rightWidth / 3, buttonHeight);
                _npcButton.Location = new Point(_typesButton.Right, _typesButton.Top);
                _npcButton.Size = new Size(rightWidth - rightWidth * 2 / 3, buttonHeight);
                _weaponButton.Location = new Point(_npcButton.Right, _typesButton.Top);
                _weaponButton.Size = new Size(rightWidth / 3, buttonHeight);

                _createButton.Location = new Point(_roomDisplay.Right, _npcButton.Bottom);
                _createButton.Size = new Size(rightWidth, (int)(buttonHeight * 1.5f));

                _errorLog.Location = new Point(_createButton.Left, _createButton.Bottom);
                _errorLog.Size = new Size(rightWidth, Bounds.Height - _createButton.Bottom);
            };

            UpdateErrors();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                _escAction.Invoke();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            _roomDisplay.Invalidate();
            _doors.Invalidate();
            _types.Invalidate();
            _roomDisplay.Update();
            _doors.Update();
            _types.Update();
        }

        private void OnClickRoom(object? obj, MouseEventArgs mouse)
        {
            if (mouse.Button == MouseButtons.None) return;

            var drawing = Drawing.GetFromInstructions(_instructions);
            var chamber = new Chamber(drawing, Point.Empty, RoomLibrary.Enums.Direction.North);
            int roomWidth = chamber.RoomSpace.Width * 12 + 1;
            int roomHeight = chamber.RoomSpace.Height * 12 + 1;

            int dimensions = Math.Min(_roomDisplay.Bounds.Width / roomWidth, _roomDisplay.Bounds.Height / roomHeight);

            int offsetX = (_roomDisplay.Bounds.Width - dimensions * roomWidth) / 2;
            int offsetY = (_roomDisplay.Bounds.Height - dimensions * roomHeight) / 2;

            int mouseX = mouse.X - offsetX;
            int mouseY = mouse.Y - offsetY;

            if (mouseX < 0 || mouseY < 0) return;

            mouseX = mouseX / dimensions;
            mouseY = mouseY / dimensions;

            if (mouseX < 1 || mouseY < 1) return;
            if (mouseX >= roomWidth - 1 || mouseY >= roomHeight - 1) return;

            var p = new Point(mouseX, mouseY);

            if (!_typesButton.Enabled)
            {
                switch (_selectedType)
                {
                    case TileTypes.Wall:
                        _instructions.Walls.Add(p);
                        _instructions.Doors.Remove(p);
                        if (_instructions.End == p) _instructions.End = null;
                        if (_instructions.Start == p) _instructions.Start = null;
                        break;
                    case TileTypes.Door:
                        _instructions.Walls.Remove(p);
                        _instructions.Doors.Add(p);
                        if (_instructions.End == p) _instructions.End = null;
                        if (_instructions.Start == p) _instructions.Start = null;
                        break;
                    case TileTypes.Floor:
                        _instructions.Walls.Remove(p);
                        _instructions.Doors.Remove(p);
                        if (_instructions.End == p) _instructions.End = null;
                        if (_instructions.Start == p) _instructions.Start = null;
                        break;
                    case TileTypes.Start:
                        _instructions.Walls.Remove(p);
                        _instructions.Doors.Remove(p);
                        if (_instructions.End == p) _instructions.End = null;
                        _instructions.Start = p;
                        break;
                    case TileTypes.End:
                        _instructions.Walls.Remove(p);
                        _instructions.Doors.Remove(p);
                        _instructions.End = p;
                        if (_instructions.Start == p) _instructions.Start = null;
                        break;
                }
            }
            if (!_npcButton.Enabled)
            {
                foreach (var npcs in _instructions.NPCs.Values) npcs.Remove(p);

                if (_npcs.PlaceNPC)
                {
                    ArgumentNullException.ThrowIfNull(_npcs.NPC);
                    NPC npc = _npcs.NPC;

                    var npcs = _instructions.NPCs;

                    if (!npcs.ContainsKey(npc.Name)) npcs.Add(npc.Name, new());

                    npcs[npc.Name].Add(p);
                }
            }
            if (!_weaponButton.Enabled)
            {
                if (_weapons.PlaceWeapon)
                {
                    if (!_instructions.Weapons.ContainsKey(p.GetHashCode()))
                        _instructions.Weapons.Add(p.GetHashCode(), new(_weapons.Weapon, p));
                }
            }

            _roomDisplay.Invalidate();
            UpdateErrors();
        }

        private void UpdateErrors()
        {
            var list = new List<string>();

            var ins = _instructions;

            if (ins.Name.Length == 0) list.Add($"The name is empty");
            if (ins.Name.Any(c => !char.IsLetterOrDigit(c) && c != ' ')) list.Add($"The name must only contain letters, digits and spaces");

            int edgeDoorCount = ins.NorthDoors.Count + ins.EastDoors.Count + ins.SouthDoors.Count + ins.WestDoors.Count;
            if (edgeDoorCount == 0) list.Add($"This room has no external doors");

            if (ins.Start.HasValue && ins.End.HasValue) list.Add($"A room cannot contain both a Start-Tile {ins.Start.Value}\nand End-Tile {ins.End.Value}");

            HashSet<Point> vitalPoints = new();
            if (ins.Start.HasValue) vitalPoints.Add(ins.Start.Value);
            if (ins.End.HasValue) vitalPoints.Add(ins.End.Value);
            foreach (var segment in ins.NorthDoors) vitalPoints.Add(new Point(segment * 12 + 6, 0));
            foreach (var segment in ins.EastDoors) vitalPoints.Add(new Point(_instructions.Width * 12 + 1, segment * 12 + 6));
            foreach (var segment in ins.SouthDoors) vitalPoints.Add(new Point(segment * 12 + 6, _instructions.Height * 12 + 1));
            foreach (var segment in ins.WestDoors) vitalPoints.Add(new Point(0, segment * 12 + 6));

            if (!CanPointsCross(vitalPoints, ins)) list.Add($"This room has vital points, which cannot access each other\nVital points are Start-Tile, End-Tile and external doors");

            foreach (var npcs in ins.NPCs)
            {
                foreach (var npc in npcs.Value)
                {
                    if (ins.Walls.Contains(npc)) list.Add($"An NPC ({npcs.Key}) may not be placed on a wall {npc}");
                    if (ins.Doors.Contains(npc)) list.Add($"An NPC ({npcs.Key}) may not be placed on a door {npc}");
                    if (ins.Start == npc) list.Add($"An NPC ({npcs.Key}) may not be placed on a Start-Tile {npc}");
                    if (ins.Weapons.ContainsKey(npc.GetHashCode())) list.Add($"An NPC ({npcs.Key}) may not be placed on a weapon {npc}");
                }
            }

            foreach (var weaponPlacement in ins.Weapons.Values)
            {
                if (ins.Walls.Contains(weaponPlacement.Location)) list.Add($"A weapon may not be placed on a wall {weaponPlacement.Location}");
                if (ins.Doors.Contains(weaponPlacement.Location)) list.Add($"A weapon may not be placed on a door {weaponPlacement.Location}");
            }

            _errors = list;

            _errorLog.Invalidate();
            _errorLog.Update();
        }

        private bool CanPointsCross(HashSet<Point> vitalPoints, RoomInstructions ins)
        {
            Point[] directions = { new Point(0, -1), new Point(1, 0), new Point(0, 1), new Point(-1, 0) };

            if (vitalPoints.Count < 2) return true;

            var bounds = new Rectangle(0, 0, ins.Width * 12 + 2, ins.Height * 12 + 2);

            Queue<Point> queue = new();
            HashSet<Point> searched = new();
            queue.Enqueue(vitalPoints.First());
            searched.Add(queue.Peek());

            while (queue.Count > 0 && !vitalPoints.IsSubsetOf(searched))
            {
                var point = queue.Dequeue();

                foreach (var dir in directions)
                {
                    var newPoint = new Point(point.X + dir.X, point.Y + dir.Y);

                    if (!bounds.Contains(newPoint)) continue;

                    if (newPoint.X == 0 || newPoint.Y == 0 || newPoint.X == bounds.Right - 1 || newPoint.Y == bounds.Bottom - 1)
                    {
                        if (vitalPoints.Contains(newPoint))
                        {
                            searched.Add(newPoint);
                        }
                        continue;
                    }

                    if (!searched.Contains(newPoint) && !ins.Walls.Contains(newPoint))
                    {
                        queue.Enqueue(newPoint);
                        searched.Add(newPoint);
                    }
                }
            } 

            return vitalPoints.IsSubsetOf(searched);
        }

        private class NPCSelectionPanel : Panel
        {
            private ListBox _options;

            private Button _placeButton;
            private Button _removeButton;

            private PaintPanel _npcDisplay;

            private Label _name;
            private Label _health;
            private Label _damage;

            private bool _placeNPC;

            public bool PlaceNPC { get => _placeNPC && NPC is not null; }
            public NPC? NPC = null;

            public NPCSelectionPanel()
            {
                _npcDisplay = new((e) =>
                {
                    Graphics g = e.Graphics;

                    if (NPC is not null)
                    {
                        g.DrawImage(NPC.Image, g.ClipBounds);
                    }
                });

                _options = new();
                _options.IntegralHeight = false;
                _options.SelectionMode = SelectionMode.One;
                foreach (var npc in InstructionsIO.GetAllNPCs()) _options.Items.Add(npc);
                if (_options.Items.Count > 0)
                {
                    _options.SelectedIndexChanged += (_, _) =>
                    {
                        NPC = NPC.GetFromPlacement(new PlacementNPC((string)(_options.SelectedItem ?? throw new NullReferenceException()), Point.Empty));
                        _npcDisplay.Invalidate();
                        _npcDisplay.Update();
                    };
                    _options.SelectedIndex = 0;
                }

                _placeButton = new();
                _placeButton.Text = "Place NPC";
                _removeButton = new();
                _removeButton.Text = "Remove NPC";

                _placeButton.Click += (_, _) =>
                {
                    _placeNPC = true;
                    _placeButton.Enabled = false;
                    _removeButton.Enabled = true;
                };
                _removeButton.Click += (_, _) =>
                {
                    _placeNPC = false;
                    _placeButton.Enabled = true;
                    _removeButton.Enabled = false;
                };

                if (_options.Items.Count > 0) _removeButton.PerformClick();
                else
                {
                    _placeButton.Enabled = false;
                    _removeButton.Enabled = false;
                }

                _name = new();
                _name.Text = $"Name: {NPC?.Name ?? "N/A"}";
                _health = new();
                _health.Text = $"Health: {(NPC?.HP)?.ToString() ?? "N/A"}";
                _damage = new();
                _damage.Text = $"Damahe: {(NPC?.Damage)?.ToString() ?? "N/A"}";


                this.Controls.Add(_options);
                this.Controls.Add(_placeButton);
                this.Controls.Add(_removeButton);
                this.Controls.Add(_npcDisplay);
                this.Controls.Add(_name);
                this.Controls.Add(_health);
                this.Controls.Add(_damage);

                this.Resize += (_, _) =>
                {
                    _options.Location = new Point(0, 0);
                    _options.Size = new Size(ClientSize.Width * 2 / 5, ClientSize.Height * 5 / 6);

                    _placeButton.Location = new Point(0, _options.Bottom);
                    _placeButton.Size = new Size(ClientSize.Width / 2, ClientSize.Height - _options.Bottom);

                    _removeButton.Location = new Point(_placeButton.Right, _placeButton.Top);
                    _removeButton.Size = _placeButton.Size;

                    _npcDisplay.Location = new Point(_options.Right, 0);
                    _npcDisplay.Size = new Size(ClientSize.Width  - _options.Width, ClientSize.Width - _options.Width);

                    _name.Location = new Point(_npcDisplay.Left, _npcDisplay.Bottom);
                    _name.Size = new Size(_npcDisplay.Width, (_removeButton.Top - _npcDisplay.Bottom) / 3);

                    _health.Location = new Point(_name.Left, _name.Bottom);
                    _health.Size = _name.Size;

                    _damage.Location = new Point(_health.Left, _health.Bottom);
                    _damage.Size = _health.Size;
                };
            }
        }

        private class WeaponSelectionPanel : Panel
        {
            private PaintPanel _weaponDisplay;

            private Button _placeButton;
            private Button _removeButton;

            private Label _name_Header;
            private TextBox _name_Selector;
            private Label _damage_Header;
            private NumericUpDown _damage_Selector;
            private Label _errorBox;

            private bool _placeWeapon;

            public bool PlaceWeapon { get => _placeWeapon; }
            public Weapon Weapon;

            public WeaponSelectionPanel()
            {
                Weapon = new("", 1);

                _weaponDisplay = new((e) =>
                {
                    Graphics g = e.Graphics;

                    g.DrawImage(Images.Floor, g.ClipBounds);
                    g.DrawImage(Images.WeaponPackage, g.ClipBounds);
                });

                _placeButton = new();
                _placeButton.Text = "Place\nWeapon";
                _removeButton = new();
                _removeButton.Text = "Remove\nWeapon";

                _name_Header = new();
                _name_Header.Text = "Name:";
                _name_Header.BackColor = Color.Black;
                _name_Header.ForeColor = Color.White;

                _name_Selector = new();

                _damage_Header = new();
                _damage_Header.Text = "Damage:";
                _damage_Header.BackColor = Color.Black;
                _damage_Header.ForeColor = Color.White;

                _damage_Selector = new();
                _damage_Selector.Minimum = 1;
                _damage_Selector.Increment = 1;

                _errorBox = new();

                _placeButton.Click += (_, _) =>
                {
                    _placeButton.Enabled = false;
                    _removeButton.Enabled = true;
                    _placeWeapon = true;
                    UpdateErrorBox();
                };
                _removeButton.Click += (_, _) =>
                {
                    _placeButton.Enabled = true;
                    _removeButton.Enabled = false;
                    _placeWeapon = false;
                };
                UpdateErrorBox();

                _name_Selector.TextChanged += (_, _) =>
                {
                    Weapon = new(_name_Selector.Text, (int)_damage_Selector.Value);
                    UpdateErrorBox();
                };
                _damage_Selector.ValueChanged += (_, _) =>
                {
                    Weapon = new(_name_Selector.Text, (int)_damage_Selector.Value);
                    UpdateErrorBox();
                };

                this.Controls.Add(_weaponDisplay);
                this.Controls.Add(_placeButton);
                this.Controls.Add(_removeButton);
                this.Controls.Add(_name_Header);
                this.Controls.Add(_name_Selector);
                this.Controls.Add(_damage_Header);
                this.Controls.Add(_damage_Selector);
                this.Controls.Add(_errorBox);

                this.Resize += (_, _) =>
                {
                    var size = ClientSize;

                    _weaponDisplay.Location = new Point(0, 0);
                    _weaponDisplay.Size = new Size(size.Width * 2 / 3, size.Width * 2 / 3);

                    _placeButton.Location = new Point(_weaponDisplay.Right, _weaponDisplay.Top);
                    _placeButton.Size = new Size(size.Width - _weaponDisplay.Width, _weaponDisplay.Height / 2);

                    _removeButton.Location = new Point(_placeButton.Left, _placeButton.Bottom);
                    _removeButton.Size = new Size(_placeButton.Width, _weaponDisplay.Height - _placeButton.Height);

                    int headerWidth = size.Width / 5;
                    _name_Header.Location = new Point(_weaponDisplay.Left, _weaponDisplay.Bottom);
                    _name_Header.Size = new Size(headerWidth, _name_Selector.Height);
                    _name_Selector.Location = new Point(_name_Header.Right, _name_Header.Top);
                    _name_Selector.Size = new Size(size.Width - _name_Header.Right, _name_Selector.Height);

                    _damage_Header.Location = new Point(_name_Header.Left, _name_Header.Bottom);
                    _damage_Header.Size = _name_Header.Size;
                    _damage_Selector.Location = new Point(_name_Selector.Left, _name_Selector.Bottom);
                    _damage_Selector.Size = _name_Selector.Size;

                    _errorBox.Location = new Point(_damage_Header.Left, _damage_Header.Bottom);
                    _errorBox.Size = new Size(size.Width, size.Height - _damage_Selector.Bottom);
                };
            }

            private void UpdateErrorBox()
            {
                string name = _name_Selector.Text;

                if (name.Length == 0)
                {
                    _errorBox.Text = "Error: The name is empty";
                    _removeButton.PerformClick();
                    return;
                }
                if (name.Any(c => !char.IsLetterOrDigit(c) && c != ' '))
                {
                    _errorBox.Text = "Error: The name must only be letters, digits and spaces";
                    _removeButton.PerformClick();
                    return;
                }

                _errorBox.Text = $"Errors: None\nYou may now place your {Weapon.Name} ({Weapon.Damage})";
            }
        }
    }
}
