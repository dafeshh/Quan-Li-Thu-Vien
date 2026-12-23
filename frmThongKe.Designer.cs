namespace QuanLyThuVien
{
    partial class frmThongKe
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpBoLoc = new System.Windows.Forms.GroupBox();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpTongQuan = new System.Windows.Forms.GroupBox();
            this.lblTongPhieu = new System.Windows.Forms.Label();
            this.lblTongCuon = new System.Windows.Forms.Label();
            this.lblDangMuon = new System.Windows.Forms.Label();
            this.lblQuaHan = new System.Windows.Forms.Label();
            this.lblPhatDaThu = new System.Windows.Forms.Label();
            this.lblPhatChuaThu = new System.Windows.Forms.Label();
            this.grpBieuDo = new System.Windows.Forms.GroupBox();
            this.chtLuotMuon = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.grpTop10 = new System.Windows.Forms.GroupBox();
            this.lsvTop10 = new System.Windows.Forms.ListView();
            this.colTopMa = new System.Windows.Forms.ColumnHeader();
            this.colTopTen = new System.Windows.Forms.ColumnHeader();
            this.colTopTheLoai = new System.Windows.Forms.ColumnHeader();
            this.colTopLuot = new System.Windows.Forms.ColumnHeader();
            this.colTopSan = new System.Windows.Forms.ColumnHeader();
            this.grpQuaHan = new System.Windows.Forms.GroupBox();
            this.lsvQuaHan = new System.Windows.Forms.ListView();
            this.colQHMaPM = new System.Windows.Forms.ColumnHeader();
            this.colQHDG = new System.Windows.Forms.ColumnHeader();
            this.colQHSDT = new System.Windows.Forms.ColumnHeader();
            this.colQHMaBS = new System.Windows.Forms.ColumnHeader();
            this.colQHTenSach = new System.Windows.Forms.ColumnHeader();
            this.colQHHanTra = new System.Windows.Forms.ColumnHeader();
            this.colQHTre = new System.Windows.Forms.ColumnHeader();
            this.grpBoLoc.SuspendLayout();
            this.grpTongQuan.SuspendLayout();
            this.grpBieuDo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chtLuotMuon)).BeginInit();
            this.grpTop10.SuspendLayout();
            this.grpQuaHan.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1104, 44);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "BÁO CÁO THỐNG KÊ HOẠT ĐỘNG THƯ VIỆN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpBoLoc
            // 
            this.grpBoLoc.Controls.Add(this.lblTuNgay);
            this.grpBoLoc.Controls.Add(this.dtpTuNgay);
            this.grpBoLoc.Controls.Add(this.lblDenNgay);
            this.grpBoLoc.Controls.Add(this.dtpDenNgay);
            this.grpBoLoc.Controls.Add(this.btnThongKe);
            this.grpBoLoc.Controls.Add(this.btnXuatExcel);
            this.grpBoLoc.Controls.Add(this.btnThoat);
            this.grpBoLoc.Location = new System.Drawing.Point(12, 48);
            this.grpBoLoc.Name = "grpBoLoc";
            this.grpBoLoc.Size = new System.Drawing.Size(1080, 56);
            this.grpBoLoc.TabIndex = 1;
            this.grpBoLoc.TabStop = false;
            this.grpBoLoc.Text = "Khoảng thời gian thống kê";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(16, 25);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(50, 13);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(76, 21);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 20);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(225, 25);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(56, 13);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(290, 21);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 20);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(445, 18);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(120, 28);
            this.btnThongKe.TabIndex = 4;
            this.btnThongKe.Text = "Xem thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Location = new System.Drawing.Point(810, 18);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(150, 28);
            this.btnXuatExcel.TabIndex = 5;
            this.btnXuatExcel.Text = "Xuất báo cáo Excel";
            this.btnXuatExcel.UseVisualStyleBackColor = true;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(970, 18);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(95, 28);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // grpTongQuan
            // 
            this.grpTongQuan.Controls.Add(this.lblTongPhieu);
            this.grpTongQuan.Controls.Add(this.lblTongCuon);
            this.grpTongQuan.Controls.Add(this.lblDangMuon);
            this.grpTongQuan.Controls.Add(this.lblQuaHan);
            this.grpTongQuan.Controls.Add(this.lblPhatDaThu);
            this.grpTongQuan.Controls.Add(this.lblPhatChuaThu);
            this.grpTongQuan.Location = new System.Drawing.Point(12, 108);
            this.grpTongQuan.Name = "grpTongQuan";
            this.grpTongQuan.Size = new System.Drawing.Size(1080, 68);
            this.grpTongQuan.TabIndex = 2;
            this.grpTongQuan.TabStop = false;
            this.grpTongQuan.Text = "Chỉ số tổng quan";
            // 
            // lblTongPhieu
            // 
            this.lblTongPhieu.AutoSize = true;
            this.lblTongPhieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongPhieu.Location = new System.Drawing.Point(18, 22);
            this.lblTongPhieu.Name = "lblTongPhieu";
            this.lblTongPhieu.Size = new System.Drawing.Size(150, 15);
            this.lblTongPhieu.TabIndex = 0;
            this.lblTongPhieu.Text = "Phiếu mượn trong kỳ: 0";
            // 
            // lblTongCuon
            // 
            this.lblTongCuon.AutoSize = true;
            this.lblTongCuon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongCuon.Location = new System.Drawing.Point(18, 44);
            this.lblTongCuon.Name = "lblTongCuon";
            this.lblTongCuon.Size = new System.Drawing.Size(150, 15);
            this.lblTongCuon.TabIndex = 1;
            this.lblTongCuon.Text = "Lượt cuốn mượn trong kỳ: 0";
            // 
            // lblDangMuon
            // 
            this.lblDangMuon.AutoSize = true;
            this.lblDangMuon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDangMuon.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblDangMuon.Location = new System.Drawing.Point(360, 22);
            this.lblDangMuon.Name = "lblDangMuon";
            this.lblDangMuon.Size = new System.Drawing.Size(155, 15);
            this.lblDangMuon.TabIndex = 2;
            this.lblDangMuon.Text = "Sách đang mượn chưa trả: 0";
            // 
            // lblQuaHan
            // 
            this.lblQuaHan.AutoSize = true;
            this.lblQuaHan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuaHan.ForeColor = System.Drawing.Color.DarkRed;
            this.lblQuaHan.Location = new System.Drawing.Point(360, 44);
            this.lblQuaHan.Name = "lblQuaHan";
            this.lblQuaHan.Size = new System.Drawing.Size(145, 15);
            this.lblQuaHan.TabIndex = 3;
            this.lblQuaHan.Text = "Sách đang quá hạn: 0";
            // 
            // lblPhatDaThu
            // 
            this.lblPhatDaThu.AutoSize = true;
            this.lblPhatDaThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhatDaThu.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblPhatDaThu.Location = new System.Drawing.Point(710, 22);
            this.lblPhatDaThu.Name = "lblPhatDaThu";
            this.lblPhatDaThu.Size = new System.Drawing.Size(170, 15);
            this.lblPhatDaThu.TabIndex = 4;
            this.lblPhatDaThu.Text = "Tiền phạt đã thu: 0 đ";
            // 
            // lblPhatChuaThu
            // 
            this.lblPhatChuaThu.AutoSize = true;
            this.lblPhatChuaThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhatChuaThu.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblPhatChuaThu.Location = new System.Drawing.Point(710, 44);
            this.lblPhatChuaThu.Name = "lblPhatChuaThu";
            this.lblPhatChuaThu.Size = new System.Drawing.Size(175, 15);
            this.lblPhatChuaThu.TabIndex = 5;
            this.lblPhatChuaThu.Text = "Tiền phạt chưa thu: 0 đ";
            // 
            // grpBieuDo
            // 
            this.grpBieuDo.Controls.Add(this.chtLuotMuon);
            this.grpBieuDo.Location = new System.Drawing.Point(12, 182);
            this.grpBieuDo.Name = "grpBieuDo";
            this.grpBieuDo.Size = new System.Drawing.Size(520, 220);
            this.grpBieuDo.TabIndex = 3;
            this.grpBieuDo.TabStop = false;
            this.grpBieuDo.Text = "Biểu đồ lượt sách mượn theo ngày";
            // 
            // chtLuotMuon
            // 
            chartArea1.Name = "ChartArea1";
            this.chtLuotMuon.ChartAreas.Add(chartArea1);
            this.chtLuotMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chtLuotMuon.Location = new System.Drawing.Point(3, 16);
            this.chtLuotMuon.Name = "chtLuotMuon";
            series1.ChartArea = "ChartArea1";
            series1.Name = "Lượt mượn";
            this.chtLuotMuon.Series.Add(series1);
            this.chtLuotMuon.Size = new System.Drawing.Size(514, 201);
            this.chtLuotMuon.TabIndex = 0;
            // 
            // grpTop10
            // 
            this.grpTop10.Controls.Add(this.lsvTop10);
            this.grpTop10.Location = new System.Drawing.Point(542, 182);
            this.grpTop10.Name = "grpTop10";
            this.grpTop10.Size = new System.Drawing.Size(550, 220);
            this.grpTop10.TabIndex = 4;
            this.grpTop10.TabStop = false;
            this.grpTop10.Text = "Top 10 đầu sách được mượn nhiều nhất trong kỳ";
            // 
            // lsvTop10
            // 
            this.lsvTop10.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTopMa,
            this.colTopTen,
            this.colTopTheLoai,
            this.colTopLuot,
            this.colTopSan});
            this.lsvTop10.FullRowSelect = true;
            this.lsvTop10.GridLines = true;
            this.lsvTop10.Location = new System.Drawing.Point(10, 20);
            this.lsvTop10.MultiSelect = false;
            this.lsvTop10.Name = "lsvTop10";
            this.lsvTop10.Size = new System.Drawing.Size(530, 190);
            this.lsvTop10.TabIndex = 0;
            this.lsvTop10.UseCompatibleStateImageBehavior = false;
            this.lsvTop10.View = System.Windows.Forms.View.Details;
            // 
            // colTopMa
            // 
            this.colTopMa.Text = "Mã ĐS";
            this.colTopMa.Width = 75;
            // 
            // colTopTen
            // 
            this.colTopTen.Text = "Tên sách";
            this.colTopTen.Width = 195;
            // 
            // colTopTheLoai
            // 
            this.colTopTheLoai.Text = "Thể loại";
            this.colTopTheLoai.Width = 120;
            // 
            // colTopLuot
            // 
            this.colTopLuot.Text = "Lượt mượn";
            this.colTopLuot.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colTopLuot.Width = 70;
            // 
            // colTopSan
            // 
            this.colTopSan.Text = "Còn sẵn";
            this.colTopSan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colTopSan.Width = 60;
            // 
            // grpQuaHan
            // 
            this.grpQuaHan.Controls.Add(this.lsvQuaHan);
            this.grpQuaHan.Location = new System.Drawing.Point(12, 408);
            this.grpQuaHan.Name = "grpQuaHan";
            this.grpQuaHan.Size = new System.Drawing.Size(1080, 210);
            this.grpQuaHan.TabIndex = 5;
            this.grpQuaHan.TabStop = false;
            this.grpQuaHan.Text = "Danh sách độc giả đang mượn sách quá hạn";
            // 
            // lsvQuaHan
            // 
            this.lsvQuaHan.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colQHMaPM,
            this.colQHDG,
            this.colQHSDT,
            this.colQHMaBS,
            this.colQHTenSach,
            this.colQHHanTra,
            this.colQHTre});
            this.lsvQuaHan.FullRowSelect = true;
            this.lsvQuaHan.GridLines = true;
            this.lsvQuaHan.Location = new System.Drawing.Point(10, 20);
            this.lsvQuaHan.MultiSelect = false;
            this.lsvQuaHan.Name = "lsvQuaHan";
            this.lsvQuaHan.Size = new System.Drawing.Size(1060, 180);
            this.lsvQuaHan.TabIndex = 0;
            this.lsvQuaHan.UseCompatibleStateImageBehavior = false;
            this.lsvQuaHan.View = System.Windows.Forms.View.Details;
            // 
            // colQHMaPM
            // 
            this.colQHMaPM.Text = "Mã phiếu";
            this.colQHMaPM.Width = 100;
            // 
            // colQHDG
            // 
            this.colQHDG.Text = "Độc giả";
            this.colQHDG.Width = 200;
            // 
            // colQHSDT
            // 
            this.colQHSDT.Text = "SĐT";
            this.colQHSDT.Width = 100;
            // 
            // colQHMaBS
            // 
            this.colQHMaBS.Text = "Mã bản sách";
            this.colQHMaBS.Width = 105;
            // 
            // colQHTenSach
            // 
            this.colQHTenSach.Text = "Tên sách";
            this.colQHTenSach.Width = 310;
            // 
            // colQHHanTra
            // 
            this.colQHHanTra.Text = "Hạn trả";
            this.colQHHanTra.Width = 100;
            // 
            // colQHTre
            // 
            this.colQHTre.Text = "Số ngày trễ";
            this.colQHTre.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colQHTre.Width = 100;
            // 
            // frmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1104, 630);
            this.Controls.Add(this.grpQuaHan);
            this.Controls.Add(this.grpTop10);
            this.Controls.Add(this.grpBieuDo);
            this.Controls.Add(this.grpTongQuan);
            this.Controls.Add(this.grpBoLoc);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "frmThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo Thống kê hoạt động thư viện";
            this.Load += new System.EventHandler(this.frmThongKe_Load);
            this.grpBoLoc.ResumeLayout(false);
            this.grpBoLoc.PerformLayout();
            this.grpTongQuan.ResumeLayout(false);
            this.grpTongQuan.PerformLayout();
            this.grpBieuDo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chtLuotMuon)).EndInit();
            this.grpTop10.ResumeLayout(false);
            this.grpQuaHan.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpBoLoc;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.GroupBox grpTongQuan;
        private System.Windows.Forms.Label lblTongPhieu;
        private System.Windows.Forms.Label lblTongCuon;
        private System.Windows.Forms.Label lblDangMuon;
        private System.Windows.Forms.Label lblQuaHan;
        private System.Windows.Forms.Label lblPhatDaThu;
        private System.Windows.Forms.Label lblPhatChuaThu;
        private System.Windows.Forms.GroupBox grpBieuDo;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtLuotMuon;
        private System.Windows.Forms.GroupBox grpTop10;
        private System.Windows.Forms.ListView lsvTop10;
        private System.Windows.Forms.ColumnHeader colTopMa;
        private System.Windows.Forms.ColumnHeader colTopTen;
        private System.Windows.Forms.ColumnHeader colTopTheLoai;
        private System.Windows.Forms.ColumnHeader colTopLuot;
        private System.Windows.Forms.ColumnHeader colTopSan;
        private System.Windows.Forms.GroupBox grpQuaHan;
        private System.Windows.Forms.ListView lsvQuaHan;
        private System.Windows.Forms.ColumnHeader colQHMaPM;
        private System.Windows.Forms.ColumnHeader colQHDG;
        private System.Windows.Forms.ColumnHeader colQHSDT;
        private System.Windows.Forms.ColumnHeader colQHMaBS;
        private System.Windows.Forms.ColumnHeader colQHTenSach;
        private System.Windows.Forms.ColumnHeader colQHHanTra;
        private System.Windows.Forms.ColumnHeader colQHTre;
    }
}
