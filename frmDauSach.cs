using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmDauSach : Form
    {
        private DauSach dsBus = new DauSach();
        private bool themmoi = false;
        private bool dangNapCombo = false;

        public frmDauSach()
        {
            InitializeComponent();
        }

        private void frmDauSach_Load(object sender, EventArgs e)
        {
            try
            {
                NapComboBox();
                setNull();
                setButton(true);
                HienthiDauSach();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu đầu sách: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NapComboBox()
        {
            dangNapCombo = true;
            try
            {
                DataTable dtTL = dsBus.LayDSTheLoai();
                cboTheLoai.DataSource = dtTL;
                cboTheLoai.DisplayMember = "TenTheLoai";
                cboTheLoai.ValueMember = "MaTheLoai";

                DataTable dtLocTL = dtTL.Copy();
                DataRow rowAll = dtLocTL.NewRow();
                rowAll["MaTheLoai"] = "";
                rowAll["TenTheLoai"] = "-- Tất cả thể loại --";
                dtLocTL.Rows.InsertAt(rowAll, 0);
                cboLocTheLoai.DataSource = dtLocTL;
                cboLocTheLoai.DisplayMember = "TenTheLoai";
                cboLocTheLoai.ValueMember = "MaTheLoai";
                cboLocTheLoai.SelectedIndex = 0;

                DataTable dtTG = dsBus.LayDSTacGia();
                cboTacGia.DataSource = dtTG;
                cboTacGia.DisplayMember = "TenTacGia";
                cboTacGia.ValueMember = "MaTacGia";

                DataTable dtNXB = dsBus.LayDSNXB();
                cboNXB.DataSource = dtNXB;
                cboNXB.DisplayMember = "TenNXB";
                cboNXB.ValueMember = "MaNXB";
            }
            finally
            {
                dangNapCombo = false;
            }
        }

        private void setNull()
        {
            txtMaDauSach.Text = "";
            txtTenSach.Text = "";
            txtGiaBia.Text = "0";
            txtMoTa.Text = "";
            nudNamXB.Value = DateTime.Today.Year;
            nudSoLuong.Value = 1;
            if (cboTheLoai.Items.Count > 0) cboTheLoai.SelectedIndex = 0;
            if (cboTacGia.Items.Count > 0) cboTacGia.SelectedIndex = 0;
            if (cboNXB.Items.Count > 0) cboNXB.SelectedIndex = 0;
        }

        private void setButton(bool val)
        {
            btnThem.Enabled = val;
            btnXoa.Enabled = val;
            btnSua.Enabled = val;
            btnThoat.Enabled = val;
            btnLuu.Enabled = !val;
            btnHuy.Enabled = !val;

            txtTenSach.Enabled = !val;
            cboTheLoai.Enabled = !val;
            cboTacGia.Enabled = !val;
            cboNXB.Enabled = !val;
            nudNamXB.Enabled = !val;
            txtGiaBia.Enabled = !val;
            txtMoTa.Enabled = !val;
            nudSoLuong.Enabled = (!val && themmoi);

            btnNhapThemBanSach.Enabled = val;
            nudNhapThem.Enabled = val;
        }

        private bool KiemTraDuLieu(out decimal giaBia)
        {
            giaBia = 0;
            if (string.IsNullOrWhiteSpace(txtTenSach.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSach.Focus();
                return false;
            }
            if (cboTheLoai.SelectedValue == null || cboTacGia.SelectedValue == null || cboNXB.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ Thể loại, Tác giả và Nhà xuất bản.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(txtGiaBia.Text.Trim(), out giaBia) || giaBia < 0)
            {
                MessageBox.Show("Giá bìa phải là số không âm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiaBia.Focus();
                return false;
            }
            if (themmoi && nudSoLuong.Value < 0)
            {
                MessageBox.Show("Số lượng bản sách ban đầu không được âm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudSoLuong.Focus();
                return false;
            }
            return true;
        }

        private void HienthiDauSach()
        {
            lsvDauSach.Items.Clear();
            string maTL = (cboLocTheLoai.SelectedValue == null) ? "" : cboLocTheLoai.SelectedValue.ToString();
            DataTable dt = dsBus.TimDauSach(txtTimKiem.Text, maTL);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow r = dt.Rows[i];
                ListViewItem lvi = new ListViewItem(r["MaDauSach"].ToString());
                lvi.SubItems.Add(r["TenSach"].ToString());
                lvi.SubItems.Add(r["TenTheLoai"].ToString());
                lvi.SubItems.Add(r["TenTacGia"].ToString());
                lvi.SubItems.Add(r["TenNXB"].ToString());
                lvi.SubItems.Add(r["NamXuatBan"] == DBNull.Value ? "" : r["NamXuatBan"].ToString());
                decimal gia = r["GiaBia"] == DBNull.Value ? 0 : Convert.ToDecimal(r["GiaBia"]);
                lvi.SubItems.Add(gia.ToString("N0"));
                lvi.SubItems.Add(r["SoLuongTong"].ToString());
                int slSanSang = Convert.ToInt32(r["SoLuongSanSang"]);
                lvi.SubItems.Add(slSanSang.ToString());

                // Lưu DataRow vào Tag để đổ ngược chính xác lên ComboBox & Mô tả
                lvi.Tag = r;

                if (slSanSang == 0)
                {
                    lvi.BackColor = Color.MistyRose;
                }
                lsvDauSach.Items.Add(lvi);
            }
            lsvBanSach.Items.Clear();
        }

        private void HienthiBanSach(string index_ds)
        {
            lsvBanSach.Items.Clear();
            if (string.IsNullOrWhiteSpace(index_ds))
            {
                return;
            }
            DataTable dt = dsBus.LayDSBanSachTheoDauSach(index_ds);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow r = dt.Rows[i];
                ListViewItem lvi = new ListViewItem(r["MaBanSach"].ToString());
                string tt = r["TinhTrang"].ToString();
                lvi.SubItems.Add(tt);
                DateTime ngayNhap = Convert.ToDateTime(r["NgayNhap"]);
                lvi.SubItems.Add(ngayNhap.ToString("dd/MM/yyyy"));

                if (tt == "Mat")
                {
                    lvi.BackColor = Color.MistyRose;
                }
                else if (tt == "DangMuon")
                {
                    lvi.BackColor = Color.LightYellow;
                }
                lsvBanSach.Items.Add(lvi);
            }
        }

        private void lsvDauSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvDauSach.SelectedItems.Count == 0)
            {
                return;
            }
            try
            {
                ListViewItem item = lsvDauSach.SelectedItems[0];
                DataRow r = item.Tag as DataRow;
                if (r != null)
                {
                    txtMaDauSach.Text = r["MaDauSach"].ToString();
                    txtTenSach.Text = r["TenSach"].ToString();
                    cboTheLoai.SelectedValue = r["MaTheLoai"].ToString();
                    cboTacGia.SelectedValue = r["MaTacGia"].ToString();
                    cboNXB.SelectedValue = r["MaNXB"].ToString();
                    if (r["NamXuatBan"] != DBNull.Value)
                    {
                        int nam = Convert.ToInt32(r["NamXuatBan"]);
                        if (nam >= nudNamXB.Minimum && nam <= nudNamXB.Maximum)
                        {
                            nudNamXB.Value = nam;
                        }
                    }
                    txtGiaBia.Text = Convert.ToDecimal(r["GiaBia"]).ToString("0");
                    txtMoTa.Text = r["MoTa"] == DBNull.Value ? "" : r["MoTa"].ToString();
                    nudSoLuong.Value = Convert.ToInt32(r["SoLuongTong"]);

                    HienthiBanSach(txtMaDauSach.Text);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp bản sách vật lý: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            themmoi = true;
            setNull();
            setButton(false);
            txtTenSach.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDauSach.Text))
            {
                MessageBox.Show("Vui lòng chọn đầu sách cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            themmoi = false;
            setButton(false);
            txtTenSach.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            decimal giaBia;
            if (!KiemTraDuLieu(out giaBia))
            {
                return;
            }

            try
            {
                string maTL = cboTheLoai.SelectedValue.ToString();
                string maTG = cboTacGia.SelectedValue.ToString();
                string maNXB = cboNXB.SelectedValue.ToString();
                int namXB = (int)nudNamXB.Value;

                if (themmoi)
                {
                    int slBanDau = (int)nudSoLuong.Value;
                    string maMoi = dsBus.ThemDauSachVaBanSach(
                        txtTenSach.Text, maTL, maTG, maNXB, namXB, giaBia, txtMoTa.Text, slBanDau);
                    MessageBox.Show("Thêm đầu sách thành công! Mã đầu sách: " + maMoi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    dsBus.CapNhatDauSach(
                        txtMaDauSach.Text, txtTenSach.Text, maTL, maTG, maNXB, namXB, giaBia, txtMoTa.Text);
                    MessageBox.Show("Cập nhật đầu sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                HienthiDauSach();
                setNull();
                themmoi = false;
                setButton(true);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu đầu sách: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            themmoi = false;
            setNull();
            setButton(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDauSach.Text))
            {
                MessageBox.Show("Vui lòng chọn đầu sách cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa đầu sách [" + txtMaDauSach.Text + "] cùng các bản sách chưa mượn của nó?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (dr != DialogResult.Yes)
            {
                return;
            }

            try
            {
                dsBus.XoaDauSach(txtMaDauSach.Text);
                MessageBox.Show("Xóa đầu sách thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienthiDauSach();
                setNull();
                setButton(true);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi xóa đầu sách: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNhapThemBanSach_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDauSach.Text))
            {
                MessageBox.Show("Vui lòng chọn đầu sách cần nhập thêm bản sách vật lý.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int slThem = (int)nudNhapThem.Value;
            string maDS = txtMaDauSach.Text;

            try
            {
                dsBus.NhapThemBanSach(maDS, slThem);
                MessageBox.Show("Đã nhập thêm " + slThem + " bản sách vật lý cho đầu sách " + maDS + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienthiDauSach();
                HienthiBanSach(maDS);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nhập thêm bản sách: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                HienthiDauSach();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi tìm kiếm đầu sách: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboLocTheLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapCombo)
            {
                return;
            }
            try
            {
                HienthiDauSach();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lọc thể loại: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
