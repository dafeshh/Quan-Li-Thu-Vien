using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ClosedXML.Excel;

namespace QuanLyThuVien
{
    public partial class frmThongKe : Form
    {
        private ThongKe tkBus = new ThongKe();
        private DataRow currentTongQuan;
        private DataTable currentTop10;
        private DataTable currentQuaHan;

        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            if (frmMDI.VaiTro != "Admin")
            {
                MessageBox.Show("Chức năng Thống kê chỉ dành cho Quản trị viên (Admin).", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDenNgay.Value = DateTime.Today;
            NapDuLieuThongKe();
        }

        private void NapDuLieuThongKe()
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Tổng quan
                currentTongQuan = tkBus.LayTongQuan(dtpTuNgay.Value, dtpDenNgay.Value);
                lblTongPhieu.Text = "Phiếu mượn trong kỳ: " + Convert.ToInt32(currentTongQuan["TongPhieuMuon"]);
                lblTongCuon.Text = "Lượt cuốn mượn trong kỳ: " + Convert.ToInt32(currentTongQuan["TongLuotCuon"]);
                lblDangMuon.Text = "Sách đang mượn chưa trả: " + Convert.ToInt32(currentTongQuan["SachDangMuon"]);
                lblQuaHan.Text = "Sách đang quá hạn: " + Convert.ToInt32(currentTongQuan["SachDangQuaHan"]);
                lblPhatDaThu.Text = "Tiền phạt đã thu: " + Convert.ToDecimal(currentTongQuan["TienPhatDaThu"]).ToString("N0") + " đ";
                lblPhatChuaThu.Text = "Tiền phạt chưa thu: " + Convert.ToDecimal(currentTongQuan["TienPhatChuaThu"]).ToString("N0") + " đ";

                // 2. Biểu đồ cột theo ngày
                DataTable dtChart = tkBus.LayLuotMuonTheoNgay(dtpTuNgay.Value, dtpDenNgay.Value);
                Series s = chtLuotMuon.Series[0];
                s.Points.Clear();
                s.ChartType = SeriesChartType.Column;
                s.IsValueShownAsLabel = true;
                for (int i = 0; i < dtChart.Rows.Count; i++)
                {
                    string ngay = Convert.ToDateTime(dtChart.Rows[i]["NgayMuon"]).ToString("dd/MM");
                    int luot = Convert.ToInt32(dtChart.Rows[i]["SoLuotCuon"]);
                    s.Points.AddXY(ngay, luot);
                }

                // 3. Top 10 đầu sách
                lsvTop10.Items.Clear();
                currentTop10 = tkBus.LayTop10DauSach(dtpTuNgay.Value, dtpDenNgay.Value);
                for (int i = 0; i < currentTop10.Rows.Count; i++)
                {
                    DataRow r = currentTop10.Rows[i];
                    ListViewItem lvi = new ListViewItem(r["MaDauSach"].ToString());
                    lvi.SubItems.Add(r["TenSach"].ToString());
                    lvi.SubItems.Add(r["TenTheLoai"].ToString());
                    lvi.SubItems.Add(r["SoLuotMuon"].ToString());
                    lvi.SubItems.Add(r["SoLuongSanSang"].ToString());
                    lsvTop10.Items.Add(lvi);
                }

                // 4. Danh sách quá hạn
                lsvQuaHan.Items.Clear();
                currentQuaHan = tkBus.LayDSQuaHan();
                for (int i = 0; i < currentQuaHan.Rows.Count; i++)
                {
                    DataRow r = currentQuaHan.Rows[i];
                    ListViewItem lvi = new ListViewItem(r["MaPM"].ToString());
                    lvi.SubItems.Add(r["MaDG"].ToString() + " - " + r["HoTen"].ToString());
                    lvi.SubItems.Add(r["SoDienThoai"] == DBNull.Value ? "" : r["SoDienThoai"].ToString());
                    lvi.SubItems.Add(r["MaBanSach"].ToString());
                    lvi.SubItems.Add(r["TenSach"].ToString());
                    lvi.SubItems.Add(Convert.ToDateTime(r["HanTra"]).ToString("dd/MM/yyyy"));
                    lvi.SubItems.Add(r["SoNgayTre"].ToString());
                    lvi.BackColor = Color.MistyRose;
                    lsvQuaHan.Items.Add(lvi);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu thống kê: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            NapDuLieuThongKe();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (currentTongQuan == null)
            {
                NapDuLieuThongKe();
                if (currentTongQuan == null) return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = "BaoCaoThongKeThuVien_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
                if (sfd.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        // Sheet 1: Tổng quan
                        IXLWorksheet wsTQ = wb.Worksheets.Add("TongQuan");
                        wsTQ.Cell(1, 1).Value = "BÁO CÁO THỐNG KÊ HOẠT ĐỘNG THƯ VIỆN";
                        wsTQ.Cell(1, 1).Style.Font.Bold = true;
                        wsTQ.Cell(1, 1).Style.Font.FontSize = 14;
                        wsTQ.Cell(2, 1).Value = "Kỳ báo cáo: " + dtpTuNgay.Value.ToString("dd/MM/yyyy") + " - " + dtpDenNgay.Value.ToString("dd/MM/yyyy");

                        wsTQ.Cell(4, 1).Value = "Chỉ tiêu";
                        wsTQ.Cell(4, 2).Value = "Giá trị";
                        wsTQ.Range("A4:B4").Style.Font.Bold = true;

                        wsTQ.Cell(5, 1).Value = "Tổng phiếu mượn trong kỳ";
                        wsTQ.Cell(5, 2).Value = Convert.ToInt32(currentTongQuan["TongPhieuMuon"]);
                        wsTQ.Cell(6, 1).Value = "Tổng lượt cuốn mượn trong kỳ";
                        wsTQ.Cell(6, 2).Value = Convert.ToInt32(currentTongQuan["TongLuotCuon"]);
                        wsTQ.Cell(7, 1).Value = "Số sách hiện đang mượn chưa trả";
                        wsTQ.Cell(7, 2).Value = Convert.ToInt32(currentTongQuan["SachDangMuon"]);
                        wsTQ.Cell(8, 1).Value = "Số sách đang quá hạn";
                        wsTQ.Cell(8, 2).Value = Convert.ToInt32(currentTongQuan["SachDangQuaHan"]);
                        wsTQ.Cell(9, 1).Value = "Tổng tiền phạt đã thu (VNĐ)";
                        wsTQ.Cell(9, 2).Value = Convert.ToDecimal(currentTongQuan["TienPhatDaThu"]);
                        wsTQ.Cell(10, 1).Value = "Tổng tiền phạt chưa thu (VNĐ)";
                        wsTQ.Cell(10, 2).Value = Convert.ToDecimal(currentTongQuan["TienPhatChuaThu"]);
                        wsTQ.Columns().AdjustToContents();

                        // Sheet 2: Top 10 đầu sách
                        IXLWorksheet wsTop = wb.Worksheets.Add("Top10DauSach");
                        wsTop.Cell(1, 1).Value = "Mã đầu sách";
                        wsTop.Cell(1, 2).Value = "Tên sách";
                        wsTop.Cell(1, 3).Value = "Thể loại";
                        wsTop.Cell(1, 4).Value = "Tác giả";
                        wsTop.Cell(1, 5).Value = "Số lượt mượn";
                        wsTop.Cell(1, 6).Value = "Còn sẵn";
                        wsTop.Range("A1:F1").Style.Font.Bold = true;

                        if (currentTop10 != null)
                        {
                            for (int i = 0; i < currentTop10.Rows.Count; i++)
                            {
                                DataRow r = currentTop10.Rows[i];
                                wsTop.Cell(i + 2, 1).Value = r["MaDauSach"].ToString();
                                wsTop.Cell(i + 2, 2).Value = r["TenSach"].ToString();
                                wsTop.Cell(i + 2, 3).Value = r["TenTheLoai"].ToString();
                                wsTop.Cell(i + 2, 4).Value = r["TenTacGia"].ToString();
                                wsTop.Cell(i + 2, 5).Value = Convert.ToInt32(r["SoLuotMuon"]);
                                wsTop.Cell(i + 2, 6).Value = Convert.ToInt32(r["SoLuongSanSang"]);
                            }
                        }
                        wsTop.Columns().AdjustToContents();

                        // Sheet 3: Sách quá hạn
                        IXLWorksheet wsQH = wb.Worksheets.Add("SachQuaHan");
                        wsQH.Cell(1, 1).Value = "Mã phiếu";
                        wsQH.Cell(1, 2).Value = "Mã ĐG";
                        wsQH.Cell(1, 3).Value = "Họ tên độc giả";
                        wsQH.Cell(1, 4).Value = "Số điện thoại";
                        wsQH.Cell(1, 5).Value = "Mã bản sách";
                        wsQH.Cell(1, 6).Value = "Tên sách";
                        wsQH.Cell(1, 7).Value = "Hạn trả";
                        wsQH.Cell(1, 8).Value = "Số ngày trễ";
                        wsQH.Range("A1:H1").Style.Font.Bold = true;

                        if (currentQuaHan != null)
                        {
                            for (int i = 0; i < currentQuaHan.Rows.Count; i++)
                            {
                                DataRow r = currentQuaHan.Rows[i];
                                wsQH.Cell(i + 2, 1).Value = r["MaPM"].ToString();
                                wsQH.Cell(i + 2, 2).Value = r["MaDG"].ToString();
                                wsQH.Cell(i + 2, 3).Value = r["HoTen"].ToString();
                                wsQH.Cell(i + 2, 4).Value = r["SoDienThoai"] == DBNull.Value ? "" : r["SoDienThoai"].ToString();
                                wsQH.Cell(i + 2, 5).Value = r["MaBanSach"].ToString();
                                wsQH.Cell(i + 2, 6).Value = r["TenSach"].ToString();
                                wsQH.Cell(i + 2, 7).Value = Convert.ToDateTime(r["HanTra"]).ToString("dd/MM/yyyy");
                                wsQH.Cell(i + 2, 8).Value = Convert.ToInt32(r["SoNgayTre"]);
                            }
                        }
                        wsQH.Columns().AdjustToContents();

                        wb.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Xuất báo cáo Excel thành công!\nTệp: " + sfd.FileName, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất tệp Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
