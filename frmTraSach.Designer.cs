namespace QuanLyThuVien
{
    partial class frmTraSach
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
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblMaPM = new System.Windows.Forms.Label();
            this.txtMaPhieuMuon = new System.Windows.Forms.TextBox();
            this.lblDocGia = new System.Windows.Forms.Label();
            this.txtDocGia = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.grpPhieuMuon = new System.Windows.Forms.GroupBox();
            this.lsvPhieuMuon = new System.Windows.Forms.ListView();
            this.colMaPM = new System.Windows.Forms.ColumnHeader();
            this.colMaDG = new System.Windows.Forms.ColumnHeader();
            this.colTenDG = new System.Windows.Forms.ColumnHeader();
            this.colNhanVien = new System.Windows.Forms.ColumnHeader();
            this.colNgayMuon = new System.Windows.Forms.ColumnHeader();
            this.colHanTra = new System.Windows.Forms.ColumnHeader();
            this.colTienDo = new System.Windows.Forms.ColumnHeader();
            this.colTrangThai = new System.Windows.Forms.ColumnHeader();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.lsvChiTietMuon = new System.Windows.Forms.ListView();
            this.colMaCTPM = new System.Windows.Forms.ColumnHeader();
            this.colMaBS = new System.Windows.Forms.ColumnHeader();
            this.colTenSach = new System.Windows.Forms.ColumnHeader();
            this.colGiaBia = new System.Windows.Forms.ColumnHeader();
            this.colHanTraCT = new System.Windows.Forms.ColumnHeader();
            this.colNgayTra = new System.Windows.Forms.ColumnHeader();
            this.colTinhTrangTra = new System.Windows.Forms.ColumnHeader();
            this.colSoNgayTre = new System.Windows.Forms.ColumnHeader();
            this.btnTraCuonSach = new System.Windows.Forms.Button();
            this.btnBaoMatSach = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpTimKiem.SuspendLayout();
            this.grpPhieuMuon.SuspendLayout();
            this.grpChiTiet.SuspendLayout();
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
            this.lblTieuDe.Text = "TRA CỨU PHIẾU MƯỢN & XỬ LÝ TRẢ SÁCH";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.lblTuNgay);
            this.grpTimKiem.Controls.Add(this.dtpTuNgay);
            this.grpTimKiem.Controls.Add(this.lblDenNgay);
            this.grpTimKiem.Controls.Add(this.dtpDenNgay);
            this.grpTimKiem.Controls.Add(this.lblMaPM);
            this.grpTimKiem.Controls.Add(this.txtMaPhieuMuon);
            this.grpTimKiem.Controls.Add(this.lblDocGia);
            this.grpTimKiem.Controls.Add(this.txtDocGia);
            this.grpTimKiem.Controls.Add(this.lblTrangThai);
            this.grpTimKiem.Controls.Add(this.cboTrangThai);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Location = new System.Drawing.Point(12, 52);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(1040, 82);
            this.grpTimKiem.TabIndex = 1;
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Text = "Điều kiện tìm kiếm";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(14, 24);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(50, 13);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(74, 20);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(115, 20);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(205, 24);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(56, 13);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(270, 20);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(115, 20);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // lblMaPM
            // 
            this.lblMaPM.AutoSize = true;
            this.lblMaPM.Location = new System.Drawing.Point(405, 24);
            this.lblMaPM.Name = "lblMaPM";
            this.lblMaPM.Size = new System.Drawing.Size(54, 13);
            this.lblMaPM.TabIndex = 4;
            this.lblMaPM.Text = "Mã phiếu:";
            // 
            // txtMaPhieuMuon
            // 
            this.txtMaPhieuMuon.Location = new System.Drawing.Point(468, 20);
            this.txtMaPhieuMuon.Name = "txtMaPhieuMuon";
            this.txtMaPhieuMuon.Size = new System.Drawing.Size(125, 20);
            this.txtMaPhieuMuon.TabIndex = 5;
            // 
            // lblDocGia
            // 
            this.lblDocGia.AutoSize = true;
            this.lblDocGia.Location = new System.Drawing.Point(610, 24);
            this.lblDocGia.Name = "lblDocGia";
            this.lblDocGia.Size = new System.Drawing.Size(50, 13);
            this.lblDocGia.TabIndex = 6;
            this.lblDocGia.Text = "Độc giả:";
            // 
            // txtDocGia
            // 
            this.txtDocGia.Location = new System.Drawing.Point(668, 20);
            this.txtDocGia.Name = "txtDocGia";
            this.txtDocGia.Size = new System.Drawing.Size(145, 20);
            this.txtDocGia.TabIndex = 7;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(14, 54);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(58, 13);
            this.lblTrangThai.TabIndex = 8;
            this.lblTrangThai.Text = "Trạng thái:";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] { "Tất cả", "DangMuon", "HoanTat" });
            this.cboTrangThai.Location = new System.Drawing.Point(74, 50);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(160, 21);
            this.cboTrangThai.TabIndex = 9;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(840, 22);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(180, 42);
            this.btnTimKiem.TabIndex = 10;
            this.btnTimKiem.Text = "Tìm kiếm phiếu mượn";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // grpPhieuMuon
            // 
            this.grpPhieuMuon.Controls.Add(this.lsvPhieuMuon);
            this.grpPhieuMuon.Location = new System.Drawing.Point(12, 140);
            this.grpPhieuMuon.Name = "grpPhieuMuon";
            this.grpPhieuMuon.Size = new System.Drawing.Size(1040, 205);
            this.grpPhieuMuon.TabIndex = 2;
            this.grpPhieuMuon.TabStop = false;
            this.grpPhieuMuon.Text = "Danh sách phiếu mượn";
            // 
            // lsvPhieuMuon
            // 
            this.lsvPhieuMuon.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMaPM,
            this.colMaDG,
            this.colTenDG,
            this.colNhanVien,
            this.colNgayMuon,
            this.colHanTra,
            this.colTienDo,
            this.colTrangThai});
            this.lsvPhieuMuon.FullRowSelect = true;
            this.lsvPhieuMuon.GridLines = true;
            this.lsvPhieuMuon.HideSelection = false;
            this.lsvPhieuMuon.Location = new System.Drawing.Point(12, 20);
            this.lsvPhieuMuon.MultiSelect = false;
            this.lsvPhieuMuon.Name = "lsvPhieuMuon";
            this.lsvPhieuMuon.Size = new System.Drawing.Size(1016, 174);
            this.lsvPhieuMuon.TabIndex = 0;
            this.lsvPhieuMuon.UseCompatibleStateImageBehavior = false;
            this.lsvPhieuMuon.View = System.Windows.Forms.View.Details;
            this.lsvPhieuMuon.SelectedIndexChanged += new System.EventHandler(this.lsvPhieuMuon_SelectedIndexChanged);
            // 
            // colMaPM
            // 
            this.colMaPM.Text = "Mã phiếu";
            this.colMaPM.Width = 105;
            // 
            // colMaDG
            // 
            this.colMaDG.Text = "Mã ĐG";
            this.colMaDG.Width = 75;
            // 
            // colTenDG
            // 
            this.colTenDG.Text = "Họ tên độc giả";
            this.colTenDG.Width = 190;
            // 
            // colNhanVien
            // 
            this.colNhanVien.Text = "Nhân viên lập";
            this.colNhanVien.Width = 165;
            // 
            // colNgayMuon
            // 
            this.colNgayMuon.Text = "Ngày mượn";
            this.colNgayMuon.Width = 95;
            // 
            // colHanTra
            // 
            this.colHanTra.Text = "Hạn trả";
            this.colHanTra.Width = 95;
            // 
            // colTienDo
            // 
            this.colTienDo.Text = "Chưa trả / Tổng";
            this.colTienDo.Width = 115;
            // 
            // colTrangThai
            // 
            this.colTrangThai.Text = "Trạng thái";
            this.colTrangThai.Width = 145;
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.lsvChiTietMuon);
            this.grpChiTiet.Controls.Add(this.btnTraCuonSach);
            this.grpChiTiet.Controls.Add(this.btnBaoMatSach);
            this.grpChiTiet.Controls.Add(this.btnThoat);
            this.grpChiTiet.Location = new System.Drawing.Point(12, 352);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(1040, 240);
            this.grpChiTiet.TabIndex = 3;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết bản sách trong phiếu (Chọn 1 cuốn để Trả lẻ hoặc Báo mất)";
            // 
            // lsvChiTietMuon
            // 
            this.lsvChiTietMuon.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMaCTPM,
            this.colMaBS,
            this.colTenSach,
            this.colGiaBia,
            this.colHanTraCT,
            this.colNgayTra,
            this.colTinhTrangTra,
            this.colSoNgayTre});
            this.lsvChiTietMuon.FullRowSelect = true;
            this.lsvChiTietMuon.GridLines = true;
            this.lsvChiTietMuon.HideSelection = false;
            this.lsvChiTietMuon.Location = new System.Drawing.Point(12, 20);
            this.lsvChiTietMuon.MultiSelect = false;
            this.lsvChiTietMuon.Name = "lsvChiTietMuon";
            this.lsvChiTietMuon.Size = new System.Drawing.Size(1016, 168);
            this.lsvChiTietMuon.TabIndex = 0;
            this.lsvChiTietMuon.UseCompatibleStateImageBehavior = false;
            this.lsvChiTietMuon.View = System.Windows.Forms.View.Details;
            // 
            // colMaCTPM
            // 
            this.colMaCTPM.Text = "Mã CT";
            this.colMaCTPM.Width = 65;
            // 
            // colMaBS
            // 
            this.colMaBS.Text = "Mã bản sách";
            this.colMaBS.Width = 105;
            // 
            // colTenSach
            // 
            this.colTenSach.Text = "Tên sách";
            this.colTenSach.Width = 260;
            // 
            // colGiaBia
            // 
            this.colGiaBia.Text = "Giá bìa";
            this.colGiaBia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colGiaBia.Width = 90;
            // 
            // colHanTraCT
            // 
            this.colHanTraCT.Text = "Hạn trả";
            this.colHanTraCT.Width = 95;
            // 
            // colNgayTra
            // 
            this.colNgayTra.Text = "Ngày trả thực tế";
            this.colNgayTra.Width = 110;
            // 
            // colTinhTrangTra
            // 
            this.colTinhTrangTra.Text = "Tình trạng trả";
            this.colTinhTrangTra.Width = 120;
            // 
            // colSoNgayTre
            // 
            this.colSoNgayTre.Text = "Số ngày trễ";
            this.colSoNgayTre.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colSoNgayTre.Width = 95;
            // 
            // btnTraCuonSach
            // 
            this.btnTraCuonSach.Location = new System.Drawing.Point(595, 198);
            this.btnTraCuonSach.Name = "btnTraCuonSach";
            this.btnTraCuonSach.Size = new System.Drawing.Size(160, 32);
            this.btnTraCuonSach.TabIndex = 1;
            this.btnTraCuonSach.Text = "Xác nhận trả cuốn này";
            this.btnTraCuonSach.UseVisualStyleBackColor = true;
            this.btnTraCuonSach.Click += new System.EventHandler(this.btnTraCuonSach_Click);
            // 
            // btnBaoMatSach
            // 
            this.btnBaoMatSach.Location = new System.Drawing.Point(765, 198);
            this.btnBaoMatSach.Name = "btnBaoMatSach";
            this.btnBaoMatSach.Size = new System.Drawing.Size(155, 32);
            this.btnBaoMatSach.TabIndex = 2;
            this.btnBaoMatSach.Text = "Báo mất sách & Bồi thường";
            this.btnBaoMatSach.UseVisualStyleBackColor = true;
            this.btnBaoMatSach.Click += new System.EventHandler(this.btnBaoMatSach_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(930, 198);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(98, 32);
            this.btnThoat.TabIndex = 3;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // frmTraSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1064, 604);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.grpPhieuMuon);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmTraSach";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tra cứu phiếu mượn & Trả sách";
            this.Load += new System.EventHandler(this.frmTraSach_Load);
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpPhieuMuon.ResumeLayout(false);
            this.grpChiTiet.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblMaPM;
        private System.Windows.Forms.TextBox txtMaPhieuMuon;
        private System.Windows.Forms.Label lblDocGia;
        private System.Windows.Forms.TextBox txtDocGia;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.GroupBox grpPhieuMuon;
        private System.Windows.Forms.ListView lsvPhieuMuon;
        private System.Windows.Forms.ColumnHeader colMaPM;
        private System.Windows.Forms.ColumnHeader colMaDG;
        private System.Windows.Forms.ColumnHeader colTenDG;
        private System.Windows.Forms.ColumnHeader colNhanVien;
        private System.Windows.Forms.ColumnHeader colNgayMuon;
        private System.Windows.Forms.ColumnHeader colHanTra;
        private System.Windows.Forms.ColumnHeader colTienDo;
        private System.Windows.Forms.ColumnHeader colTrangThai;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.ListView lsvChiTietMuon;
        private System.Windows.Forms.ColumnHeader colMaCTPM;
        private System.Windows.Forms.ColumnHeader colMaBS;
        private System.Windows.Forms.ColumnHeader colTenSach;
        private System.Windows.Forms.ColumnHeader colGiaBia;
        private System.Windows.Forms.ColumnHeader colHanTraCT;
        private System.Windows.Forms.ColumnHeader colNgayTra;
        private System.Windows.Forms.ColumnHeader colTinhTrangTra;
        private System.Windows.Forms.ColumnHeader colSoNgayTre;
        private System.Windows.Forms.Button btnTraCuonSach;
        private System.Windows.Forms.Button btnBaoMatSach;
        private System.Windows.Forms.Button btnThoat;
    }
}
