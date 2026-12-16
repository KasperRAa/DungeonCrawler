using DungeonCrawler.DungeonRoomLibrary;
using DungeonCrawler.Instructions;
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
    public partial class NPCEditor : UserControl
    {
        private PaintPanel _npcDisplay;

        private TextBox _name;
        private NumericUpDown _health;
        private NumericUpDown _damage;
        private PaintPanel _npcImage_Display;
        private Button _npcImage_Selector;
        private Button _createNPC;
        private PaintPanel _errorLog;

        private Image? _npcImage;

        private Action _escAction;

        private IReadOnlyList<string> _errors = new List<string>();

        public NPCEditor(Action escAction)
        {
            InitializeComponent();
            _escAction = escAction;

            _name = new();
            _name.PlaceholderText = "Name";
            _health = new();
            _health.Minimum = 1;
            _health.Increment = 1;
            _damage = new();
            _damage.Increment = 1;
            _damage.Minimum = 1;
            _npcImage_Display = new((e) =>
            {
                Graphics g = e.Graphics;

                g.FillRectangle(Brushes.DarkGray, g.ClipBounds);

                if (_npcImage is not null)
                {
                    g.DrawImage(_npcImage, g.ClipBounds);
                }
            });
            _npcImage_Selector = new();
            _npcImage_Selector.Text = "Select NPC .png\n64*64 pixels is preffered, but not required";
            _npcImage_Selector.Click += (_, e) =>//~95% AI
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Title = "Select a PNG Image";
                    openFileDialog.Filter = "PNG Files (*.png)|*.png";
                    openFileDialog.RestoreDirectory = true;

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Get the path of the selected file
                        string filePath = openFileDialog.FileName;

                        // Store the image
                        _npcImage = Image.FromFile(filePath);

                        this.Invalidate();
                        UpateErrorLog();
                    }
                }
            };
            _errorLog = new((e) =>
            {
                Graphics g = e.Graphics;

                g.FillRectangle(Brushes.Black, g.ClipBounds);

                g.DrawString($"There are {_errors.Count} errors", Font, Brushes.Red, PointF.Empty);
                float offsetY = g.MeasureString($"There are {_errors.Count} errors", Font).Height;
                g.DrawLine(Pens.Red, new PointF(0, offsetY), new PointF(g.ClipBounds.Width, offsetY));
                offsetY++;

                foreach (var error in _errors)
                {
                    g.DrawString(error, Font, Brushes.Red, new PointF(0, offsetY));
                    offsetY += g.MeasureString(error, Font).Height;
                    g.DrawLine(Pens.Red, new PointF(0, offsetY), new PointF(g.ClipBounds.Width, offsetY));
                    offsetY++;
                }
            });
            _createNPC = new();
            _createNPC.Text = "Create NPC";

            _createNPC.Click += (_, e) =>
            {
                _errors = GetErrors();
                _errorLog.Invalidate();

                if (_errors.Count == 0)
                {
                    InstructionsIO.SaveNPC(new NPCInstructions((int)_health.Value, (int)_damage.Value, _name.Text));
                    Images.SaveImage(_name.Text, _npcImage ?? throw new NullReferenceException());
                    _escAction.Invoke();
                }
            };
            _npcDisplay = new((e) =>
            {
                Graphics g = e.Graphics;

                var bounds = g.ClipBounds;

                g.FillRectangle(Brushes.Gray, bounds);

                Font font = new Font(FontFamily.GenericMonospace, Font.Size * 1.5f, FontStyle.Bold);

                //Stats
                string hp = $"HP: {_health.Value}";
                string name = $" Name: {_name.Text} ";
                string damage = $"Damage: {_damage.Value}";

                var totalSize = g.MeasureString(hp + name + damage, font);
                float width = totalSize.Width;

                if (width > bounds.Width) font = new Font(FontFamily.GenericMonospace, font.Size / (width / bounds.Width), FontStyle.Bold);
                totalSize = g.MeasureString(damage + name + hp, font);
                float offsetY = totalSize.Height;

                var damageSize = g.MeasureString(damage, font);
                var nameSize = g.MeasureString(name, font);
                var hpSize = g.MeasureString(hp, font);

                g.DrawString(damage, font, Brushes.Red, 0, bounds.Bottom - offsetY);
                g.DrawString(name, font, Brushes.Blue, (bounds.Width - nameSize.Width - damageSize.Width - hpSize.Width) / 2 + damageSize.Width, bounds.Bottom - offsetY);
                g.DrawString(hp, font, Brushes.LightGreen, bounds.Width - hpSize.Width, bounds.Bottom - offsetY);

                //Image
                if (_npcImage is not null)
                {
                    g.DrawImage(_npcImage, offsetY / 2, 0, bounds.Width - offsetY, bounds.Height - offsetY);
                }
            });
            _name.TextChanged += (_, _) => { _npcDisplay.Invalidate(); UpateErrorLog(); };
            _health.ValueChanged += (_, _) => { _npcDisplay.Invalidate(); UpateErrorLog(); };
            _damage.ValueChanged += (_, _) => { _npcDisplay.Invalidate(); UpateErrorLog(); };

            this.Controls.Add(_npcDisplay);
            this.Controls.Add(_name);
            this.Controls.Add(_health);
            this.Controls.Add(_damage);
            this.Controls.Add(_npcImage_Display);
            this.Controls.Add(_npcImage_Selector);
            this.Controls.Add(_createNPC);
            this.Controls.Add(_errorLog);

            this.Resize += (_, _) =>
            {
                var bounds = this.Bounds;
                int imageDisplayWidth = bounds.Height;

                _npcDisplay.Location = new Point(0, 0);
                _npcDisplay.Size = new Size(imageDisplayWidth, imageDisplayWidth);

                int width = bounds.Width - imageDisplayWidth;

                _name.Location = new Point(imageDisplayWidth, 0);
                _name.Size = new Size(width, _name.Size.Height);

                _health.Location = new Point(imageDisplayWidth, _name.Bounds.Bottom);
                _health.Size = new Size(width, _health.Size.Height);

                _damage.Location = new Point(imageDisplayWidth, _health.Bounds.Bottom);
                _damage.Size = new Size(width, _damage.Size.Height);

                _npcImage_Display.Location = new Point(imageDisplayWidth, _damage.Bounds.Bottom);
                _npcImage_Display.Size = new Size(width / 2, width / 2);
                _npcImage_Selector.Location = new Point(_npcImage_Display.Bounds.Right, _damage.Bounds.Bottom);
                _npcImage_Selector.Size = new Size(width - _npcImage_Display.Size.Width, _npcImage_Display.Size.Height);

                int remnantHeight = bounds.Height - _npcImage_Display.Bottom;

                _createNPC.Location = new Point(imageDisplayWidth, _npcImage_Display.Bounds.Bottom);
                _createNPC.Size = new Size(width, remnantHeight / 5);

                _errorLog.Location = new Point(imageDisplayWidth, _createNPC.Bounds.Bottom);
                _errorLog.Size = new Size(width, remnantHeight - _createNPC.Size.Height);
            };

            UpateErrorLog();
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

            _npcImage_Display.Invalidate();
            _npcDisplay.Invalidate();
        }

        private void UpateErrorLog()
        {
            _errors = GetErrors();
            _errorLog.Invalidate();
        }
        private List<string> GetErrors()
        {
            var result = new List<string>();

            if (_name.TextLength == 0) result.Add($"No name is provided");
            if (_name.Text.Any(c => !(char.IsAsciiDigit(c) || char.IsAsciiLetter(c)))) result.Add($"The name, \"{_name.Text}\", is invalid as only letters and numbers are allowed");
            if (Images.ImageExistsNPC(_name.Text)) result.Add("An image for this NPC-name already exists and may not be overwritten through the editor");
            if (InstructionsIO.NPCExists(_name.Text)) result.Add("This NPC already exists and may not be overwritten through the editor");

            if (_npcImage is null) result.Add("No image has been selected for the NPC");

            return result;
        }
    }
}
