using System;
using System.Data;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace QLy_BVMB
{
    public partial class FrmBaoCaoCrystal : Form
    {
        KETNOI_CSDL db = new KETNOI_CSDL();
        ReportDocument _rpt = null;

        public FrmBaoCaoCrystal()
        {
            InitializeComponent();
        }

        private void FrmBaoCaoCrystal_Load(object sender, EventArgs e)
        {
            cboLoaiBaoCao.SelectedIndex = 0;
            dtpTuNgay.Value  = DateTime.Now.AddMonths(-1);
            dtpDenNgay.Value = DateTime.Now;
        }

        private void cboLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Chi bao cao 0 (Doanh thu) va 2 (Khach VIP) can khoang ngay
            bool canNgay = (cboLoaiBaoCao.SelectedIndex == 0
                         || cboLoaiBaoCao.SelectedIndex == 2);
            lblTuNgay.Visible  = canNgay;
            dtpTuNgay.Visible  = canNgay;
            lblDenNgay.Visible = canNgay;
            dtpDenNgay.Visible = canNgay;
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            switch (cboLoaiBaoCao.SelectedIndex)
            {
                case 0: LoadDoanhThu();  break;
                case 1: LoadVeBanNgay(); break;
                case 2: LoadKhachVip();  break;
                case 3: LoadGheTrong();  break;
                default:
                    MessageBox.Show("Vui long chon loai bao cao!",
                        "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }

        private void LoadDoanhThu()
        {
            string tu  = dtpTuNgay.Value.ToString("yyyy-MM-dd");
            string den = dtpDenNgay.Value.ToString("yyyy-MM-dd 23:59:59");
            string sql = "SELECT"
                + "  TT.MaThanhToan   AS SoHoaDon,"
                + "  V.MaVe,"
                + "  H.HoTen,"
                + "  CB.MaCB          AS MaChuyenBay,"
                + "  SBD.TenSanBay    AS SanBayDi,"
                + "  SBN.TenSanBay    AS SanBayDen,"
                + "  CB.NgayGioDi,"
                + "  V.MaGhe,"
                + "  G.LoaiGhe,"
                + "  GV.Gia           AS GiaVe,"
                + "  ISNULL(HL.PhiThem,0) AS PhiHanhLy,"
                + "  TT.PhuongThuc,"
                + "  TT.TongTien,"
                + "  V.ThoiGianDat"
                + " FROM VECHUYENBAY V"
                + " INNER JOIN HANHKHACH H   ON V.MaHK      = H.MaHK"
                + " INNER JOIN CHUYENBAY CB  ON V.MaCB       = CB.MaCB"
                + " INNER JOIN MAYBAY    MB  ON CB.MaMayBay  = MB.MaMayBay"
                + " INNER JOIN SANBAY    SBD ON CB.SanBayDi  = SBD.MaSanBay"
                + " INNER JOIN SANBAY    SBN ON CB.SanBayDen = SBN.MaSanBay"
                + " INNER JOIN GHE       G   ON V.MaGhe      = G.MaGhe"
                + "                        AND CB.MaMayBay   = G.MaMayBay"
                + " INNER JOIN GIAVE     GV  ON CB.MaCB      = GV.MaCB"
                + "                        AND G.LoaiGhe     = GV.LoaiGhe"
                + " INNER JOIN THANHTOAN TT  ON V.MaVe       = TT.MaVe"
                + " LEFT  JOIN HANHLY    HL  ON V.MaVe       = HL.MaVe"
                + " WHERE V.ThoiGianDat BETWEEN '" + tu + "' AND '" + den + "'"
                + " ORDER BY V.ThoiGianDat";
            HienThiBaoCao(sql, "RptBaoCaoDoanhThu.rpt", "Bao cao doanh thu ve");
        }

        private void LoadVeBanNgay()
        {
            string sql = "SELECT"
                + "  CONVERT(DATE, V.ThoiGianDat) AS Ngay,"
                + "  COUNT(*)                      AS SoVeDaBan,"
                + "  SUM(TT.TongTien)              AS DoanhThu"
                + " FROM VECHUYENBAY V"
                + " INNER JOIN THANHTOAN TT ON V.MaVe = TT.MaVe"
                + " GROUP BY CONVERT(DATE, V.ThoiGianDat)"
                + " ORDER BY Ngay DESC";
            HienThiBaoCao(sql, "RptBCVeBanNgay.rpt", "Bao cao ve ban theo ngay");
        }

        private void LoadKhachVip()
        {
            string tu  = dtpTuNgay.Value.ToString("yyyy-MM-dd");
            string den = dtpDenNgay.Value.ToString("yyyy-MM-dd 23:59:59");
            string sql = "SELECT"
                + "  H.MaHK,"
                + "  H.HoTen,"
                + "  H.Email,"
                + "  H.SDT,"
                + "  COUNT(V.MaVe)      AS SoVe,"
                + "  SUM(TT.TongTien)   AS TongChiTieu,"
                + "  MAX(V.ThoiGianDat) AS LanDatCuoi"
                + " FROM HANHKHACH H"
                + " INNER JOIN VECHUYENBAY V ON H.MaHK  = V.MaHK"
                + " INNER JOIN THANHTOAN TT  ON V.MaVe   = TT.MaVe"
                + " WHERE V.ThoiGianDat BETWEEN '" + tu + "' AND '" + den + "'"
                + " GROUP BY H.MaHK, H.HoTen, H.Email, H.SDT"
                + " HAVING COUNT(V.MaVe) >= 2"
                + " ORDER BY TongChiTieu DESC";
            HienThiBaoCao(sql, "RptBaoCaoKhachVip.rpt", "Bao cao khach VIP");
        }

        private void LoadGheTrong()
        {
            string sql = "SELECT"
                + "  CB.MaCB,"
                + "  MB.HangHangKhong,"
                + "  SBD.TenSanBay      AS SanBayDi,"
                + "  SBN.TenSanBay      AS SanBayDen,"
                + "  CB.NgayGioDi,"
                + "  G.MaGhe,"
                + "  G.LoaiGhe,"
                + "  ISNULL(GV.Gia,0)   AS GiaVe,"
                + "  CB.TrangThai"
                + " FROM GHE G"
                + " INNER JOIN MAYBAY    MB  ON G.MaMayBay   = MB.MaMayBay"
                + " INNER JOIN CHUYENBAY CB  ON CB.MaMayBay  = MB.MaMayBay"
                + " INNER JOIN SANBAY    SBD ON CB.SanBayDi  = SBD.MaSanBay"
                + " INNER JOIN SANBAY    SBN ON CB.SanBayDen = SBN.MaSanBay"
                + " LEFT  JOIN GIAVE     GV  ON CB.MaCB      = GV.MaCB"
                + "                        AND G.LoaiGhe     = GV.LoaiGhe"
                + " WHERE CB.TrangThai = N'Dang mo ban'"
                + " AND NOT EXISTS ("
                + "   SELECT 1 FROM VECHUYENBAY V"
                + "   WHERE V.MaCB = CB.MaCB AND V.MaGhe = G.MaGhe)"
                + " ORDER BY CB.NgayGioDi, G.MaGhe";
            HienThiBaoCao(sql, "RptBaoCaoGheTrong.rpt", "Bao cao ghe trong");
        }

        private void HienThiBaoCao(string sql, string rptFile, string tieuDe)
        {
            try
            {
                lblStatus.Text      = "Dang tai du lieu...";
                lblStatus.ForeColor = System.Drawing.Color.FromArgb(230, 119, 0);
                Application.DoEvents();

                DataTable dt = db.LayBang(sql);
                if (dt.Rows.Count == 0)
                {
                    lblStatus.Text      = "Khong co du lieu.";
                    lblStatus.ForeColor = System.Drawing.Color.FromArgb(230, 119, 0);
                    MessageBox.Show("Khong co du lieu cho bao cao nay!",
                        "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                lblSoLieu.Text = "Tong: " + dt.Rows.Count + " ban ghi";
                TinhTongTien(dt);

                string path = System.IO.Path.Combine(
                    Application.StartupPath, "Reports", rptFile);

                if (!System.IO.File.Exists(path))
                {
                    MessageBox.Show("Khong tim thay file bao cao:\n" + path
                        + "\n\nVui long tao file .rpt trong Crystal Report Designer"
                        + "\nva dat vao thu muc Reports.",
                        "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblStatus.Text      = "Thieu file: " + rptFile;
                    lblStatus.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
                    return;
                }

                if (_rpt != null) { _rpt.Close(); _rpt.Dispose(); }
                _rpt = new ReportDocument();
                _rpt.Load(path);
                _rpt.SetDataSource(dt);

                crystalReportViewer1.ReportSource = _rpt;
                crystalReportViewer1.Refresh();

                lblStatus.Text      = tieuDe + " - " + dt.Rows.Count + " ban ghi";
                lblStatus.ForeColor = System.Drawing.Color.FromArgb(27, 152, 75);
            }
            catch (Exception ex)
            {
                lblStatus.Text      = "Loi: " + ex.Message;
                lblStatus.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
                MessageBox.Show("Loi tai bao cao:\n" + ex.Message,
                    "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TinhTongTien(DataTable dt)
        {
            string[] cols = { "TongTien", "DoanhThu", "TongChiTieu" };
            foreach (string col in cols)
            {
                if (!dt.Columns.Contains(col)) continue;
                decimal tong = 0;
                foreach (DataRow row in dt.Rows)
                    if (row[col] != DBNull.Value)
                        tong += Convert.ToDecimal(row[col]);
                lblTongTien.Text      = "Tong tien: " + string.Format("{0:N0}", tong) + " d";
                lblTongTien.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
                return;
            }
            lblTongTien.Text = "";
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (_rpt == null)
            { MessageBox.Show("Vui long xem bao cao truoc!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            _rpt.PrintToPrinter(1, false, 0, 0);
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            XuatFile(ExportFormatType.PortableDocFormat, "PDF (*.pdf)|*.pdf", ".pdf");
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            XuatFile(ExportFormatType.Excel, "Excel (*.xls)|*.xls", ".xls");
        }

        private void XuatFile(ExportFormatType fmt, string filter, string ext)
        {
            if (_rpt == null)
            { MessageBox.Show("Vui long xem bao cao truoc!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter   = filter;
            dlg.FileName = "BaoCao_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ext;
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                ExportOptions eo = new ExportOptions();
                eo.ExportFormatType      = fmt;
                eo.ExportDestinationType = ExportDestinationType.DiskFile;
                DiskFileDestinationOptions dfo = new DiskFileDestinationOptions();
                dfo.DiskFileName         = dlg.FileName;
                eo.ExportDestinationOptions = dfo;
                _rpt.Export(eo);
                MessageBox.Show("Xuat file thanh cong!\n" + dlg.FileName,
                    "Thanh cong", MessageBoxButtons.OK, MessageBoxIcon.Information);
                System.Diagnostics.Process.Start(dlg.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi xuat file:\n" + ex.Message,
                    "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            if (_rpt != null) { _rpt.Close(); _rpt.Dispose(); }
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_rpt != null) { _rpt.Close(); _rpt.Dispose(); }
            base.OnFormClosing(e);
        }
    }
}
