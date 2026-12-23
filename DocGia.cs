using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyThuVien
{
    /// <summary>
    /// Lớp nghiệp vụ Quản lý Độc giả & Cổng thông tin Độc giả (Reader Portal).
    /// </summary>
    public class DocGia
    {
        private Database db;

        public DocGia()
        {
            db = new Database();
        }

        public DataTable LayDSDocGia()
        {
            string sql = @"SELECT dg.MaDG, dg.HoTen, dg.NgaySinh, dg.SoDienThoai, dg.DiaChi,
                                  dg.NgayDangKy, dg.TrangThaiThe, tk.TenDangNhap
                           FROM DOCGIA dg
                           LEFT JOIN TAIKHOAN tk ON dg.MaTK = tk.MaTK
                           ORDER BY dg.MaDG";
            return db.Execute(sql);
        }

        public DataTable TimDocGia(string tukhoa)
        {
            string kw = string.IsNullOrWhiteSpace(tukhoa) ? "" : "%" + tukhoa.Trim() + "%";
            string sql = @"SELECT dg.MaDG, dg.HoTen, dg.NgaySinh, dg.SoDienThoai, dg.DiaChi,
                                  dg.NgayDangKy, dg.TrangThaiThe, tk.TenDangNhap
                           FROM DOCGIA dg
                           LEFT JOIN TAIKHOAN tk ON dg.MaTK = tk.MaTK
                           WHERE (@kw = '' OR dg.MaDG LIKE @kw OR dg.HoTen LIKE @kw OR dg.SoDienThoai LIKE @kw)
                           ORDER BY dg.MaDG";
            return db.Execute(sql, new SqlParameter[]
            {
                new SqlParameter("@kw", SqlDbType.NVarChar, 150) { Value = kw }
            });
        }

        public string SinhMaDocGia()
        {
            DataTable dt = db.Execute("SELECT MaDG FROM DOCGIA");
            int maxStt = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string ma = dt.Rows[i]["MaDG"].ToString();
                if (ma.StartsWith("DG") && ma.Length > 2)
                {
                    int stt;
                    if (int.TryParse(ma.Substring(2), out stt) && stt > maxStt)
                    {
                        maxStt = stt;
                    }
                }
            }
            return "DG" + (maxStt + 1).ToString("D3");
        }

        /// <summary>
        /// Thêm độc giả mới và tự động tạo tài khoản Reader băm PBKDF2 trong cùng Transaction.
        /// </summary>
        public string ThemDocGiaVaTaiKhoan(
            string hoTen, DateTime ngaySinh, string soDienThoai, string diaChi,
            string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 8)
            {
                throw new Exception("Mật khẩu tài khoản độc giả phải có tối thiểu 8 ký tự.");
            }

            string hash;
            string salt;
            NhanVien.TaoHashMatKhau(matKhau, out hash, out salt);

            try
            {
                db.BeginTran();

                object objExists = db.ExecuteScalar(
                    "SELECT COUNT(*) FROM TAIKHOAN WHERE TenDangNhap = @user",
                    new SqlParameter[] { new SqlParameter("@user", SqlDbType.VarChar, 50) { Value = tenDangNhap.Trim() } });
                if (Convert.ToInt32(objExists) > 0)
                {
                    throw new Exception("Tên đăng nhập đã tồn tại.");
                }

                string sqlTK = @"INSERT INTO TAIKHOAN (TenDangNhap, MatKhauHash, MatKhauSalt, VaiTro, TrangThai, NgayTao)
                                 VALUES (@user, @hash, @salt, N'Reader', 1, GETDATE());
                                 SELECT SCOPE_IDENTITY();";
                int maTK = Convert.ToInt32(db.ExecuteScalar(sqlTK, new SqlParameter[]
                {
                    new SqlParameter("@user", SqlDbType.VarChar, 50) { Value = tenDangNhap.Trim() },
                    new SqlParameter("@hash", SqlDbType.VarChar, 255) { Value = hash },
                    new SqlParameter("@salt", SqlDbType.VarChar, 255) { Value = salt }
                }));

                string maDG = SinhMaDocGia();
                string sqlDG = @"INSERT INTO DOCGIA (MaDG, MaTK, HoTen, NgaySinh, SoDienThoai, DiaChi, NgayDangKy, TrangThaiThe)
                                 VALUES (@maDG, @maTK, @hoTen, @ngaySinh, @sdt, @diaChi, @ngayDK, N'HoatDong')";
                db.ExecuteNonQuery(sqlDG, new SqlParameter[]
                {
                    new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = maDG },
                    new SqlParameter("@maTK", SqlDbType.Int) { Value = maTK },
                    new SqlParameter("@hoTen", SqlDbType.NVarChar, 100) { Value = hoTen.Trim() },
                    new SqlParameter("@ngaySinh", SqlDbType.Date) { Value = ngaySinh.Date },
                    new SqlParameter("@sdt", SqlDbType.VarChar, 15) { Value = soDienThoai.Trim() },
                    new SqlParameter("@diaChi", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi.Trim() },
                    new SqlParameter("@ngayDK", SqlDbType.Date) { Value = DateTime.Today }
                });

                db.Commit();
                return maDG;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public void CapNhatDocGia(string index_dg, string hoTen, DateTime ngaySinh, string soDienThoai, string diaChi)
        {
            string sql = @"UPDATE DOCGIA
                           SET HoTen = @hoTen,
                               NgaySinh = @ngaySinh,
                               SoDienThoai = @sdt,
                               DiaChi = @diaChi
                           WHERE MaDG = @maDG";
            db.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = index_dg },
                new SqlParameter("@hoTen", SqlDbType.NVarChar, 100) { Value = hoTen.Trim() },
                new SqlParameter("@ngaySinh", SqlDbType.Date) { Value = ngaySinh.Date },
                new SqlParameter("@sdt", SqlDbType.VarChar, 15) { Value = soDienThoai.Trim() },
                new SqlParameter("@diaChi", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi.Trim() }
            });
        }

        /// <summary>
        /// Khóa hoặc mở khóa thẻ độc giả đồng bộ với trạng thái tài khoản đăng nhập.
        /// </summary>
        public void KhoaMoTheDocGia(string index_dg, bool hoatDong)
        {
            try
            {
                db.BeginTran();
                string trangThaiThe = hoatDong ? "HoatDong" : "Khoa";
                int trangThaiTK = hoatDong ? 1 : 0;

                db.ExecuteNonQuery("UPDATE DOCGIA SET TrangThaiThe = @tt WHERE MaDG = @maDG", new SqlParameter[]
                {
                    new SqlParameter("@tt", SqlDbType.NVarChar, 20) { Value = trangThaiThe },
                    new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = index_dg }
                });

                db.ExecuteNonQuery("UPDATE TAIKHOAN SET TrangThai = @tt WHERE MaTK = (SELECT MaTK FROM DOCGIA WHERE MaDG = @maDG)", new SqlParameter[]
                {
                    new SqlParameter("@tt", SqlDbType.Bit) { Value = trangThaiTK },
                    new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = index_dg }
                });

                db.Commit();
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        // ===================== CỔNG ĐỘC GIẢ (READER PORTAL) =====================

        public DataRow LayThongTinCaNhan(string index_dg)
        {
            string sql = @"SELECT MaDG, HoTen, NgaySinh, SoDienThoai, DiaChi, NgayDangKy, TrangThaiThe
                           FROM DOCGIA WHERE MaDG = @maDG";
            DataTable dt = db.Execute(sql, new SqlParameter[]
            {
                new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = index_dg }
            });
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public void CapNhatThongTinCaNhan(string index_dg, string soDienThoai, string diaChi)
        {
            string sql = "UPDATE DOCGIA SET SoDienThoai = @sdt, DiaChi = @diaChi WHERE MaDG = @maDG";
            db.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = index_dg },
                new SqlParameter("@sdt", SqlDbType.VarChar, 15) { Value = soDienThoai.Trim() },
                new SqlParameter("@diaChi", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi.Trim() }
            });
        }

        public DataTable LaySachDangMuonCuaDocGia(string index_dg)
        {
            string sql = @"SELECT pm.MaPM, ct.MaBanSach, ds.TenSach, pm.NgayMuon, pm.HanTra, ct.TinhTrangTra
                           FROM PHIEUMUON pm
                           INNER JOIN CHITIETPHIEUMUON ct ON pm.MaPM = ct.MaPM
                           INNER JOIN BANSACH bs ON ct.MaBanSach = bs.MaBanSach
                           INNER JOIN DAUSACH ds ON bs.MaDauSach = ds.MaDauSach
                           WHERE pm.MaDG = @maDG AND ct.TinhTrangTra = N'ChuaTra'
                           ORDER BY pm.HanTra ASC";
            return db.Execute(sql, new SqlParameter[]
            {
                new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = index_dg }
            });
        }

        public DataTable LayLichSuMuonTraCuaDocGia(string index_dg)
        {
            string sql = @"SELECT pm.MaPM, ct.MaBanSach, ds.TenSach, pm.NgayMuon, pm.HanTra,
                                  ct.NgayTraThucTe, ct.TinhTrangTra
                           FROM PHIEUMUON pm
                           INNER JOIN CHITIETPHIEUMUON ct ON pm.MaPM = ct.MaPM
                           INNER JOIN BANSACH bs ON ct.MaBanSach = bs.MaBanSach
                           INNER JOIN DAUSACH ds ON bs.MaDauSach = ds.MaDauSach
                           WHERE pm.MaDG = @maDG
                           ORDER BY pm.NgayMuon DESC, pm.MaPM DESC";
            return db.Execute(sql, new SqlParameter[]
            {
                new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = index_dg }
            });
        }

        public DataTable LayPhieuPhatCuaDocGia(string index_dg)
        {
            string sql = @"SELECT pp.MaPhieuPhat, ct.MaPM, ct.MaBanSach, pp.LoaiPhat, pp.SoNgayTre,
                                  pp.SoTienPhat, pp.LyDo, pp.TrangThaiThanhToan, pp.NgayLap
                           FROM PHIEUPHAT pp
                           INNER JOIN CHITIETPHIEUMUON ct ON pp.MaCTPM = ct.MaCTPM
                           WHERE pp.MaDG = @maDG
                           ORDER BY pp.NgayLap DESC";
            return db.Execute(sql, new SqlParameter[]
            {
                new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = index_dg }
            });
        }
    }
}
