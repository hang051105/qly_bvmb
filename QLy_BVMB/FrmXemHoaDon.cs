using System;
using System.Data;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace QLy_BVMB
{
    public partial class FrmXemHoaDon : Form
    {
        KETNOI_CSDL db = new KETNOI_CSDL();
        ReportDocument _rpt = null;
        string _maVeKhoiDong = null;

        public FrmXemHoaDon(string maVe = null)
        {
            InitializeComponent();
            _maVeKhoiDong = maVe;
        }

        private void FrmXemHoaDon_Load(object sender, EventArgs e)
        {
            LoadDanhSachVe();
            if (!string.IsNullOrEmpty(_maVeKhoiDong))
            {
                cboMaVe.SelectedValue = _maVeKhoiDong;
                XemHoaDon(_maVeKhoiDong);
            }
        }

        private void LoadDanhSachVe()
        {
            string sql = @"SELECT V.MaVe,
                                  V.MaVe + ' - ' + H.HoTen AS HienThi
                           FROM   VECHUYENBAY V
                           INNER JOIN HANHKHACH H ON V.MaHK = H.MaHK
                           ORDER  BY V.MaVe";
            DataTable dt = db.LayBang(sql);
            cboMaVe.DisplayMember = "HienThi";
            cboMaVe.ValueMember   = "MaVe";
            cboMaVe.DataSource    = dt;
            cboMaVe.SelectedIndex = -1;
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            if (cboMaVe.SelectedValue == null)
            {
                MessageBox.Show("Vui long chon ma ve!", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            XemHoaDon(cboMaVe.SelectedValue.ToString());
        }

        private void XemHoaDon(string maVe)
        {
            try
            {
                string sql = "SELECT"
                    + "  TT.MaThanhToan  AS SoHoaDon,"
                    + "  V.MaVe,"
                    + "  H.HoTen,"
                    + "  H.SDT,"
                    + "  H.Email,"
                    + "  H.CCCD,"
                    + "  CB.MaCB,"
                    + "  MB.HangHangKhong,"
                    + "  SBD.TenSanBay   AS SanBayDi,"
                    + "  SBD.ThanhPho    AS ThanhPhoDi,"
                    + "  SBN.TenSanBay   AS SanBayDen,"
                    + "  SBN.ThanhPho    AS ThanhPhoDen,"
                    + "  CB.NgayGioDi,"
                    + "  CB.NgayGioDen,"
                    + "  V.MaGhe,"
                    + "  G.LoaiGhe,"
                    + "  GV.Gia          AS GiaVe,"
                    + "  ISNULL(HL.KhoiLuongKg,0) AS HanhLyKg,"
                    + "  ISNULL(HL.PhiThem,0)     AS PhiHanhLy,"
                    + "  TT.PhuongThuc,"
                    + "  TT.TongTien,"
                    + "  V.ThoiGianDat,"
                    + "  GETDATE()       AS NgayIn"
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
                    + " WHERE V.MaVe = '" + maVe + "'";

                DataTable dt = db.LayBang(sql);
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Khong tim thay hoa don cho ve: " + maVe,
                        "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string rptPath = System.IO.Path.Combine(
                    Application.StartupPath, "Reports", "RptHoaDon.rpt");

                if (!System.IO.File.Exists(rptPath))
                {
                    MessageBox.Show("Khong tim thay file bao cao:\n" + rptPath
                        + "\n\nVui long tao file RptHoaDon.rpt trong Crystal Report Designer"
                        + " va dat vao thu muc Reports.",
                        "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (_rpt != null) { _rpt.Close(); _rpt.Dispose(); }
                _rpt = new ReportDocument();
                _rpt.Load(rptPath);
                _rpt.SetDataSource(dt);

                crystalReportViewer1.ReportSource = _rpt;
                crystalReportViewer1.Refresh();

                lblStatus.Text      = "Hoa don ve: " + maVe;
                lblStatus.ForeColor = System.Drawing.Color.FromArgb(27, 152, 75);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi tai hoa don:\n" + ex.Message,
                    "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (_rpt == null)
            {
                MessageBox.Show("Vui long xem hoa don truoc!",
                    "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _rpt.PrintToPrinter(1, false, 0, 0);
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            if (_rpt == null)
            {
                MessageBox.Show("Vui long xem hoa don truoc!",
                    "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter   = "PDF (*.pdf)|*.pdf";
            dlg.FileName = "HoaDon_" + DateTime.Now.ToString("yyyyMMdd");
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try
            {
                ExportOptions eo = new ExportOptions();
                eo.ExportFormatType      = ExportFormatType.PortableDocFormat;
                eo.ExportDestinationType = ExportDestinationType.DiskFile;
                DiskFileDestinationOptions dfo = new DiskFileDestinationOptions();
                dfo.DiskFileName         = dlg.FileName;
                eo.ExportDestinationOptions = dfo;
                _rpt.Export(eo);
                MessageBox.Show("Xuat PDF thanh cong!\n" + dlg.FileName,
                    "Thanh cong", MessageBoxButtons.OK, MessageBoxIcon.Information);
                System.Diagnostics.Process.Start(dlg.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi xuat PDF:\n" + ex.Message,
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
