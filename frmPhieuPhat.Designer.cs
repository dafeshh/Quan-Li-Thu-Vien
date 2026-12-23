namespace QuanLyThuVien
{
    partial class frmPhieuPhat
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
            this.grpLoc = new System.Windows.Forms.GroupBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblLoaiPhat = new System.Windows.Forms.Label();
            this.cboLoaiPhat = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.grpDanhSach = new System.Windows.Forms.GroupBox();
            this.lsvPhieuPhat = new System.Windows.Forms.ListView();
            this.colMaPP = new System.Windows.Forms.ColumnHeader();
            this.colMaPM = new System.Windows.Forms.ColumnHeader();
            this.colMaBS = new System.Windows.Forms.ColumnHeader();
            this.colDocGia = new System.Windows.Forms.ColumnHeader();
            this.colLoaiPhat = new System.Windows.Forms.ColumnHeader();
            this.colSoNgayTre = new System.Windows.Forms.ColumnHeader();
            this.colSoTien = new System.Windows.Forms.ColumnHeader();
            this.colLyDo = new System.Windows.Forms.ColumnHeader();
            this.colTrangThai = new System.Windows.Forms.ColumnHeader();
            this.colNgayLap = new System.Windows.Forms.ColumnHeader();
            this.btnXacNhanThu = new System.Windows.Forms.Button();
            this.btnInBienLai = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpLoc.SuspendLayout();
            this.grpDanhSach.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1024, 46);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ PHIẾU PHẠT & BỒI THƯỜNG";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpLoc
            // 
            this.grpLoc.Controls.Add(this.lblTimKiem);
            this.grpLoc.Controls.Add(this.txtTimKiem);
            this.grpLoc.Controls.Add(this.lblLoaiPhat);
            this.grpLoc.Controls.Add(this.cboLoaiPhat);
            this.grpLoc.Controls.Add(this.lblTrangThai);
            this.grpLoc.Controls.Add(this.cboTrangThai);
            this.grpLoc.Controls.Add(this.btnTimKiem);
            this.grpLoc.Location = new System.Drawing.Point(12, 52);
            this.grpLoc.Name = "grpLoc";
            this.grpLoc.Size = new System.Drawing.Size(1000, 62);
            this.grpLoc.TabIndex = 1;
            this.grpLoc.TabStop = false;
            this.grpLoc.Text = "Điều kiện lọc";
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(14, 27);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(105, 13);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Độc giả / Mã phiếu:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(125, 24);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(210, 20);
            this.txtTimKiem.TabIndex = 1;
            // 
            // lblLoaiPhat
            // 
            this.lblLoaiPhat.AutoSize = true;
            this.lblLoaiPhat.Location = new System.Drawing.Point(350, 27);
            this.lblLoaiPhat.Name = "lblLoaiPhat";
            this.lblLoaiPhat.Size = new System.Drawing.Size(54, 13);
            this.lblLoaiPhat.TabIndex = 2;
            this.lblLoaiPhat.Text = "Loại phạt:";
            // 
            // cboLoaiPhat
            // 
            this.cboLoaiPhat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiPhat.FormattingEnabled = true;
            this.cboLoaiPhat.Items.AddRange(new object[] { "Tất cả", "QuaHan", "MatSach" });
            this.cboLoaiPhat.Location = new System.Drawing.Point(412, 24);
            this.cboLoaiPhat.Name = "cboLoaiPhat";
            this.cboLoaiPhat.Size = new System.Drawing.Size(130, 21);
            this.cboLoaiPhat.TabIndex = 3;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(560, 27);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(65, 13);
            this.lblTrangThai.TabIndex = 4;
            this.lblTrangThai.Text = "Thanh toán:";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] { "Tất cả", "ChuaThanhToan", "DaThanhToan" });
            this.cboTrangThai.Location = new System.Drawing.Point(634, 24);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(150, 21);
            this.cboTrangThai.TabIndex = 5;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(808, 21);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(174, 27);
            this.btnTimKiem.TabIndex = 6;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // grpDanhSach
            // 
            this.grpDanhSach.Controls.Add(this.lsvPhieuPhat);
            this.grpDanhSach.Controls.Add(this.btnXacNhanThu);
            this.grpDanhSach.Controls.Add(this.btnInBienLai);
            this.grpDanhSach.Controls.Add(this.btnThoat);
            this.grpDanhSach.Location = new System.Drawing.Point(12, 120);
            this.grpDanhSach.Name = "grpDanhSach";
            this.grpDanhSach.Size = new System.Drawing.Size(1000, 418);
            this.grpDanhSach.TabIndex = 2;
            this.grpDanhSach.TabStop = false;
            this.grpDanhSach.Text = "Danh sách phiếu phạt";
            // 
            // lsvPhieuPhat
            // 
            this.lsvPhieuPhat.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMaPP,
            this.colMaPM,
            this.colMaBS,
            this.colDocGia,
            this.colLoaiPhat,
            this.colSoNgayTre,
            this.colSoTien,
            this.colLyDo,
            this.colTrangThai,
            this.colNgayLap});
            this.lsvPhieuPhat.FullRowSelect = true;
            this.lsvPhieuPhat.GridLines = true;
            this.lsvPhieuPhat.HideSelection = false;
            this.lsvPhieuPhat.Location = new System.Drawing.Point(12, 22);
            this.lsvPhieuPhat.MultiSelect = false;
            this.lsvPhieuPhat.Name = "lsvPhieuPhat";
            this.lsvPhieuPhat.Size = new System.Drawing.Size(976, 340);
            this.lsvPhieuPhat.TabIndex = 0;
            this.lsvPhieuPhat.UseCompatibleStateImageBehavior = false;
            this.lsvPhieuPhat.View = System.Windows.Forms.View.Details;
            // 
            // colMaPP
            // 
            this.colMaPP.Text = "Mã phạt";
            this.colMaPP.Width = 60;
            // 
            // colMaPM
            // 
            this.colMaPM.Text = "Mã phiếu";
            this.colMaPM.Width = 95;
            // 
            // colMaBS
            // 
            this.colMaBS.Text = "Mã bản sách";
            this.colMaBS.Width = 90;
            // 
            // colDocGia
            // 
            this.colDocGia.Text = "Độc giả";
            this.colDocGia.Width = 140;
            // 
            // colLoaiPhat
            // 
            this.colLoaiPhat.Text = "Loại";
            this.colLoaiPhat.Width = 70;
            // 
            // colSoNgayTre
            // 
            this.colSoNgayTre.Text = "Ngày trễ";
            this.colSoNgayTre.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colSoNgayTre.Width = 60;
            // 
            // colSoTien
            // 
            this.colSoTien.Text = "Số tiền (đ)";
            this.colSoTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colSoTien.Width = 90;
            // 
            // colLyDo
            // 
            this.colLyDo.Text = "Lý do";
            this.colLyDo.Width = 195;
            // 
            // colTrangThai
            // 
            this.colTrangThai.Text = "Trạng thái";
            this.colTrangThai.Width = 100;
            // 
            // colNgayLap
            // 
            this.colNgayLap.Text = "Ngày lập";
            this.colNgayLap.Width = 85;
            // 
            // btnXacNhanThu
            // 
            this.btnXacNhanThu.Location = new System.Drawing.Point(568, 372);
            this.btnXacNhanThu.Name = "btnXacNhanThu";
            this.btnXacNhanThu.Size = new System.Drawing.Size(165, 32);
            this.btnXacNhanThu.TabIndex = 1;
            this.btnXacNhanThu.Text = "Xác nhận thanh toán";
            this.btnXacNhanThu.UseVisualStyleBackColor = true;
            this.btnXacNhanThu.Click += new System.EventHandler(this.btnXacNhanThu_Click);
            // 
            // btnInBienLai
            // 
            this.btnInBienLai.Location = new System.Drawing.Point(743, 372);
            this.btnInBienLai.Name = "btnInBienLai";
            this.btnInBienLai.Size = new System.Drawing.Size(135, 32);
            this.btnInBienLai.TabIndex = 2;
            this.btnInBienLai.Text = "In biên lai phạt";
            this.btnInBienLai.UseVisualStyleBackColor = true;
            this.btnInBienLai.Click += new System.EventHandler(this.btnInBienLai_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(888, 372);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(100, 32);
            this.btnThoat.TabIndex = 3;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // frmPhieuPhat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 550);
            this.Controls.Add(this.grpDanhSach);
            this.Controls.Add(this.grpLoc);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmPhieuPhat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Phiếu phạt & Bồi thường";
            this.Load += new System.EventHandler(this.frmPhieuPhat_Load);
            this.grpLoc.ResumeLayout(false);
            this.grpLoc.PerformLayout();
            this.grpDanhSach.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpLoc;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblLoaiPhat;
        private System.Windows.Forms.ComboBox cboLoaiPhat;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.GroupBox grpDanhSach;
        private System.Windows.Forms.ListView lsvPhieuPhat;
        private System.Windows.Forms.ColumnHeader colMaPP;
        private System.Windows.Forms.ColumnHeader colMaPM;
        private System.Windows.Forms.ColumnHeader colMaBS;
        private System.Windows.Forms.ColumnHeader colDocGia;
        private System.Windows.Forms.ColumnHeader colLoaiPhat;
        private System.Windows.Forms.ColumnHeader colSoNgayTre;
        private System.Windows.Forms.ColumnHeader colSoTien;
        private System.Windows.Forms.ColumnHeader colLyDo;
        private System.Windows.Forms.ColumnHeader colTrangThai;
        private System.Windows.Forms.ColumnHeader colNgayLap;
        private System.Windows.Forms.Button btnXacNhanThu;
        private System.Windows.Forms.Button btnInBienLai;
        private System.Windows.Forms.Button btnThoat;
    }
}
