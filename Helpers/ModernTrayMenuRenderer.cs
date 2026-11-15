using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ClassicStickyNotes.Helpers
{
    public class ModernTrayMenuRenderer : ToolStripProfessionalRenderer
    {
        private readonly bool _isDark;
        private readonly Color _backColor;
        private readonly Color _borderColor;
        private readonly Color _textColor;
        private readonly Color _hoverColor;
        private readonly Color _separatorColor;

        public ModernTrayMenuRenderer(bool isDark) : base(new CustomColorTable(isDark))
        {
            _isDark = isDark;
            if (_isDark)
            {
                _backColor = Color.FromArgb(30, 41, 59);       // #1E293B
                _borderColor = Color.FromArgb(51, 65, 85);      // #334155
                _textColor = Color.FromArgb(241, 245, 249);     // #F1F5F9
                _hoverColor = Color.FromArgb(51, 65, 85);      // #334155
                _separatorColor = Color.FromArgb(51, 65, 85);  // #334155
            }
            else
            {
                _backColor = Color.FromArgb(255, 255, 255);     // #FFFFFF
                _borderColor = Color.FromArgb(226, 232, 240);   // #E2E8F0
                _textColor = Color.FromArgb(30, 41, 59);        // #1E293B
                _hoverColor = Color.FromArgb(241, 245, 249);    // #F1F5F9
                _separatorColor = Color.FromArgb(226, 232, 240); // #E2E8F0
            }
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using var brush = new SolidBrush(_backColor);
            e.Graphics.FillRectangle(brush, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using var pen = new Pen(_borderColor, 1);
            var rect = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            e.Graphics.DrawRectangle(pen, rect);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected || e.Item.Pressed)
            {
                using var brush = new SolidBrush(_hoverColor);
                var rect = new Rectangle(4, 1, e.Item.Width - 8, e.Item.Height - 2);
                using var path = GetRoundedRect(rect, 4);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, path);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = _textColor;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using var pen = new Pen(_separatorColor, 1);
            int y = e.Item.Height / 2;
            e.Graphics.DrawLine(pen, 10, y, e.Item.Width - 10, y);
        }

        private static GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            var path = new GraphicsPath();
            var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        private class CustomColorTable : ProfessionalColorTable
        {
            private readonly bool _isDark;
            public CustomColorTable(bool isDark) { _isDark = isDark; }

            public override Color ToolStripDropDownBackground => _isDark ? Color.FromArgb(30, 41, 59) : Color.White;
            public override Color ImageMarginGradientBegin => ToolStripDropDownBackground;
            public override Color ImageMarginGradientMiddle => ToolStripDropDownBackground;
            public override Color ImageMarginGradientEnd => ToolStripDropDownBackground;
            public override Color MenuBorder => _isDark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(226, 232, 240);
            public override Color MenuItemSelected => _isDark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(241, 245, 249);
            public override Color MenuItemBorder => Color.Transparent;
            public override Color SeparatorDark => _isDark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(226, 232, 240);
            public override Color SeparatorLight => Color.Transparent;
        }
    }
}
