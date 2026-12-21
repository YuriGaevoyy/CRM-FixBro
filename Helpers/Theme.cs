using System.Drawing;
using System.Windows.Forms;

namespace CRM_FixBro.Helpers
{
    public static class Theme
    {
        public static readonly Color Primary = Color.FromArgb(41, 98, 255);
        public static readonly Color PrimaryDark = Color.FromArgb(26, 71, 196);
        public static readonly Color SidebarBg = Color.FromArgb(30, 34, 45);
        public static readonly Color SidebarHover = Color.FromArgb(45, 50, 65);
        public static readonly Color ContentBg = Color.FromArgb(245, 247, 250);
        public static readonly Color CardBg = Color.White;
        public static readonly Color TextDark = Color.FromArgb(33, 37, 41);
        public static readonly Color TextLight = Color.FromArgb(200, 205, 215);
        public static readonly Color Accent = Color.FromArgb(0, 184, 148);
        public static readonly Color Danger = Color.FromArgb(231, 76, 60);
        public static readonly Color Warning = Color.FromArgb(241, 196, 15);
        public static readonly Font TitleFont = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font SubtitleFont = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font NormalFont = new Font("Segoe UI", 10F);
        public static readonly Font SmallFont = new Font("Segoe UI", 9F);

        public static void StyleButton(Button btn, bool primary = true)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = NormalFont;
            btn.Cursor = Cursors.Hand;
            btn.Padding = new Padding(8, 4, 8, 4);
            if (primary)
            {
                btn.BackColor = Primary;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = PrimaryDark;
            }
            else
            {
                btn.BackColor = Color.FromArgb(230, 233, 240);
                btn.ForeColor = TextDark;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(210, 215, 225);
            }
        }

        public static void StyleTextBox(TextBox tb)
        {
            tb.Font = NormalFont;
            tb.BorderStyle = BorderStyle.FixedSingle;
        }

        public static Panel CreateCard(int width = 280, int height = 120)
        {
            return new Panel
            {
                Width = width,
                Height = height,
                BackColor = CardBg,
                Margin = new Padding(10),
                Padding = new Padding(15)
            };
        }
    }
}
