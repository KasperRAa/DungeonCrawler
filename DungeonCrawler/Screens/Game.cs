using DungeonCrawler.Characters;
using DungeonCrawler.DungeonRoomLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DungeonCrawler.Screens
{
    public partial class Game : UserControl
    {
        private Dungeon _dungeon;
        private HashSet<Keys> _validMoves = new HashSet<Keys>() { Keys.W, Keys.A, Keys.S, Keys.D, Keys.Space};

        private PaintPanel _gameDisplay;
        private PaintPanel _logDisplay;
        private PaintPanel _playerDisplay;
        private PaintPanel _npcDisplay;
        private NPC? _displayNPC;

        private Action _escAction;

        public Game(Action escAction)
        {
            InitializeComponent();
            _escAction = escAction;

            _dungeon = new Dungeon();

            _gameDisplay = new((e) =>
            {
                if (!_dungeon.IsConstructed)
                {
                    string s = "The Dungeon is being constructed, please wait...";
                    Graphics g = e.Graphics;
                    SizeF size = g.MeasureString(s, Font);
                    g.DrawString(s, Font, Brushes.Black, new PointF(g.ClipBounds.Width / 2 - size.Width / 2, g.ClipBounds.Height / 2 - size.Height / 2));
                    return;
                }
                else _dungeon.DrawDungeon(e.Graphics);
            });
            _logDisplay = new((e) =>
            {
                Graphics g = e.Graphics;
                Font font = new Font(Font, FontStyle.Bold);
                g.FillRectangle(Brushes.Black, g.ClipBounds);

                float height = 0;
                foreach (var line in _dungeon.Log)
                {
                    height += g.MeasureString(line, font).Height + 1;
                }
                float offset = MathF.Min(g.ClipBounds.Height - height, 0);

                foreach (var line in _dungeon.Log)
                {
                    g.DrawString(line, font, Brushes.White, new PointF(5, offset));
                    offset += g.MeasureString(line, font).Height;
                    g.DrawLine(Pens.Gray, new PointF(0, offset), new PointF(g.ClipBounds.Width, offset));
                    offset++;
                }
            });
            _playerDisplay = new((e) =>
            {
                _dungeon.DrawPlayer(e.Graphics);
            });
            _npcDisplay = new((e) =>
            {
                Graphics g = e.Graphics;
                g.FillRectangle(Brushes.DarkGray, g.ClipBounds);

                List<string> words = new();
                if (_displayNPC is not null)
                {
                    words.Add($"{_displayNPC.Name}");
                    words.Add($"Alive: {(_displayNPC.IsAlive ? _displayNPC.HP + "HP": "No")}");
                    words.Add($"Damage: {_displayNPC.Damage}");
                }
                else
                {
                    words.Add($"No NPC selected");
                }

                float fontSize = 1;
                SizeF textSize;
                float offsetX = 0;
                float offsetY = 0;

                Font font = new(FontFamily.GenericMonospace, fontSize, FontStyle.Bold);
                foreach (var line in words)
                {
                    textSize = g.MeasureString(line, font);
                    offsetX = MathF.Max(textSize.Width, offsetX); ;
                    offsetY += textSize.Height;
                }

                fontSize *= MathF.Min((g.ClipBounds.Height - 10f) / offsetY, (g.ClipBounds.Width - 10f) / offsetX);

                font = new(FontFamily.GenericMonospace, fontSize, FontStyle.Bold);
                foreach (var line in words)
                {
                    g.DrawString(line, font, Brushes.Black, new PointF(5, offsetY));
                    textSize = g.MeasureString(line, font);
                    offsetX = MathF.Max(textSize.Width, offsetX); ;
                    offsetY += textSize.Height;
                }
            });

            _gameDisplay.MouseClick += (_, args) =>
            {
                const int ImageSize = Dungeon.ImageSize;
                var bounds = new Size(_gameDisplay.Bounds.Width / ImageSize, _gameDisplay.Bounds.Height / ImageSize);
                int offset = (ImageSize - _gameDisplay.Bounds.Width % ImageSize) % ImageSize / 2;
                var point = new Point(
                    (args.Location.X + offset) / ImageSize - bounds.Width / 2,
                    (args.Location.Y + offset) / ImageSize - bounds.Height / 2
                    );
                _displayNPC = _dungeon.GetNPC(point);

                this._npcDisplay.Invalidate();
                this._npcDisplay.Update();
            };

            this.Controls.Add(_gameDisplay);
            this.Controls.Add(_logDisplay);
            this.Controls.Add(_playerDisplay);
            this.Controls.Add(_npcDisplay);
            this.Resize += (_, _) =>
            {
                var size = this.ClientSize;
                int displayDimension = size.Height;

                int logWidth = size.Width - displayDimension;
                int logHeight = size.Height * 5 / 6;

                int playerDisplayWidth = logWidth / 2;
                int playerDisplayHeight = size.Height - logHeight;

                int npcDisplayWidth = logWidth - playerDisplayWidth;
                int npcDisplayHeight = playerDisplayHeight;

                _gameDisplay.Location = new System.Drawing.Point(0, 0);
                _gameDisplay.Size = new System.Drawing.Size(displayDimension, displayDimension);

                _playerDisplay.Location = new System.Drawing.Point(displayDimension, 0);
                _playerDisplay.Size = new System.Drawing.Size(playerDisplayWidth, playerDisplayHeight);

                _npcDisplay.Location = new System.Drawing.Point(displayDimension + playerDisplayWidth, 0);
                _npcDisplay.Size = new System.Drawing.Size(npcDisplayWidth, npcDisplayHeight);

                _logDisplay.Location = new System.Drawing.Point(displayDimension, playerDisplayHeight);
                _logDisplay.Size = new System.Drawing.Size(logWidth, logHeight);
            };

            Invalidate();
            Update();
            Task.Run(() =>
            {
                _dungeon.ConstructHouse();
                Invalidate();
                Update();
            });
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                _escAction.Invoke();
                return true;
            }

            if (!_dungeon.IsConstructed) return base.ProcessCmdKey(ref msg, keyData);

            if (_validMoves.Contains(keyData))
            {
                _dungeon.MakeMove(keyData);
                Invalidate();
                Update();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            this._gameDisplay.Invalidate();
            this._logDisplay.Invalidate();
            this._playerDisplay.Invalidate();
            this._npcDisplay.Invalidate();
            this._gameDisplay.Update();
            this._logDisplay.Update();
            this._playerDisplay.Update();
            this._npcDisplay.Update();
        }
    }
}
