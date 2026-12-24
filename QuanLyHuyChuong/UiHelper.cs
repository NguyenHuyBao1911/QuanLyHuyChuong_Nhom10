using System.Drawing;
using System.Windows.Forms;

namespace QuanLyHuyChuong
{
    internal static class UiHelper
    {
        public static readonly Font DefaultFont = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Color AccentColor = Color.FromArgb(190, 45, 52);

        public static Label CreateTitle(string text, int height)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = AccentColor,
                Height = height,
                AutoEllipsis = true
            };
        }

        public static DataGridView CreateReadOnlyGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersWidth = 28,
                RowTemplate = { Height = 30 },
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle =
                {
                    BackColor = Color.FromArgb(235, 238, 242),
                    ForeColor = Color.FromArgb(35, 45, 55),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                DefaultCellStyle =
                {
                    Font = DefaultFont,
                    SelectionBackColor = Color.FromArgb(210, 229, 247),
                    SelectionForeColor = Color.Black
                },
                AlternatingRowsDefaultCellStyle =
                {
                    BackColor = Color.FromArgb(248, 250, 252)
                }
            };
        }

        public static Button CreateButton(string text, int width, int height)
        {
            return new Button
            {
                Text = text,
                Width = width,
                Height = height,
                AutoSize = false,
                Font = DefaultFont,
                UseVisualStyleBackColor = true,
                Margin = new Padding(5)
            };
        }
    }
}
