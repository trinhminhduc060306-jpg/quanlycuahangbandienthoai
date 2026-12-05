using System.Drawing;
using System.Windows.Forms;

namespace QLCHDienThoai.GUI
{
    internal static class DashboardTheme
    {
        private static readonly Color BackgroundColor = Color.FromArgb(244, 246, 249);
        private static readonly Color SurfaceColor = Color.White;
        private static readonly Color TextColor = Color.FromArgb(35, 45, 60);
        private static readonly Color AccentColor = Color.FromArgb(40, 100, 180);
        private static readonly Color SelectionColor = Color.FromArgb(220, 233, 248);
        private static readonly Color GridColor = Color.FromArgb(230, 234, 240);

        public static void Apply(Form form)
        {
            form.BackColor = BackgroundColor;
            form.ForeColor = TextColor;
            form.Font = new Font("Segoe UI", 9F);

            ApplyToControls(form.Controls);
        }

        private static void ApplyToControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is DataGridView grid)
                {
                    StyleGrid(grid);
                }
                else if (control is Button button)
                {
                    StyleButton(button);
                }
                else if (control is Panel || control is GroupBox)
                {
                    control.BackColor = SurfaceColor;
                    SetTextColorIfDefault(control);
                }
                else if (control is TextBox || control is ComboBox || control is DateTimePicker)
                {
                    control.BackColor = SurfaceColor;
                    control.ForeColor = TextColor;
                }
                else
                {
                    SetTextColorIfDefault(control);
                }

                if (control.HasChildren)
                {
                    ApplyToControls(control.Controls);
                }
            }
        }

        private static void StyleButton(Button button)
        {
            button.BackColor = SurfaceColor;
            button.ForeColor = TextColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = GridColor;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = SurfaceColor;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = GridColor;
            grid.ColumnHeadersDefaultCellStyle.BackColor = AccentColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = SurfaceColor;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = SurfaceColor;
            grid.DefaultCellStyle.ForeColor = TextColor;
            grid.DefaultCellStyle.SelectionBackColor = SelectionColor;
            grid.DefaultCellStyle.SelectionForeColor = TextColor;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private static void SetTextColorIfDefault(Control control)
        {
            if (control.ForeColor == SystemColors.ControlText || control.ForeColor == Color.Black)
            {
                control.ForeColor = TextColor;
            }
        }
    }
}
