using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmDocGia : Form
    {
        private DocGia dgBus = new DocGia();
        private bool themmoi = false;

        public frmDocGia()
        {
            InitializeComponent();
        }

        private void frmDocGia_Load(object sender, EventArgs e)
        {
            setNull();
            setButton(true);
            HienthiDocGia();
        }

        private void setNull()
        {
            txtMaDG.Text = "";
            txtHoTen.Text = "";
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            txtSDT.Text = "";
            txtDiaChi.Text = "";
            txtTenDangNhap.Text = "";
            txtMatKhau.Text = "";
        }

        private void setButton(bool val)
        {
            btnThem.Enabled = val;
            btnXoa.Enabled = val;
            btnSua.Enabled = val;
            btnThoat.Enabled = val;
            btnKhoaMoThe.Enabled = val;
            btnLuu.Enabled = !val;
            btnHuy.Enabled = !val;

            txtHoTen.Enabled = !val;
            dtpNgaySinh.Enabled = !val;
            txtSDT.Enabled = !val;
            txtDiaChi.Enabled = !val;
            txtTenDangNhap.Enabled = (!val && themmoi);
            txtMatKhau.Enabled = (!val && themmoi);
        }

        public static bool KiemTraSoDienThoai(string sdt)
        {
            if (string.IsNullOrWhiteSpace(sdt)) return false;
            string s = sdt.Trim();
            if (s.Length != 10 || s[0] != '0') return false;
            for (int i = 0; i < s.Length; i++)
            {
                if (!char.IsDigit(s[i])) return false;
            }
            return true;
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên độc giả.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }
            if (!KiemTraSoDienThoai(txtSDT.Text))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }
            if (themmoi)
            {
                if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập cho tài khoản độc giả.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDangNhap.Focus();
                    return false;
                }
                if (txtMatKhau.Text.Length < 8)
                {
                    MessageBox.Show("Mật khẩu phải có tối thiểu 8 ký tự.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Focus();
                    return false;
                }
            }
            return true;
        }

        private void HienthiDocGia()
        {
            try
            {
                lsvDocGia.Items.Clear();
                DataTable dt = dgBus.TimDocGia(txtTimKiem.Text);
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow r = dt.Rows[i];
                    ListViewItem lvi = new ListViewItem(r["MaDG"].ToString());
                    lvi.SubItems.Add(r["HoTen"].ToString());
                    string ngaySinh = r["NgaySinh"] == DBNull.Value ? "" : Convert.ToDateTime(r["NgaySinh"]).ToString("dd/MM/yyyy");
                    lvi.SubItems.Add(ngaySinh);
                    lvi.SubItems.Add(r["SoDienThoai"] == DBNull.Value ? "" : r["SoDienThoai"].ToString());
                    lvi.SubItems.Add(r["DiaChi"] == DBNull.Value ? "" : r["DiaChi"].ToString());
                    lvi.SubItems.Add(Convert.ToDateTime(r["NgayDangKy"]).ToString("dd/MM/yyyy"));
                    lvi.SubItems.Add(r["TenDangNhap"] == DBNull.Value ? "" : r["TenDangNhap"].ToString());
                    string trangThai = r["TrangThaiThe"].ToString();
                    lvi.SubItems.Add(trangThai);

                    if (trangThai == "Khoa")
                    {
                        lvi.BackColor = Color.MistyRose;
                    }
                    lsvDocGia.Items.Add(lvi);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp danh sách độc giả: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lsvDocGia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvDocGia.SelectedItems.Count == 0)
            {
                return;
            }
            ListViewItem item = lsvDocGia.SelectedItems[0];
            txtMaDG.Text = item.SubItems[0].Text;
            txtHoTen.Text = item.SubItems[1].Text;
            DateTime ns;
            if (DateTime.TryParseExact(item.SubItems[2].Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ns))
            {
                dtpNgaySinh.Value = ns;
            }
            txtSDT.Text = item.SubItems[3].Text;
            txtDiaChi.Text = item.SubItems[4].Text;
            txtTenDangNhap.Text = item.SubItems[6].Text;
            txtMatKhau.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            themmoi = true;
            setNull();
            setButton(false);
            txtHoTen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDG.Text))
            {
                MessageBox.Show("Vui lòng chọn độc giả cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            themmoi = false;
            setButton(false);
            txtHoTen.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu())
            {
                return;
            }

            try
            {
                if (themmoi)
                {
                    string maMoi = dgBus.ThemDocGiaVaTaiKhoan(
                        txtHoTen.Text, dtpNgaySinh.Value, txtSDT.Text, txtDiaChi.Text,
                        txtTenDangNhap.Text, txtMatKhau.Text);
                    MessageBox.Show("Thêm độc giả và cấp tài khoản Reader thành công! Mã ĐG: " + maMoi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    dgBus.CapNhatDocGia(txtMaDG.Text, txtHoTen.Text, dtpNgaySinh.Value, txtSDT.Text, txtDiaChi.Text);
                    MessageBox.Show("Cập nhật thông tin độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                HienthiDocGia();
                themmoi = false;
                setNull();
                setButton(true);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu độc giả: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (string.IsNullOrWhiteSpace(txtMaDG.Text))
            {
                MessageBox.Show("Vui lòng chọn độc giả cần khóa thẻ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show(
                "Xác nhận khóa thẻ (xóa mềm) độc giả [" + txtMaDG.Text + " - " + txtHoTen.Text + "]?\nĐộc giả sẽ không thể đăng nhập hoặc mượn sách mới.",
                "Xác nhận khóa thẻ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (dr != DialogResult.Yes)
            {
                return;
            }

            try
            {
                dgBus.KhoaMoTheDocGia(txtMaDG.Text, false);
                MessageBox.Show("Đã khóa thẻ và tài khoản độc giả.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienthiDocGia();
                setNull();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi khóa thẻ độc giả: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKhoaMoThe_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDG.Text))
            {
                MessageBox.Show("Vui lòng chọn độc giả cần mở khóa thẻ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                dgBus.KhoaMoTheDocGia(txtMaDG.Text, true);
                MessageBox.Show("Đã mở khóa thẻ và tài khoản độc giả [" + txtMaDG.Text + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienthiDocGia();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi mở khóa thẻ: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            HienthiDocGia();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
