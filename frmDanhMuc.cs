using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmDanhMuc : Form
    {
        private DanhMuc dmBus = new DanhMuc();
        private bool themmoi = false;

        public frmDanhMuc()
        {
            InitializeComponent();
        }

        private void frmDanhMuc_Load(object sender, EventArgs e)
        {
            CapNhatNhanTheoTab();
            setNull();
            setButton(true);
            HienthiDanhMuc();
        }

        private void CapNhatNhanTheoTab()
        {
            if (tabDanhMuc.SelectedIndex == 0)
            {
                lblMa.Text = "Mã thể loại:";
                lblTen.Text = "Tên thể loại:";
                lblMoTaHoacDiaChi.Text = "Mô tả:";
                lblSoDienThoai.Visible = false;
                txtSoDienThoai.Visible = false;
                colMa.Text = "Mã thể loại";
                colTen.Text = "Tên thể loại";
                colThongTinThem.Text = "Mô tả";
                colSDT.Width = 0;
            }
            else if (tabDanhMuc.SelectedIndex == 1)
            {
                lblMa.Text = "Mã tác giả:";
                lblTen.Text = "Tên tác giả:";
                lblMoTaHoacDiaChi.Text = "Tiểu sử:";
                lblSoDienThoai.Visible = false;
                txtSoDienThoai.Visible = false;
                colMa.Text = "Mã tác giả";
                colTen.Text = "Tên tác giả";
                colThongTinThem.Text = "Tiểu sử";
                colSDT.Width = 0;
            }
            else
            {
                lblMa.Text = "Mã NXB:";
                lblTen.Text = "Tên NXB:";
                lblMoTaHoacDiaChi.Text = "Địa chỉ:";
                lblSoDienThoai.Visible = true;
                txtSoDienThoai.Visible = true;
                colMa.Text = "Mã NXB";
                colTen.Text = "Tên nhà xuất bản";
                colThongTinThem.Text = "Địa chỉ";
                colSDT.Width = 135;
            }
        }

        private void setNull()
        {
            txtMa.Text = "";
            txtTen.Text = "";
            txtMoTaHoacDiaChi.Text = "";
            txtSoDienThoai.Text = "";
        }

        private void setButton(bool val)
        {
            btnThem.Enabled = val;
            btnXoa.Enabled = val;
            btnSua.Enabled = val;
            btnThoat.Enabled = val;
            btnLuu.Enabled = !val;
            btnHuy.Enabled = !val;

            txtMa.Enabled = (!val && themmoi);
            txtTen.Enabled = !val;
            txtMoTaHoacDiaChi.Enabled = !val;
            txtSoDienThoai.Enabled = !val;
            tabDanhMuc.Enabled = val;
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text))
            {
                MessageBox.Show("Vui lòng nhập mã danh mục.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMa.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTen.Focus();
                return false;
            }
            return true;
        }

        private void HienthiDanhMuc()
        {
            try
            {
                lsvDanhMuc.Items.Clear();
                DataTable dt;
                if (tabDanhMuc.SelectedIndex == 0)
                {
                    dt = dmBus.LayDSTheLoai();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        ListViewItem lvi = new ListViewItem(dt.Rows[i]["MaTheLoai"].ToString());
                        lvi.SubItems.Add(dt.Rows[i]["TenTheLoai"].ToString());
                        lvi.SubItems.Add(dt.Rows[i]["MoTa"] == DBNull.Value ? "" : dt.Rows[i]["MoTa"].ToString());
                        lvi.SubItems.Add("");
                        lsvDanhMuc.Items.Add(lvi);
                    }
                }
                else if (tabDanhMuc.SelectedIndex == 1)
                {
                    dt = dmBus.LayDSTacGia();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        ListViewItem lvi = new ListViewItem(dt.Rows[i]["MaTacGia"].ToString());
                        lvi.SubItems.Add(dt.Rows[i]["TenTacGia"].ToString());
                        lvi.SubItems.Add(dt.Rows[i]["TieuSu"] == DBNull.Value ? "" : dt.Rows[i]["TieuSu"].ToString());
                        lvi.SubItems.Add("");
                        lsvDanhMuc.Items.Add(lvi);
                    }
                }
                else
                {
                    dt = dmBus.LayDSNXB();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        ListViewItem lvi = new ListViewItem(dt.Rows[i]["MaNXB"].ToString());
                        lvi.SubItems.Add(dt.Rows[i]["TenNXB"].ToString());
                        lvi.SubItems.Add(dt.Rows[i]["DiaChi"] == DBNull.Value ? "" : dt.Rows[i]["DiaChi"].ToString());
                        lvi.SubItems.Add(dt.Rows[i]["SoDienThoai"] == DBNull.Value ? "" : dt.Rows[i]["SoDienThoai"].ToString());
                        lsvDanhMuc.Items.Add(lvi);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tabDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            themmoi = false;
            CapNhatNhanTheoTab();
            setNull();
            setButton(true);
            HienthiDanhMuc();
        }

        private void lsvDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvDanhMuc.SelectedItems.Count == 0)
            {
                return;
            }
            ListViewItem item = lsvDanhMuc.SelectedItems[0];
            txtMa.Text = item.SubItems[0].Text;
            txtTen.Text = item.SubItems[1].Text;
            txtMoTaHoacDiaChi.Text = item.SubItems[2].Text;
            txtSoDienThoai.Text = item.SubItems[3].Text;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            themmoi = true;
            setNull();
            setButton(false);
            txtMa.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text))
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            themmoi = false;
            setButton(false);
            txtTen.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu())
            {
                return;
            }

            try
            {
                if (tabDanhMuc.SelectedIndex == 0)
                {
                    if (themmoi) dmBus.ThemTheLoai(txtMa.Text, txtTen.Text, txtMoTaHoacDiaChi.Text);
                    else dmBus.CapNhatTheLoai(txtMa.Text, txtTen.Text, txtMoTaHoacDiaChi.Text);
                }
                else if (tabDanhMuc.SelectedIndex == 1)
                {
                    if (themmoi) dmBus.ThemTacGia(txtMa.Text, txtTen.Text, txtMoTaHoacDiaChi.Text);
                    else dmBus.CapNhatTacGia(txtMa.Text, txtTen.Text, txtMoTaHoacDiaChi.Text);
                }
                else
                {
                    if (themmoi) dmBus.ThemNXB(txtMa.Text, txtTen.Text, txtMoTaHoacDiaChi.Text, txtSoDienThoai.Text);
                    else dmBus.CapNhatNXB(txtMa.Text, txtTen.Text, txtMoTaHoacDiaChi.Text, txtSoDienThoai.Text);
                }

                MessageBox.Show("Lưu danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienthiDanhMuc();
                themmoi = false;
                setNull();
                setButton(true);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Mã danh mục đã tồn tại trong hệ thống.", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi lưu danh mục: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
            if (string.IsNullOrWhiteSpace(txtMa.Text))
            {
                MessageBox.Show("Vui lòng chọn mục cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa [" + txtMa.Text + " - " + txtTen.Text + "]?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (dr != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (tabDanhMuc.SelectedIndex == 0) dmBus.XoaTheLoai(txtMa.Text);
                else if (tabDanhMuc.SelectedIndex == 1) dmBus.XoaTacGia(txtMa.Text);
                else dmBus.XoaNXB(txtMa.Text);

                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienthiDanhMuc();
                setNull();
                setButton(true);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi xóa danh mục: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
