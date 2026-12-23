namespace QuanLyThuVien
{
    partial class frmMuonSach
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
            this.grpTrai = new System.Windows.Forms.GroupBox();
            this.lblDocGia = new System.Windows.Forms.Label();
            this.cboDocGia = new System.Windows.Forms.ComboBox();
            this.lblHanMuc = new System.Windows.Forms.Label();
            this.lblTimSach = new System.Windows.Forms.Label();
            this.txtTimSach = new System.Windows.Forms.TextBox();
            this.btnTimSach = new System.Windows.Forms.Button();
            this.lsvBanSachCoSan = new System.Windows.Forms.ListView();
            this.colMaBS = new System.Windows.Forms.ColumnHeader();
            this.colTenSach = new System.Windows.Forms.ColumnHeader();
            this.colTheLoai = new System.Windows.Forms.ColumnHeader();
            this.colGiaBia = new System.Windows.Forms.ColumnHeader();
            this.btnThemVaoPhieu = new System.Windows.Forms.Button();
            this.grpPhai = new System.Windows.Forms.GroupBox();
            this.lsvGioMuon = new System.Windows.Forms.ListView();
            this.colGMaBS = new System.Windows.Forms.ColumnHeader();
            this.colGMaDS = new System.Windows.Forms.ColumnHeader();
            this.colGTenSach = new System.Windows.Forms.ColumnHeader();
            this.colGGiaBia = new System.Windows.Forms.ColumnHeader();
            this.btnXoaKhoiPhieu = new System.Windows.Forms.Button();
            this.grpDuoi = new System.Windows.Forms.GroupBox();
            this.lblNgayMuon = new System.Windows.Forms.Label();
            this.lblHanTra = new System.Windows.Forms.Label();
            this.lblTongSoCuon = new System.Windows.Forms.Label();
            this.lblGhiChuPhi = new System.Windows.Forms.Label();
            this.btnLapPhieu = new System.Windows.Forms.Button();
            this.btnHuyGio = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpTrai.SuspendLayout();
            this.grpPhai.SuspendLayout();
            this.grpDuoi.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1064, 46);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "LẬP PHIẾU MƯỢN SÁCH";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpTrai
            // 
            this.grpTrai.Controls.Add(this.lblDocGia);
            this.grpTrai.Controls.Add(this.cboDocGia);
            this.grpTrai.Controls.Add(this.lblHanMuc);
            this.grpTrai.Controls.Add(this.lblTimSach);
            this.grpTrai.Controls.Add(this.txtTimSach);
            this.grpTrai.Controls.Add(this.btnTimSach);
            this.grpTrai.Controls.Add(this.lsvBanSachCoSan);
            this.grpTrai.Controls.Add(this.btnThemVaoPhieu);
            this.grpTrai.Location = new System.Drawing.Point(12, 52);
            this.grpTrai.Name = "grpTrai";
            this.grpTrai.Size = new System.Drawing.Size(560, 424);
            this.grpTrai.TabIndex = 1;
            this.grpTrai.TabStop = false;
            this.grpTrai.Text = "Chọn độc giả & Bản sách có sẵn";
            // 
            // lblDocGia
            // 
            this.lblDocGia.AutoSize = true;
            this.lblDocGia.Location = new System.Drawing.Point(12, 26);
            this.lblDocGia.Name = "lblDocGia";
            this.lblDocGia.Size = new System.Drawing.Size(50, 13);
            this.lblDocGia.TabIndex = 0;
            this.lblDocGia.Text = "Độc giả:";
            // 
            // cboDocGia
            // 
            this.cboDocGia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDocGia.FormattingEnabled = true;
            this.cboDocGia.Location = new System.Drawing.Point(76, 23);
            this.cboDocGia.Name = "cboDocGia";
            this.cboDocGia.Size = new System.Drawing.Size(260, 21);
            this.cboDocGia.TabIndex = 1;
            this.cboDocGia.SelectedIndexChanged += new System.EventHandler(this.cboDocGia_SelectedIndexChanged);
            // 
            // lblHanMuc
            // 
            this.lblHanMuc.AutoSize = true;
            this.lblHanMuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHanMuc.Location = new System.Drawing.Point(344, 26);
            this.lblHanMuc.Name = "lblHanMuc";
            this.lblHanMuc.Size = new System.Drawing.Size(140, 13);
            this.lblHanMuc.TabIndex = 2;
            this.lblHanMuc.Text = "Đang mượn: 0/5 cuốn";
            // 
            // lblTimSach
            // 
            this.lblTimSach.AutoSize = true;
            this.lblTimSach.Location = new System.Drawing.Point(12, 58);
            this.lblTimSach.Name = "lblTimSach";
            this.lblTimSach.Size = new System.Drawing.Size(54, 13);
            this.lblTimSach.TabIndex = 3;
            this.lblTimSach.Text = "Tìm sách:";
            // 
            // txtTimSach
            // 
            this.txtTimSach.Location = new System.Drawing.Point(76, 55);
            this.txtTimSach.Name = "txtTimSach";
            this.txtTimSach.Size = new System.Drawing.Size(365, 20);
            this.txtTimSach.TabIndex = 4;
            // 
            // btnTimSach
            // 
            this.btnTimSach.Location = new System.Drawing.Point(450, 53);
            this.btnTimSach.Name = "btnTimSach";
            this.btnTimSach.Size = new System.Drawing.Size(96, 24);
            this.btnTimSach.TabIndex = 5;
            this.btnTimSach.Text = "Tìm kiếm";
            this.btnTimSach.UseVisualStyleBackColor = true;
            this.btnTimSach.Click += new System.EventHandler(this.btnTimSach_Click);
            // 
            // lsvBanSachCoSan
            // 
            this.lsvBanSachCoSan.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMaBS,
            this.colTenSach,
            this.colTheLoai,
            this.colGiaBia});
            this.lsvBanSachCoSan.FullRowSelect = true;
            this.lsvBanSachCoSan.GridLines = true;
            this.lsvBanSachCoSan.HideSelection = false;
            this.lsvBanSachCoSan.Location = new System.Drawing.Point(12, 86);
            this.lsvBanSachCoSan.MultiSelect = false;
            this.lsvBanSachCoSan.Name = "lsvBanSachCoSan";
            this.lsvBanSachCoSan.Size = new System.Drawing.Size(536, 286);
            this.lsvBanSachCoSan.TabIndex = 6;
            this.lsvBanSachCoSan.UseCompatibleStateImageBehavior = false;
            this.lsvBanSachCoSan.View = System.Windows.Forms.View.Details;
            // 
            // colMaBS
            // 
            this.colMaBS.Text = "Mã bản sách";
            this.colMaBS.Width = 100;
            // 
            // colTenSach
            // 
            this.colTenSach.Text = "Tên sách";
            this.colTenSach.Width = 220;
            // 
            // colTheLoai
            // 
            this.colTheLoai.Text = "Thể loại";
            this.colTheLoai.Width = 120;
            // 
            // colGiaBia
            // 
            this.colGiaBia.Text = "Giá bìa";
            this.colGiaBia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colGiaBia.Width = 80;
            // 
            // btnThemVaoPhieu
            // 
            this.btnThemVaoPhieu.Location = new System.Drawing.Point(378, 382);
            this.btnThemVaoPhieu.Name = "btnThemVaoPhieu";
            this.btnThemVaoPhieu.Size = new System.Drawing.Size(170, 30);
            this.btnThemVaoPhieu.TabIndex = 7;
            this.btnThemVaoPhieu.Text = "Thêm vào phiếu mượn >>";
            this.btnThemVaoPhieu.UseVisualStyleBackColor = true;
            this.btnThemVaoPhieu.Click += new System.EventHandler(this.btnThemVaoPhieu_Click);
            // 
            // grpPhai
            // 
            this.grpPhai.Controls.Add(this.lsvGioMuon);
            this.grpPhai.Controls.Add(this.btnXoaKhoiPhieu);
            this.grpPhai.Location = new System.Drawing.Point(582, 52);
            this.grpPhai.Name = "grpPhai";
            this.grpPhai.Size = new System.Drawing.Size(470, 424);
            this.grpPhai.TabIndex = 2;
            this.grpPhai.TabStop = false;
            this.grpPhai.Text = "Danh sách sách chọn mượn";
            // 
            // lsvGioMuon
            // 
            this.lsvGioMuon.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colGMaBS,
            this.colGMaDS,
            this.colGTenSach,
            this.colGGiaBia});
            this.lsvGioMuon.FullRowSelect = true;
            this.lsvGioMuon.GridLines = true;
            this.lsvGioMuon.HideSelection = false;
            this.lsvGioMuon.Location = new System.Drawing.Point(12, 24);
            this.lsvGioMuon.MultiSelect = false;
            this.lsvGioMuon.Name = "lsvGioMuon";
            this.lsvGioMuon.Size = new System.Drawing.Size(446, 348);
            this.lsvGioMuon.TabIndex = 0;
            this.lsvGioMuon.UseCompatibleStateImageBehavior = false;
            this.lsvGioMuon.View = System.Windows.Forms.View.Details;
            // 
            // colGMaBS
            // 
            this.colGMaBS.Text = "Mã bản sách";
            this.colGMaBS.Width = 95;
            // 
            // colGMaDS
            // 
            this.colGMaDS.Text = "Mã đầu sách";
            this.colGMaDS.Width = 85;
            // 
            // colGTenSach
            // 
            this.colGTenSach.Text = "Tên sách";
            this.colGTenSach.Width = 175;
            // 
            // colGGiaBia
            // 
            this.colGGiaBia.Text = "Giá bìa";
            this.colGGiaBia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colGGiaBia.Width = 75;
            // 
            // btnXoaKhoiPhieu
            // 
            this.btnXoaKhoiPhieu.Location = new System.Drawing.Point(318, 382);
            this.btnXoaKhoiPhieu.Name = "btnXoaKhoiPhieu";
            this.btnXoaKhoiPhieu.Size = new System.Drawing.Size(140, 30);
            this.btnXoaKhoiPhieu.TabIndex = 1;
            this.btnXoaKhoiPhieu.Text = "Xóa khỏi danh sách";
            this.btnXoaKhoiPhieu.UseVisualStyleBackColor = true;
            this.btnXoaKhoiPhieu.Click += new System.EventHandler(this.btnXoaKhoiPhieu_Click);
            // 
            // grpDuoi
            // 
            this.grpDuoi.Controls.Add(this.lblNgayMuon);
            this.grpDuoi.Controls.Add(this.lblHanTra);
            this.grpDuoi.Controls.Add(this.lblTongSoCuon);
            this.grpDuoi.Controls.Add(this.lblGhiChuPhi);
            this.grpDuoi.Controls.Add(this.btnLapPhieu);
            this.grpDuoi.Controls.Add(this.btnHuyGio);
            this.grpDuoi.Controls.Add(this.btnThoat);
            this.grpDuoi.Location = new System.Drawing.Point(12, 482);
            this.grpDuoi.Name = "grpDuoi";
            this.grpDuoi.Size = new System.Drawing.Size(1040, 96);
            this.grpDuoi.TabIndex = 3;
            this.grpDuoi.TabStop = false;
            this.grpDuoi.Text = "Thông tin phiếu mượn";
            // 
            // lblNgayMuon
            // 
            this.lblNgayMuon.AutoSize = true;
            this.lblNgayMuon.Location = new System.Drawing.Point(18, 28);
            this.lblNgayMuon.Name = "lblNgayMuon";
            this.lblNgayMuon.Size = new System.Drawing.Size(130, 13);
            this.lblNgayMuon.TabIndex = 0;
            this.lblNgayMuon.Text = "Ngày mượn: ...";
            // 
            // lblHanTra
            // 
            this.lblHanTra.AutoSize = true;
            this.lblHanTra.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHanTra.Location = new System.Drawing.Point(230, 28);
            this.lblHanTra.Name = "lblHanTra";
            this.lblHanTra.Size = new System.Drawing.Size(120, 13);
            this.lblHanTra.TabIndex = 1;
            this.lblHanTra.Text = "Hạn trả: ...";
            // 
            // lblTongSoCuon
            // 
            this.lblTongSoCuon.AutoSize = true;
            this.lblTongSoCuon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongSoCuon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.lblTongSoCuon.Location = new System.Drawing.Point(440, 26);
            this.lblTongSoCuon.Name = "lblTongSoCuon";
            this.lblTongSoCuon.Size = new System.Drawing.Size(145, 16);
            this.lblTongSoCuon.TabIndex = 2;
            this.lblTongSoCuon.Text = "Số cuốn chọn: 0";
            // 
            // lblGhiChuPhi
            // 
            this.lblGhiChuPhi.AutoSize = true;
            this.lblGhiChuPhi.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblGhiChuPhi.Location = new System.Drawing.Point(18, 58);
            this.lblGhiChuPhi.Name = "lblGhiChuPhi";
            this.lblGhiChuPhi.Size = new System.Drawing.Size(270, 13);
            this.lblGhiChuPhi.TabIndex = 3;
            this.lblGhiChuPhi.Text = "Quy định: Mượn sách miễn phí – Không yêu cầu đặt cọc.";
            // 
            // btnLapPhieu
            // 
            this.btnLapPhieu.Location = new System.Drawing.Point(675, 34);
            this.btnLapPhieu.Name = "btnLapPhieu";
            this.btnLapPhieu.Size = new System.Drawing.Size(130, 36);
            this.btnLapPhieu.TabIndex = 4;
            this.btnLapPhieu.Text = "Lập phiếu mượn";
            this.btnLapPhieu.UseVisualStyleBackColor = true;
            this.btnLapPhieu.Click += new System.EventHandler(this.btnLapPhieu_Click);
            // 
            // btnHuyGio
            // 
            this.btnHuyGio.Location = new System.Drawing.Point(815, 34);
            this.btnHuyGio.Name = "btnHuyGio";
            this.btnHuyGio.Size = new System.Drawing.Size(105, 36);
            this.btnHuyGio.TabIndex = 5;
            this.btnHuyGio.Text = "Hủy danh sách";
            this.btnHuyGio.UseVisualStyleBackColor = true;
            this.btnHuyGio.Click += new System.EventHandler(this.btnHuyGio_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(930, 34);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(92, 36);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // frmMuonSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1064, 590);
            this.Controls.Add(this.grpDuoi);
            this.Controls.Add(this.grpPhai);
            this.Controls.Add(this.grpTrai);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmMuonSach";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lập phiếu mượn sách";
            this.Load += new System.EventHandler(this.frmMuonSach_Load);
            this.grpTrai.ResumeLayout(false);
            this.grpTrai.PerformLayout();
            this.grpPhai.ResumeLayout(false);
            this.grpDuoi.ResumeLayout(false);
            this.grpDuoi.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpTrai;
        private System.Windows.Forms.Label lblDocGia;
        private System.Windows.Forms.ComboBox cboDocGia;
        private System.Windows.Forms.Label lblHanMuc;
        private System.Windows.Forms.Label lblTimSach;
        private System.Windows.Forms.TextBox txtTimSach;
        private System.Windows.Forms.Button btnTimSach;
        private System.Windows.Forms.ListView lsvBanSachCoSan;
        private System.Windows.Forms.ColumnHeader colMaBS;
        private System.Windows.Forms.ColumnHeader colTenSach;
        private System.Windows.Forms.ColumnHeader colTheLoai;
        private System.Windows.Forms.ColumnHeader colGiaBia;
        private System.Windows.Forms.Button btnThemVaoPhieu;
        private System.Windows.Forms.GroupBox grpPhai;
        private System.Windows.Forms.ListView lsvGioMuon;
        private System.Windows.Forms.ColumnHeader colGMaBS;
        private System.Windows.Forms.ColumnHeader colGMaDS;
        private System.Windows.Forms.ColumnHeader colGTenSach;
        private System.Windows.Forms.ColumnHeader colGGiaBia;
        private System.Windows.Forms.Button btnXoaKhoiPhieu;
        private System.Windows.Forms.GroupBox grpDuoi;
        private System.Windows.Forms.Label lblNgayMuon;
        private System.Windows.Forms.Label lblHanTra;
        private System.Windows.Forms.Label lblTongSoCuon;
        private System.Windows.Forms.Label lblGhiChuPhi;
        private System.Windows.Forms.Button btnLapPhieu;
        private System.Windows.Forms.Button btnHuyGio;
        private System.Windows.Forms.Button btnThoat;
    }
}
