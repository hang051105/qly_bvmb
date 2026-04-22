using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLy_BVMB
{
    /// <summary>
    /// Form Shell chính — hiển thị sau đăng nhập.
    /// Sidebar bên trái điều hướng, content panel bên phải nhúng form con.
    /// Tất cả form con được nhúng theo kiểu TopLevel=false, không mở cửa sổ riêng.
    /// </summary>
    public partial class FrmShell : Form
    {
        // Form con đang hiển thị hiện tại
        private Form _currentForm = null;

        // Nút sidebar đang được chọn
        private Button _activeBtn = null;

        public FrmShell()
        {
            InitializeComponent();
        }

        // ─────────────────────────────────────────────────
        //  LOAD
        // ─────────────────────────────────────────────────
        private void FrmShell_Load(object sender, EventArgs e)
        {
            // Mặc định mở màn hình Bán Vé khi khởi động
            SetActive(btnBanVe);
            LoadForm(new FrmBanVe());
        }

        // ─────────────────────────────────────────────────
        //  ĐIỀU HƯỚNG SIDEBAR — NHÓM NGHIỆP VỤ
        // ─────────────────────────────────────────────────
        private void btnBanVe_Click(object sender, EventArgs e)
        {
            SetActive(btnBanVe);
            LoadForm(new FrmBanVe());
        }

        private void btnVeChuyenBay_Click(object sender, EventArgs e)
        {
            SetActive(btnVeChuyenBay);
            LoadForm(new FrmVeChuyenBay());
        }

        private void btnHuyVe_Click(object sender, EventArgs e)
        {
            SetActive(btnHuyVe);
            LoadForm(new FrmHuyVe());
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            SetActive(btnThanhToan);
            LoadForm(new FrmThanhToan());
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            SetActive(btnHoaDon);
            LoadForm(new FrmXemHoaDon());
        }

        // ─────────────────────────────────────────────────
        //  NHÓM DANH MỤC
        // ─────────────────────────────────────────────────
        private void btnChuyenBay_Click(object sender, EventArgs e)
        {
            SetActive(btnChuyenBay);
            LoadForm(new FrmChuyenBay());
        }

        private void btnSanBay_Click(object sender, EventArgs e)
        {
            SetActive(btnSanBay);
            LoadForm(new FrmSanBay());
        }

        private void btnMayBay_Click(object sender, EventArgs e)
        {
            SetActive(btnMayBay);
            LoadForm(new FrmMayBay());
        }

        private void btnGhe_Click(object sender, EventArgs e)
        {
            SetActive(btnGhe);
            LoadForm(new FrmGhe());
        }

        private void btnGiaVe_Click(object sender, EventArgs e)
        {
            SetActive(btnGiaVe);
            LoadForm(new FrmGiaVe());
        }

        private void btnHanhKhach_Click(object sender, EventArgs e)
        {
            SetActive(btnHanhKhach);
            LoadForm(new FrmHanhKhach());
        }

        private void btnHanhLy_Click(object sender, EventArgs e)
        {
            SetActive(btnHanhLy);
            LoadForm(new FrmHanhLy());
        }

        // ─────────────────────────────────────────────────
        //  NHÓM BÁO CÁO
        // ─────────────────────────────────────────────────
        private void btnBaoCaoCrystal_Click(object sender, EventArgs e)
        {
            SetActive(btnBaoCaoCrystal);
            LoadForm(new FrmBaoCaoCrystal());
        }

        private void btnDoanhThu_Click(object sender, EventArgs e)
        {
            SetActive(btnDoanhThu);
            LoadForm(new FrmBCDoanhThuVe());
        }

        private void btnGheTrong_Click(object sender, EventArgs e)
        {
            SetActive(btnGheTrong);
            LoadForm(new FrmBaoCaoGheTrong());
        }

        private void btnKhachVip_Click(object sender, EventArgs e)
        {
            SetActive(btnKhachVip);
            LoadForm(new FrmBaoCaoKhachVip());
        }

        private void btnVeBanNgay_Click(object sender, EventArgs e)
        {
            SetActive(btnVeBanNgay);
            LoadForm(new FrmBCVeBanNgay());
        }

        // ─────────────────────────────────────────────────
        //  NHÓM HỆ THỐNG
        // ─────────────────────────────────────────────────
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            SetActive(btnTimKiem);
            LoadForm(new FrmTimKiem());
        }

        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            SetActive(btnDoiMK);
            LoadForm(new FrmDoiMK());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                // Mở lại màn hình đăng nhập
                FrmDangNhap frmDN = new FrmDangNhap();
                frmDN.Show();
                this.Close();
            }
        }

        // ─────────────────────────────────────────────────
        //  CORE: LOAD FORM VÀO CONTENT PANEL
        // ─────────────────────────────────────────────────
        private void LoadForm(Form frm)
        {
            // Dọn form cũ
            if (_currentForm != null)
            {
                _currentForm.Hide();
                pnlContent.Controls.Remove(_currentForm);
                _currentForm.Dispose();
                _currentForm = null;
            }

            // Nhúng form mới vào content panel
            frm.TopLevel          = false;
            frm.FormBorderStyle   = FormBorderStyle.None;
            frm.Dock              = DockStyle.Fill;
            frm.BackColor         = UITheme.Background;

            pnlContent.Controls.Add(frm);
            pnlContent.Tag = frm;
            frm.BringToFront();
            frm.Show();

            _currentForm = frm;

            // Cập nhật tiêu đề content
            lblContentTitle.Text = frm.Text.Length > 0
                ? frm.Text
                : "Quản lý Bán vé Máy bay";
        }

        // ─────────────────────────────────────────────────
        //  CORE: ĐỔI TRẠNG THÁI NÚT SIDEBAR
        // ─────────────────────────────────────────────────
        private void SetActive(Button btn)
        {
            // Reset nút cũ
            if (_activeBtn != null)
            {
                _activeBtn.BackColor = UITheme.Primary;
                _activeBtn.ForeColor = Color.FromArgb(200, 220, 255);
                _activeBtn.Font      = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            }

            // Đánh dấu nút mới
            btn.BackColor = UITheme.PrimaryDark;
            btn.ForeColor = Color.White;
            btn.Font      = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            _activeBtn = btn;
        }
    }
}
