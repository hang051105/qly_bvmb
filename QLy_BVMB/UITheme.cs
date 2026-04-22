using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLy_BVMB
{
    /// <summary>
    /// Centralized UI theme for all forms - Modern Blue Airline theme
    /// </summary>
    public static class UITheme
    {
        // === COLOR PALETTE ===
        public static readonly Color Primary       = Color.FromArgb(13, 71, 161);   // Deep blue
        public static readonly Color PrimaryLight  = Color.FromArgb(25, 118, 210);  // Medium blue
        public static readonly Color PrimaryDark   = Color.FromArgb(0, 40, 104);    // Dark blue
        public static readonly Color Accent        = Color.FromArgb(0, 172, 193);   // Teal accent
        public static readonly Color Success       = Color.FromArgb(27, 152, 75);   // Green
        public static readonly Color Danger        = Color.FromArgb(198, 40, 40);   // Red
        public static readonly Color Warning       = Color.FromArgb(230, 119, 0);   // Orange
        public static readonly Color Background    = Color.FromArgb(240, 244, 252); // Light blue-grey bg
        public static readonly Color Surface       = Color.White;
        public static readonly Color SurfaceAlt    = Color.FromArgb(248, 249, 255);
        public static readonly Color TextPrimary   = Color.FromArgb(30, 30, 50);
        public static readonly Color TextSecondary = Color.FromArgb(100, 110, 140);
        public static readonly Color BorderColor   = Color.FromArgb(200, 210, 235);
        public static readonly Color HeaderBg      = Color.FromArgb(13, 71, 161);
        public static readonly Color HeaderFg      = Color.White;
        public static readonly Color GridHeader    = Color.FromArgb(13, 71, 161);
        public static readonly Color GridAlt       = Color.FromArgb(240, 245, 255);

        // === FONTS ===
        public static readonly Font FontTitle       = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font FontSubtitle    = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font FontLabel       = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font FontInput       = new Font("Segoe UI", 9.5F);
        public static readonly Font FontButton      = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font FontGrid        = new Font("Segoe UI", 9F);
        public static readonly Font FontGroupHeader = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        // === APPLY METHODS ===

        public static void ApplyForm(Form frm, string title)
        {
            frm.BackColor = Background;
            frm.Font = FontInput;
            frm.Text = title + " — Quản lý Bán vé Máy bay";
            frm.StartPosition = FormStartPosition.CenterScreen;
        }

        public static void StyleButton(Button btn, ButtonStyle style = ButtonStyle.Primary)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = FontButton;
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;

            switch (style)
            {
                case ButtonStyle.Primary:
                    btn.BackColor = Primary;
                    btn.ForeColor = Color.White;
                    break;
                case ButtonStyle.Success:
                    btn.BackColor = Success;
                    btn.ForeColor = Color.White;
                    break;
                case ButtonStyle.Danger:
                    btn.BackColor = Danger;
                    btn.ForeColor = Color.White;
                    break;
                case ButtonStyle.Warning:
                    btn.BackColor = Warning;
                    btn.ForeColor = Color.White;
                    break;
                case ButtonStyle.Secondary:
                    btn.BackColor = Color.White;
                    btn.ForeColor = TextPrimary;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = BorderColor;
                    break;
                case ButtonStyle.Info:
                    btn.BackColor = Accent;
                    btn.ForeColor = Color.White;
                    break;
            }
        }

        public static void StyleTextBox(TextBox txt)
        {
            txt.Font = FontInput;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = SurfaceAlt;
        }

        public static void StyleComboBox(ComboBox cbo)
        {
            cbo.Font = FontInput;
            cbo.FlatStyle = FlatStyle.Flat;
            cbo.BackColor = SurfaceAlt;
        }

        public static void StyleGroupBox(GroupBox grp, string title = null)
        {
            grp.Font = FontGroupHeader;
            grp.ForeColor = Primary;
            if (title != null) grp.Text = title;
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.Font = FontGrid;
            dgv.BackgroundColor = Surface;
            dgv.GridColor = Color.FromArgb(220, 225, 240);
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAlt;
            dgv.RowTemplate.Height = 28;

            // Header style
            var hs = new DataGridViewCellStyle();
            hs.BackColor = GridHeader;
            hs.ForeColor = Color.White;
            hs.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            hs.Alignment = DataGridViewContentAlignment.MiddleLeft;
            hs.Padding = new Padding(4, 0, 0, 0);
            dgv.ColumnHeadersDefaultCellStyle = hs;
            dgv.ColumnHeadersHeight = 34;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row selection style
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 220, 255);
            dgv.DefaultCellStyle.SelectionForeColor = TextPrimary;
            dgv.DefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
        }

        /// <summary>
        /// Paint a header strip at the top of a form with title + icon
        /// </summary>
        public static Panel CreateHeader(string icon, string title, int width)
        {
            var pnl = new Panel();
            pnl.BackColor = Primary;
            pnl.Height = 56;
            pnl.Width = width;
            pnl.Dock = DockStyle.Top;

            var lbl = new Label();
            lbl.Text = icon + "  " + title;
            lbl.Font = FontTitle;
            lbl.ForeColor = Color.White;
            lbl.AutoSize = false;
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            pnl.Controls.Add(lbl);
            return pnl;
        }

        /// <summary>
        /// Apply theme to all controls in a form recursively
        /// </summary>
        public static void ApplyAll(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button btn) StyleButton(btn);
                else if (c is TextBox txt && !txt.ReadOnly) StyleTextBox(txt);
                else if (c is ComboBox cbo) StyleComboBox(cbo);
                else if (c is DataGridView dgv) StyleDataGridView(dgv);
                else if (c is GroupBox grp) StyleGroupBox(grp);
                if (c.HasChildren) ApplyAll(c);
            }
        }
    }

    public enum ButtonStyle { Primary, Success, Danger, Warning, Secondary, Info }
}
