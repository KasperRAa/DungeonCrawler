using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.Screens
{
    internal class PaintPanel : Panel
    {
        private Action<PaintEventArgs> _action;

        public PaintPanel(Action<PaintEventArgs> action)
        {
            _action = action;
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            _action(e);
        }
    }
}
