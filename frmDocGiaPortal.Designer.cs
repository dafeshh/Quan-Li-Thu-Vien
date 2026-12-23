namespace QuanLyThuVien
{
    partial class frmDocGiaPortal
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
            this.lblChaoMung = new System.Windows.Forms.Label();
            this.btnDoiMatKhau = new System.Windows.Forms.Button();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.tabPortal = new System.Windows.Forms.TabControl();
            this.tpTraCuu = new System.Windows.Forms.TabPage();
            this.lblTimSach = new System.Windows.Forms.Label();
            this.txtTimSach = new System.Windows.Forms.TextBox();
            this.cboTheLoai = new System.Windows.Forms.ComboBox();
            this.btnTimSach = new System.Windows.Forms.Button();
            this.lsvTraCuu = new System.Windows.Forms.ListView();
            this.colMaDS = new System.Windows.Forms.ColumnHeader();
            this.colTenSach = new System.Windows.Forms.ColumnHeader();
            this.colTheLoai = new System.Windows.Forms.ColumnHeader();
            this.colTacGia = new System.Windows.Forms.ColumnHeader();
            this.colNXB = new System.Windows.Forms.ColumnHeader();
            this.colSLSanSang = new System.Windows.Forms.ColumnHeader();
            this.tpDangMuon = new System.Windows.Forms.TabPage();
            this.lsvDangMuon = new System.Windows.Forms.ListView();
            this.colDMMaPM = new System.Windows.Forms.ColumnHeader();
            this.colDMMaBS = new System.Windows.Forms.ColumnHeader();
            this.colDMTenSach = new System.Windows.Forms.ColumnHeader();
            this.colDMNgayMuon = new System.Windows.Forms.ColumnHeader();
            this.colDMHanTra = new System.Windows.Forms.ColumnHeader();
            this.colDMTrangThai = new System.Windows.Forms.ColumnHeader();
            this.tpLichSuPhat = new System.Windows.Forms.TabPage();
            this.grpLichSu = new System.Windows.Forms.GroupBox();
            this.lsvLichSu = new System.Windows.Forms.ListView();
            this.colLSMaPM = new System.Windows.Forms.ColumnHeader();
            this.colLSMaBS = new System.Windows.Forms.ColumnHeader();
            this.colLSTenSach = new System.Windows.Forms.ColumnHeader();
            this.colLSNgayMuon = new System.Windows.Forms.ColumnHeader();
            this.colLSNgayTra = new System.Windows.Forms.ColumnHeader();
            this.colLSTinhTrang = new System.Windows.Forms.ColumnHeader();
            this.grpPhat = new System.Windows.Forms.GroupBox();
            this.lsvPhat = new System.Windows.Forms.ListView();
            this.colPPMa = new System.Windows.Forms.ColumnHeader();
            this.colPPMaPM = new System.Windows.Forms.ColumnHeader();
            this.colPPLoai = new System.Windows.Forms.ColumnHeader();
            this.colPPSoTien = new System.Windows.Forms.ColumnHeader();
            this.colPPLyDo = new System.Windows.Forms.ColumnHeader();
            this.colPPTrangThai = new System.Windows.Forms.ColumnHeader();
            this.tpCaNhan = new System.Windows.Forms.TabPage();
            this.grpCaNhan = new System.Windows.Forms.GroupBox();
            this.lblMaDG = new System.Windows.Forms.Label();
            this.txtMaDG = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.btnCapNhatCaNhan = new System.Windows.Forms.Button();
            this.tabPortal.SuspendLayout();
            this.tpTraCuu.SuspendLayout();
            this.tpDangMuon.SuspendLayout();
            this.tpLichSuPhat.SuspendLayout();
            this.grpLichSu.SuspendLayout();
            this.grpPhat.SuspendLayout();
            this.tpCaNhan.SuspendLayout();
            this.grpCaNhan.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.lblTieuDe.Location = new System.Drawing.Point(12, 8);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(540, 36);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "CỔNG THÔNG TIN ĐỘC GIẢ";
            // 
            // lblChaoMung
            // 
            this.lblChaoMung.AutoSize = true;
            this.lblChaoMung.Location = new System.Drawing.Point(15, 48);
            this.lblChaoMung.Name = "lblChaoMung";
            this.lblChaoMung.Size = new System.Drawing.Size(120, 13);
            this.lblChaoMung.TabIndex = 1;
            this.lblChaoMung.Text = "Xin chào độc giả...";
            // 
            // btnDoiMatKhau
            // 
            this.btnDoiMatKhau.Location = new System.Drawing.Point(710, 14);
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Size = new System.Drawing.Size(110, 28);
            this.btnDoiMatKhau.TabIndex = 2;
            this.btnDoiMatKhau.Text = "Đổi mật khẩu";
            this.btnDoiMatKhau.UseVisualStyleBackColor = true;
            this.btnDoiMatKhau.Click += new System.EventHandler(this.btnDoiMatKhau_Click);
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Location = new System.Drawing.Point(828, 14);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(100, 28);
            this.btnDangXuat.TabIndex = 3;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // tabPortal
            // 
            this.tabPortal.Controls.Add(this.tpTraCuu);
            this.tabPortal.Controls.Add(this.tpDangMuon);
            this.tabPortal.Controls.Add(this.tpLichSuPhat);
            this.tabPortal.Controls.Add(this.tpCaNhan);
            this.tabPortal.Location = new System.Drawing.Point(12, 70);
            this.tabPortal.Name = "tabPortal";
            this.tabPortal.SelectedIndex = 0;
            this.tabPortal.Size = new System.Drawing.Size(916, 486);
            this.tabPortal.TabIndex = 4;
            // 
            // tpTraCuu
            // 
            this.tpTraCuu.Controls.Add(this.lblTimSach);
            this.tpTraCuu.Controls.Add(this.txtTimSach);
            this.tpTraCuu.Controls.Add(this.cboTheLoai);
            this.tpTraCuu.Controls.Add(this.btnTimSach);
            this.tpTraCuu.Controls.Add(this.lsvTraCuu);
            this.tpTraCuu.Location = new System.Drawing.Point(4, 22);
            this.tpTraCuu.Name = "tpTraCuu";
            this.tpTraCuu.Size = new System.Drawing.Size(908, 460);
            this.tpTraCuu.TabIndex = 0;
            this.tpTraCuu.Text = "Tra cứu sách";
            this.tpTraCuu.UseVisualStyleBackColor = true;
            // 
            // lblTimSach
            // 
            this.lblTimSach.AutoSize = true;
            this.lblTimSach.Location = new System.Drawing.Point(14, 18);
            this.lblTimSach.Name = "lblTimSach";
            this.lblTimSach.Size = new System.Drawing.Size(116, 13);
            this.lblTimSach.TabIndex = 0;
            this.lblTimSach.Text = "Tên sách / Tác giả:";
            // 
            // txtTimSach
            // 
            this.txtTimSach.Location = new System.Drawing.Point(135, 15);
            this.txtTimSach.Name = "txtTimSach";
            this.txtTimSach.Size = new System.Drawing.Size(260, 20);
            this.txtTimSach.TabIndex = 1;
            // 
            // cboTheLoai
            // 
            this.cboTheLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTheLoai.FormattingEnabled = true;
            this.cboTheLoai.Location = new System.Drawing.Point(408, 15);
            this.cboTheLoai.Name = "cboTheLoai";
            this.cboTheLoai.Size = new System.Drawing.Size(220, 21);
            this.cboTheLoai.TabIndex = 2;
            // 
            // btnTimSach
            // 
            this.btnTimSach.Location = new System.Drawing.Point(640, 13);
            this.btnTimSach.Name = "btnTimSach";
            this.btnTimSach.Size = new System.Drawing.Size(100, 25);
            this.btnTimSach.TabIndex = 3;
            this.btnTimSach.Text = "Tìm kiếm";
            this.btnTimSach.UseVisualStyleBackColor = true;
            this.btnTimSach.Click += new System.EventHandler(this.btnTimSach_Click);
            // 
            // lsvTraCuu
            // 
            this.lsvTraCuu.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMaDS,
            this.colTenSach,
            this.colTheLoai,
            this.colTacGia,
            this.colNXB,
            this.colSLSanSang});
            this.lsvTraCuu.FullRowSelect = true;
            this.lsvTraCuu.GridLines = true;
            this.lsvTraCuu.Location = new System.Drawing.Point(14, 48);
            this.lsvTraCuu.MultiSelect = false;
            this.lsvTraCuu.Name = "lsvTraCuu";
            this.lsvTraCuu.Size = new System.Drawing.Size(880, 398);
            this.lsvTraCuu.TabIndex = 4;
            this.lsvTraCuu.UseCompatibleStateImageBehavior = false;
            this.lsvTraCuu.View = System.Windows.Forms.View.Details;
            // 
            // colMaDS
            // 
            this.colMaDS.Text = "Mã đầu sách";
            this.colMaDS.Width = 95;
            // 
            // colTenSach
            // 
            this.colTenSach.Text = "Tên sách";
            this.colTenSach.Width = 230;
            // 
            // colTheLoai
            // 
            this.colTheLoai.Text = "Thể loại";
            this.colTheLoai.Width = 140;
            // 
            // colTacGia
            // 
            this.colTacGia.Text = "Tác giả";
            this.colTacGia.Width = 145;
            // 
            // colNXB
            // 
            this.colNXB.Text = "Nhà xuất bản";
            this.colNXB.Width = 155;
            // 
            // colSLSanSang
            // 
            this.colSLSanSang.Text = "Số bản sẵn";
            this.colSLSanSang.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colSLSanSang.Width = 95;
            // 
            // tpDangMuon
            // 
            this.tpDangMuon.Controls.Add(this.lsvDangMuon);
            this.tpDangMuon.Location = new System.Drawing.Point(4, 22);
            this.tpDangMuon.Name = "tpDangMuon";
            this.tpDangMuon.Size = new System.Drawing.Size(908, 460);
            this.tpDangMuon.TabIndex = 1;
            this.tpDangMuon.Text = "Sách đang mượn & Hạn trả";
            this.tpDangMuon.UseVisualStyleBackColor = true;
            // 
            // lsvDangMuon
            // 
            this.lsvDangMuon.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colDMMaPM,
            this.colDMMaBS,
            this.colDMTenSach,
            this.colDMNgayMuon,
            this.colDMHanTra,
            this.colDMTrangThai});
            this.lsvDangMuon.FullRowSelect = true;
            this.lsvDangMuon.GridLines = true;
            this.lsvDangMuon.Location = new System.Drawing.Point(14, 14);
            this.lsvDangMuon.MultiSelect = false;
            this.lsvDangMuon.Name = "lsvDangMuon";
            this.lsvDangMuon.Size = new System.Drawing.Size(880, 432);
            this.lsvDangMuon.TabIndex = 0;
            this.lsvDangMuon.UseCompatibleStateImageBehavior = false;
            this.lsvDangMuon.View = System.Windows.Forms.View.Details;
            // 
            // colDMMaPM
            // 
            this.colDMMaPM.Text = "Mã phiếu mượn";
            this.colDMMaPM.Width = 115;
            // 
            // colDMMaBS
            // 
            this.colDMMaBS.Text = "Mã bản sách";
            this.colDMMaBS.Width = 115;
            // 
            // colDMTenSach
            // 
            this.colDMTenSach.Text = "Tên sách";
            this.colDMTenSach.Width = 280;
            // 
            // colDMNgayMuon
            // 
            this.colDMNgayMuon.Text = "Ngày mượn";
            this.colDMNgayMuon.Width = 110;
            // 
            // colDMHanTra
            // 
            this.colDMHanTra.Text = "Hạn trả";
            this.colDMHanTra.Width = 110;
            // 
            // colDMTrangThai
            // 
            this.colDMTrangThai.Text = "Tình trạng";
            this.colDMTrangThai.Width = 130;
            // 
            // tpLichSuPhat
            // 
            this.tpLichSuPhat.Controls.Add(this.grpPhat);
            this.tpLichSuPhat.Controls.Add(this.grpLichSu);
            this.tpLichSuPhat.Location = new System.Drawing.Point(4, 22);
            this.tpLichSuPhat.Name = "tpLichSuPhat";
            this.tpLichSuPhat.Size = new System.Drawing.Size(908, 460);
            this.tpLichSuPhat.TabIndex = 2;
            this.tpLichSuPhat.Text = "Lịch sử mượn/trả & Khoản phạt";
            this.tpLichSuPhat.UseVisualStyleBackColor = true;
            // 
            // grpLichSu
            // 
            this.grpLichSu.Controls.Add(this.lsvLichSu);
            this.grpLichSu.Location = new System.Drawing.Point(10, 10);
            this.grpLichSu.Name = "grpLichSu";
            this.grpLichSu.Size = new System.Drawing.Size(888, 225);
            this.grpLichSu.TabIndex = 0;
            this.grpLichSu.TabStop = false;
            this.grpLichSu.Text = "Lịch sử mượn / trả";
            // 
            // lsvLichSu
            // 
            this.lsvLichSu.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colLSMaPM,
            this.colLSMaBS,
            this.colLSTenSach,
            this.colLSNgayMuon,
            this.colLSNgayTra,
            this.colLSTinhTrang});
            this.lsvLichSu.FullRowSelect = true;
            this.lsvLichSu.GridLines = true;
            this.lsvLichSu.Location = new System.Drawing.Point(10, 20);
            this.lsvLichSu.MultiSelect = false;
            this.lsvLichSu.Name = "lsvLichSu";
            this.lsvLichSu.Size = new System.Drawing.Size(868, 195);
            this.lsvLichSu.TabIndex = 0;
            this.lsvLichSu.UseCompatibleStateImageBehavior = false;
            this.lsvLichSu.View = System.Windows.Forms.View.Details;
            // 
            // colLSMaPM
            // 
            this.colLSMaPM.Text = "Mã phiếu";
            this.colLSMaPM.Width = 105;
            // 
            // colLSMaBS
            // 
            this.colLSMaBS.Text = "Mã bản sách";
            this.colLSMaBS.Width = 105;
            // 
            // colLSTenSach
            // 
            this.colLSTenSach.Text = "Tên sách";
            this.colLSTenSach.Width = 270;
            // 
            // colLSNgayMuon
            // 
            this.colLSNgayMuon.Text = "Ngày mượn";
            this.colLSNgayMuon.Width = 100;
            // 
            // colLSNgayTra
            // 
            this.colLSNgayTra.Text = "Ngày trả";
            this.colLSNgayTra.Width = 100;
            // 
            // colLSTinhTrang
            // 
            this.colLSTinhTrang.Text = "Tình trạng";
            this.colLSTinhTrang.Width = 120;
            // 
            // grpPhat
            // 
            this.grpPhat.Controls.Add(this.lsvPhat);
            this.grpPhat.Location = new System.Drawing.Point(10, 240);
            this.grpPhat.Name = "grpPhat";
            this.grpPhat.Size = new System.Drawing.Size(888, 210);
            this.grpPhat.TabIndex = 1;
            this.grpPhat.TabStop = false;
            this.grpPhat.Text = "Các khoản phạt / bồi thường";
            // 
            // lsvPhat
            // 
            this.lsvPhat.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPPMa,
            this.colPPMaPM,
            this.colPPLoai,
            this.colPPSoTien,
            this.colPPLyDo,
            this.colPPTrangThai});
            this.lsvPhat.FullRowSelect = true;
            this.lsvPhat.GridLines = true;
            this.lsvPhat.Location = new System.Drawing.Point(10, 20);
            this.lsvPhat.MultiSelect = false;
            this.lsvPhat.Name = "lsvPhat";
            this.lsvPhat.Size = new System.Drawing.Size(868, 180);
            this.lsvPhat.TabIndex = 0;
            this.lsvPhat.UseCompatibleStateImageBehavior = false;
            this.lsvPhat.View = System.Windows.Forms.View.Details;
            // 
            // colPPMa
            // 
            this.colPPMa.Text = "Mã phạt";
            this.colPPMa.Width = 75;
            // 
            // colPPMaPM
            // 
            this.colPPMaPM.Text = "Mã phiếu mượn";
            this.colPPMaPM.Width = 110;
            // 
            // colPPLoai
            // 
            this.colPPLoai.Text = "Loại phạt";
            this.colPPLoai.Width = 95;
            // 
            // colPPSoTien
            // 
            this.colPPSoTien.Text = "Số tiền (đ)";
            this.colPPSoTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colPPSoTien.Width = 105;
            // 
            // colPPLyDo
            // 
            this.colPPLyDo.Text = "Lý do";
            this.colPPLyDo.Width = 330;
            // 
            // colPPTrangThai
            // 
            this.colPPTrangThai.Text = "Thanh toán";
            this.colPPTrangThai.Width = 125;
            // 
            // tpCaNhan
            // 
            this.tpCaNhan.Controls.Add(this.grpCaNhan);
            this.tpCaNhan.Location = new System.Drawing.Point(4, 22);
            this.tpCaNhan.Name = "tpCaNhan";
            this.tpCaNhan.Size = new System.Drawing.Size(908, 460);
            this.tpCaNhan.TabIndex = 3;
            this.tpCaNhan.Text = "Thông tin cá nhân";
            this.tpCaNhan.UseVisualStyleBackColor = true;
            // 
            // grpCaNhan
            // 
            this.grpCaNhan.Controls.Add(this.lblMaDG);
            this.grpCaNhan.Controls.Add(this.txtMaDG);
            this.grpCaNhan.Controls.Add(this.lblHoTen);
            this.grpCaNhan.Controls.Add(this.txtHoTen);
            this.grpCaNhan.Controls.Add(this.lblSDT);
            this.grpCaNhan.Controls.Add(this.txtSDT);
            this.grpCaNhan.Controls.Add(this.lblDiaChi);
            this.grpCaNhan.Controls.Add(this.txtDiaChi);
            this.grpCaNhan.Controls.Add(this.btnCapNhatCaNhan);
            this.grpCaNhan.Location = new System.Drawing.Point(20, 20);
            this.grpCaNhan.Name = "grpCaNhan";
            this.grpCaNhan.Size = new System.Drawing.Size(520, 220);
            this.grpCaNhan.TabIndex = 0;
            this.grpCaNhan.TabStop = false;
            this.grpCaNhan.Text = "Cập nhật SĐT & Địa chỉ cá nhân";
            // 
            // lblMaDG
            // 
            this.lblMaDG.AutoSize = true;
            this.lblMaDG.Location = new System.Drawing.Point(20, 32);
            this.lblMaDG.Name = "lblMaDG";
            this.lblMaDG.Size = new System.Drawing.Size(66, 13);
            this.lblMaDG.TabIndex = 0;
            this.lblMaDG.Text = "Mã độc giả:";
            // 
            // txtMaDG
            // 
            this.txtMaDG.Location = new System.Drawing.Point(130, 29);
            this.txtMaDG.Name = "txtMaDG";
            this.txtMaDG.ReadOnly = true;
            this.txtMaDG.Size = new System.Drawing.Size(360, 20);
            this.txtMaDG.TabIndex = 1;
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(20, 66);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(46, 13);
            this.lblHoTen.TabIndex = 2;
            this.lblHoTen.Text = "Họ tên:";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(130, 63);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.ReadOnly = true;
            this.txtHoTen.Size = new System.Drawing.Size(360, 20);
            this.txtHoTen.TabIndex = 3;
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(20, 100);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(73, 13);
            this.lblSDT.TabIndex = 4;
            this.lblSDT.Text = "Số điện thoại:";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(130, 97);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(360, 20);
            this.txtSDT.TabIndex = 5;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Location = new System.Drawing.Point(20, 134);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(43, 13);
            this.lblDiaChi.TabIndex = 6;
            this.lblDiaChi.Text = "Địa chỉ:";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(130, 131);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(360, 20);
            this.txtDiaChi.TabIndex = 7;
            // 
            // btnCapNhatCaNhan
            // 
            this.btnCapNhatCaNhan.Location = new System.Drawing.Point(340, 170);
            this.btnCapNhatCaNhan.Name = "btnCapNhatCaNhan";
            this.btnCapNhatCaNhan.Size = new System.Drawing.Size(150, 30);
            this.btnCapNhatCaNhan.TabIndex = 8;
            this.btnCapNhatCaNhan.Text = "Lưu thông tin cá nhân";
            this.btnCapNhatCaNhan.UseVisualStyleBackColor = true;
            this.btnCapNhatCaNhan.Click += new System.EventHandler(this.btnCapNhatCaNhan_Click);
            // 
            // frmDocGiaPortal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 568);
            this.Controls.Add(this.tabPortal);
            this.Controls.Add(this.btnDangXuat);
            this.Controls.Add(this.btnDoiMatKhau);
            this.Controls.Add(this.lblChaoMung);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmDocGiaPortal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cổng thông tin Độc giả - Quản lý Thư viện Tư nhân";
            this.Load += new System.EventHandler(this.frmDocGiaPortal_Load);
            this.tabPortal.ResumeLayout(false);
            this.tpTraCuu.ResumeLayout(false);
            this.tpTraCuu.PerformLayout();
            this.tpDangMuon.ResumeLayout(false);
            this.tpLichSuPhat.ResumeLayout(false);
            this.grpLichSu.ResumeLayout(false);
            this.grpPhat.ResumeLayout(false);
            this.tpCaNhan.ResumeLayout(false);
            this.grpCaNhan.ResumeLayout(false);
            this.grpCaNhan.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblChaoMung;
        private System.Windows.Forms.Button btnDoiMatKhau;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.TabControl tabPortal;
        private System.Windows.Forms.TabPage tpTraCuu;
        private System.Windows.Forms.Label lblTimSach;
        private System.Windows.Forms.TextBox txtTimSach;
        private System.Windows.Forms.ComboBox cboTheLoai;
        private System.Windows.Forms.Button btnTimSach;
        private System.Windows.Forms.ListView lsvTraCuu;
        private System.Windows.Forms.ColumnHeader colMaDS;
        private System.Windows.Forms.ColumnHeader colTenSach;
        private System.Windows.Forms.ColumnHeader colTheLoai;
        private System.Windows.Forms.ColumnHeader colTacGia;
        private System.Windows.Forms.ColumnHeader colNXB;
        private System.Windows.Forms.ColumnHeader colSLSanSang;
        private System.Windows.Forms.TabPage tpDangMuon;
        private System.Windows.Forms.ListView lsvDangMuon;
        private System.Windows.Forms.ColumnHeader colDMMaPM;
        private System.Windows.Forms.ColumnHeader colDMMaBS;
        private System.Windows.Forms.ColumnHeader colDMTenSach;
        private System.Windows.Forms.ColumnHeader colDMNgayMuon;
        private System.Windows.Forms.ColumnHeader colDMHanTra;
        private System.Windows.Forms.ColumnHeader colDMTrangThai;
        private System.Windows.Forms.TabPage tpLichSuPhat;
        private System.Windows.Forms.GroupBox grpLichSu;
        private System.Windows.Forms.ListView lsvLichSu;
        private System.Windows.Forms.ColumnHeader colLSMaPM;
        private System.Windows.Forms.ColumnHeader colLSMaBS;
        private System.Windows.Forms.ColumnHeader colLSTenSach;
        private System.Windows.Forms.ColumnHeader colLSNgayMuon;
        private System.Windows.Forms.ColumnHeader colLSNgayTra;
        private System.Windows.Forms.ColumnHeader colLSTinhTrang;
        private System.Windows.Forms.GroupBox grpPhat;
        private System.Windows.Forms.ListView lsvPhat;
        private System.Windows.Forms.ColumnHeader colPPMa;
        private System.Windows.Forms.ColumnHeader colPPMaPM;
        private System.Windows.Forms.ColumnHeader colPPLoai;
        private System.Windows.Forms.ColumnHeader colPPSoTien;
        private System.Windows.Forms.ColumnHeader colPPLyDo;
        private System.Windows.Forms.ColumnHeader colPPTrangThai;
        private System.Windows.Forms.TabPage tpCaNhan;
        private System.Windows.Forms.GroupBox grpCaNhan;
        private System.Windows.Forms.Label lblMaDG;
        private System.Windows.Forms.TextBox txtMaDG;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Button btnCapNhatCaNhan;
    }
}
