using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace QuanLyThuVien
{
    /// <summary>
    /// Lớp nghiệp vụ Quản lý Nhân viên & Hệ thống Tài khoản / Bảo mật PBKDF2.
    /// </summary>
    public class NhanVien
    {
        private const int SaltSize = 32;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        private Database db;

        public NhanVien()
        {
            db = new Database();
        }

        /// <summary>
        /// Tạo Salt ngẫu nhiên 32 bytes và băm mật khẩu bằng PBKDF2-SHA256 (100.000 vòng lặp).
        /// </summary>
        public static void TaoHashMatKhau(string matKhau, out string hashBase64, out string saltBase64)
        {
            byte[] salt = new byte[SaltSize];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(matKhau, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);
                hashBase64 = Convert.ToBase64String(hash);
                saltBase64 = Convert.ToBase64String(salt);
            }
        }

        /// <summary>
        /// Kiểm tra mật khẩu theo chuẩn so sánh thời gian hằng (chống timing attack).
        /// </summary>
        public static bool KiemTraMatKhau(string matKhau, string hashBase64, string saltBase64)
        {
            if (string.IsNullOrEmpty(hashBase64) || string.IsNullOrEmpty(saltBase64))
            {
                return false;
            }
            try
            {
                byte[] salt = Convert.FromBase64String(saltBase64);
                byte[] expectedHash = Convert.FromBase64String(hashBase64);
                using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(matKhau, salt, Iterations, HashAlgorithmName.SHA256))
                {
                    byte[] actualHash = pbkdf2.GetBytes(expectedHash.Length);
                    int diff = actualHash.Length ^ expectedHash.Length;
                    for (int i = 0; i < actualHash.Length && i < expectedHash.Length; i++)
                    {
                        diff |= actualHash[i] ^ expectedHash[i];
                    }
                    return diff == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool KiemTraCoAdmin()
        {
            object obj = db.ExecuteScalar("SELECT COUNT(*) FROM TAIKHOAN WHERE VaiTro = N'Admin'");
            int count = (obj == null || obj == DBNull.Value) ? 0 : Convert.ToInt32(obj);
            return count > 0;
        }

        public string SinhMaNhanVien()
        {
            DataTable dt = db.Execute("SELECT MaNV FROM NHANVIEN");
            int maxStt = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string ma = dt.Rows[i]["MaNV"].ToString();
                if (ma.StartsWith("NV") && ma.Length > 2)
                {
                    int stt;
                    if (int.TryParse(ma.Substring(2), out stt) && stt > maxStt)
                    {
                        maxStt = stt;
                    }
                }
            }
            return "NV" + (maxStt + 1).ToString("D3");
        }

        /// <summary>
        /// Đăng nhập hệ thống. Trả về DataTable 1 dòng chứa MaTK, VaiTro, MaNguoiDung, HoTen nếu thành công;
        /// hoặc ném Exception nếu tài khoản/thẻ bị khóa; trả về null nếu sai thông tin.
        /// </summary>
        public DataRow DangNhap(string tenDangNhap, string matKhau)
        {
            string sql = @"SELECT tk.MaTK, tk.TenDangNhap, tk.MatKhauHash, tk.MatKhauSalt, tk.VaiTro, tk.TrangThai,
                                  nv.MaNV, nv.HoTen AS HoTenNV, nv.TrangThai AS TrangThaiNV,
                                  dg.MaDG, dg.HoTen AS HoTenDG, dg.TrangThaiThe
                           FROM TAIKHOAN tk
                           LEFT JOIN NHANVIEN nv ON tk.MaTK = nv.MaTK
                           LEFT JOIN DOCGIA dg ON tk.MaTK = dg.MaTK
                           WHERE tk.TenDangNhap = @user";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@user", SqlDbType.VarChar, 50) { Value = tenDangNhap.Trim() }
            };
            DataTable dt = db.Execute(sql, prms);
            if (dt.Rows.Count == 0)
            {
                return null;
            }

            DataRow r = dt.Rows[0];
            string hash = r["MatKhauHash"].ToString();
            string salt = r["MatKhauSalt"].ToString();
            if (!KiemTraMatKhau(matKhau, hash, salt))
            {
                return null;
            }

            bool tkHoatDong = Convert.ToBoolean(r["TrangThai"]);
            if (!tkHoatDong)
            {
                throw new Exception("Tài khoản của bạn đã bị khóa. Vui lòng liên hệ Quản trị viên.");
            }

            string vaiTro = r["VaiTro"].ToString();
            if (vaiTro == "Reader")
            {
                if (r["MaDG"] == DBNull.Value)
                {
                    throw new Exception("Tài khoản chưa được liên kết với hồ sơ độc giả.");
                }
                if (r["TrangThaiThe"].ToString() != "HoatDong")
                {
                    throw new Exception("Thẻ độc giả của bạn đang bị khóa. Vui lòng liên hệ thư viện.");
                }
            }
            else
            {
                if (r["MaNV"] != DBNull.Value && !Convert.ToBoolean(r["TrangThaiNV"]))
                {
                    throw new Exception("Tài khoản nhân viên đã ngừng hoạt động.");
                }
            }

            return r;
        }

        public DataTable LayDSNhanVien()
        {
            string sql = @"SELECT nv.MaNV, nv.HoTen, nv.NgaySinh, nv.SoDienThoai, nv.DiaChi,
                                  nv.NgayVaoLam, nv.TrangThai, tk.MaTK, tk.TenDangNhap, tk.VaiTro,
                                  tk.TrangThai AS TrangThaiTK
                           FROM NHANVIEN nv
                           LEFT JOIN TAIKHOAN tk ON nv.MaTK = tk.MaTK
                           ORDER BY nv.MaNV";
            return db.Execute(sql);
        }

        public string ThemNhanVienVaTaiKhoan(
            string hoTen, DateTime ngaySinh, string soDienThoai, string diaChi,
            string tenDangNhap, string matKhau, string vaiTro)
        {
            if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 8)
            {
                throw new Exception("Mật khẩu phải có tối thiểu 8 ký tự.");
            }
            if (vaiTro != "Admin" && vaiTro != "Staff")
            {
                throw new Exception("Vai trò nhân viên chỉ được là Admin hoặc Staff.");
            }

            string hash;
            string salt;
            TaoHashMatKhau(matKhau, out hash, out salt);

            try
            {
                db.BeginTran();

                object objExists = db.ExecuteScalar(
                    "SELECT COUNT(*) FROM TAIKHOAN WHERE TenDangNhap = @user",
                    new SqlParameter[] { new SqlParameter("@user", SqlDbType.VarChar, 50) { Value = tenDangNhap.Trim() } });
                if (Convert.ToInt32(objExists) > 0)
                {
                    throw new Exception("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.");
                }

                string sqlTK = @"INSERT INTO TAIKHOAN (TenDangNhap, MatKhauHash, MatKhauSalt, VaiTro, TrangThai, NgayTao)
                                 VALUES (@user, @hash, @salt, @vaiTro, 1, GETDATE());
                                 SELECT SCOPE_IDENTITY();";
                object objMaTK = db.ExecuteScalar(sqlTK, new SqlParameter[]
                {
                    new SqlParameter("@user", SqlDbType.VarChar, 50) { Value = tenDangNhap.Trim() },
                    new SqlParameter("@hash", SqlDbType.VarChar, 255) { Value = hash },
                    new SqlParameter("@salt", SqlDbType.VarChar, 255) { Value = salt },
                    new SqlParameter("@vaiTro", SqlDbType.NVarChar, 20) { Value = vaiTro }
                });
                int maTK = Convert.ToInt32(objMaTK);

                string maNV = SinhMaNhanVien();
                string sqlNV = @"INSERT INTO NHANVIEN (MaNV, MaTK, HoTen, NgaySinh, SoDienThoai, DiaChi, NgayVaoLam, TrangThai)
                                 VALUES (@maNV, @maTK, @hoTen, @ngaySinh, @sdt, @diaChi, @ngayVaoLam, 1)";
                db.ExecuteNonQuery(sqlNV, new SqlParameter[]
                {
                    new SqlParameter("@maNV", SqlDbType.VarChar, 15) { Value = maNV },
                    new SqlParameter("@maTK", SqlDbType.Int) { Value = maTK },
                    new SqlParameter("@hoTen", SqlDbType.NVarChar, 100) { Value = hoTen.Trim() },
                    new SqlParameter("@ngaySinh", SqlDbType.Date) { Value = ngaySinh.Date },
                    new SqlParameter("@sdt", SqlDbType.VarChar, 15) { Value = string.IsNullOrWhiteSpace(soDienThoai) ? (object)DBNull.Value : soDienThoai.Trim() },
                    new SqlParameter("@diaChi", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi.Trim() },
                    new SqlParameter("@ngayVaoLam", SqlDbType.Date) { Value = DateTime.Today }
                });

                db.Commit();
                return maNV;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public void CapNhatNhanVien(string index_nv, string hoTen, DateTime ngaySinh, string soDienThoai, string diaChi, string vaiTro)
        {
            if (vaiTro != "Admin" && vaiTro != "Staff")
            {
                throw new Exception("Vai trò nhân viên chỉ được là Admin hoặc Staff.");
            }

            try
            {
                db.BeginTran();

                string sqlNV = @"UPDATE NHANVIEN
                                 SET HoTen = @hoTen,
                                     NgaySinh = @ngaySinh,
                                     SoDienThoai = @sdt,
                                     DiaChi = @diaChi
                                 WHERE MaNV = @maNV";
                db.ExecuteNonQuery(sqlNV, new SqlParameter[]
                {
                    new SqlParameter("@maNV", SqlDbType.VarChar, 15) { Value = index_nv },
                    new SqlParameter("@hoTen", SqlDbType.NVarChar, 100) { Value = hoTen.Trim() },
                    new SqlParameter("@ngaySinh", SqlDbType.Date) { Value = ngaySinh.Date },
                    new SqlParameter("@sdt", SqlDbType.VarChar, 15) { Value = string.IsNullOrWhiteSpace(soDienThoai) ? (object)DBNull.Value : soDienThoai.Trim() },
                    new SqlParameter("@diaChi", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi.Trim() }
                });

                string sqlTK = @"UPDATE TAIKHOAN
                                 SET VaiTro = @vaiTro
                                 WHERE MaTK = (SELECT MaTK FROM NHANVIEN WHERE MaNV = @maNV)";
                db.ExecuteNonQuery(sqlTK, new SqlParameter[]
                {
                    new SqlParameter("@vaiTro", SqlDbType.NVarChar, 20) { Value = vaiTro },
                    new SqlParameter("@maNV", SqlDbType.VarChar, 15) { Value = index_nv }
                });

                db.Commit();
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public void KhoaMoTaiKhoanNhanVien(string index_nv, bool hoatDong, string maNVDangDangNhap)
        {
            if (!hoatDong && index_nv == maNVDangDangNhap)
            {
                throw new Exception("Không thể tự khóa tài khoản Admin đang đăng nhập.");
            }

            try
            {
                db.BeginTran();
                int tt = hoatDong ? 1 : 0;
                db.ExecuteNonQuery("UPDATE NHANVIEN SET TrangThai = @tt WHERE MaNV = @maNV", new SqlParameter[]
                {
                    new SqlParameter("@tt", SqlDbType.Bit) { Value = tt },
                    new SqlParameter("@maNV", SqlDbType.VarChar, 15) { Value = index_nv }
                });
                db.ExecuteNonQuery("UPDATE TAIKHOAN SET TrangThai = @tt WHERE MaTK = (SELECT MaTK FROM NHANVIEN WHERE MaNV = @maNV)", new SqlParameter[]
                {
                    new SqlParameter("@tt", SqlDbType.Bit) { Value = tt },
                    new SqlParameter("@maNV", SqlDbType.VarChar, 15) { Value = index_nv }
                });
                db.Commit();
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public void DatLaiMatKhau(string index_nv, string matKhauMoi)
        {
            if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 8)
            {
                throw new Exception("Mật khẩu mới phải có tối thiểu 8 ký tự.");
            }
            string hash;
            string salt;
            TaoHashMatKhau(matKhauMoi, out hash, out salt);

            string sql = @"UPDATE TAIKHOAN
                           SET MatKhauHash = @hash, MatKhauSalt = @salt
                           WHERE MaTK = (SELECT MaTK FROM NHANVIEN WHERE MaNV = @maNV)";
            db.ExecuteNonQuery(sql, new SqlParameter[]
            {
                new SqlParameter("@hash", SqlDbType.VarChar, 255) { Value = hash },
                new SqlParameter("@salt", SqlDbType.VarChar, 255) { Value = salt },
                new SqlParameter("@maNV", SqlDbType.VarChar, 15) { Value = index_nv }
            });
        }

        public void DoiMatKhau(int maTK, string matKhauCu, string matKhauMoi)
        {
            if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 8)
            {
                throw new Exception("Mật khẩu mới phải có tối thiểu 8 ký tự.");
            }

            DataTable dt = db.Execute(
                "SELECT MatKhauHash, MatKhauSalt FROM TAIKHOAN WHERE MaTK = @maTK",
                new SqlParameter[] { new SqlParameter("@maTK", SqlDbType.Int) { Value = maTK } });
            if (dt.Rows.Count == 0)
            {
                throw new Exception("Không tìm thấy tài khoản.");
            }

            string oldHash = dt.Rows[0]["MatKhauHash"].ToString();
            string oldSalt = dt.Rows[0]["MatKhauSalt"].ToString();
            if (!KiemTraMatKhau(matKhauCu, oldHash, oldSalt))
            {
                throw new Exception("Mật khẩu cũ không chính xác.");
            }

            string newHash;
            string newSalt;
            TaoHashMatKhau(matKhauMoi, out newHash, out newSalt);

            db.ExecuteNonQuery(
                "UPDATE TAIKHOAN SET MatKhauHash = @hash, MatKhauSalt = @salt WHERE MaTK = @maTK",
                new SqlParameter[]
                {
                    new SqlParameter("@hash", SqlDbType.VarChar, 255) { Value = newHash },
                    new SqlParameter("@salt", SqlDbType.VarChar, 255) { Value = newSalt },
                    new SqlParameter("@maTK", SqlDbType.Int) { Value = maTK }
                });
        }
    }
}
