namespace QuanLyThuVien
{
    partial class frmQuyDinh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpQuyDinh = new System.Windows.Forms.GroupBox();
            this.lblSoSachToiDa = new System.Windows.Forms.Label();
            this.nudSoSachToiDa = new System.Windows.Forms.NumericUpDown();
            this.lblSoNgayToiDa = new System.Windows.Forms.Label();
            this.nudSoNgayToiDa = new System.Windows.Forms.NumericUpDown();
            this.lblMucPhat = new System.Windows.Forms.Label();
            this.txtMucPhat = new System.Windows.Forms.TextBox();
            this.lblTyLeDen = new System.Windows.Forms.Label();
            this.txtTyLeDen = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpQuyDinh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoSachToiDa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoNgayToiDa)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(484, 46);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUY ĐỊNH HOẠT ĐỘNG THƯ VIỆN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpQuyDinh
            // 
            this.grpQuyDinh.Controls.Add(this.lblSoSachToiDa);
            this.grpQuyDinh.Controls.Add(this.nudSoSachToiDa);
            this.grpQuyDinh.Controls.Add(this.lblSoNgayToiDa);
            this.grpQuyDinh.Controls.Add(this.nudSoNgayToiDa);
            this.grpQuyDinh.Controls.Add(this.lblMucPhat);
            this.grpQuyDinh.Controls.Add(this.txtMucPhat);
            this.grpQuyDinh.Controls.Add(this.lblTyLeDen);
            this.grpQuyDinh.Controls.Add(this.txtTyLeDen);
            this.grpQuyDinh.Location = new System.Drawing.Point(16, 54);
            this.grpQuyDinh.Name = "grpQuyDinh";
            this.grpQuyDinh.Size = new System.Drawing.Size(452, 168);
            this.grpQuyDinh.TabIndex = 1;
            this.grpQuyDinh.TabStop = false;
            this.grpQuyDinh.Text = "Tham số quy định (bảng QUYDINH)";
            // 
            // lblSoSachToiDa
            // 
            this.lblSoSachToiDa.AutoSize = true;
            this.lblSoSachToiDa.Location = new System.Drawing.Point(20, 32);
            this.lblSoSachToiDa.Name = "lblSoSachToiDa";
            this.lblSoSachToiDa.Size = new System.Drawing.Size(172, 13);
            this.lblSoSachToiDa.TabIndex = 0;
            this.lblSoSachToiDa.Text = "Số sách mượn tối đa cùng lúc (cuốn):";
            // 
            // nudSoSachToiDa
            // 
            this.nudSoSachToiDa.Location = new System.Drawing.Point(245, 29);
            this.nudSoSachToiDa.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.nudSoSachToiDa.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoSachToiDa.Name = "nudSoSachToiDa";
            this.nudSoSachToiDa.Size = new System.Drawing.Size(180, 20);
            this.nudSoSachToiDa.TabIndex = 1;
            this.nudSoSachToiDa.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblSoNgayToiDa
            // 
            this.lblSoNgayToiDa.AutoSize = true;
            this.lblSoNgayToiDa.Location = new System.Drawing.Point(20, 66);
            this.lblSoNgayToiDa.Name = "lblSoNgayToiDa";
            this.lblSoNgayToiDa.Size = new System.Drawing.Size(145, 13);
            this.lblSoNgayToiDa.TabIndex = 2;
            this.lblSoNgayToiDa.Text = "Thời hạn mượn tối đa (ngày):";
            // 
            // nudSoNgayToiDa
            // 
            this.nudSoNgayToiDa.Location = new System.Drawing.Point(245, 63);
            this.nudSoNgayToiDa.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.nudSoNgayToiDa.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoNgayToiDa.Name = "nudSoNgayToiDa";
            this.nudSoNgayToiDa.Size = new System.Drawing.Size(180, 20);
            this.nudSoNgayToiDa.TabIndex = 3;
            this.nudSoNgayToiDa.Value = new decimal(new int[] { 14, 0, 0, 0 });
            // 
            // lblMucPhat
            // 
            this.lblMucPhat.AutoSize = true;
            this.lblMucPhat.Location = new System.Drawing.Point(20, 100);
            this.lblMucPhat.Name = "lblMucPhat";
            this.lblMucPhat.Size = new System.Drawing.Size(156, 13);
            this.lblMucPhat.TabIndex = 4;
            this.lblMucPhat.Text = "Mức phạt quá hạn mỗi ngày (đ):";
            // 
            // txtMucPhat
            // 
            this.txtMucPhat.Location = new System.Drawing.Point(245, 97);
            this.txtMucPhat.Name = "txtMucPhat";
            this.txtMucPhat.Size = new System.Drawing.Size(180, 20);
            this.txtMucPhat.TabIndex = 5;
            // 
            // lblTyLeDen
            // 
            this.lblTyLeDen.AutoSize = true;
            this.lblTyLeDen.Location = new System.Drawing.Point(20, 134);
            this.lblTyLeDen.Name = "lblTyLeDen";
            this.lblTyLeDen.Size = new System.Drawing.Size(210, 13);
            this.lblTyLeDen.TabIndex = 6;
            this.lblTyLeDen.Text = "Tỷ lệ bồi thường mất sách (VD: 1.00 = 100%):";
            // 
            // txtTyLeDen
            // 
            this.txtTyLeDen.Location = new System.Drawing.Point(245, 131);
            this.txtTyLeDen.Name = "txtTyLeDen";
            this.txtTyLeDen.Size = new System.Drawing.Size(180, 20);
            this.txtTyLeDen.TabIndex = 7;
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(248, 234);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(110, 30);
            this.btnLuu.TabIndex = 2;
            this.btnLuu.Text = "Lưu quy định";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(368, 234);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(100, 30);
            this.btnThoat.TabIndex = 3;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // frmQuyDinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 280);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.grpQuyDinh);
            this.Controls.Add(this.lblTieuDe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmQuyDinh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quy định hoạt động thư viện";
            this.Load += new System.EventHandler(this.frmQuyDinh_Load);
            this.grpQuyDinh.ResumeLayout(false);
            this.grpQuyDinh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoSachToiDa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoNgayToiDa)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpQuyDinh;
        private System.Windows.Forms.Label lblSoSachToiDa;
        private System.Windows.Forms.NumericUpDown nudSoSachToiDa;
        private System.Windows.Forms.Label lblSoNgayToiDa;
        private System.Windows.Forms.NumericUpDown nudSoNgayToiDa;
        private System.Windows.Forms.Label lblMucPhat;
        private System.Windows.Forms.TextBox txtMucPhat;
        private System.Windows.Forms.Label lblTyLeDen;
        private System.Windows.Forms.TextBox txtTyLeDen;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnThoat;
    }
}
