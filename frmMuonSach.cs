using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmMuonSach : Form
    {
        private PhieuMuon pmBus = new PhieuMuon();
        private QuyDinh qdBus = new QuyDinh();
        private DataTable dtGioMuon;
        private DataTable dtDocGia;
        private int soSachToiDa = 5;
        private int soNgayToiDa = 14;
        private int soSachDangMuon = 0;
        private string trangThaiTheHienTai = "";
        private bool dangNapCombo = false;

        // Trạng thái in phiếu (hỗ trợ ngắt trang tự động)
        private DataTable dtInPhieu;
        private int printRowIndex = 0;

        public frmMuonSach()
        {
            InitializeComponent();
        }

        private void frmMuonSach_Load(object sender, EventArgs e)
        {
            KhoiTaoGioMuon();
            try
            {
                DataRow rQD = qdBus.LayQuyDinh();
                soSachToiDa = Convert.ToInt32(rQD["SoSachMuonToiDa"]);
                soNgayToiDa = Convert.ToInt32(rQD["SoNgayMuonToiDa"]);

                lblNgayMuon.Text = "Ngày mượn: " + DateTime.Today.ToString("dd/MM/yyyy");
                lblHanTra.Text = "Hạn trả: " + DateTime.Today.AddDays(soNgayToiDa).ToString("dd/MM/yyyy") + " (" + soNgayToiDa + " ngày)";

                dangNapCombo = true;
                dtDocGia = pmBus.LayDSDocGia();
                cboDocGia.DataSource = dtDocGia;
                cboDocGia.DisplayMember = "HienThi";
                cboDocGia.ValueMember = "MaDG";
                dangNapCombo = false;

                CapNhatThongTinDocGia();
                HienthiBanSachCoSan();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp màn hình mượn sách: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void KhoiTaoGioMuon()
        {
            dtGioMuon = new DataTable();
            dtGioMuon.Columns.Add("MaBanSach", typeof(string));
            dtGioMuon.Columns.Add("MaDauSach", typeof(string));
            dtGioMuon.Columns.Add("TenSach", typeof(string));
            dtGioMuon.Columns.Add("GiaBia", typeof(decimal));
            HienthiGioMuon();
        }

        private void CapNhatThongTinDocGia()
        {
            if (cboDocGia.SelectedValue == null || dtDocGia == null || cboDocGia.SelectedIndex < 0)
            {
                return;
            }
            string maDG = cboDocGia.SelectedValue.ToString();
            DataRow rDG = dtDocGia.Rows[cboDocGia.SelectedIndex];
            trangThaiTheHienTai = rDG["TrangThaiThe"].ToString();
            soSachDangMuon = pmBus.DemSoSachDangMuon(maDG);

            if (trangThaiTheHienTai != "HoatDong")
            {
                lblHanMuc.Text = "THẺ ĐANG BỊ KHÓA!";
                lblHanMuc.ForeColor = Color.Red;
            }
            else
            {
                lblHanMuc.Text = "Đang mượn: " + soSachDangMuon + "/" + soSachToiDa + " cuốn";
                lblHanMuc.ForeColor = (soSachDangMuon >= soSachToiDa) ? Color.Red : Color.DarkBlue;
            }
        }

        private void HienthiBanSachCoSan()
        {
            lsvBanSachCoSan.Items.Clear();
            DataTable dt = pmBus.LayDSBanSachCoSan(txtTimSach.Text);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow r = dt.Rows[i];
                ListViewItem lvi = new ListViewItem(r["MaBanSach"].ToString());
                lvi.SubItems.Add(r["TenSach"].ToString());
                lvi.SubItems.Add(r["TenTheLoai"].ToString());
                lvi.SubItems.Add(Convert.ToDecimal(r["GiaBia"]).ToString("N0"));
                lvi.Tag = r;
                lsvBanSachCoSan.Items.Add(lvi);
            }
        }

        private void HienthiGioMuon()
        {
            lsvGioMuon.Items.Clear();
            for (int i = 0; i < dtGioMuon.Rows.Count; i++)
            {
                DataRow r = dtGioMuon.Rows[i];
                ListViewItem lvi = new ListViewItem(r["MaBanSach"].ToString());
                lvi.SubItems.Add(r["MaDauSach"].ToString());
                lvi.SubItems.Add(r["TenSach"].ToString());
                lvi.SubItems.Add(Convert.ToDecimal(r["GiaBia"]).ToString("N0"));
                lsvGioMuon.Items.Add(lvi);
            }
            lblTongSoCuon.Text = "Số cuốn chọn: " + dtGioMuon.Rows.Count;
        }

        private void cboDocGia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapCombo) return;
            try
            {
                CapNhatThongTinDocGia();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kiểm tra hạn mức độc giả: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimSach_Click(object sender, EventArgs e)
        {
            try
            {
                HienthiBanSachCoSan();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi tìm kiếm sách: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemVaoPhieu_Click(object sender, EventArgs e)
        {
            if (lsvBanSachCoSan.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn bản sách có sẵn cần mượn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (trangThaiTheHienTai != "HoatDong")
            {
                MessageBox.Show("Thẻ độc giả đang bị khóa, không thể mượn sách.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow r = lsvBanSachCoSan.SelectedItems[0].Tag as DataRow;
            if (r == null) return;

            string maBS = r["MaBanSach"].ToString();
            for (int i = 0; i < dtGioMuon.Rows.Count; i++)
            {
                if (dtGioMuon.Rows[i]["MaBanSach"].ToString() == maBS)
                {
                    MessageBox.Show("Bản sách [" + maBS + "] đã có trong danh sách chọn mượn.", "Trùng sách", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (soSachDangMuon + dtGioMuon.Rows.Count + 1 > soSachToiDa)
            {
                MessageBox.Show(
                    "Vượt quá giới hạn mượn tối đa " + soSachToiDa + " cuốn (Độc giả đang mượn " + soSachDangMuon + " cuốn).",
                    "Vượt hạn mức",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DataRow newRow = dtGioMuon.NewRow();
            newRow["MaBanSach"] = maBS;
            newRow["MaDauSach"] = r["MaDauSach"].ToString();
            newRow["TenSach"] = r["TenSach"].ToString();
            newRow["GiaBia"] = Convert.ToDecimal(r["GiaBia"]);
            dtGioMuon.Rows.Add(newRow);

            HienthiGioMuon();
        }

        private void btnXoaKhoiPhieu_Click(object sender, EventArgs e)
        {
            if (lsvGioMuon.SelectedItems.Count == 0)
            {
                return;
            }
            int idx = lsvGioMuon.SelectedIndices[0];
            dtGioMuon.Rows.RemoveAt(idx);
            HienthiGioMuon();
        }

        private void btnHuyGio_Click(object sender, EventArgs e)
        {
            dtGioMuon.Rows.Clear();
            HienthiGioMuon();
        }

        private void btnLapPhieu_Click(object sender, EventArgs e)
        {
            if (cboDocGia.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn độc giả.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (trangThaiTheHienTai != "HoatDong")
            {
                MessageBox.Show("Thẻ độc giả đang bị khóa, không thể lập phiếu mượn.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtGioMuon.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 bản sách để mượn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maDG = cboDocGia.SelectedValue.ToString();
                string maPM = pmBus.LapPhieuMuon(maDG, frmMDI.MaNguoiDung, dtGioMuon);

                dtGioMuon.Rows.Clear();
                HienthiGioMuon();
                CapNhatThongTinDocGia();
                HienthiBanSachCoSan();

                DialogResult dr = MessageBox.Show(
                    "Lập phiếu mượn [" + maPM + "] thành công!\nBạn có muốn xem trước và in phiếu mượn không?",
                    "Thành công",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);
                if (dr == DialogResult.Yes)
                {
                    InPhieuMuon(maPM);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL khi lập phiếu mượn: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể lập phiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void InPhieuMuon(string maPM)
        {
            dtInPhieu = pmBus.LayThongTinInPhieuMuon(maPM);
            if (dtInPhieu.Rows.Count == 0) return;

            printRowIndex = 0;
            PrintDocument doc = new PrintDocument();
            doc.PrintPage += new PrintPageEventHandler(Doc_PrintPage);

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 800;
                preview.Height = 600;
                preview.ShowDialog();
            }
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            using (Font fontTitle = new Font("Arial", 16, FontStyle.Bold))
            using (Font fontHeader = new Font("Arial", 11, FontStyle.Bold))
            using (Font fontNormal = new Font("Arial", 10, FontStyle.Regular))
            {
                float left = 50;
                float y = 40;

                DataRow first = dtInPhieu.Rows[0];

                if (printRowIndex == 0)
                {
                    g.DrawString("THƯ VIỆN TƯ NHÂN - PHIẾU MƯỢN SÁCH", fontTitle, Brushes.Black, left, y);
                    y += 38;
                    g.DrawString("Mã phiếu mượn: " + first["MaPM"].ToString(), fontHeader, Brushes.Black, left, y);
                    y += 22;
                    g.DrawString("Ngày mượn: " + Convert.ToDateTime(first["NgayMuon"]).ToString("dd/MM/yyyy")
                        + "    |    Hạn trả: " + Convert.ToDateTime(first["HanTra"]).ToString("dd/MM/yyyy"), fontNormal, Brushes.Black, left, y);
                    y += 22;
                    g.DrawString("Độc giả: " + first["MaDG"].ToString() + " - " + first["TenDocGia"].ToString()
                        + " (SĐT: " + first["SoDienThoai"].ToString() + ")", fontNormal, Brushes.Black, left, y);
                    y += 22;
                    g.DrawString("Nhân viên lập: " + first["MaNV"].ToString() + " - " + first["TenNhanVien"].ToString(), fontNormal, Brushes.Black, left, y);
                    y += 28;
                }

                // Tiêu đề bảng
                g.DrawLine(Pens.Black, left, y, 760, y);
                y += 6;
                g.DrawString("STT", fontHeader, Brushes.Black, left, y);
                g.DrawString("Mã bản sách", fontHeader, Brushes.Black, left + 50, y);
                g.DrawString("Tên sách", fontHeader, Brushes.Black, left + 185, y);
                g.DrawString("Giá bìa (đ)", fontHeader, Brushes.Black, left + 600, y);
                y += 22;
                g.DrawLine(Pens.Black, left, y, 760, y);
                y += 8;

                while (printRowIndex < dtInPhieu.Rows.Count)
                {
                    if (y > e.MarginBounds.Bottom - 60)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    DataRow r = dtInPhieu.Rows[printRowIndex];
                    g.DrawString((printRowIndex + 1).ToString(), fontNormal, Brushes.Black, left, y);
                    g.DrawString(r["MaBanSach"].ToString(), fontNormal, Brushes.Black, left + 50, y);
                    g.DrawString(r["TenSach"].ToString(), fontNormal, Brushes.Black, left + 185, y);
                    g.DrawString(Convert.ToDecimal(r["GiaBia"]).ToString("N0"), fontNormal, Brushes.Black, left + 600, y);
                    y += 22;
                    printRowIndex++;
                }

                y += 10;
                g.DrawLine(Pens.Black, left, y, 760, y);
                y += 14;
                g.DrawString("Tổng số sách mượn: " + dtInPhieu.Rows.Count + " cuốn. (Miễn phí mượn – Không đặt cọc)", fontHeader, Brushes.Black, left, y);
                y += 30;
                g.DrawString("Lưu ý: Trả sách đúng hạn để tránh phát sinh phí phạt quá hạn.", fontNormal, Brushes.Black, left, y);

                e.HasMorePages = false;
                printRowIndex = 0;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
