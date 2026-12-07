using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace LuminaApp
{
    internal static class Theme
    {
        public static readonly Color Primary = Color.FromArgb(160, 82, 111);
        public static readonly Color Bg = Color.FromArgb(253, 245, 248);
        public static readonly Color Hover = Color.FromArgb(243, 230, 235);
        public static readonly Color Border = Color.FromArgb(233, 226, 229);
        public static readonly Color Text = Color.FromArgb(40, 33, 37);
        public static readonly Color Muted = Color.FromArgb(130, 120, 125);
    }

    internal static class Gfx
    {
        public static GraphicsPath Round(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d - 1, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d - 1, r.Bottom - d - 1, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d - 1, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void RoundCorners(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            int rad = (int)(radius * c.DeviceDpi / 96.0);
            using (var path = Round(new Rectangle(0, 0, c.Width, c.Height), rad))
                c.Region = new Region(path);
        }
    }

    [DesignerCategory("Code")]
    public class SidebarItem : Control
    {
        private bool _selected;
        private bool _hover;
        private string _glyph = "";
        private string _section = "";

        public SidebarItem()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(240, 42);
        }

        [Category("Lumina"), DefaultValue("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Glyph
        {
            get => _glyph;
            set { _glyph = value ?? ""; Invalidate(); }
        }

        [Category("Lumina"), DefaultValue("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Section
        {
            get => _section;
            set { _section = value ?? ""; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Selected
        {
            get => _selected;
            set { _selected = value; Invalidate(); }
        }

        protected override Cursor DefaultCursor => Cursors.Hand;

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        private int S(int v) => (int)Math.Round(v * DeviceDpi / 96.0);

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var r = new Rectangle(S(12), S(3), Width - S(24), Height - S(7));

            if (_selected || _hover)
            {
                using (var path = Gfx.Round(r, S(8)))
                using (var br = new SolidBrush(_selected ? Theme.Primary : Theme.Hover))
                    g.FillPath(br, path);
            }

            Color fore = _selected ? Color.White : Theme.Text;
            Color iconColor = _selected ? Color.White : Theme.Muted;

            using (var sf = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap,
                Trimming = StringTrimming.EllipsisCharacter
            })
            {
                using (var iconFont = new Font("Segoe MDL2 Assets", 11f))
                using (var br = new SolidBrush(iconColor))
                    g.DrawString(_glyph, iconFont, br, new Rectangle(r.X + S(12), r.Y, S(26), r.Height), sf);

                using (var f = new Font(Font, _selected ? FontStyle.Bold : FontStyle.Regular))
                using (var br = new SolidBrush(fore))
                    g.DrawString(Text, f, br, new Rectangle(r.X + S(44), r.Y, r.Width - S(48), r.Height), sf);
            }
        }
    }
}
