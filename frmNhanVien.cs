using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmNhanVien : Form
    {
        private NhanVien nvBus = new NhanVien();
        private bool themmoi = false;

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            // Kiểm tra lại phân quyền Admin tại tầng Form_Load
            if (frmMDI.VaiTro != "Admin")
            {
                MessageBox.Show("Chức năng này chỉ dành cho Quản trị viên (Admin).", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            setNull();
            setButton(true);
            HienthiNhanVien();
        }

        private void setNull()
        {
            txtMaNV.Text = "";
            txtHoTen.Text = "";
            dtpNgaySinh.Value = new DateTime(1995, 1, 1);
            txtSDT.Text = "";
            txtDiaChi.Text = "";
            txtTenDangNhap.Text = "";
            txtMatKhau.Text = "";
            if (cboVaiTro.Items.Count > 1) cboVaiTro.SelectedIndex = 1;
        }

        private void setButton(bool val)
        {
            btnThem.Enabled = val;
            btnXoa.Enabled = val;
            btnSua.Enabled = val;
            btnThoat.Enabled = val;
            btnMoKhoa.Enabled = val;
            btnDatLaiMK.Enabled = val;
            btnLuu.Enabled = !val;
            btnHuy.Enabled = !val;

            txtHoTen.Enabled = !val;
            dtpNgaySinh.Enabled = !val;
            txtSDT.Enabled = !val;
            txtDiaChi.Enabled = !val;
            cboVaiTro.Enabled = !val;
            txtTenDangNhap.Enabled = (!val && themmoi);
            txtMatKhau.Enabled = (!val && themmoi);
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txtSDT.Text) && !frmDocGia.KiemTraSoDienThoai(txtSDT.Text))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }
            if (cboVaiTro.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn vai trò.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (themmoi)
            {
                if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void HienthiNhanVien()
        {
            try
            {
                lsvNhanVien.Items.Clear();
                DataTable dt = nvBus.LayDSNhanVien();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow r = dt.Rows[i];
                    ListViewItem lvi = new ListViewItem(r["MaNV"].ToString());
                    lvi.SubItems.Add(r["HoTen"].ToString());
                    string ns = r["NgaySinh"] == DBNull.Value ? "" : Convert.ToDateTime(r["NgaySinh"]).ToString("dd/MM/yyyy");
                    lvi.SubItems.Add(ns);
                    lvi.SubItems.Add(r["SoDienThoai"] == DBNull.Value ? "" : r["SoDienThoai"].ToString());
                    lvi.SubItems.Add(r["DiaChi"] == DBNull.Value ? "" : r["DiaChi"].ToString());
                    lvi.SubItems.Add(r["TenDangNhap"] == DBNull.Value ? "" : r["TenDangNhap"].ToString());
                    lvi.SubItems.Add(r["VaiTro"] == DBNull.Value ? "" : r["VaiTro"].ToString());
                    bool hoatDong = Convert.ToBoolean(r["TrangThai"]);
                    lvi.SubItems.Add(hoatDong ? "Đang hoạt động" : "Đã khóa");
                    if (!hoatDong)
                    {
                        lvi.BackColor = Color.MistyRose;
                    }
                    lsvNhanVien.Items.Add(lvi);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp danh sách nhân viên: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lsvNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvNhanVien.SelectedItems.Count == 0)
            {
                return;
            }
            ListViewItem item = lsvNhanVien.SelectedItems[0];
            txtMaNV.Text = item.SubItems[0].Text;
            txtHoTen.Text = item.SubItems[1].Text;
            if (!string.IsNullOrWhiteSpace(item.SubItems[2].Text))
            {
                dtpNgaySinh.Value = DateTime.ParseExact(item.SubItems[2].Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            txtSDT.Text = item.SubItems[3].Text;
            txtDiaChi.Text = item.SubItems[4].Text;
            txtTenDangNhap.Text = item.SubItems[5].Text;
            cboVaiTro.SelectedItem = item.SubItems[6].Text;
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
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                string vaiTro = cboVaiTro.SelectedItem.ToString();
                if (themmoi)
                {
                    string maMoi = nvBus.ThemNhanVienVaTaiKhoan(
                        txtHoTen.Text, dtpNgaySinh.Value, txtSDT.Text, txtDiaChi.Text,
                        txtTenDangNhap.Text, txtMatKhau.Text, vaiTro);
                    MessageBox.Show("Thêm nhân viên thành công! Mã NV: " + maMoi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    nvBus.CapNhatNhanVien(txtMaNV.Text, txtHoTen.Text, dtpNgaySinh.Value, txtSDT.Text, txtDiaChi.Text, vaiTro);
                    MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                HienthiNhanVien();
                themmoi = false;
                setNull();
                setButton(true);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu nhân viên: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần khóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtMaNV.Text == frmMDI.MaNguoiDung)
            {
                MessageBox.Show("Không thể tự khóa tài khoản Admin đang đăng nhập.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show(
                "Bạn có chắc chắn muốn khóa (xóa mềm) tài khoản nhân viên [" + txtMaNV.Text + " - " + txtHoTen.Text + "]?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            try
            {
                nvBus.KhoaMoTaiKhoanNhanVien(txtMaNV.Text, false, frmMDI.MaNguoiDung);
                MessageBox.Show("Đã khóa tài khoản nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienthiNhanVien();
                setNull();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi khóa nhân viên: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMoKhoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần mở khóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                nvBus.KhoaMoTaiKhoanNhanVien(txtMaNV.Text, true, frmMDI.MaNguoiDung);
                MessageBox.Show("Đã mở khóa tài khoản nhân viên [" + txtMaNV.Text + "].", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienthiNhanVien();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi mở khóa nhân viên: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDatLaiMK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần đặt lại mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form fInput = new Form();
            fInput.Width = 360;
            fInput.Height = 160;
            fInput.FormBorderStyle = FormBorderStyle.FixedDialog;
            fInput.StartPosition = FormStartPosition.CenterParent;
            fInput.Text = "Đặt lại mật khẩu cho " + txtMaNV.Text;
            fInput.MaximizeBox = false;
            fInput.MinimizeBox = false;

            Label lbl = new Label();
            lbl.Text = "Nhập mật khẩu mới (tối thiểu 8 ký tự):";
            lbl.Left = 16;
            lbl.Top = 18;
            lbl.AutoSize = true;

            TextBox txtNewPass = new TextBox();
            txtNewPass.Left = 16;
            txtNewPass.Top = 42;
            txtNewPass.Width = 310;
            txtNewPass.UseSystemPasswordChar = true;

            Button btnOk = new Button();
            btnOk.Text = "Xác nhận";
            btnOk.Left = 156;
            btnOk.Top = 78;
            btnOk.Width = 80;
            btnOk.DialogResult = DialogResult.OK;

            Button btnCancel = new Button();
            btnCancel.Text = "Hủy";
            btnCancel.Left = 246;
            btnCancel.Top = 78;
            btnCancel.Width = 80;
            btnCancel.DialogResult = DialogResult.Cancel;

            fInput.Controls.Add(lbl);
            fInput.Controls.Add(txtNewPass);
            fInput.Controls.Add(btnOk);
            fInput.Controls.Add(btnCancel);
            fInput.AcceptButton = btnOk;
            fInput.CancelButton = btnCancel;

            if (fInput.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    nvBus.DatLaiMatKhau(txtMaNV.Text, txtNewPass.Text);
                    MessageBox.Show("Đặt lại mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Lỗi đặt lại mật khẩu: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            fInput.Dispose();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
