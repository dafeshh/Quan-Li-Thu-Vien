namespace QuanLyThuVien
{
    partial class frmDanhMuc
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
            this.tabDanhMuc = new System.Windows.Forms.TabControl();
            this.tpTheLoai = new System.Windows.Forms.TabPage();
            this.tpTacGia = new System.Windows.Forms.TabPage();
            this.tpNXB = new System.Windows.Forms.TabPage();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.lblMa = new System.Windows.Forms.Label();
            this.txtMa = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblMoTaHoacDiaChi = new System.Windows.Forms.Label();
            this.txtMoTaHoacDiaChi = new System.Windows.Forms.TextBox();
            this.lblSoDienThoai = new System.Windows.Forms.Label();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.grpChucNang = new System.Windows.Forms.GroupBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpThongTinChung = new System.Windows.Forms.GroupBox();
            this.lsvDanhMuc = new System.Windows.Forms.ListView();
            this.colMa = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTen = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colThongTinThem = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSDT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabDanhMuc.SuspendLayout();
            this.grpChiTiet.SuspendLayout();
            this.grpChucNang.SuspendLayout();
            this.grpThongTinChung.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1296, 71);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ DANH MỤC THƯ VIỆN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabDanhMuc
            // 
            this.tabDanhMuc.Controls.Add(this.tpTheLoai);
            this.tabDanhMuc.Controls.Add(this.tpTacGia);
            this.tabDanhMuc.Controls.Add(this.tpNXB);
            this.tabDanhMuc.Location = new System.Drawing.Point(18, 80);
            this.tabDanhMuc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabDanhMuc.Name = "tabDanhMuc";
            this.tabDanhMuc.SelectedIndex = 0;
            this.tabDanhMuc.Size = new System.Drawing.Size(1260, 43);
            this.tabDanhMuc.TabIndex = 1;
            this.tabDanhMuc.SelectedIndexChanged += new System.EventHandler(this.tabDanhMuc_SelectedIndexChanged);
            // 
            // tpTheLoai
            // 
            this.tpTheLoai.Location = new System.Drawing.Point(4, 29);
            this.tpTheLoai.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tpTheLoai.Name = "tpTheLoai";
            this.tpTheLoai.Size = new System.Drawing.Size(1252, 10);
            this.tpTheLoai.TabIndex = 0;
            this.tpTheLoai.Text = "Thể loại";
            this.tpTheLoai.UseVisualStyleBackColor = true;
            // 
            // tpTacGia
            // 
            this.tpTacGia.Location = new System.Drawing.Point(4, 29);
            this.tpTacGia.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tpTacGia.Name = "tpTacGia";
            this.tpTacGia.Size = new System.Drawing.Size(1252, 10);
            this.tpTacGia.TabIndex = 1;
            this.tpTacGia.Text = "Tác giả";
            this.tpTacGia.UseVisualStyleBackColor = true;
            // 
            // tpNXB
            // 
            this.tpNXB.Location = new System.Drawing.Point(4, 29);
            this.tpNXB.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tpNXB.Name = "tpNXB";
            this.tpNXB.Size = new System.Drawing.Size(1252, 10);
            this.tpNXB.TabIndex = 2;
            this.tpNXB.Text = "Nhà xuất bản";
            this.tpNXB.UseVisualStyleBackColor = true;
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.lblMa);
            this.grpChiTiet.Controls.Add(this.txtMa);
            this.grpChiTiet.Controls.Add(this.lblTen);
            this.grpChiTiet.Controls.Add(this.txtTen);
            this.grpChiTiet.Controls.Add(this.lblMoTaHoacDiaChi);
            this.grpChiTiet.Controls.Add(this.txtMoTaHoacDiaChi);
            this.grpChiTiet.Controls.Add(this.lblSoDienThoai);
            this.grpChiTiet.Controls.Add(this.txtSoDienThoai);
            this.grpChiTiet.Location = new System.Drawing.Point(18, 132);
            this.grpChiTiet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpChiTiet.Size = new System.Drawing.Size(1260, 169);
            this.grpChiTiet.TabIndex = 2;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Thông tin chi tiết";
            // 
            // lblMa
            // 
            this.lblMa.AutoSize = true;
            this.lblMa.Location = new System.Drawing.Point(30, 46);
            this.lblMa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(90, 20);
            this.lblMa.TabIndex = 0;
            this.lblMa.Text = "Mã thể loại:";
            // 
            // txtMa
            // 
            this.txtMa.Location = new System.Drawing.Point(180, 42);
            this.txtMa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMa.Name = "txtMa";
            this.txtMa.Size = new System.Drawing.Size(403, 26);
            this.txtMa.TabIndex = 1;
            // 
            // lblTen
            // 
            this.lblTen.AutoSize = true;
            this.lblTen.Location = new System.Drawing.Point(645, 46);
            this.lblTen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(95, 20);
            this.lblTen.TabIndex = 2;
            this.lblTen.Text = "Tên thể loại:";
            // 
            // txtTen
            // 
            this.txtTen.Location = new System.Drawing.Point(795, 42);
            this.txtTen.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(433, 26);
            this.txtTen.TabIndex = 3;
            // 
            // lblMoTaHoacDiaChi
            // 
            this.lblMoTaHoacDiaChi.AutoSize = true;
            this.lblMoTaHoacDiaChi.Location = new System.Drawing.Point(30, 105);
            this.lblMoTaHoacDiaChi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMoTaHoacDiaChi.Name = "lblMoTaHoacDiaChi";
            this.lblMoTaHoacDiaChi.Size = new System.Drawing.Size(53, 20);
            this.lblMoTaHoacDiaChi.TabIndex = 4;
            this.lblMoTaHoacDiaChi.Text = "Mô tả:";
            // 
            // txtMoTaHoacDiaChi
            // 
            this.txtMoTaHoacDiaChi.Location = new System.Drawing.Point(180, 100);
            this.txtMoTaHoacDiaChi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMoTaHoacDiaChi.Name = "txtMoTaHoacDiaChi";
            this.txtMoTaHoacDiaChi.Size = new System.Drawing.Size(403, 26);
            this.txtMoTaHoacDiaChi.TabIndex = 5;
            // 
            // lblSoDienThoai
            // 
            this.lblSoDienThoai.AutoSize = true;
            this.lblSoDienThoai.Location = new System.Drawing.Point(645, 105);
            this.lblSoDienThoai.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSoDienThoai.Name = "lblSoDienThoai";
            this.lblSoDienThoai.Size = new System.Drawing.Size(106, 20);
            this.lblSoDienThoai.TabIndex = 6;
            this.lblSoDienThoai.Text = "Số điện thoại:";
            // 
            // txtSoDienThoai
            // 
            this.txtSoDienThoai.Location = new System.Drawing.Point(795, 100);
            this.txtSoDienThoai.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.Size = new System.Drawing.Size(433, 26);
            this.txtSoDienThoai.TabIndex = 7;
            // 
            // grpChucNang
            // 
            this.grpChucNang.Controls.Add(this.btnThem);
            this.grpChucNang.Controls.Add(this.btnXoa);
            this.grpChucNang.Controls.Add(this.btnSua);
            this.grpChucNang.Controls.Add(this.btnLuu);
            this.grpChucNang.Controls.Add(this.btnHuy);
            this.grpChucNang.Controls.Add(this.btnThoat);
            this.grpChucNang.Location = new System.Drawing.Point(18, 311);
            this.grpChucNang.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpChucNang.Name = "grpChucNang";
            this.grpChucNang.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpChucNang.Size = new System.Drawing.Size(1260, 80);
            this.grpChucNang.TabIndex = 3;
            this.grpChucNang.TabStop = false;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(363, 25);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(135, 43);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(510, 25);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(135, 43);
            this.btnXoa.TabIndex = 1;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(657, 25);
            this.btnSua.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(135, 43);
            this.btnSua.TabIndex = 2;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(804, 25);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(135, 43);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(951, 25);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(135, 43);
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(1098, 25);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(135, 43);
            this.btnThoat.TabIndex = 5;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // grpThongTinChung
            // 
            this.grpThongTinChung.Controls.Add(this.lsvDanhMuc);
            this.grpThongTinChung.Location = new System.Drawing.Point(18, 400);
            this.grpThongTinChung.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpThongTinChung.Name = "grpThongTinChung";
            this.grpThongTinChung.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpThongTinChung.Size = new System.Drawing.Size(1260, 446);
            this.grpThongTinChung.TabIndex = 4;
            this.grpThongTinChung.TabStop = false;
            this.grpThongTinChung.Text = "Thông tin chung";
            // 
            // lsvDanhMuc
            // 
            this.lsvDanhMuc.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMa,
            this.colTen,
            this.colThongTinThem,
            this.colSDT});
            this.lsvDanhMuc.FullRowSelect = true;
            this.lsvDanhMuc.GridLines = true;
            this.lsvDanhMuc.HideSelection = false;
            this.lsvDanhMuc.Location = new System.Drawing.Point(18, 34);
            this.lsvDanhMuc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lsvDanhMuc.MultiSelect = false;
            this.lsvDanhMuc.Name = "lsvDanhMuc";
            this.lsvDanhMuc.Size = new System.Drawing.Size(1222, 392);
            this.lsvDanhMuc.TabIndex = 0;
            this.lsvDanhMuc.UseCompatibleStateImageBehavior = false;
            this.lsvDanhMuc.View = System.Windows.Forms.View.Details;
            this.lsvDanhMuc.SelectedIndexChanged += new System.EventHandler(this.lsvDanhMuc_SelectedIndexChanged);
            // 
            // colMa
            // 
            this.colMa.Text = "Mã";
            this.colMa.Width = 110;
            // 
            // colTen
            // 
            this.colTen.Text = "Tên";
            this.colTen.Width = 240;
            // 
            // colThongTinThem
            // 
            this.colThongTinThem.Text = "Mô tả / Tiểu sử / Địa chỉ";
            this.colThongTinThem.Width = 310;
            // 
            // colSDT
            // 
            this.colSDT.Text = "Số điện thoại";
            this.colSDT.Width = 135;
            // 
            // frmDanhMuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1296, 865);
            this.Controls.Add(this.grpThongTinChung);
            this.Controls.Add(this.grpChucNang);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.tabDanhMuc);
            this.Controls.Add(this.lblTieuDe);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmDanhMuc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Danh mục Thư viện";
            this.Load += new System.EventHandler(this.frmDanhMuc_Load);
            this.tabDanhMuc.ResumeLayout(false);
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            this.grpChucNang.ResumeLayout(false);
            this.grpThongTinChung.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.TabControl tabDanhMuc;
        private System.Windows.Forms.TabPage tpTheLoai;
        private System.Windows.Forms.TabPage tpTacGia;
        private System.Windows.Forms.TabPage tpNXB;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.TextBox txtMa;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblMoTaHoacDiaChi;
        private System.Windows.Forms.TextBox txtMoTaHoacDiaChi;
        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.GroupBox grpChucNang;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.GroupBox grpThongTinChung;
        private System.Windows.Forms.ListView lsvDanhMuc;
        private System.Windows.Forms.ColumnHeader colMa;
        private System.Windows.Forms.ColumnHeader colTen;
        private System.Windows.Forms.ColumnHeader colThongTinThem;
        private System.Windows.Forms.ColumnHeader colSDT;
    }
}
