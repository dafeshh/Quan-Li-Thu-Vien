namespace QuanLyThuVien
{
    partial class frmDauSach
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
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.lblMaDauSach = new System.Windows.Forms.Label();
            this.txtMaDauSach = new System.Windows.Forms.TextBox();
            this.lblTenSach = new System.Windows.Forms.Label();
            this.txtTenSach = new System.Windows.Forms.TextBox();
            this.lblTheLoai = new System.Windows.Forms.Label();
            this.cboTheLoai = new System.Windows.Forms.ComboBox();
            this.lblTacGia = new System.Windows.Forms.Label();
            this.cboTacGia = new System.Windows.Forms.ComboBox();
            this.lblNXB = new System.Windows.Forms.Label();
            this.cboNXB = new System.Windows.Forms.ComboBox();
            this.lblNamXB = new System.Windows.Forms.Label();
            this.nudNamXB = new System.Windows.Forms.NumericUpDown();
            this.lblGiaBia = new System.Windows.Forms.Label();
            this.txtGiaBia = new System.Windows.Forms.TextBox();
            this.lblSoLuongBanDau = new System.Windows.Forms.Label();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.grpChucNang = new System.Windows.Forms.GroupBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpThongTinChung = new System.Windows.Forms.GroupBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblLocTheLoai = new System.Windows.Forms.Label();
            this.cboLocTheLoai = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.lsvDauSach = new System.Windows.Forms.ListView();
            this.colMaDS = new System.Windows.Forms.ColumnHeader();
            this.colTenSach = new System.Windows.Forms.ColumnHeader();
            this.colTheLoai = new System.Windows.Forms.ColumnHeader();
            this.colTacGia = new System.Windows.Forms.ColumnHeader();
            this.colNXB = new System.Windows.Forms.ColumnHeader();
            this.colNamXB = new System.Windows.Forms.ColumnHeader();
            this.colGiaBia = new System.Windows.Forms.ColumnHeader();
            this.colSLTong = new System.Windows.Forms.ColumnHeader();
            this.colSLSanSang = new System.Windows.Forms.ColumnHeader();
            this.grpBanSach = new System.Windows.Forms.GroupBox();
            this.lsvBanSach = new System.Windows.Forms.ListView();
            this.colMaBS = new System.Windows.Forms.ColumnHeader();
            this.colTinhTrangBS = new System.Windows.Forms.ColumnHeader();
            this.colNgayNhapBS = new System.Windows.Forms.ColumnHeader();
            this.lblNhapThem = new System.Windows.Forms.Label();
            this.nudNhapThem = new System.Windows.Forms.NumericUpDown();
            this.btnNhapThemBanSach = new System.Windows.Forms.Button();
            this.grpChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNamXB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.grpChucNang.SuspendLayout();
            this.grpThongTinChung.SuspendLayout();
            this.grpBanSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNhapThem)).BeginInit();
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
            this.lblTieuDe.Text = "QUẢN LÝ ĐẦU SÁCH & BẢN SÁCH";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.lblMaDauSach);
            this.grpChiTiet.Controls.Add(this.txtMaDauSach);
            this.grpChiTiet.Controls.Add(this.lblTenSach);
            this.grpChiTiet.Controls.Add(this.txtTenSach);
            this.grpChiTiet.Controls.Add(this.lblTheLoai);
            this.grpChiTiet.Controls.Add(this.cboTheLoai);
            this.grpChiTiet.Controls.Add(this.lblTacGia);
            this.grpChiTiet.Controls.Add(this.cboTacGia);
            this.grpChiTiet.Controls.Add(this.lblNXB);
            this.grpChiTiet.Controls.Add(this.cboNXB);
            this.grpChiTiet.Controls.Add(this.lblNamXB);
            this.grpChiTiet.Controls.Add(this.nudNamXB);
            this.grpChiTiet.Controls.Add(this.lblGiaBia);
            this.grpChiTiet.Controls.Add(this.txtGiaBia);
            this.grpChiTiet.Controls.Add(this.lblSoLuongBanDau);
            this.grpChiTiet.Controls.Add(this.nudSoLuong);
            this.grpChiTiet.Controls.Add(this.lblMoTa);
            this.grpChiTiet.Controls.Add(this.txtMoTa);
            this.grpChiTiet.Location = new System.Drawing.Point(12, 52);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(1040, 172);
            this.grpChiTiet.TabIndex = 1;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Thông tin chi tiết";
            // 
            // lblMaDauSach
            // 
            this.lblMaDauSach.AutoSize = true;
            this.lblMaDauSach.Location = new System.Drawing.Point(18, 28);
            this.lblMaDauSach.Name = "lblMaDauSach";
            this.lblMaDauSach.Size = new System.Drawing.Size(79, 13);
            this.lblMaDauSach.TabIndex = 0;
            this.lblMaDauSach.Text = "Mã đầu sách:";
            // 
            // txtMaDauSach
            // 
            this.txtMaDauSach.Location = new System.Drawing.Point(125, 25);
            this.txtMaDauSach.Name = "txtMaDauSach";
            this.txtMaDauSach.ReadOnly = true;
            this.txtMaDauSach.Size = new System.Drawing.Size(350, 20);
            this.txtMaDauSach.TabIndex = 1;
            // 
            // lblTenSach
            // 
            this.lblTenSach.AutoSize = true;
            this.lblTenSach.Location = new System.Drawing.Point(525, 28);
            this.lblTenSach.Name = "lblTenSach";
            this.lblTenSach.Size = new System.Drawing.Size(58, 13);
            this.lblTenSach.TabIndex = 2;
            this.lblTenSach.Text = "Tên sách:";
            // 
            // txtTenSach
            // 
            this.txtTenSach.Location = new System.Drawing.Point(640, 25);
            this.txtTenSach.Name = "txtTenSach";
            this.txtTenSach.Size = new System.Drawing.Size(380, 20);
            this.txtTenSach.TabIndex = 3;
            // 
            // lblTheLoai
            // 
            this.lblTheLoai.AutoSize = true;
            this.lblTheLoai.Location = new System.Drawing.Point(18, 58);
            this.lblTheLoai.Name = "lblTheLoai";
            this.lblTheLoai.Size = new System.Drawing.Size(53, 13);
            this.lblTheLoai.TabIndex = 4;
            this.lblTheLoai.Text = "Thể loại:";
            // 
            // cboTheLoai
            // 
            this.cboTheLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTheLoai.FormattingEnabled = true;
            this.cboTheLoai.Location = new System.Drawing.Point(125, 55);
            this.cboTheLoai.Name = "cboTheLoai";
            this.cboTheLoai.Size = new System.Drawing.Size(350, 21);
            this.cboTheLoai.TabIndex = 5;
            // 
            // lblTacGia
            // 
            this.lblTacGia.AutoSize = true;
            this.lblTacGia.Location = new System.Drawing.Point(525, 58);
            this.lblTacGia.Name = "lblTacGia";
            this.lblTacGia.Size = new System.Drawing.Size(50, 13);
            this.lblTacGia.TabIndex = 6;
            this.lblTacGia.Text = "Tác giả:";
            // 
            // cboTacGia
            // 
            this.cboTacGia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTacGia.FormattingEnabled = true;
            this.cboTacGia.Location = new System.Drawing.Point(640, 55);
            this.cboTacGia.Name = "cboTacGia";
            this.cboTacGia.Size = new System.Drawing.Size(380, 21);
            this.cboTacGia.TabIndex = 7;
            // 
            // lblNXB
            // 
            this.lblNXB.AutoSize = true;
            this.lblNXB.Location = new System.Drawing.Point(18, 88);
            this.lblNXB.Name = "lblNXB";
            this.lblNXB.Size = new System.Drawing.Size(78, 13);
            this.lblNXB.TabIndex = 8;
            this.lblNXB.Text = "Nhà xuất bản:";
            // 
            // cboNXB
            // 
            this.cboNXB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNXB.FormattingEnabled = true;
            this.cboNXB.Location = new System.Drawing.Point(125, 85);
            this.cboNXB.Name = "cboNXB";
            this.cboNXB.Size = new System.Drawing.Size(350, 21);
            this.cboNXB.TabIndex = 9;
            // 
            // lblNamXB
            // 
            this.lblNamXB.AutoSize = true;
            this.lblNamXB.Location = new System.Drawing.Point(525, 88);
            this.lblNamXB.Name = "lblNamXB";
            this.lblNamXB.Size = new System.Drawing.Size(76, 13);
            this.lblNamXB.TabIndex = 10;
            this.lblNamXB.Text = "Năm xuất bản:";
            // 
            // nudNamXB
            // 
            this.nudNamXB.Location = new System.Drawing.Point(640, 86);
            this.nudNamXB.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.nudNamXB.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            this.nudNamXB.Name = "nudNamXB";
            this.nudNamXB.Size = new System.Drawing.Size(120, 20);
            this.nudNamXB.TabIndex = 11;
            this.nudNamXB.Value = new decimal(new int[] { 2024, 0, 0, 0 });
            // 
            // lblGiaBia
            // 
            this.lblGiaBia.AutoSize = true;
            this.lblGiaBia.Location = new System.Drawing.Point(785, 88);
            this.lblGiaBia.Name = "lblGiaBia";
            this.lblGiaBia.Size = new System.Drawing.Size(68, 13);
            this.lblGiaBia.TabIndex = 12;
            this.lblGiaBia.Text = "Giá bìa (đ):";
            // 
            // txtGiaBia
            // 
            this.txtGiaBia.Location = new System.Drawing.Point(870, 85);
            this.txtGiaBia.Name = "txtGiaBia";
            this.txtGiaBia.Size = new System.Drawing.Size(150, 20);
            this.txtGiaBia.TabIndex = 13;
            // 
            // lblSoLuongBanDau
            // 
            this.lblSoLuongBanDau.AutoSize = true;
            this.lblSoLuongBanDau.Location = new System.Drawing.Point(18, 118);
            this.lblSoLuongBanDau.Name = "lblSoLuongBanDau";
            this.lblSoLuongBanDau.Size = new System.Drawing.Size(101, 13);
            this.lblSoLuongBanDau.TabIndex = 14;
            this.lblSoLuongBanDau.Text = "SL bản sách đầu:";
            // 
            // nudSoLuong
            // 
            this.nudSoLuong.Location = new System.Drawing.Point(125, 116);
            this.nudSoLuong.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(120, 20);
            this.nudSoLuong.TabIndex = 15;
            this.nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Location = new System.Drawing.Point(525, 118);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(37, 13);
            this.lblMoTa.TabIndex = 16;
            this.lblMoTa.Text = "Mô tả:";
            // 
            // txtMoTa
            // 
            this.txtMoTa.Location = new System.Drawing.Point(640, 116);
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(380, 44);
            this.txtMoTa.TabIndex = 17;
            // 
            // grpChucNang
            // 
            this.grpChucNang.Controls.Add(this.btnThem);
            this.grpChucNang.Controls.Add(this.btnXoa);
            this.grpChucNang.Controls.Add(this.btnSua);
            this.grpChucNang.Controls.Add(this.btnLuu);
            this.grpChucNang.Controls.Add(this.btnHuy);
            this.grpChucNang.Controls.Add(this.btnThoat);
            this.grpChucNang.Location = new System.Drawing.Point(12, 228);
            this.grpChucNang.Name = "grpChucNang";
            this.grpChucNang.Size = new System.Drawing.Size(1040, 52);
            this.grpChucNang.TabIndex = 2;
            this.grpChucNang.TabStop = false;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(440, 16);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(90, 28);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(538, 16);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(90, 28);
            this.btnXoa.TabIndex = 1;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(636, 16);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(90, 28);
            this.btnSua.TabIndex = 2;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(734, 16);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(90, 28);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(832, 16);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(90, 28);
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(930, 16);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(90, 28);
            this.btnThoat.TabIndex = 5;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // grpThongTinChung
            // 
            this.grpThongTinChung.Controls.Add(this.lblTimKiem);
            this.grpThongTinChung.Controls.Add(this.txtTimKiem);
            this.grpThongTinChung.Controls.Add(this.lblLocTheLoai);
            this.grpThongTinChung.Controls.Add(this.cboLocTheLoai);
            this.grpThongTinChung.Controls.Add(this.btnTimKiem);
            this.grpThongTinChung.Controls.Add(this.lsvDauSach);
            this.grpThongTinChung.Location = new System.Drawing.Point(12, 286);
            this.grpThongTinChung.Name = "grpThongTinChung";
            this.grpThongTinChung.Size = new System.Drawing.Size(710, 322);
            this.grpThongTinChung.TabIndex = 3;
            this.grpThongTinChung.TabStop = false;
            this.grpThongTinChung.Text = "Thông tin chung (Đầu sách - Tô hồng khi hết bản sẵn)";
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(12, 25);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(55, 13);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(72, 22);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(210, 20);
            this.txtTimKiem.TabIndex = 1;
            // 
            // lblLocTheLoai
            // 
            this.lblLocTheLoai.AutoSize = true;
            this.lblLocTheLoai.Location = new System.Drawing.Point(295, 25);
            this.lblLocTheLoai.Name = "lblLocTheLoai";
            this.lblLocTheLoai.Size = new System.Drawing.Size(53, 13);
            this.lblLocTheLoai.TabIndex = 2;
            this.lblLocTheLoai.Text = "Thể loại:";
            // 
            // cboLocTheLoai
            // 
            this.cboLocTheLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTheLoai.FormattingEnabled = true;
            this.cboLocTheLoai.Location = new System.Drawing.Point(354, 22);
            this.cboLocTheLoai.Name = "cboLocTheLoai";
            this.cboLocTheLoai.Size = new System.Drawing.Size(220, 21);
            this.cboLocTheLoai.TabIndex = 3;
            this.cboLocTheLoai.SelectedIndexChanged += new System.EventHandler(this.cboLocTheLoai_SelectedIndexChanged);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(585, 20);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(110, 24);
            this.btnTimKiem.TabIndex = 4;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // lsvDauSach
            // 
            this.lsvDauSach.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMaDS,
            this.colTenSach,
            this.colTheLoai,
            this.colTacGia,
            this.colNXB,
            this.colNamXB,
            this.colGiaBia,
            this.colSLTong,
            this.colSLSanSang});
            this.lsvDauSach.FullRowSelect = true;
            this.lsvDauSach.GridLines = true;
            this.lsvDauSach.HideSelection = false;
            this.lsvDauSach.Location = new System.Drawing.Point(12, 52);
            this.lsvDauSach.MultiSelect = false;
            this.lsvDauSach.Name = "lsvDauSach";
            this.lsvDauSach.Size = new System.Drawing.Size(686, 258);
            this.lsvDauSach.TabIndex = 5;
            this.lsvDauSach.UseCompatibleStateImageBehavior = false;
            this.lsvDauSach.View = System.Windows.Forms.View.Details;
            this.lsvDauSach.SelectedIndexChanged += new System.EventHandler(this.lsvDauSach_SelectedIndexChanged);
            // 
            // colMaDS
            // 
            this.colMaDS.Text = "Mã đầu sách";
            this.colMaDS.Width = 85;
            // 
            // colTenSach
            // 
            this.colTenSach.Text = "Tên sách";
            this.colTenSach.Width = 155;
            // 
            // colTheLoai
            // 
            this.colTheLoai.Text = "Thể loại";
            this.colTheLoai.Width = 100;
            // 
            // colTacGia
            // 
            this.colTacGia.Text = "Tác giả";
            this.colTacGia.Width = 100;
            // 
            // colNXB
            // 
            this.colNXB.Text = "NXB";
            this.colNXB.Width = 90;
            // 
            // colNamXB
            // 
            this.colNamXB.Text = "Năm XB";
            this.colNamXB.Width = 55;
            // 
            // colGiaBia
            // 
            this.colGiaBia.Text = "Giá bìa";
            this.colGiaBia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colGiaBia.Width = 75;
            // 
            // colSLTong
            // 
            this.colSLTong.Text = "Tổng";
            this.colSLTong.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colSLTong.Width = 45;
            // 
            // colSLSanSang
            // 
            this.colSLSanSang.Text = "Sẵn";
            this.colSLSanSang.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colSLSanSang.Width = 45;
            // 
            // grpBanSach
            // 
            this.grpBanSach.Controls.Add(this.lsvBanSach);
            this.grpBanSach.Controls.Add(this.lblNhapThem);
            this.grpBanSach.Controls.Add(this.nudNhapThem);
            this.grpBanSach.Controls.Add(this.btnNhapThemBanSach);
            this.grpBanSach.Location = new System.Drawing.Point(728, 286);
            this.grpBanSach.Name = "grpBanSach";
            this.grpBanSach.Size = new System.Drawing.Size(324, 322);
            this.grpBanSach.TabIndex = 4;
            this.grpBanSach.TabStop = false;
            this.grpBanSach.Text = "Danh sách bản sách vật lý";
            // 
            // lsvBanSach
            // 
            this.lsvBanSach.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMaBS,
            this.colTinhTrangBS,
            this.colNgayNhapBS});
            this.lsvBanSach.FullRowSelect = true;
            this.lsvBanSach.GridLines = true;
            this.lsvBanSach.HideSelection = false;
            this.lsvBanSach.Location = new System.Drawing.Point(10, 22);
            this.lsvBanSach.MultiSelect = false;
            this.lsvBanSach.Name = "lsvBanSach";
            this.lsvBanSach.Size = new System.Drawing.Size(304, 248);
            this.lsvBanSach.TabIndex = 0;
            this.lsvBanSach.UseCompatibleStateImageBehavior = false;
            this.lsvBanSach.View = System.Windows.Forms.View.Details;
            // 
            // colMaBS
            // 
            this.colMaBS.Text = "Mã bản sách";
            this.colMaBS.Width = 105;
            // 
            // colTinhTrangBS
            // 
            this.colTinhTrangBS.Text = "Tình trạng";
            this.colTinhTrangBS.Width = 95;
            // 
            // colNgayNhapBS
            // 
            this.colNgayNhapBS.Text = "Ngày nhập";
            this.colNgayNhapBS.Width = 90;
            // 
            // lblNhapThem
            // 
            this.lblNhapThem.AutoSize = true;
            this.lblNhapThem.Location = new System.Drawing.Point(10, 285);
            this.lblNhapThem.Name = "lblNhapThem";
            this.lblNhapThem.Size = new System.Drawing.Size(61, 13);
            this.lblNhapThem.TabIndex = 1;
            this.lblNhapThem.Text = "Nhập thêm:";
            // 
            // nudNhapThem
            // 
            this.nudNhapThem.Location = new System.Drawing.Point(78, 282);
            this.nudNhapThem.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            this.nudNhapThem.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudNhapThem.Name = "nudNhapThem";
            this.nudNhapThem.Size = new System.Drawing.Size(65, 20);
            this.nudNhapThem.TabIndex = 2;
            this.nudNhapThem.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnNhapThemBanSach
            // 
            this.btnNhapThemBanSach.Location = new System.Drawing.Point(155, 279);
            this.btnNhapThemBanSach.Name = "btnNhapThemBanSach";
            this.btnNhapThemBanSach.Size = new System.Drawing.Size(159, 28);
            this.btnNhapThemBanSach.TabIndex = 3;
            this.btnNhapThemBanSach.Text = "Nhập thêm bản sách";
            this.btnNhapThemBanSach.UseVisualStyleBackColor = true;
            this.btnNhapThemBanSach.Click += new System.EventHandler(this.btnNhapThemBanSach_Click);
            // 
            // frmDauSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1064, 620);
            this.Controls.Add(this.grpBanSach);
            this.Controls.Add(this.grpThongTinChung);
            this.Controls.Add(this.grpChucNang);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmDauSach";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Đầu sách & Bản sách";
            this.Load += new System.EventHandler(this.frmDauSach_Load);
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNamXB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.grpChucNang.ResumeLayout(false);
            this.grpThongTinChung.ResumeLayout(false);
            this.grpThongTinChung.PerformLayout();
            this.grpBanSach.ResumeLayout(false);
            this.grpBanSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNhapThem)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.Label lblMaDauSach;
        private System.Windows.Forms.TextBox txtMaDauSach;
        private System.Windows.Forms.Label lblTenSach;
        private System.Windows.Forms.TextBox txtTenSach;
        private System.Windows.Forms.Label lblTheLoai;
        private System.Windows.Forms.ComboBox cboTheLoai;
        private System.Windows.Forms.Label lblTacGia;
        private System.Windows.Forms.ComboBox cboTacGia;
        private System.Windows.Forms.Label lblNXB;
        private System.Windows.Forms.ComboBox cboNXB;
        private System.Windows.Forms.Label lblNamXB;
        private System.Windows.Forms.NumericUpDown nudNamXB;
        private System.Windows.Forms.Label lblGiaBia;
        private System.Windows.Forms.TextBox txtGiaBia;
        private System.Windows.Forms.Label lblSoLuongBanDau;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.GroupBox grpChucNang;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.GroupBox grpThongTinChung;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblLocTheLoai;
        private System.Windows.Forms.ComboBox cboLocTheLoai;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.ListView lsvDauSach;
        private System.Windows.Forms.ColumnHeader colMaDS;
        private System.Windows.Forms.ColumnHeader colTenSach;
        private System.Windows.Forms.ColumnHeader colTheLoai;
        private System.Windows.Forms.ColumnHeader colTacGia;
        private System.Windows.Forms.ColumnHeader colNXB;
        private System.Windows.Forms.ColumnHeader colNamXB;
        private System.Windows.Forms.ColumnHeader colGiaBia;
        private System.Windows.Forms.ColumnHeader colSLTong;
        private System.Windows.Forms.ColumnHeader colSLSanSang;
        private System.Windows.Forms.GroupBox grpBanSach;
        private System.Windows.Forms.ListView lsvBanSach;
        private System.Windows.Forms.ColumnHeader colMaBS;
        private System.Windows.Forms.ColumnHeader colTinhTrangBS;
        private System.Windows.Forms.ColumnHeader colNgayNhapBS;
        private System.Windows.Forms.Label lblNhapThem;
        private System.Windows.Forms.NumericUpDown nudNhapThem;
        private System.Windows.Forms.Button btnNhapThemBanSach;
    }
}
