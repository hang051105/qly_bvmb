using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLy_BVMB
{
    public partial class FrmMain : Form
    {
        private int childFormNumber = 0;

        public FrmMain()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = UITheme.Background;
            this.Text = "Quản lý Bán vé Máy bay";

            // Style the MenuStrip
            menuStrip.BackColor = UITheme.Primary;
            menuStrip.ForeColor = Color.White;
            menuStrip.Renderer = new ToolStripProfessionalRenderer(new BlueMenuColorTable());
            foreach (ToolStripMenuItem item in menuStrip.Items)
            {
                item.ForeColor = Color.White;
                item.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }

            // Style the ToolStrip
            toolStrip.BackColor = UITheme.PrimaryLight;
            toolStrip.Renderer = new ToolStripProfessionalRenderer(new BlueMenuColorTable());

            // Style the StatusStrip
            statusStrip.BackColor = UITheme.PrimaryDark;
            statusStrip.ForeColor = Color.White;
            toolStripStatusLabel.ForeColor = Color.White;
            toolStripStatusLabel.Font = new Font("Segoe UI", 9F);
            toolStripStatusLabel.Text = "✈  Hệ thống Quản lý Bán vé Máy bay  |  Sẵn sàng";
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e) { this.Close(); }
        private void CutToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void CopyToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void PasteToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e) { toolStrip.Visible = toolBarToolStripMenuItem.Checked; }
        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e) { statusStrip.Visible = statusBarToolStripMenuItem.Checked; }
        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.Cascade); }
        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.TileVertical); }
        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.TileHorizontal); }
        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.ArrangeIcons); }
        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren) childForm.Close();
        }

        private void chuyếnBayToolStripMenuItem_Click(object sender, EventArgs e) { new FrmChuyenBay().ShowDialog(); }
        private void giáVéToolStripMenuItem_Click(object sender, EventArgs e) { new FrmGiaVe().ShowDialog(); }
        private void quảnLýDanhMụcToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void sânBayToolStripMenuItem_Click(object sender, EventArgs e) { new FrmSanBay().ShowDialog(); }
        private void máyBayToolStripMenuItem_Click(object sender, EventArgs e) { new FrmMayBay().ShowDialog(); }
        private void ghếToolStripMenuItem_Click(object sender, EventArgs e) { new FrmGhe().ShowDialog(); }
        private void hànhLýToolStripMenuItem_Click(object sender, EventArgs e) { new FrmHanhLy().ShowDialog(); }
        private void hànhKháchToolStripMenuItem_Click(object sender, EventArgs e) { new FrmHanhKhach().ShowDialog(); }
        private void bánVéToolStripMenuItem_Click(object sender, EventArgs e) { new FrmBanVe().ShowDialog(); }
        private void huỷVéToolStripMenuItem_Click(object sender, EventArgs e) { new FrmHuyVe().ShowDialog(); }
        private void thanhToánToolStripMenuItem_Click(object sender, EventArgs e) { new FrmThanhToan().ShowDialog(); }
        private void véChuyếnBayToolStripMenuItem_Click(object sender, EventArgs e) { new FrmVeChuyenBay().ShowDialog(); }
        private void doanhThuToolStripMenuItem_Click(object sender, EventArgs e) { new FrmBCDoanhThuVe().ShowDialog(); }
        private void ghếTrốngToolStripMenuItem_Click(object sender, EventArgs e) { new FrmBaoCaoGheTrong().ShowDialog(); }
        private void kháchVIPToolStripMenuItem_Click(object sender, EventArgs e) { new FrmBaoCaoKhachVip().ShowDialog(); }
        private void véBánToolStripMenuItem_Click(object sender, EventArgs e) { new FrmBCVeBanNgay().ShowDialog(); }

        private void FrmMain_Load(object sender, EventArgs e)
        {

        }
    }

    // Custom menu color table for blue theme
    public class BlueMenuColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Color.FromArgb(25, 118, 210);
        public override Color MenuItemSelectedGradientBegin => Color.FromArgb(25, 118, 210);
        public override Color MenuItemSelectedGradientEnd => Color.FromArgb(25, 118, 210);
        public override Color MenuItemPressedGradientBegin => Color.FromArgb(0, 40, 104);
        public override Color MenuItemPressedGradientEnd => Color.FromArgb(0, 40, 104);
        public override Color MenuItemBorder => Color.FromArgb(0, 172, 193);
        public override Color MenuBorder => Color.FromArgb(13, 71, 161);
        public override Color MenuStripGradientBegin => Color.FromArgb(13, 71, 161);
        public override Color MenuStripGradientEnd => Color.FromArgb(13, 71, 161);
        public override Color ToolStripGradientBegin => Color.FromArgb(25, 118, 210);
        public override Color ToolStripGradientMiddle => Color.FromArgb(25, 118, 210);
        public override Color ToolStripGradientEnd => Color.FromArgb(25, 118, 210);
        public override Color StatusStripGradientBegin => Color.FromArgb(0, 40, 104);
        public override Color StatusStripGradientEnd => Color.FromArgb(0, 40, 104);
        public override Color ToolStripDropDownBackground => Color.White;
        public override Color ImageMarginGradientBegin => Color.FromArgb(240, 244, 255);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(240, 244, 255);
        public override Color ImageMarginGradientEnd => Color.FromArgb(240, 244, 255);


        private void hoaDonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Add your logic here for handling the "Hóa Đơn Thanh Toán" menu item click event.
            MessageBox.Show("Hóa Đơn Thanh Toán clicked!");
        }


        private void baoCaoCrystalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBaoCaoCrystal f = new FrmBaoCaoCrystal();
            f.ShowDialog();
        }
       

    }
}