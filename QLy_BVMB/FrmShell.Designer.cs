namespace QLy_BVMB
{
    partial class FrmShell
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar          = new System.Windows.Forms.Panel();
            this.pnlLogo             = new System.Windows.Forms.Panel();
            this.lblAppName          = new System.Windows.Forms.Label();
            this.lblAppSub           = new System.Windows.Forms.Label();
            this.pnlNav              = new System.Windows.Forms.Panel();
            this.lblGroupNghiepVu    = new System.Windows.Forms.Label();
            this.btnBanVe            = new System.Windows.Forms.Button();
            this.btnVeChuyenBay      = new System.Windows.Forms.Button();
            this.btnHuyVe            = new System.Windows.Forms.Button();
            this.btnThanhToan        = new System.Windows.Forms.Button();
            this.btnHoaDon           = new System.Windows.Forms.Button();
            this.lblGroupDanhMuc     = new System.Windows.Forms.Label();
            this.btnChuyenBay        = new System.Windows.Forms.Button();
            this.btnSanBay           = new System.Windows.Forms.Button();
            this.btnMayBay           = new System.Windows.Forms.Button();
            this.btnGhe              = new System.Windows.Forms.Button();
            this.btnGiaVe            = new System.Windows.Forms.Button();
            this.btnHanhKhach        = new System.Windows.Forms.Button();
            this.btnHanhLy           = new System.Windows.Forms.Button();
            this.lblGroupBaoCao      = new System.Windows.Forms.Label();
            this.btnBaoCaoCrystal    = new System.Windows.Forms.Button();
            this.btnDoanhThu         = new System.Windows.Forms.Button();
            this.btnGheTrong         = new System.Windows.Forms.Button();
            this.btnKhachVip         = new System.Windows.Forms.Button();
            this.btnVeBanNgay        = new System.Windows.Forms.Button();
            this.lblGroupHeThong     = new System.Windows.Forms.Label();
            this.btnTimKiem          = new System.Windows.Forms.Button();
            this.btnDoiMK            = new System.Windows.Forms.Button();
            this.btnDangXuat         = new System.Windows.Forms.Button();
            this.pnlRight            = new System.Windows.Forms.Panel();
            this.pnlContentHeader    = new System.Windows.Forms.Panel();
            this.lblContentTitle     = new System.Windows.Forms.Label();
            this.pnlContent          = new System.Windows.Forms.Panel();

            this.pnlSidebar.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlNav.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlContentHeader.SuspendLayout();
            this.SuspendLayout();

            // ── pnlSidebar ────────────────────────────────
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.pnlSidebar.Dock      = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Width     = 210;
            this.pnlSidebar.Name      = "pnlSidebar";
            this.pnlSidebar.Controls.Add(this.pnlNav);
            this.pnlSidebar.Controls.Add(this.pnlLogo);

            // ── pnlLogo ───────────────────────────────────
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(0, 40, 104);
            this.pnlLogo.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Height    = 90;
            this.pnlLogo.Name      = "pnlLogo";
            this.pnlLogo.Controls.Add(this.lblAppSub);
            this.pnlLogo.Controls.Add(this.lblAppName);

            // lblAppName
            this.lblAppName.Text      = "VIET AIR";
            this.lblAppName.Font      = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.AutoSize  = false;
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.lblAppName.Location  = new System.Drawing.Point(0, 10);
            this.lblAppName.Size      = new System.Drawing.Size(210, 38);
            this.lblAppName.Name      = "lblAppName";

            // lblAppSub
            this.lblAppSub.Text      = "Quan ly Ban ve May bay";
            this.lblAppSub.Font      = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppSub.ForeColor = System.Drawing.Color.FromArgb(160, 200, 255);
            this.lblAppSub.AutoSize  = false;
            this.lblAppSub.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblAppSub.Location  = new System.Drawing.Point(0, 52);
            this.lblAppSub.Size      = new System.Drawing.Size(210, 22);
            this.lblAppSub.Name      = "lblAppSub";

            // ── pnlNav ────────────────────────────────────
            this.pnlNav.BackColor  = System.Drawing.Color.FromArgb(13, 71, 161);
            this.pnlNav.Dock       = System.Windows.Forms.DockStyle.Fill;
            this.pnlNav.AutoScroll = true;
            this.pnlNav.Name       = "pnlNav";
            this.pnlNav.Controls.Add(this.btnDangXuat);
            this.pnlNav.Controls.Add(this.btnDoiMK);
            this.pnlNav.Controls.Add(this.btnTimKiem);
            this.pnlNav.Controls.Add(this.lblGroupHeThong);
            this.pnlNav.Controls.Add(this.btnVeBanNgay);
            this.pnlNav.Controls.Add(this.btnKhachVip);
            this.pnlNav.Controls.Add(this.btnGheTrong);
            this.pnlNav.Controls.Add(this.btnDoanhThu);
            this.pnlNav.Controls.Add(this.btnBaoCaoCrystal);
            this.pnlNav.Controls.Add(this.lblGroupBaoCao);
            this.pnlNav.Controls.Add(this.btnHanhLy);
            this.pnlNav.Controls.Add(this.btnHanhKhach);
            this.pnlNav.Controls.Add(this.btnGiaVe);
            this.pnlNav.Controls.Add(this.btnGhe);
            this.pnlNav.Controls.Add(this.btnMayBay);
            this.pnlNav.Controls.Add(this.btnSanBay);
            this.pnlNav.Controls.Add(this.btnChuyenBay);
            this.pnlNav.Controls.Add(this.lblGroupDanhMuc);
            this.pnlNav.Controls.Add(this.btnHoaDon);
            this.pnlNav.Controls.Add(this.btnThanhToan);
            this.pnlNav.Controls.Add(this.btnHuyVe);
            this.pnlNav.Controls.Add(this.btnVeChuyenBay);
            this.pnlNav.Controls.Add(this.btnBanVe);
            this.pnlNav.Controls.Add(this.lblGroupNghiepVu);

            // ── NGHIEP VU ─────────────────────────────────
            this.lblGroupNghiepVu.Text      = "  NGHIEP VU";
            this.lblGroupNghiepVu.Font      = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGroupNghiepVu.ForeColor = System.Drawing.Color.FromArgb(130, 180, 255);
            this.lblGroupNghiepVu.AutoSize  = false;
            this.lblGroupNghiepVu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGroupNghiepVu.Location  = new System.Drawing.Point(6, 8);
            this.lblGroupNghiepVu.Size      = new System.Drawing.Size(198, 26);
            this.lblGroupNghiepVu.Name      = "lblGroupNghiepVu";

            this.btnBanVe.Text          = "  Ban Ve";
            this.btnBanVe.Location      = new System.Drawing.Point(6, 36);
            this.btnBanVe.Size          = new System.Drawing.Size(198, 38);
            this.btnBanVe.Name          = "btnBanVe";
            this.btnBanVe.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBanVe.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnBanVe.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnBanVe.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnBanVe.FlatAppearance.BorderSize = 0;
            this.btnBanVe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnBanVe.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBanVe.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnBanVe.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnBanVe.UseVisualStyleBackColor = false;
            this.btnBanVe.Click        += new System.EventHandler(this.btnBanVe_Click);

            this.btnVeChuyenBay.Text          = "  Ve Chuyen Bay";
            this.btnVeChuyenBay.Location      = new System.Drawing.Point(6, 76);
            this.btnVeChuyenBay.Size          = new System.Drawing.Size(198, 38);
            this.btnVeChuyenBay.Name          = "btnVeChuyenBay";
            this.btnVeChuyenBay.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVeChuyenBay.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnVeChuyenBay.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnVeChuyenBay.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnVeChuyenBay.FlatAppearance.BorderSize = 0;
            this.btnVeChuyenBay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnVeChuyenBay.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVeChuyenBay.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnVeChuyenBay.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnVeChuyenBay.UseVisualStyleBackColor = false;
            this.btnVeChuyenBay.Click        += new System.EventHandler(this.btnVeChuyenBay_Click);

            this.btnHuyVe.Text          = "  Huy Ve";
            this.btnHuyVe.Location      = new System.Drawing.Point(6, 116);
            this.btnHuyVe.Size          = new System.Drawing.Size(198, 38);
            this.btnHuyVe.Name          = "btnHuyVe";
            this.btnHuyVe.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuyVe.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnHuyVe.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnHuyVe.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyVe.FlatAppearance.BorderSize = 0;
            this.btnHuyVe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnHuyVe.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHuyVe.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnHuyVe.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnHuyVe.UseVisualStyleBackColor = false;
            this.btnHuyVe.Click        += new System.EventHandler(this.btnHuyVe_Click);

            this.btnThanhToan.Text          = "  Thanh Toan";
            this.btnThanhToan.Location      = new System.Drawing.Point(6, 156);
            this.btnThanhToan.Size          = new System.Drawing.Size(198, 38);
            this.btnThanhToan.Name          = "btnThanhToan";
            this.btnThanhToan.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThanhToan.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnThanhToan.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnThanhToan.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhToan.FlatAppearance.BorderSize = 0;
            this.btnThanhToan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnThanhToan.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThanhToan.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnThanhToan.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnThanhToan.UseVisualStyleBackColor = false;
            this.btnThanhToan.Click        += new System.EventHandler(this.btnThanhToan_Click);

            this.btnHoaDon.Text          = "  Hoa Don";
            this.btnHoaDon.Location      = new System.Drawing.Point(6, 196);
            this.btnHoaDon.Size          = new System.Drawing.Size(198, 38);
            this.btnHoaDon.Name          = "btnHoaDon";
            this.btnHoaDon.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHoaDon.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnHoaDon.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnHoaDon.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnHoaDon.FlatAppearance.BorderSize = 0;
            this.btnHoaDon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnHoaDon.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHoaDon.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnHoaDon.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnHoaDon.UseVisualStyleBackColor = false;
            this.btnHoaDon.Click        += new System.EventHandler(this.btnHoaDon_Click);

            // ── DANH MUC ──────────────────────────────────
            this.lblGroupDanhMuc.Text      = "  DANH MUC";
            this.lblGroupDanhMuc.Font      = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGroupDanhMuc.ForeColor = System.Drawing.Color.FromArgb(130, 180, 255);
            this.lblGroupDanhMuc.AutoSize  = false;
            this.lblGroupDanhMuc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGroupDanhMuc.Location  = new System.Drawing.Point(6, 244);
            this.lblGroupDanhMuc.Size      = new System.Drawing.Size(198, 26);
            this.lblGroupDanhMuc.Name      = "lblGroupDanhMuc";

            this.btnChuyenBay.Text          = "  Chuyen Bay";
            this.btnChuyenBay.Location      = new System.Drawing.Point(6, 272);
            this.btnChuyenBay.Size          = new System.Drawing.Size(198, 38);
            this.btnChuyenBay.Name          = "btnChuyenBay";
            this.btnChuyenBay.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChuyenBay.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnChuyenBay.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnChuyenBay.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyenBay.FlatAppearance.BorderSize = 0;
            this.btnChuyenBay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnChuyenBay.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChuyenBay.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnChuyenBay.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnChuyenBay.UseVisualStyleBackColor = false;
            this.btnChuyenBay.Click        += new System.EventHandler(this.btnChuyenBay_Click);

            this.btnSanBay.Text          = "  San Bay";
            this.btnSanBay.Location      = new System.Drawing.Point(6, 312);
            this.btnSanBay.Size          = new System.Drawing.Size(198, 38);
            this.btnSanBay.Name          = "btnSanBay";
            this.btnSanBay.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSanBay.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnSanBay.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnSanBay.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnSanBay.FlatAppearance.BorderSize = 0;
            this.btnSanBay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnSanBay.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSanBay.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnSanBay.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnSanBay.UseVisualStyleBackColor = false;
            this.btnSanBay.Click        += new System.EventHandler(this.btnSanBay_Click);

            this.btnMayBay.Text          = "  May Bay";
            this.btnMayBay.Location      = new System.Drawing.Point(6, 352);
            this.btnMayBay.Size          = new System.Drawing.Size(198, 38);
            this.btnMayBay.Name          = "btnMayBay";
            this.btnMayBay.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMayBay.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnMayBay.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnMayBay.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnMayBay.FlatAppearance.BorderSize = 0;
            this.btnMayBay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnMayBay.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMayBay.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnMayBay.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnMayBay.UseVisualStyleBackColor = false;
            this.btnMayBay.Click        += new System.EventHandler(this.btnMayBay_Click);

            this.btnGhe.Text          = "  Ghe";
            this.btnGhe.Location      = new System.Drawing.Point(6, 392);
            this.btnGhe.Size          = new System.Drawing.Size(198, 38);
            this.btnGhe.Name          = "btnGhe";
            this.btnGhe.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGhe.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnGhe.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnGhe.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnGhe.FlatAppearance.BorderSize = 0;
            this.btnGhe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnGhe.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGhe.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnGhe.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnGhe.UseVisualStyleBackColor = false;
            this.btnGhe.Click        += new System.EventHandler(this.btnGhe_Click);

            this.btnGiaVe.Text          = "  Gia Ve";
            this.btnGiaVe.Location      = new System.Drawing.Point(6, 432);
            this.btnGiaVe.Size          = new System.Drawing.Size(198, 38);
            this.btnGiaVe.Name          = "btnGiaVe";
            this.btnGiaVe.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGiaVe.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnGiaVe.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnGiaVe.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiaVe.FlatAppearance.BorderSize = 0;
            this.btnGiaVe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnGiaVe.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGiaVe.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnGiaVe.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnGiaVe.UseVisualStyleBackColor = false;
            this.btnGiaVe.Click        += new System.EventHandler(this.btnGiaVe_Click);

            this.btnHanhKhach.Text          = "  Hanh Khach";
            this.btnHanhKhach.Location      = new System.Drawing.Point(6, 472);
            this.btnHanhKhach.Size          = new System.Drawing.Size(198, 38);
            this.btnHanhKhach.Name          = "btnHanhKhach";
            this.btnHanhKhach.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHanhKhach.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnHanhKhach.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnHanhKhach.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnHanhKhach.FlatAppearance.BorderSize = 0;
            this.btnHanhKhach.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnHanhKhach.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHanhKhach.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnHanhKhach.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnHanhKhach.UseVisualStyleBackColor = false;
            this.btnHanhKhach.Click        += new System.EventHandler(this.btnHanhKhach_Click);

            this.btnHanhLy.Text          = "  Hanh Ly";
            this.btnHanhLy.Location      = new System.Drawing.Point(6, 512);
            this.btnHanhLy.Size          = new System.Drawing.Size(198, 38);
            this.btnHanhLy.Name          = "btnHanhLy";
            this.btnHanhLy.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHanhLy.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnHanhLy.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnHanhLy.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnHanhLy.FlatAppearance.BorderSize = 0;
            this.btnHanhLy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnHanhLy.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHanhLy.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnHanhLy.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnHanhLy.UseVisualStyleBackColor = false;
            this.btnHanhLy.Click        += new System.EventHandler(this.btnHanhLy_Click);

            // ── BAO CAO ───────────────────────────────────
            this.lblGroupBaoCao.Text      = "  BAO CAO";
            this.lblGroupBaoCao.Font      = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGroupBaoCao.ForeColor = System.Drawing.Color.FromArgb(130, 180, 255);
            this.lblGroupBaoCao.AutoSize  = false;
            this.lblGroupBaoCao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGroupBaoCao.Location  = new System.Drawing.Point(6, 560);
            this.lblGroupBaoCao.Size      = new System.Drawing.Size(198, 26);
            this.lblGroupBaoCao.Name      = "lblGroupBaoCao";

            this.btnBaoCaoCrystal.Text          = "  Tong hop Crystal";
            this.btnBaoCaoCrystal.Location      = new System.Drawing.Point(6, 588);
            this.btnBaoCaoCrystal.Size          = new System.Drawing.Size(198, 38);
            this.btnBaoCaoCrystal.Name          = "btnBaoCaoCrystal";
            this.btnBaoCaoCrystal.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBaoCaoCrystal.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnBaoCaoCrystal.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnBaoCaoCrystal.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaoCaoCrystal.FlatAppearance.BorderSize = 0;
            this.btnBaoCaoCrystal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnBaoCaoCrystal.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBaoCaoCrystal.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnBaoCaoCrystal.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnBaoCaoCrystal.UseVisualStyleBackColor = false;
            this.btnBaoCaoCrystal.Click        += new System.EventHandler(this.btnBaoCaoCrystal_Click);

            this.btnDoanhThu.Text          = "  Doanh Thu";
            this.btnDoanhThu.Location      = new System.Drawing.Point(6, 628);
            this.btnDoanhThu.Size          = new System.Drawing.Size(198, 38);
            this.btnDoanhThu.Name          = "btnDoanhThu";
            this.btnDoanhThu.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDoanhThu.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnDoanhThu.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnDoanhThu.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoanhThu.FlatAppearance.BorderSize = 0;
            this.btnDoanhThu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnDoanhThu.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDoanhThu.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnDoanhThu.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnDoanhThu.UseVisualStyleBackColor = false;
            this.btnDoanhThu.Click        += new System.EventHandler(this.btnDoanhThu_Click);

            this.btnGheTrong.Text          = "  Ghe Trong";
            this.btnGheTrong.Location      = new System.Drawing.Point(6, 668);
            this.btnGheTrong.Size          = new System.Drawing.Size(198, 38);
            this.btnGheTrong.Name          = "btnGheTrong";
            this.btnGheTrong.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGheTrong.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnGheTrong.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnGheTrong.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnGheTrong.FlatAppearance.BorderSize = 0;
            this.btnGheTrong.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnGheTrong.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGheTrong.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnGheTrong.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnGheTrong.UseVisualStyleBackColor = false;
            this.btnGheTrong.Click        += new System.EventHandler(this.btnGheTrong_Click);

            this.btnKhachVip.Text          = "  Khach VIP";
            this.btnKhachVip.Location      = new System.Drawing.Point(6, 708);
            this.btnKhachVip.Size          = new System.Drawing.Size(198, 38);
            this.btnKhachVip.Name          = "btnKhachVip";
            this.btnKhachVip.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKhachVip.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnKhachVip.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnKhachVip.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnKhachVip.FlatAppearance.BorderSize = 0;
            this.btnKhachVip.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnKhachVip.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKhachVip.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnKhachVip.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnKhachVip.UseVisualStyleBackColor = false;
            this.btnKhachVip.Click        += new System.EventHandler(this.btnKhachVip_Click);

            this.btnVeBanNgay.Text          = "  Ve Ban Theo Ngay";
            this.btnVeBanNgay.Location      = new System.Drawing.Point(6, 748);
            this.btnVeBanNgay.Size          = new System.Drawing.Size(198, 38);
            this.btnVeBanNgay.Name          = "btnVeBanNgay";
            this.btnVeBanNgay.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVeBanNgay.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnVeBanNgay.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnVeBanNgay.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnVeBanNgay.FlatAppearance.BorderSize = 0;
            this.btnVeBanNgay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnVeBanNgay.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVeBanNgay.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnVeBanNgay.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnVeBanNgay.UseVisualStyleBackColor = false;
            this.btnVeBanNgay.Click        += new System.EventHandler(this.btnVeBanNgay_Click);

            // ── HE THONG ──────────────────────────────────
            this.lblGroupHeThong.Text      = "  HE THONG";
            this.lblGroupHeThong.Font      = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGroupHeThong.ForeColor = System.Drawing.Color.FromArgb(130, 180, 255);
            this.lblGroupHeThong.AutoSize  = false;
            this.lblGroupHeThong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGroupHeThong.Location  = new System.Drawing.Point(6, 796);
            this.lblGroupHeThong.Size      = new System.Drawing.Size(198, 26);
            this.lblGroupHeThong.Name      = "lblGroupHeThong";

            this.btnTimKiem.Text          = "  Tim Kiem";
            this.btnTimKiem.Location      = new System.Drawing.Point(6, 824);
            this.btnTimKiem.Size          = new System.Drawing.Size(198, 38);
            this.btnTimKiem.Name          = "btnTimKiem";
            this.btnTimKiem.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnTimKiem.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnTimKiem.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnTimKiem.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimKiem.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnTimKiem.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click        += new System.EventHandler(this.btnTimKiem_Click);

            this.btnDoiMK.Text          = "  Doi Mat Khau";
            this.btnDoiMK.Location      = new System.Drawing.Point(6, 864);
            this.btnDoiMK.Size          = new System.Drawing.Size(198, 38);
            this.btnDoiMK.Name          = "btnDoiMK";
            this.btnDoiMK.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDoiMK.ForeColor     = System.Drawing.Color.FromArgb(200, 220, 255);
            this.btnDoiMK.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnDoiMK.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoiMK.FlatAppearance.BorderSize = 0;
            this.btnDoiMK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(25, 90, 180);
            this.btnDoiMK.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDoiMK.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnDoiMK.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnDoiMK.UseVisualStyleBackColor = false;
            this.btnDoiMK.Click        += new System.EventHandler(this.btnDoiMK_Click);

            this.btnDangXuat.Text          = "  Dang Xuat";
            this.btnDangXuat.Location      = new System.Drawing.Point(6, 904);
            this.btnDangXuat.Size          = new System.Drawing.Size(198, 38);
            this.btnDangXuat.Name          = "btnDangXuat";
            this.btnDangXuat.Font          = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangXuat.ForeColor     = System.Drawing.Color.FromArgb(255, 160, 160);
            this.btnDangXuat.BackColor     = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnDangXuat.FlatStyle     = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangXuat.FlatAppearance.BorderSize = 0;
            this.btnDangXuat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(100, 30, 30);
            this.btnDangXuat.TextAlign     = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDangXuat.Padding       = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnDangXuat.Cursor        = System.Windows.Forms.Cursors.Hand;
            this.btnDangXuat.UseVisualStyleBackColor = false;
            this.btnDangXuat.Click        += new System.EventHandler(this.btnDangXuat_Click);

            // ── pnlContentHeader ──────────────────────────
            this.pnlContentHeader.BackColor = System.Drawing.Color.FromArgb(0, 40, 104);
            this.pnlContentHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlContentHeader.Height    = 48;
            this.pnlContentHeader.Name      = "pnlContentHeader";
            this.pnlContentHeader.Controls.Add(this.lblContentTitle);

            this.lblContentTitle.Text      = "";
            this.lblContentTitle.Font      = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContentTitle.ForeColor = System.Drawing.Color.White;
            this.lblContentTitle.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblContentTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblContentTitle.Padding   = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblContentTitle.Name      = "lblContentTitle";

            // ── pnlContent ────────────────────────────────
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(240, 244, 252);
            this.pnlContent.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Name      = "pnlContent";

            // ── pnlRight ──────────────────────────────────
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Controls.Add(this.pnlContent);
            this.pnlRight.Controls.Add(this.pnlContentHeader);

            // ── FrmShell ──────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.FromArgb(240, 244, 252);
            this.ClientSize          = new System.Drawing.Size(1440, 900);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize         = new System.Drawing.Size(1100, 700);
            this.Name                = "FrmShell";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "Quan ly Ban ve May bay";
            this.WindowState         = System.Windows.Forms.FormWindowState.Maximized;
            this.Load               += new System.EventHandler(this.FrmShell_Load);

            this.pnlSidebar.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlNav.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlContentHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel  pnlSidebar;
        private System.Windows.Forms.Panel  pnlLogo;
        private System.Windows.Forms.Label  lblAppName;
        private System.Windows.Forms.Label  lblAppSub;
        private System.Windows.Forms.Panel  pnlNav;
        private System.Windows.Forms.Panel  pnlRight;
        private System.Windows.Forms.Panel  pnlContentHeader;
        private System.Windows.Forms.Label  lblContentTitle;
        private System.Windows.Forms.Panel  pnlContent;
        private System.Windows.Forms.Label  lblGroupNghiepVu;
        private System.Windows.Forms.Label  lblGroupDanhMuc;
        private System.Windows.Forms.Label  lblGroupBaoCao;
        private System.Windows.Forms.Label  lblGroupHeThong;
        private System.Windows.Forms.Button btnBanVe;
        private System.Windows.Forms.Button btnVeChuyenBay;
        private System.Windows.Forms.Button btnHuyVe;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnHoaDon;
        private System.Windows.Forms.Button btnChuyenBay;
        private System.Windows.Forms.Button btnSanBay;
        private System.Windows.Forms.Button btnMayBay;
        private System.Windows.Forms.Button btnGhe;
        private System.Windows.Forms.Button btnGiaVe;
        private System.Windows.Forms.Button btnHanhKhach;
        private System.Windows.Forms.Button btnHanhLy;
        private System.Windows.Forms.Button btnBaoCaoCrystal;
        private System.Windows.Forms.Button btnDoanhThu;
        private System.Windows.Forms.Button btnGheTrong;
        private System.Windows.Forms.Button btnKhachVip;
        private System.Windows.Forms.Button btnVeBanNgay;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnDoiMK;
        private System.Windows.Forms.Button btnDangXuat;
    }
}
