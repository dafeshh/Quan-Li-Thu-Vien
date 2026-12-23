using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                NhanVien nvBus = new NhanVien();
                if (!nvBus.KiemTraCoAdmin())
                {
                    MessageBox.Show(
                        "Hệ thống chưa có tài khoản Quản trị viên (Admin). Vui lòng khởi tạo tài khoản Admin đầu tiên.",
                        "Khởi tạo hệ thống",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    using (frmKhoiTaoAdmin fInit = new frmKhoiTaoAdmin())
                    {
                        if (fInit.ShowDialog() != DialogResult.OK)
                        {
                            return;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Không thể kết nối cơ sở dữ liệu QuanLyThuVien. Vui lòng kiểm tra SQL Server và tệp App.config.\nChi tiết: " + ex.Message,
                    "Lỗi kết nối CSDL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khởi động ứng dụng: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // Vòng lặp đăng nhập -> điều hướng theo vai trò (Admin/Staff -> frmMDI; Reader -> frmDocGiaPortal)
            while (true)
            {
                using (frmDangNhap fLogin = new frmDangNhap())
                {
                    if (fLogin.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                }

                bool dangXuat = false;
                if (frmMDI.VaiTro == "Reader")
                {
                    using (frmDocGiaPortal fPortal = new frmDocGiaPortal())
                    {
                        Application.Run(fPortal);
                        dangXuat = fPortal.DaDangXuat;
                    }
                }
                else
                {
                    using (frmMDI fMain = new frmMDI())
                    {
                        Application.Run(fMain);
                        dangXuat = fMain.DaDangXuat;
                    }
                }

                if (!dangXuat)
                {
                    break;
                }
            }
        }
    }
}
