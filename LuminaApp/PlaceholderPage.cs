using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel;

namespace LuminaApp
{
    [DesignerCategory("Code")]
    public class PlaceholderPage : UserControl
    {
        public PlaceholderPage() : this("")
        {
        }

        public PlaceholderPage(string title)
        {
            BackColor = Color.White;
            Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14f),
                ForeColor = Color.FromArgb(130, 120, 125),
                Text = title + "\n(đang xây dựng)"
            });
        }
    }
}
