using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmDocGiaPortal : Form
    {
        private DauSach dsBus = new DauSach();
        private DocGia dgBus = new DocGia();

        public bool DaDangXuat = false;

        public frmDocGiaPortal()
        {
            InitializeComponent();
        }

        private void frmDocGiaPortal_Load(object sender, EventArgs e)
        {
            lblChaoMung.Text = "Độc giả: " + frmMDI.HoTen + " (" + frmMDI.MaNguoiDung + ") | Mượn & trả sách thực hiện trực tiếp tại quầy thư viện.";
            try
            {
                NapTheLoai();
                HienthiTraCuuSach();
                HienthiSachDangMuon();
                HienthiLichSuVaPhat();
                HienthiThongTinCaNhan();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu cổng độc giả: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NapTheLoai()
        {
            DataTable dt = dsBus.LayDSTheLoai();
            DataRow r = dt.NewRow();
            r["MaTheLoai"] = "";
            r["TenTheLoai"] = "-- Tất cả thể loại --";
            dt.Rows.InsertAt(r, 0);
            cboTheLoai.DataSource = dt;
            cboTheLoai.DisplayMember = "TenTheLoai";
            cboTheLoai.ValueMember = "MaTheLoai";
            cboTheLoai.SelectedIndex = 0;
        }

        private void HienthiTraCuuSach()
        {
            lsvTraCuu.Items.Clear();
            string maTL = cboTheLoai.SelectedValue == null ? "" : cboTheLoai.SelectedValue.ToString();
            DataTable dt = dsBus.TimDauSach(txtTimSach.Text, maTL);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow r = dt.Rows[i];
                ListViewItem lvi = new ListViewItem(r["MaDauSach"].ToString());
                lvi.SubItems.Add(r["TenSach"].ToString());
                lvi.SubItems.Add(r["TenTheLoai"].ToString());
                lvi.SubItems.Add(r["TenTacGia"].ToString());
                lvi.SubItems.Add(r["TenNXB"].ToString());
                int san = Convert.ToInt32(r["SoLuongSanSang"]);
                lvi.SubItems.Add(san.ToString());
                if (san == 0)
                {
                    lvi.BackColor = Color.MistyRose;
                }
                lsvTraCuu.Items.Add(lvi);
            }
        }

        private void HienthiSachDangMuon()
        {
            lsvDangMuon.Items.Clear();
            DataTable dt = dgBus.LaySachDangMuonCuaDocGia(frmMDI.MaNguoiDung);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow r = dt.Rows[i];
                ListViewItem lvi = new ListViewItem(r["MaPM"].ToString());
                lvi.SubItems.Add(r["MaBanSach"].ToString());
                lvi.SubItems.Add(r["TenSach"].ToString());
                lvi.SubItems.Add(Convert.ToDateTime(r["NgayMuon"]).ToString("dd/MM/yyyy"));
                DateTime hanTra = Convert.ToDateTime(r["HanTra"]);
                lvi.SubItems.Add(hanTra.ToString("dd/MM/yyyy"));

                if (DateTime.Today > hanTra.Date)
                {
                    int tre = (DateTime.Today - hanTra.Date).Days;
                    lvi.SubItems.Add("Quá hạn " + tre + " ngày");
                    lvi.BackColor = Color.MistyRose;
                }
                else
                {
                    lvi.SubItems.Add("Đang mượn (trong hạn)");
                }
                lsvDangMuon.Items.Add(lvi);
            }
        }

        private void HienthiLichSuVaPhat()
        {
            lsvLichSu.Items.Clear();
            DataTable dtLS = dgBus.LayLichSuMuonTraCuaDocGia(frmMDI.MaNguoiDung);
            for (int i = 0; i < dtLS.Rows.Count; i++)
            {
                DataRow r = dtLS.Rows[i];
                ListViewItem lvi = new ListViewItem(r["MaPM"].ToString());
                lvi.SubItems.Add(r["MaBanSach"].ToString());
                lvi.SubItems.Add(r["TenSach"].ToString());
                lvi.SubItems.Add(Convert.ToDateTime(r["NgayMuon"]).ToString("dd/MM/yyyy"));
                string ngayTra = r["NgayTraThucTe"] == DBNull.Value ? "-" : Convert.ToDateTime(r["NgayTraThucTe"]).ToString("dd/MM/yyyy");
                lvi.SubItems.Add(ngayTra);
                lvi.SubItems.Add(r["TinhTrangTra"].ToString());
                lsvLichSu.Items.Add(lvi);
            }

            lsvPhat.Items.Clear();
            DataTable dtPP = dgBus.LayPhieuPhatCuaDocGia(frmMDI.MaNguoiDung);
            for (int i = 0; i < dtPP.Rows.Count; i++)
            {
                DataRow r = dtPP.Rows[i];
                ListViewItem lvi = new ListViewItem(r["MaPhieuPhat"].ToString());
                lvi.SubItems.Add(r["MaPM"].ToString());
                lvi.SubItems.Add(r["LoaiPhat"].ToString());
                lvi.SubItems.Add(Convert.ToDecimal(r["SoTienPhat"]).ToString("N0"));
                lvi.SubItems.Add(r["LyDo"] == DBNull.Value ? "" : r["LyDo"].ToString());
                string tt = r["TrangThaiThanhToan"].ToString();
                lvi.SubItems.Add(tt);
                if (tt == "ChuaThanhToan")
                {
                    lvi.BackColor = Color.MistyRose;
                }
                lsvPhat.Items.Add(lvi);
            }
        }

        private void HienthiThongTinCaNhan()
        {
            DataRow r = dgBus.LayThongTinCaNhan(frmMDI.MaNguoiDung);
            if (r != null)
            {
                txtMaDG.Text = r["MaDG"].ToString();
                txtHoTen.Text = r["HoTen"].ToString();
                txtSDT.Text = r["SoDienThoai"] == DBNull.Value ? "" : r["SoDienThoai"].ToString();
                txtDiaChi.Text = r["DiaChi"] == DBNull.Value ? "" : r["DiaChi"].ToString();
            }
        }

        private void btnTimSach_Click(object sender, EventArgs e)
        {
            try
            {
                HienthiTraCuuSach();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi tra cứu sách: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhatCaNhan_Click(object sender, EventArgs e)
        {
            if (!frmDocGia.KiemTraSoDienThoai(txtSDT.Text))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }
            try
            {
                dgBus.CapNhatThongTinCaNhan(frmMDI.MaNguoiDung, txtSDT.Text, txtDiaChi.Text);
                MessageBox.Show("Cập nhật thông tin cá nhân thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi cập nhật thông tin: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            using (frmDoiMatKhau f = new frmDoiMatKhau())
            {
                f.ShowDialog();
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            frmMDI.MaTK = 0;
            frmMDI.MaNguoiDung = "";
            frmMDI.HoTen = "";
            frmMDI.VaiTro = "";
            DaDangXuat = true;
            this.Close();
        }
    }
}
