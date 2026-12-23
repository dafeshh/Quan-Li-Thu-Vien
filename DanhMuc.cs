using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyThuVien
{
    /// <summary>
    /// Lớp nghiệp vụ Quản lý Danh mục: Thể loại, Tác giả, Nhà xuất bản.
    /// </summary>
    public class DanhMuc
    {
        private Database db;

        public DanhMuc()
        {
            db = new Database();
        }

        // ===================== THỂ LOẠI =====================
        public DataTable LayDSTheLoai()
        {
            return db.Execute("SELECT MaTheLoai, TenTheLoai, MoTa FROM THELOAI ORDER BY MaTheLoai");
        }

        public void ThemTheLoai(string index_tl, string tenTheLoai, string moTa)
        {
            string sql = "INSERT INTO THELOAI (MaTheLoai, TenTheLoai, MoTa) VALUES (@ma, @ten, @moTa)";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@ma", SqlDbType.VarChar, 15) { Value = index_tl.Trim().ToUpper() },
                new SqlParameter("@ten", SqlDbType.NVarChar, 100) { Value = tenTheLoai.Trim() },
                new SqlParameter("@moTa", SqlDbType.NVarChar, 255) { Value = string.IsNullOrWhiteSpace(moTa) ? (object)DBNull.Value : moTa.Trim() }
            };
            db.ExecuteNonQuery(sql, prms);
        }

        public void CapNhatTheLoai(string index_tl, string tenTheLoai, string moTa)
        {
            string sql = "UPDATE THELOAI SET TenTheLoai = @ten, MoTa = @moTa WHERE MaTheLoai = @ma";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@ma", SqlDbType.VarChar, 15) { Value = index_tl.Trim() },
                new SqlParameter("@ten", SqlDbType.NVarChar, 100) { Value = tenTheLoai.Trim() },
                new SqlParameter("@moTa", SqlDbType.NVarChar, 255) { Value = string.IsNullOrWhiteSpace(moTa) ? (object)DBNull.Value : moTa.Trim() }
            };
            db.ExecuteNonQuery(sql, prms);
        }

        public void XoaTheLoai(string index_tl)
        {
            object obj = db.ExecuteScalar("SELECT COUNT(*) FROM DAUSACH WHERE MaTheLoai = @ma",
                new SqlParameter[] { new SqlParameter("@ma", SqlDbType.VarChar, 15) { Value = index_tl } });
            int count = (obj == null || obj == DBNull.Value) ? 0 : Convert.ToInt32(obj);
            if (count > 0)
            {
                throw new Exception("Không thể xóa thể loại này vì đang có " + count + " đầu sách sử dụng.");
            }
            db.ExecuteNonQuery("DELETE FROM THELOAI WHERE MaTheLoai = @ma",
                new SqlParameter[] { new SqlParameter("@ma", SqlDbType.VarChar, 15) { Value = index_tl } });
        }

        // ===================== TÁC GIẢ =====================
        public DataTable LayDSTacGia()
        {
            return db.Execute("SELECT MaTacGia, TenTacGia, TieuSu FROM TACGIA ORDER BY MaTacGia");
        }

        public void ThemTacGia(string index_tg, string tenTacGia, string tieuSu)
        {
            string sql = "INSERT INTO TACGIA (MaTacGia, TenTacGia, TieuSu) VALUES (@ma, @ten, @tieuSu)";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@ma", SqlDbType.VarChar, 15) { Value = index_tg.Trim().ToUpper() },
                new SqlParameter("@ten", SqlDbType.NVarChar, 100) { Value = tenTacGia.Trim() },
                new SqlParameter("@tieuSu", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(tieuSu) ? (object)DBNull.Value : tieuSu.Trim() }
            };
            db.ExecuteNonQuery(sql, prms);
        }

        public void CapNhatTacGia(string index_tg, string tenTacGia, string tieuSu)
        {
            string sql = "UPDATE TACGIA SET TenTacGia = @ten, TieuSu = @tieuSu WHERE MaTacGia = @ma";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@ma", SqlDbType.VarChar, 15) { Value = index_tg.Trim() },
                new SqlParameter("@ten", SqlDbType.NVarChar, 100) { Value = tenTacGia.Trim() },
                new SqlParameter("@tieuSu", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(tieuSu) ? (object)DBNull.Value : tieuSu.Trim() }
            };
            db.ExecuteNonQuery(sql, prms);
        }

        public void XoaTacGia(string index_tg)
        {
            object obj = db.ExecuteScalar("SELECT COUNT(*) FROM DAUSACH WHERE MaTacGia = @ma",
                new SqlParameter[] { new SqlParameter("@ma", SqlDbType.VarChar, 15) { Value = index_tg } });
            int count = (obj == null || obj == DBNull.Value) ? 0 : Convert.ToInt32(obj);
            if (count > 0)
            {
                throw new Exception("Không thể xóa tác giả này vì đang có " + count + " đầu sách sử dụng.");
            }
            db.ExecuteNonQuery("DELETE FROM TACGIA WHERE MaTacGia = @ma",
                new SqlParameter[] { new SqlParameter("@ma", SqlDbType.VarChar, 15) { Value = index_tg } });
        }

        // ===================== NHÀ XUẤT BẢN =====================
        public DataTable LayDSNXB()
        {
            return db.Execute("SELECT MaNXB, TenNXB, DiaChi, SoDienThoai FROM NHAXUATBAN ORDER BY MaNXB");
        }

        public void ThemNXB(string index_nxb, string tenNXB, string diaChi, string soDienThoai)
        {
            string sql = "INSERT INTO NHAXUATBAN (MaNXB, TenNXB, DiaChi, SoDienThoai) VALUES (@ma, @ten, @dc, @sdt)";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@ma", SqlDbType.VarChar, 15) { Value = index_nxb.Trim().ToUpper() },
                new SqlParameter("@ten", SqlDbType.NVarChar, 150) { Value = tenNXB.Trim() },
                new SqlParameter("@dc", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi.Trim() },
                new SqlParameter("@sdt", SqlDbType.VarChar, 15) { Value = string.IsNullOrWhiteSpace(soDienThoai) ? (object)DBNull.Value : soDienThoai.Trim() }
            };
            db.ExecuteNonQuery(sql, prms);
        }

        public void CapNhatNXB(string index_nxb, string tenNXB, string diaChi, string soDienThoai)
        {
            string sql = "UPDATE NHAXUATBAN SET TenNXB = @ten, DiaChi = @dc, SoDienThoai = @sdt WHERE MaNXB = @ma";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@ma", SqlDbType.VarChar, 15) { Value = index_nxb.Trim() },
                new SqlParameter("@ten", SqlDbType.NVarChar, 150) { Value = tenNXB.Trim() },
                new SqlParameter("@dc", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi.Trim() },
                new SqlParameter("@sdt", SqlDbType.VarChar, 15) { Value = string.IsNullOrWhiteSpace(soDienThoai) ? (object)DBNull.Value : soDienThoai.Trim() }
            };
            db.ExecuteNonQuery(sql, prms);
        }

        public void XoaNXB(string index_nxb)
        {
            object obj = db.ExecuteScalar("SELECT COUNT(*) FROM DAUSACH WHERE MaNXB = @ma",
                new SqlParameter[] { new SqlParameter("@ma", SqlDbType.VarChar, 15) { Value = index_nxb } });
            int count = (obj == null || obj == DBNull.Value) ? 0 : Convert.ToInt32(obj);
            if (count > 0)
            {
                throw new Exception("Không thể xóa nhà xuất bản này vì đang có " + count + " đầu sách sử dụng.");
            }
            db.ExecuteNonQuery("DELETE FROM NHAXUATBAN WHERE MaNXB = @ma",
                new SqlParameter[] { new SqlParameter("@ma", SqlDbType.VarChar, 15) { Value = index_nxb } });
        }
    }
}
