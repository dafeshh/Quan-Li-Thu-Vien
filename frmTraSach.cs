using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmTraSach : Form
    {
        private PhieuMuon pmBus = new PhieuMuon();
        private string maPMDangChon = "";

        public frmTraSach()
        {
            InitializeComponent();
        }

        private void frmTraSach_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddMonths(-3);
            dtpDenNgay.Value = DateTime.Today;
            cboTrangThai.SelectedIndex = 0;
            HienthiPhieuMuon();
        }

        private void HienthiPhieuMuon()
        {
            try
            {
                lsvPhieuMuon.Items.Clear();
                lsvChiTietMuon.Items.Clear();
                string tt = cboTrangThai.SelectedIndex <= 0 ? "" : cboTrangThai.SelectedItem.ToString();
                DataTable dt = pmBus.TimPhieuMuon(dtpTuNgay.Value, dtpDenNgay.Value, txtMaPhieuMuon.Text, txtDocGia.Text, tt);

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow r = dt.Rows[i];
                    ListViewItem lvi = new ListViewItem(r["MaPM"].ToString());
                    lvi.SubItems.Add(r["MaDG"].ToString());
                    lvi.SubItems.Add(r["TenDocGia"].ToString());
                    lvi.SubItems.Add(r["TenNhanVien"].ToString());
                    lvi.SubItems.Add(Convert.ToDateTime(r["NgayMuon"]).ToString("dd/MM/yyyy"));
                    DateTime hanTra = Convert.ToDateTime(r["HanTra"]);
                    lvi.SubItems.Add(hanTra.ToString("dd/MM/yyyy"));
                    int chuaTra = Convert.ToInt32(r["ChuaTra"]);
                    int tong = Convert.ToInt32(r["TongCuon"]);
                    lvi.SubItems.Add(chuaTra + " / " + tong);

                    string trangThai = r["TrangThai"].ToString();
                    if (trangThai == "DangMuon" && DateTime.Today > hanTra.Date)
                    {
                        lvi.SubItems.Add("Đang mượn (Quá hạn)");
                        lvi.BackColor = Color.MistyRose;
                    }
                    else if (trangThai == "DangMuon")
                    {
                        lvi.SubItems.Add("Đang mượn");
                        lvi.BackColor = Color.LightYellow;
                    }
                    else
                    {
                        lvi.SubItems.Add("Hoàn tất");
                    }

                    lsvPhieuMuon.Items.Add(lvi);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi tra cứu phiếu mượn: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienthiChiTiet(string maPM)
        {
            lsvChiTietMuon.Items.Clear();
            if (string.IsNullOrWhiteSpace(maPM)) return;

            DataTable dt = pmBus.LayChiTietPhieuMuon(maPM);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow r = dt.Rows[i];
                ListViewItem lvi = new ListViewItem(r["MaCTPM"].ToString());
                lvi.SubItems.Add(r["MaBanSach"].ToString());
                lvi.SubItems.Add(r["TenSach"].ToString());
                lvi.SubItems.Add(Convert.ToDecimal(r["GiaBia"]).ToString("N0"));
                DateTime hanTra = Convert.ToDateTime(r["HanTra"]).Date;
                lvi.SubItems.Add(hanTra.ToString("dd/MM/yyyy"));
                string ngayTra = r["NgayTraThucTe"] == DBNull.Value ? "-" : Convert.ToDateTime(r["NgayTraThucTe"]).ToString("dd/MM/yyyy");
                lvi.SubItems.Add(ngayTra);
                string ttTra = r["TinhTrangTra"].ToString();
                lvi.SubItems.Add(ttTra);

                int soNgayTre = 0;
                if (ttTra == "ChuaTra")
                {
                    soNgayTre = (DateTime.Today - hanTra).Days;
                    if (soNgayTre < 0) soNgayTre = 0;
                }
                else if (r["NgayTraThucTe"] != DBNull.Value)
                {
                    DateTime nt = Convert.ToDateTime(r["NgayTraThucTe"]).Date;
                    soNgayTre = (nt - hanTra).Days;
                    if (soNgayTre < 0) soNgayTre = 0;
                }
                lvi.SubItems.Add(soNgayTre.ToString());

                if (ttTra == "MatSach" || (ttTra == "ChuaTra" && soNgayTre > 0))
                {
                    lvi.BackColor = Color.MistyRose;
                }
                lsvChiTietMuon.Items.Add(lvi);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            maPMDangChon = "";
            HienthiPhieuMuon();
        }

        private void lsvPhieuMuon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvPhieuMuon.SelectedItems.Count == 0) return;
            try
            {
                maPMDangChon = lsvPhieuMuon.SelectedItems[0].SubItems[0].Text;
                HienthiChiTiet(maPMDangChon);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp chi tiết phiếu mượn: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTraCuonSach_Click(object sender, EventArgs e)
        {
            if (lsvChiTietMuon.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 cuốn sách cần trả trong danh sách chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ListViewItem item = lsvChiTietMuon.SelectedItems[0];
            if (item.SubItems[6].Text != "ChuaTra")
            {
                MessageBox.Show("Cuốn sách này đã được xử lý trước đó.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int maCTPM = Convert.ToInt32(item.SubItems[0].Text);
            string maBS = item.SubItems[1].Text;
            DialogResult dr = MessageBox.Show(
                "Xác nhận trả bản sách [" + maBS + "]?",
                "Xác nhận trả sách",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            try
            {
                string msg = pmBus.TraMotCuonSach(maCTPM);
                MessageBox.Show(msg, "Trả sách thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                string currentPM = maPMDangChon;
                HienthiPhieuMuon();
                if (!string.IsNullOrEmpty(currentPM))
                {
                    HienthiChiTiet(currentPM);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL khi trả sách: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBaoMatSach_Click(object sender, EventArgs e)
        {
            if (lsvChiTietMuon.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 cuốn sách cần báo mất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ListViewItem item = lsvChiTietMuon.SelectedItems[0];
            if (item.SubItems[6].Text != "ChuaTra")
            {
                MessageBox.Show("Cuốn sách này đã được xử lý trước đó.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int maCTPM = Convert.ToInt32(item.SubItems[0].Text);
            string maBS = item.SubItems[1].Text;
            string tenSach = item.SubItems[2].Text;
            DialogResult dr = MessageBox.Show(
                "Xác nhận báo MẤT bản sách [" + maBS + " - " + tenSach + "]?\nBản sách sẽ chuyển sang trạng thái 'Mat' và hệ thống lập phiếu bồi thường.",
                "Xác nhận báo mất sách",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (dr != DialogResult.Yes) return;

            try
            {
                string msg = pmBus.BaoMatSach(maCTPM);
                MessageBox.Show(msg, "Đã ghi nhận mất sách", MessageBoxButtons.OK, MessageBoxIcon.Information);
                string currentPM = maPMDangChon;
                HienthiPhieuMuon();
                if (!string.IsNullOrEmpty(currentPM))
                {
                    HienthiChiTiet(currentPM);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL khi báo mất sách: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
