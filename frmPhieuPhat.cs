using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmPhieuPhat : Form
    {
        private PhieuPhat ppBus = new PhieuPhat();
        private DataRow rowInBienLai;

        public frmPhieuPhat()
        {
            InitializeComponent();
        }

        private void frmPhieuPhat_Load(object sender, EventArgs e)
        {
            cboLoaiPhat.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
            HienthiPhieuPhat();
        }

        private void HienthiPhieuPhat()
        {
            try
            {
                lsvPhieuPhat.Items.Clear();
                string loai = cboLoaiPhat.SelectedIndex <= 0 ? "" : cboLoaiPhat.SelectedItem.ToString();
                string tt = cboTrangThai.SelectedIndex <= 0 ? "" : cboTrangThai.SelectedItem.ToString();
                DataTable dt = ppBus.TimPhieuPhat(txtTimKiem.Text, loai, tt);

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow r = dt.Rows[i];
                    ListViewItem lvi = new ListViewItem(r["MaPhieuPhat"].ToString());
                    lvi.SubItems.Add(r["MaPM"].ToString());
                    lvi.SubItems.Add(r["MaBanSach"].ToString());
                    lvi.SubItems.Add(r["MaDG"].ToString() + " - " + r["TenDocGia"].ToString());
                    lvi.SubItems.Add(r["LoaiPhat"].ToString());
                    lvi.SubItems.Add(r["SoNgayTre"].ToString());
                    lvi.SubItems.Add(Convert.ToDecimal(r["SoTienPhat"]).ToString("N0"));
                    lvi.SubItems.Add(r["LyDo"] == DBNull.Value ? "" : r["LyDo"].ToString());
                    string trangThai = r["TrangThaiThanhToan"].ToString();
                    lvi.SubItems.Add(trangThai);
                    lvi.SubItems.Add(Convert.ToDateTime(r["NgayLap"]).ToString("dd/MM/yyyy"));

                    if (trangThai == "ChuaThanhToan")
                    {
                        lvi.BackColor = Color.MistyRose;
                    }
                    lsvPhieuPhat.Items.Add(lvi);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp danh sách phiếu phạt: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            HienthiPhieuPhat();
        }

        private void btnXacNhanThu_Click(object sender, EventArgs e)
        {
            if (lsvPhieuPhat.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu phạt cần thu tiền.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ListViewItem item = lsvPhieuPhat.SelectedItems[0];
            if (item.SubItems[8].Text == "DaThanhToan")
            {
                MessageBox.Show("Phiếu phạt này đã được thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int maPP = Convert.ToInt32(item.SubItems[0].Text);
            string soTien = item.SubItems[6].Text;
            DialogResult dr = MessageBox.Show(
                "Xác nhận đã thu đủ " + soTien + " đ cho phiếu phạt #" + maPP + "?",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            try
            {
                ppBus.XacNhanThanhToan(maPP);
                HienthiPhieuPhat();

                DialogResult drIn = MessageBox.Show(
                    "Đã xác nhận thanh toán thành công!\nBạn có muốn xem trước và in biên lai không?",
                    "Thành công",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);
                if (drIn == DialogResult.Yes)
                {
                    InBienLai(maPP);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi xác nhận thanh toán: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnInBienLai_Click(object sender, EventArgs e)
        {
            if (lsvPhieuPhat.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu phạt cần in biên lai.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int maPP = Convert.ToInt32(lsvPhieuPhat.SelectedItems[0].SubItems[0].Text);
            InBienLai(maPP);
        }

        private void InBienLai(int maPP)
        {
            try
            {
                rowInBienLai = ppBus.LayThongTinInPhieuPhat(maPP);
                if (rowInBienLai == null) return;

                PrintDocument doc = new PrintDocument();
                doc.PrintPage += new PrintPageEventHandler(Doc_PrintPage);

                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    preview.Document = doc;
                    preview.Width = 750;
                    preview.Height = 550;
                    preview.ShowDialog();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu in biên lai: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            using (Font fontTitle = new Font("Arial", 16, FontStyle.Bold))
            using (Font fontBold = new Font("Arial", 11, FontStyle.Bold))
            using (Font fontNormal = new Font("Arial", 10, FontStyle.Regular))
            {
                float left = 60;
                float y = 50;

                g.DrawString("THƯ VIỆN TƯ NHÂN - BIÊN LAI THU TIỀN PHẠT", fontTitle, Brushes.Black, left, y);
                y += 42;
                g.DrawLine(Pens.Black, left, y, 740, y);
                y += 16;

                g.DrawString("Mã phiếu phạt: #" + rowInBienLai["MaPhieuPhat"].ToString(), fontBold, Brushes.Black, left, y);
                y += 24;
                g.DrawString("Ngày lập: " + Convert.ToDateTime(rowInBienLai["NgayLap"]).ToString("dd/MM/yyyy HH:mm"), fontNormal, Brushes.Black, left, y);
                y += 24;
                g.DrawString("Mã phiếu mượn: " + rowInBienLai["MaPM"].ToString(), fontNormal, Brushes.Black, left, y);
                y += 24;
                g.DrawString("Độc giả: " + rowInBienLai["MaDG"].ToString() + " - " + rowInBienLai["TenDocGia"].ToString()
                    + " (SĐT: " + rowInBienLai["SoDienThoai"].ToString() + ")", fontNormal, Brushes.Black, left, y);
                y += 24;
                g.DrawString("Bản sách: " + rowInBienLai["MaBanSach"].ToString() + " - " + rowInBienLai["TenSach"].ToString(), fontNormal, Brushes.Black, left, y);
                y += 24;
                g.DrawString("Loại vi phạm: " + rowInBienLai["LoaiPhat"].ToString() + " (Số ngày trễ: " + rowInBienLai["SoNgayTre"].ToString() + ")", fontNormal, Brushes.Black, left, y);
                y += 24;
                g.DrawString("Lý do: " + rowInBienLai["LyDo"].ToString(), fontNormal, Brushes.Black, left, y);
                y += 32;
                g.DrawString("TỔNG TIỀN: " + Convert.ToDecimal(rowInBienLai["SoTienPhat"]).ToString("N0") + " VNĐ", fontBold, Brushes.Black, left, y);
                y += 24;
                g.DrawString("Trạng thái: " + rowInBienLai["TrangThaiThanhToan"].ToString(), fontBold, Brushes.Black, left, y);
                y += 34;
                g.DrawString("Nhân viên thu: " + frmMDI.HoTen + " (" + frmMDI.MaNguoiDung + ")", fontNormal, Brushes.Black, left, y);

                e.HasMorePages = false;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
