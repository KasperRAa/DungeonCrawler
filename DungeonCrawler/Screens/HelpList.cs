using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.Screens
{
    internal class HelpList : Panel
    {
        private Label _label;
        private ListBox _listBox;

        public HelpList(string label, Font font)
        {
            var newFont = new Font(FontFamily.GenericMonospace, font.Size * 1.20f);

            _label = new()
            {
                Text = label,
                BackColor = Color.Black,
                ForeColor = Color.White,
                Font = new Font(FontFamily.GenericMonospace, newFont.Size * 2, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            _listBox = new()
            {
                SelectionMode = SelectionMode.None,
                IntegralHeight = false,
                Font = newFont,
            };

            this.Controls.Add(_label);
            this.Controls.Add(_listBox);

            this.Resize += (_, _) =>
            {
                _label.Location = new Point(0, 0);
                _label.Size = new Size(Width, (int)_label.Font.Size * 3);

                _listBox.Location = new Point(0, _label.Bottom);
                _listBox.Size = new Size(Bounds.Width, ClientSize.Height - _label.Bottom);
            };
        }

        public void AddText(string text, bool addLinebreak = true)
        {
            _listBox.Items.Add(text);
            if (addLinebreak) AddLinebreak();
        }
        public void AddLinebreak() => _listBox.Items.Add("");
    }
}
