using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QLy_BVMB
{
    public partial class FrmDangNhap : Form
    {
        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void btnEXIT_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        KETNOI_CSDL kn = new KETNOI_CSDL();

        private void btnDANGNHAP_Click(object sender, EventArgs e)
        {
            kn.KetNoi_Dulieu();
            string a = txtDANGNHAP.Text;
            string b = txtMATKHAU.Text;

            string Sql1 = "SELECT * FROM USERS WHERE TENDN ='" + a + "' AND MATKHAU = '" + b + "'";
            SqlCommand cmd = new SqlCommand(Sql1, kn.cnn);
            SqlDataReader DocDL = cmd.ExecuteReader();

            if (DocDL.Read() == true)
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FrmShell frmShell = new FrmShell();
                frmShell.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Lỗi đăng nhập",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMATKHAU.Clear();
                txtMATKHAU.Focus();
            }
        }

        private void FrmDangNhap_Load(object sender, EventArgs e)
        {
            // Add shadow effect to card panel
            pnlCard.Paint += (s, pe) =>
            {
                ControlPaint.DrawBorder(pe.Graphics, pnlCard.ClientRectangle,
                    Color.FromArgb(210, 220, 240), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(210, 220, 240), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(210, 220, 240), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(210, 220, 240), 1, ButtonBorderStyle.Solid);
            };

            // Hover effects for buttons
            btnDANGNHAP.MouseEnter += (s, ev) => btnDANGNHAP.BackColor = UITheme.PrimaryLight;
            btnDANGNHAP.MouseLeave += (s, ev) => btnDANGNHAP.BackColor = UITheme.Primary;

            txtDANGNHAP.Focus();
        }
    }
}
