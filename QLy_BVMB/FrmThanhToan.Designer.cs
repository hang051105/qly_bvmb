namespace QLy_BVMB
{
    partial class FrmThanhToan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cboMAVE = new System.Windows.Forms.ComboBox();
            this.Data_ThanhToan = new System.Windows.Forms.DataGridView();
            this.lblTIEUDE = new System.Windows.Forms.Label();
            this.lblGIAVE = new System.Windows.Forms.Label();
            this.lblMACHUYENBAY = new System.Windows.Forms.Label();
            this.lblLOAIGHE = new System.Windows.Forms.Label();
            this.txtPT = new System.Windows.Forms.TextBox();
            this.btnTHOAT = new System.Windows.Forms.Button();
            this.btnXOA = new System.Windows.Forms.Button();
            this.btnSUA = new System.Windows.Forms.Button();
            this.btnLUU = new System.Windows.Forms.Button();
            this.btnTAOMOI = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTT = new System.Windows.Forms.TextBox();
            this.txtMATT = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.Data_ThanhToan)).BeginInit();
            this.SuspendLayout();
            // 
            // cboMAVE
            // 
            this.cboMAVE.FormattingEnabled = true;
            this.cboMAVE.Location = new System.Drawing.Point(243, 202);
            this.cboMAVE.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboMAVE.Name = "cboMAVE";
            this.cboMAVE.Size = new System.Drawing.Size(231, 28);
            this.cboMAVE.TabIndex = 79;
            // 
            // Data_ThanhToan
            // 
            this.Data_ThanhToan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Data_ThanhToan.Location = new System.Drawing.Point(41, 395);
            this.Data_ThanhToan.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Data_ThanhToan.Name = "Data_ThanhToan";
            this.Data_ThanhToan.RowHeadersWidth = 51;
            this.Data_ThanhToan.RowTemplate.Height = 24;
            this.Data_ThanhToan.Size = new System.Drawing.Size(793, 236);
            this.Data_ThanhToan.EnableHeadersVisualStyles = false;
            this.Data_ThanhToan.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.Data_ThanhToan.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.Data_ThanhToan.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Data_ThanhToan.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 245, 255);
            this.Data_ThanhToan.BackgroundColor = System.Drawing.Color.White;
            this.Data_ThanhToan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Data_ThanhToan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Data_ThanhToan.TabIndex = 78;
            // 
            // lblTIEUDE
            // 
            this.lblTIEUDE.AutoSize = true;
            this.lblTIEUDE.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTIEUDE.Location = new System.Drawing.Point(252, 38);
            this.lblTIEUDE.Name = "lblTIEUDE";
            this.lblTIEUDE.Size = new System.Drawing.Size(685, 59);
            this.lblTIEUDE.TabIndex = 77;
            this.lblTIEUDE.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblTIEUDE.Text = "THÔNG TIN THANH TOÁN";
            // 
            // lblGIAVE
            // 
            this.lblGIAVE.AutoSize = true;
            this.lblGIAVE.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGIAVE.Location = new System.Drawing.Point(14, 252);
            this.lblGIAVE.Name = "lblGIAVE";
            this.lblGIAVE.Size = new System.Drawing.Size(193, 26);
            this.lblGIAVE.TabIndex = 74;
            this.lblGIAVE.Text = "PHƯƠNG THỨC:";
            // 
            // lblMACHUYENBAY
            // 
            this.lblMACHUYENBAY.AutoSize = true;
            this.lblMACHUYENBAY.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMACHUYENBAY.Location = new System.Drawing.Point(14, 146);
            this.lblMACHUYENBAY.Name = "lblMACHUYENBAY";
            this.lblMACHUYENBAY.Size = new System.Drawing.Size(212, 26);
            this.lblMACHUYENBAY.TabIndex = 75;
            this.lblMACHUYENBAY.Text = "MÃ THANH TOÁN:";
            // 
            // lblLOAIGHE
            // 
            this.lblLOAIGHE.AutoSize = true;
            this.lblLOAIGHE.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOAIGHE.Location = new System.Drawing.Point(14, 205);
            this.lblLOAIGHE.Name = "lblLOAIGHE";
            this.lblLOAIGHE.Size = new System.Drawing.Size(93, 26);
            this.lblLOAIGHE.TabIndex = 76;
            this.lblLOAIGHE.Text = "MÃ VÉ:";
            // 
            // txtPT
            // 
            this.txtPT.Location = new System.Drawing.Point(243, 255);
            this.txtPT.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPT.Name = "txtPT";
            this.txtPT.Size = new System.Drawing.Size(235, 26);
            this.txtPT.TabIndex = 73;
            // 
            // btnTHOAT
            // 
            this.btnTHOAT.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTHOAT.Location = new System.Drawing.Point(866, 395);
            this.btnTHOAT.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnTHOAT.Name = "btnTHOAT";
            this.btnTHOAT.Size = new System.Drawing.Size(216, 42);
            this.btnTHOAT.TabIndex = 72;
            this.btnTHOAT.BackColor = System.Drawing.Color.FromArgb(96, 96, 120);
            this.btnTHOAT.ForeColor = System.Drawing.Color.White;
            this.btnTHOAT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTHOAT.FlatAppearance.BorderSize = 0;
            this.btnTHOAT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTHOAT.Text = "THOÁT";
            this.btnTHOAT.UseVisualStyleBackColor = true;
            this.btnTHOAT.Click += new System.EventHandler(this.btnTHOAT_Click);
            // 
            // btnXOA
            // 
            this.btnXOA.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXOA.Location = new System.Drawing.Point(866, 324);
            this.btnXOA.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnXOA.Name = "btnXOA";
            this.btnXOA.Size = new System.Drawing.Size(216, 50);
            this.btnXOA.TabIndex = 71;
            this.btnXOA.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnXOA.ForeColor = System.Drawing.Color.White;
            this.btnXOA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXOA.FlatAppearance.BorderSize = 0;
            this.btnXOA.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXOA.Text = "XÓA DỮ LIỆU";
            this.btnXOA.UseVisualStyleBackColor = true;
            this.btnXOA.Click += new System.EventHandler(this.btnXOA_Click);
            // 
            // btnSUA
            // 
            this.btnSUA.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSUA.Location = new System.Drawing.Point(866, 251);
            this.btnSUA.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSUA.Name = "btnSUA";
            this.btnSUA.Size = new System.Drawing.Size(216, 51);
            this.btnSUA.TabIndex = 70;
            this.btnSUA.BackColor = System.Drawing.Color.FromArgb(230, 119, 0);
            this.btnSUA.ForeColor = System.Drawing.Color.White;
            this.btnSUA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSUA.FlatAppearance.BorderSize = 0;
            this.btnSUA.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSUA.Text = "SỬA DỮ LIỆU";
            this.btnSUA.UseVisualStyleBackColor = true;
            this.btnSUA.Click += new System.EventHandler(this.btnSUA_Click);
            // 
            // btnLUU
            // 
            this.btnLUU.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLUU.Location = new System.Drawing.Point(866, 195);
            this.btnLUU.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnLUU.Name = "btnLUU";
            this.btnLUU.Size = new System.Drawing.Size(216, 49);
            this.btnLUU.TabIndex = 69;
            this.btnLUU.BackColor = System.Drawing.Color.FromArgb(27, 152, 75);
            this.btnLUU.ForeColor = System.Drawing.Color.White;
            this.btnLUU.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLUU.FlatAppearance.BorderSize = 0;
            this.btnLUU.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLUU.Text = "LƯU DỮ LIỆU";
            this.btnLUU.UseVisualStyleBackColor = true;
            this.btnLUU.Click += new System.EventHandler(this.btnLUU_Click);
            // 
            // btnTAOMOI
            // 
            this.btnTAOMOI.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTAOMOI.Location = new System.Drawing.Point(866, 120);
            this.btnTAOMOI.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnTAOMOI.Name = "btnTAOMOI";
            this.btnTAOMOI.Size = new System.Drawing.Size(216, 54);
            this.btnTAOMOI.TabIndex = 68;
            this.btnTAOMOI.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnTAOMOI.ForeColor = System.Drawing.Color.White;
            this.btnTAOMOI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTAOMOI.FlatAppearance.BorderSize = 0;
            this.btnTAOMOI.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTAOMOI.Text = "TẠO MỚI";
            this.btnTAOMOI.UseVisualStyleBackColor = true;
            this.btnTAOMOI.Click += new System.EventHandler(this.btnTAOMOI_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(14, 297);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 26);
            this.label1.TabIndex = 82;
            this.label1.Text = "TỔNG TIỀN:";
            // 
            // txtTT
            // 
            this.txtTT.Location = new System.Drawing.Point(243, 300);
            this.txtTT.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTT.Name = "txtTT";
            this.txtTT.Size = new System.Drawing.Size(235, 26);
            this.txtTT.TabIndex = 81;
            // 
            // txtMATT
            // 
            this.txtMATT.Location = new System.Drawing.Point(243, 146);
            this.txtMATT.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtMATT.Name = "txtMATT";
            this.txtMATT.Size = new System.Drawing.Size(235, 26);
            this.txtMATT.TabIndex = 83;
            // 
            // FrmThanhToan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1205, 675);
            this.Controls.Add(this.txtMATT);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTT);
            this.Controls.Add(this.cboMAVE);
            this.Controls.Add(this.Data_ThanhToan);
            this.Controls.Add(this.lblTIEUDE);
            this.Controls.Add(this.lblGIAVE);
            this.Controls.Add(this.lblMACHUYENBAY);
            this.Controls.Add(this.lblLOAIGHE);
            this.Controls.Add(this.txtPT);
            this.Controls.Add(this.btnTHOAT);
            this.Controls.Add(this.btnXOA);
            this.Controls.Add(this.btnSUA);
            this.Controls.Add(this.btnLUU);
            this.Controls.Add(this.btnTAOMOI);
            this.Name = "FrmThanhToan";
            this.Text = "Thanh Toán";
            this.Load += new System.EventHandler(this.FrmThanhToan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Data_ThanhToan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cboMAVE;
        private System.Windows.Forms.DataGridView Data_ThanhToan;
        private System.Windows.Forms.Label lblTIEUDE;
        private System.Windows.Forms.Label lblGIAVE;
        private System.Windows.Forms.Label lblMACHUYENBAY;
        private System.Windows.Forms.Label lblLOAIGHE;
        private System.Windows.Forms.TextBox txtPT;
        private System.Windows.Forms.Button btnTHOAT;
        private System.Windows.Forms.Button btnXOA;
        private System.Windows.Forms.Button btnSUA;
        private System.Windows.Forms.Button btnLUU;
        private System.Windows.Forms.Button btnTAOMOI;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTT;
        private System.Windows.Forms.TextBox txtMATT;
    }
}