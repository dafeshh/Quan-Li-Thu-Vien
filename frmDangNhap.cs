using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmDangNhap : Form
    {
        private NhanVien nvBus = new NhanVien();
        private int soLanSai = 0;
        private const int SoLanSaiToiDa = 5;

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (soLanSai >= SoLanSaiToiDa)
            {
                MessageBox.Show("Bạn đã nhập sai quá " + SoLanSaiToiDa + " lần. Vui lòng khởi động lại ứng dụng hoặc liên hệ Quản trị viên.", "Tạm khóa đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text) || string.IsNullOrEmpty(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataRow r = nvBus.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                if (r == null)
                {
                    soLanSai++;
                    int conLai = SoLanSaiToiDa - soLanSai;
                    string msg = conLai > 0
                        ? "Sai tên đăng nhập hoặc mật khẩu. (Còn " + conLai + " lần thử)"
                        : "Sai tên đăng nhập hoặc mật khẩu. Đã vượt quá số lần thử cho phép.";
                    MessageBox.Show(msg, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    if (conLai <= 0)
                    {
                        btnDangNhap.Enabled = false;
                    }
                    return;
                }
                soLanSai = 0;

                frmMDI.MaTK = Convert.ToInt32(r["MaTK"]);
                frmMDI.VaiTro = r["VaiTro"].ToString();
                if (frmMDI.VaiTro == "Reader")
                {
                    frmMDI.MaNguoiDung = r["MaDG"].ToString();
                    frmMDI.HoTen = r["HoTenDG"].ToString();
                }
                else
                {
                    frmMDI.MaNguoiDung = r["MaNV"] == DBNull.Value ? "" : r["MaNV"].ToString();
                    frmMDI.HoTen = r["HoTenNV"] == DBNull.Value ? r["TenDangNhap"].ToString() : r["HoTenNV"].ToString();
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL khi đăng nhập: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
