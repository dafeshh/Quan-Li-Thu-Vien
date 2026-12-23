namespace QuanLyThuVien
{
    partial class frmMDI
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
            this.mnuChinh = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDoiMatKhau = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDauSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMucSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDocGia = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMuonTra = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLapPhieuMuon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTraSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhieuPhat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuanTri = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuyDinh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCaoThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.stsTrangThai = new System.Windows.Forms.StatusStrip();
            this.lblNguoiDung = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblVaiTro = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblNgayHienTai = new System.Windows.Forms.ToolStripStatusLabel();
            this.mnuChinh.SuspendLayout();
            this.stsTrangThai.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuChinh
            // 
            this.mnuChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuMuonTra,
            this.mnuQuanTri,
            this.mnuThongKe});
            this.mnuChinh.Location = new System.Drawing.Point(0, 0);
            this.mnuChinh.Name = "mnuChinh";
            this.mnuChinh.Size = new System.Drawing.Size(1184, 24);
            this.mnuChinh.TabIndex = 0;
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDoiMatKhau,
            this.mnuDangXuat,
            this.mnuThoat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(70, 20);
            this.mnuHeThong.Text = "Hệ thống";
            // 
            // mnuDoiMatKhau
            // 
            this.mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            this.mnuDoiMatKhau.Size = new System.Drawing.Size(150, 22);
            this.mnuDoiMatKhau.Text = "Đổi mật khẩu";
            this.mnuDoiMatKhau.Click += new System.EventHandler(this.mnuDoiMatKhau_Click);
            // 
            // mnuDangXuat
            // 
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Size = new System.Drawing.Size(150, 22);
            this.mnuDangXuat.Text = "Đăng xuất";
            this.mnuDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(150, 22);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDauSach,
            this.mnuDanhMucSach,
            this.mnuDocGia,
            this.mnuNhanVien});
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(74, 20);
            this.mnuDanhMuc.Text = "Danh mục";
            // 
            // mnuDauSach
            // 
            this.mnuDauSach.Name = "mnuDauSach";
            this.mnuDauSach.Size = new System.Drawing.Size(210, 22);
            this.mnuDauSach.Text = "Đầu sách && Bản sách";
            this.mnuDauSach.Click += new System.EventHandler(this.mnuDauSach_Click);
            // 
            // mnuDanhMucSach
            // 
            this.mnuDanhMucSach.Name = "mnuDanhMucSach";
            this.mnuDanhMucSach.Size = new System.Drawing.Size(210, 22);
            this.mnuDanhMucSach.Text = "Thể loại - Tác giả - NXB";
            this.mnuDanhMucSach.Click += new System.EventHandler(this.mnuDanhMucSach_Click);
            // 
            // mnuDocGia
            // 
            this.mnuDocGia.Name = "mnuDocGia";
            this.mnuDocGia.Size = new System.Drawing.Size(210, 22);
            this.mnuDocGia.Text = "Độc giả";
            this.mnuDocGia.Click += new System.EventHandler(this.mnuDocGia_Click);
            // 
            // mnuNhanVien
            // 
            this.mnuNhanVien.Name = "mnuNhanVien";
            this.mnuNhanVien.Size = new System.Drawing.Size(210, 22);
            this.mnuNhanVien.Text = "Nhân viên";
            this.mnuNhanVien.Click += new System.EventHandler(this.mnuNhanVien_Click);
            // 
            // mnuMuonTra
            // 
            this.mnuMuonTra.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLapPhieuMuon,
            this.mnuTraSach,
            this.mnuPhieuPhat});
            this.mnuMuonTra.Name = "mnuMuonTra";
            this.mnuMuonTra.Size = new System.Drawing.Size(78, 20);
            this.mnuMuonTra.Text = "Mượn - Trả";
            // 
            // mnuLapPhieuMuon
            // 
            this.mnuLapPhieuMuon.Name = "mnuLapPhieuMuon";
            this.mnuLapPhieuMuon.Size = new System.Drawing.Size(200, 22);
            this.mnuLapPhieuMuon.Text = "Lập phiếu mượn";
            this.mnuLapPhieuMuon.Click += new System.EventHandler(this.mnuLapPhieuMuon_Click);
            // 
            // mnuTraSach
            // 
            this.mnuTraSach.Name = "mnuTraSach";
            this.mnuTraSach.Size = new System.Drawing.Size(200, 22);
            this.mnuTraSach.Text = "Trả sách && Xử lý vi phạm";
            this.mnuTraSach.Click += new System.EventHandler(this.mnuTraSach_Click);
            // 
            // mnuPhieuPhat
            // 
            this.mnuPhieuPhat.Name = "mnuPhieuPhat";
            this.mnuPhieuPhat.Size = new System.Drawing.Size(200, 22);
            this.mnuPhieuPhat.Text = "Quản lý phiếu phạt";
            this.mnuPhieuPhat.Click += new System.EventHandler(this.mnuPhieuPhat_Click);
            // 
            // mnuQuanTri
            // 
            this.mnuQuanTri.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuQuyDinh});
            this.mnuQuanTri.Name = "mnuQuanTri";
            this.mnuQuanTri.Size = new System.Drawing.Size(65, 20);
            this.mnuQuanTri.Text = "Quản trị";
            // 
            // mnuQuyDinh
            // 
            this.mnuQuyDinh.Name = "mnuQuyDinh";
            this.mnuQuyDinh.Size = new System.Drawing.Size(180, 22);
            this.mnuQuyDinh.Text = "Quy định thư viện";
            this.mnuQuyDinh.Click += new System.EventHandler(this.mnuQuyDinh_Click);
            // 
            // mnuThongKe
            // 
            this.mnuThongKe.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBaoCaoThongKe});
            this.mnuThongKe.Name = "mnuThongKe";
            this.mnuThongKe.Size = new System.Drawing.Size(70, 20);
            this.mnuThongKe.Text = "Thống kê";
            // 
            // mnuBaoCaoThongKe
            // 
            this.mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
            this.mnuBaoCaoThongKe.Size = new System.Drawing.Size(185, 22);
            this.mnuBaoCaoThongKe.Text = "Báo cáo thống kê";
            this.mnuBaoCaoThongKe.Click += new System.EventHandler(this.mnuBaoCaoThongKe_Click);
            // 
            // stsTrangThai
            // 
            this.stsTrangThai.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblNguoiDung,
            this.lblVaiTro,
            this.lblNgayHienTai});
            this.stsTrangThai.Location = new System.Drawing.Point(0, 679);
            this.stsTrangThai.Name = "stsTrangThai";
            this.stsTrangThai.Size = new System.Drawing.Size(1184, 22);
            this.stsTrangThai.TabIndex = 1;
            // 
            // lblNguoiDung
            // 
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.Size = new System.Drawing.Size(90, 17);
            this.lblNguoiDung.Text = "Người dùng: ...";
            // 
            // lblVaiTro
            // 
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(65, 17);
            this.lblVaiTro.Text = "| Vai trò: ...";
            // 
            // lblNgayHienTai
            // 
            this.lblNgayHienTai.Name = "lblNgayHienTai";
            this.lblNgayHienTai.Spring = true;
            this.lblNgayHienTai.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // frmMDI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 701);
            this.Controls.Add(this.stsTrangThai);
            this.Controls.Add(this.mnuChinh);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.mnuChinh;
            this.Name = "frmMDI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phần mềm Quản lý Thư viện Tư nhân";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMDI_Load);
            this.mnuChinh.ResumeLayout(false);
            this.mnuChinh.PerformLayout();
            this.stsTrangThai.ResumeLayout(false);
            this.stsTrangThai.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip mnuChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuDoiMatKhau;
        private System.Windows.Forms.ToolStripMenuItem mnuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnuDauSach;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMucSach;
        private System.Windows.Forms.ToolStripMenuItem mnuDocGia;
        private System.Windows.Forms.ToolStripMenuItem mnuNhanVien;
        private System.Windows.Forms.ToolStripMenuItem mnuMuonTra;
        private System.Windows.Forms.ToolStripMenuItem mnuLapPhieuMuon;
        private System.Windows.Forms.ToolStripMenuItem mnuTraSach;
        private System.Windows.Forms.ToolStripMenuItem mnuPhieuPhat;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanTri;
        private System.Windows.Forms.ToolStripMenuItem mnuQuyDinh;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCaoThongKe;
        private System.Windows.Forms.StatusStrip stsTrangThai;
        private System.Windows.Forms.ToolStripStatusLabel lblNguoiDung;
        private System.Windows.Forms.ToolStripStatusLabel lblVaiTro;
        private System.Windows.Forms.ToolStripStatusLabel lblNgayHienTai;
    }
}
