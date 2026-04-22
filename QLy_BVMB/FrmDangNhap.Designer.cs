namespace QLy_BVMB
{
    partial class FrmDangNhap
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblAirline = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTitleLine = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtDANGNHAP = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtMATKHAU = new System.Windows.Forms.TextBox();
            this.btnDANGNHAP = new System.Windows.Forms.Button();
            this.btnEXIT = new System.Windows.Forms.Button();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlLeft.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();

            // pnlLeft - Blue gradient panel
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Size = new System.Drawing.Size(480, 600);
            this.pnlLeft.Controls.Add(this.lblAirline);
            this.pnlLeft.Controls.Add(this.lblWelcome);
            this.pnlLeft.Controls.Add(this.lblSubtitle);

            // lblAirline - big airplane icon text
            this.lblAirline.AutoSize = true;
            this.lblAirline.Font = new System.Drawing.Font("Segoe UI", 56F);
            this.lblAirline.ForeColor = System.Drawing.Color.FromArgb(100, 255, 255, 255);
            this.lblAirline.Location = new System.Drawing.Point(160, 120);
            this.lblAirline.Name = "lblAirline";
            this.lblAirline.Text = "✈";

            // lblWelcome
            this.lblWelcome.AutoSize = false;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(40, 260);
            this.lblWelcome.Size = new System.Drawing.Size(400, 60);
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Text = "QUẢN LÝ BÁN VÉ";

            // lblSubtitle
            this.lblSubtitle.AutoSize = false;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(180, 255, 255, 255);
            this.lblSubtitle.Location = new System.Drawing.Point(40, 320);
            this.lblSubtitle.Size = new System.Drawing.Size(400, 40);
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "MÁY BAY";

            // pnlRight - white panel
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(240, 244, 255);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Controls.Add(this.pnlCard);

            // pnlCard - login card
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Location = new System.Drawing.Point(60, 80);
            this.pnlCard.Size = new System.Drawing.Size(420, 440);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblTitleLine);
            this.pnlCard.Controls.Add(this.lblUser);
            this.pnlCard.Controls.Add(this.txtDANGNHAP);
            this.pnlCard.Controls.Add(this.lblPass);
            this.pnlCard.Controls.Add(this.txtMATKHAU);
            this.pnlCard.Controls.Add(this.btnDANGNHAP);
            this.pnlCard.Controls.Add(this.btnEXIT);
            this.pnlCard.Controls.Add(this.lblFooter);

            // lblTitle
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblTitle.Location = new System.Drawing.Point(30, 30);
            this.lblTitle.Size = new System.Drawing.Size(360, 50);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "ĐĂNG NHẬP";

            // lblTitleLine - decorative line
            this.lblTitleLine.AutoSize = false;
            this.lblTitleLine.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblTitleLine.Location = new System.Drawing.Point(155, 82);
            this.lblTitleLine.Size = new System.Drawing.Size(110, 3);
            this.lblTitleLine.Name = "lblTitleLine";
            this.lblTitleLine.Text = "";

            // lblUser
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.lblUser.Location = new System.Drawing.Point(30, 110);
            this.lblUser.Name = "lblUser";
            this.lblUser.Text = "Tên đăng nhập";

            // txtDANGNHAP
            this.txtDANGNHAP.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDANGNHAP.Location = new System.Drawing.Point(30, 135);
            this.txtDANGNHAP.Name = "txtDANGNHAP";
            this.txtDANGNHAP.Size = new System.Drawing.Size(360, 36);
            this.txtDANGNHAP.TabIndex = 0;
            this.txtDANGNHAP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDANGNHAP.BackColor = System.Drawing.Color.FromArgb(248, 249, 255);

            // lblPass
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPass.ForeColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.lblPass.Location = new System.Drawing.Point(30, 195);
            this.lblPass.Name = "lblPass";
            this.lblPass.Text = "Mật khẩu";

            // txtMATKHAU
            this.txtMATKHAU.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMATKHAU.Location = new System.Drawing.Point(30, 220);
            this.txtMATKHAU.Name = "txtMATKHAU";
            this.txtMATKHAU.PasswordChar = '●';
            this.txtMATKHAU.Size = new System.Drawing.Size(360, 36);
            this.txtMATKHAU.TabIndex = 1;
            this.txtMATKHAU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMATKHAU.BackColor = System.Drawing.Color.FromArgb(248, 249, 255);

            // btnDANGNHAP
            this.btnDANGNHAP.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnDANGNHAP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDANGNHAP.FlatAppearance.BorderSize = 0;
            this.btnDANGNHAP.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDANGNHAP.ForeColor = System.Drawing.Color.White;
            this.btnDANGNHAP.Location = new System.Drawing.Point(30, 295);
            this.btnDANGNHAP.Name = "btnDANGNHAP";
            this.btnDANGNHAP.Size = new System.Drawing.Size(360, 48);
            this.btnDANGNHAP.TabIndex = 2;
            this.btnDANGNHAP.Text = "✈  ĐĂNG NHẬP";
            this.btnDANGNHAP.UseVisualStyleBackColor = false;
            this.btnDANGNHAP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDANGNHAP.Click += new System.EventHandler(this.btnDANGNHAP_Click);

            // btnEXIT
            this.btnEXIT.BackColor = System.Drawing.Color.White;
            this.btnEXIT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEXIT.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 200, 220);
            this.btnEXIT.FlatAppearance.BorderSize = 1;
            this.btnEXIT.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnEXIT.ForeColor = System.Drawing.Color.FromArgb(100, 100, 120);
            this.btnEXIT.Location = new System.Drawing.Point(30, 360);
            this.btnEXIT.Name = "btnEXIT";
            this.btnEXIT.Size = new System.Drawing.Size(360, 42);
            this.btnEXIT.TabIndex = 3;
            this.btnEXIT.Text = "THOÁT";
            this.btnEXIT.UseVisualStyleBackColor = false;
            this.btnEXIT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEXIT.Click += new System.EventHandler(this.btnEXIT_Click);

            // lblFooter
            this.lblFooter.AutoSize = false;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(150, 150, 170);
            this.lblFooter.Location = new System.Drawing.Point(30, 415);
            this.lblFooter.Size = new System.Drawing.Size(360, 20);
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Text = "© 2026 Hệ thống Quản lý Bán vé Máy bay";

            // FrmDangNhap
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 600);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Bán vé Máy bay - Đăng nhập";
            this.Load += new System.EventHandler(this.FrmDangNhap_Load);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblAirline;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTitleLine;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.TextBox txtDANGNHAP;
        private System.Windows.Forms.TextBox txtMATKHAU;
        private System.Windows.Forms.Button btnDANGNHAP;
        private System.Windows.Forms.Button btnEXIT;
        // Keep old names for compatibility with .cs logic
        private System.Windows.Forms.Label label3 { get { return lblPass; } }
        private System.Windows.Forms.Label label2 { get { return lblUser; } }
        private System.Windows.Forms.Label label1 { get { return lblTitle; } }
    }
}
