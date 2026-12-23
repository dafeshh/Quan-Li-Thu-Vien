using System;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmMDI : Form
    {
        public static int MaTK = 0;
        public static string MaNguoiDung = "";
        public static string HoTen = "";
        public static string VaiTro = "";

        public bool DaDangXuat = false;

        public frmMDI()
        {
            InitializeComponent();
        }

        private void frmMDI_Load(object sender, EventArgs e)
        {
            lblNguoiDung.Text = "Người dùng: " + HoTen + " (" + MaNguoiDung + ")";
            lblVaiTro.Text = " | Vai trò: " + VaiTro;
            lblNgayHienTai.Text = "Ngày làm việc: " + DateTime.Today.ToString("dd/MM/yyyy");

            // Phân quyền: Staff không được mở Nhân viên, Quản trị (Quy định) và Thống kê
            if (VaiTro != "Admin")
            {
                mnuNhanVien.Visible = false;
                mnuQuanTri.Visible = false;
                mnuThongKe.Visible = false;
            }
        }

        private void MoFormCon(Type formType)
        {
            for (int i = 0; i < this.MdiChildren.Length; i++)
            {
                if (this.MdiChildren[i].GetType() == formType)
                {
                    this.MdiChildren[i].Activate();
                    return;
                }
            }
            Form child = (Form)Activator.CreateInstance(formType);
            child.MdiParent = this;
            child.Show();
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            using (frmDoiMatKhau f = new frmDoiMatKhau())
            {
                f.ShowDialog();
            }
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có muốn đăng xuất khỏi hệ thống?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                MaTK = 0;
                MaNguoiDung = "";
                HoTen = "";
                VaiTro = "";
                DaDangXuat = true;
                this.Close();
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            DaDangXuat = false;
            this.Close();
        }

        private void mnuDauSach_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmDauSach));
        }

        private void mnuDanhMucSach_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmDanhMuc));
        }

        private void mnuDocGia_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmDocGia));
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            if (VaiTro != "Admin")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này.", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MoFormCon(typeof(frmNhanVien));
        }

        private void mnuLapPhieuMuon_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmMuonSach));
        }

        private void mnuTraSach_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmTraSach));
        }

        private void mnuPhieuPhat_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmPhieuPhat));
        }

        private void mnuQuyDinh_Click(object sender, EventArgs e)
        {
            if (VaiTro != "Admin")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này.", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MoFormCon(typeof(frmQuyDinh));
        }

        private void mnuBaoCaoThongKe_Click(object sender, EventArgs e)
        {
            if (VaiTro != "Admin")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này.", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MoFormCon(typeof(frmThongKe));
        }
    }
}
