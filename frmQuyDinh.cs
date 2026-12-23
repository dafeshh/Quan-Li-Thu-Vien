using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmQuyDinh : Form
    {
        private QuyDinh qdBus = new QuyDinh();

        public frmQuyDinh()
        {
            InitializeComponent();
        }

        private void frmQuyDinh_Load(object sender, EventArgs e)
        {
            if (frmMDI.VaiTro != "Admin")
            {
                MessageBox.Show("Chức năng này chỉ dành cho Quản trị viên (Admin).", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            try
            {
                DataRow r = qdBus.LayQuyDinh();
                nudSoSachToiDa.Value = Convert.ToInt32(r["SoSachMuonToiDa"]);
                nudSoNgayToiDa.Value = Convert.ToInt32(r["SoNgayMuonToiDa"]);
                txtMucPhat.Text = Convert.ToDecimal(r["MucPhatMoiNgay"]).ToString("0");
                txtTyLeDen.Text = Convert.ToDecimal(r["TyLeBoiThuongMatSach"]).ToString("0.00", CultureInfo.InvariantCulture);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp quy định: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            decimal mucPhat;
            decimal tyLe;
            if (!decimal.TryParse(txtMucPhat.Text.Trim(), out mucPhat) || mucPhat < 0)
            {
                MessageBox.Show("Mức phạt mỗi ngày phải là số không âm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMucPhat.Focus();
                return;
            }
            if (!decimal.TryParse(txtTyLeDen.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out tyLe) || tyLe < 0)
            {
                MessageBox.Show("Tỷ lệ bồi thường không hợp lệ (ví dụ: 1.00 hoặc 1.50).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTyLeDen.Focus();
                return;
            }

            try
            {
                qdBus.CapNhatQuyDinh((int)nudSoSachToiDa.Value, (int)nudSoNgayToiDa.Value, mucPhat, tyLe);
                MessageBox.Show("Cập nhật quy định hoạt động thư viện thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lưu quy định: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
