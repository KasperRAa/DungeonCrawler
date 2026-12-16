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

        private TextBox _name_Selector;
        private TextBox _name_Header;
        private NumericUpDown _health_Selector;
        private TextBox _health_Header;
        private NumericUpDown _damage_Selector;
        private TextBox _damage_Header;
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

            _name_Header = new();
            _name_Header.Text = "Name:";
            _name_Header.ReadOnly = true;
            _name_Header.BackColor = Color.Black;
            _name_Header.ForeColor = Color.White;

            _name_Selector = new();

            _health_Header = new();
            _health_Header.Text = "HP:";
            _health_Header.ReadOnly = true;
            _health_Header.BackColor = Color.Black;
            _health_Header.ForeColor = Color.White;

            _health_Selector = new();
            _health_Selector.Minimum = 1;
            _health_Selector.Increment = 1;

            _damage_Header = new();
            _damage_Header.Text = "Damage:";
            _damage_Header.ReadOnly = true;
            _damage_Header.BackColor = Color.Black;
            _damage_Header.ForeColor = Color.White;

            _damage_Selector = new();
            _damage_Selector.Increment = 1;
            _damage_Selector.Minimum = 1;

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
                    InstructionsIO.SaveNPC(new NPCInstructions((int)_health_Selector.Value, (int)_damage_Selector.Value, _name_Selector.Text));
                    Images.SaveImage(_name_Selector.Text, _npcImage ?? throw new NullReferenceException());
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
                string hp = $"HP: {_health_Selector.Value}";
                string name = $" Name: {_name_Selector.Text} ";
                string damage = $"Damage: {_damage_Selector.Value}";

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
            _name_Selector.TextChanged += (_, _) => { _npcDisplay.Invalidate(); UpateErrorLog(); };
            _health_Selector.ValueChanged += (_, _) => { _npcDisplay.Invalidate(); UpateErrorLog(); };
            _damage_Selector.ValueChanged += (_, _) => { _npcDisplay.Invalidate(); UpateErrorLog(); };

            this.Controls.Add(_npcDisplay);
            this.Controls.Add(_name_Header);
            this.Controls.Add(_name_Selector);
            this.Controls.Add(_health_Header);
            this.Controls.Add(_health_Selector);
            this.Controls.Add(_damage_Header);
            this.Controls.Add(_damage_Selector);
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
                int headerWidth = width / 8;
                int selectorPositionX = imageDisplayWidth + headerWidth;
                int selectorWidth = width - headerWidth;

                _name_Header.Location = new Point(imageDisplayWidth, 0);
                _name_Header.Size = new Size(headerWidth, _name_Selector.Size.Height);
                _name_Selector.Location = new Point(selectorPositionX, 0);
                _name_Selector.Size = new Size(selectorWidth, _name_Selector.Size.Height);

                _health_Header.Location = new Point(imageDisplayWidth, _name_Selector.Bounds.Bottom);
                _health_Header.Size = new Size(headerWidth, _health_Selector.Size.Height);
                _health_Selector.Location = new Point(selectorPositionX, _name_Selector.Bounds.Bottom);
                _health_Selector.Size = new Size(selectorWidth, _health_Selector.Size.Height);

                _damage_Header.Location = new Point(imageDisplayWidth, _health_Selector.Bounds.Bottom);
                _damage_Header.Size = new Size(headerWidth, _damage_Selector.Size.Height);
                _damage_Selector.Location = new Point(selectorPositionX, _health_Selector.Bounds.Bottom);
                _damage_Selector.Size = new Size(selectorWidth, _damage_Selector.Size.Height);

                _npcImage_Display.Location = new Point(imageDisplayWidth, _damage_Selector.Bounds.Bottom);
                _npcImage_Display.Size = new Size(width / 2, width / 2);
                _npcImage_Selector.Location = new Point(_npcImage_Display.Bounds.Right, _damage_Selector.Bounds.Bottom);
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

            if (_name_Selector.TextLength == 0) result.Add($"No name is provided");
            if (_name_Selector.Text.Any(c => !(char.IsAsciiDigit(c) || char.IsAsciiLetter(c)))) result.Add($"The name, \"{_name_Selector.Text}\", is invalid as only letters and numbers are allowed");
            if (Images.ImageExistsNPC(_name_Selector.Text)) result.Add("An image for this NPC-name already exists and may not be overwritten through the editor");
            if (InstructionsIO.NPCExists(_name_Selector.Text)) result.Add("This NPC already exists and may not be overwritten through the editor");

            if (_npcImage is null) result.Add("No image has been selected for the NPC");

            return result;
        }
    }
}
