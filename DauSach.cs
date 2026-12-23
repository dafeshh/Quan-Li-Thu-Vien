using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyThuVien
{
    /// <summary>
    /// Lớp nghiệp vụ Quản lý Đầu sách & Bản sách vật lý (Business Logic Layer).
    /// </summary>
    public class DauSach
    {
        private Database db;

        public DauSach()
        {
            db = new Database();
        }

        public DataTable LayDSDauSach()
        {
            string sql = @"SELECT ds.MaDauSach, ds.TenSach, ds.MaTheLoai, tl.TenTheLoai,
                                  ds.MaTacGia, tg.TenTacGia, ds.MaNXB, nxb.TenNXB,
                                  ds.NamXuatBan, ds.GiaBia, ds.MoTa,
                                  ds.SoLuongTong, ds.SoLuongSanSang
                           FROM DAUSACH ds
                           INNER JOIN THELOAI tl ON ds.MaTheLoai = tl.MaTheLoai
                           INNER JOIN TACGIA tg ON ds.MaTacGia = tg.MaTacGia
                           INNER JOIN NHAXUATBAN nxb ON ds.MaNXB = nxb.MaNXB
                           ORDER BY ds.MaDauSach";
            return db.Execute(sql);
        }

        public DataTable TimDauSach(string tukhoa, string index_tl)
        {
            string kw = string.IsNullOrWhiteSpace(tukhoa) ? "" : "%" + tukhoa.Trim() + "%";
            string maTL = string.IsNullOrWhiteSpace(index_tl) ? "" : index_tl.Trim();

            string sql = @"SELECT ds.MaDauSach, ds.TenSach, ds.MaTheLoai, tl.TenTheLoai,
                                  ds.MaTacGia, tg.TenTacGia, ds.MaNXB, nxb.TenNXB,
                                  ds.NamXuatBan, ds.GiaBia, ds.MoTa,
                                  ds.SoLuongTong, ds.SoLuongSanSang
                           FROM DAUSACH ds
                           INNER JOIN THELOAI tl ON ds.MaTheLoai = tl.MaTheLoai
                           INNER JOIN TACGIA tg ON ds.MaTacGia = tg.MaTacGia
                           INNER JOIN NHAXUATBAN nxb ON ds.MaNXB = nxb.MaNXB
                           WHERE (@maTL = '' OR ds.MaTheLoai = @maTL)
                             AND (@kw = '' OR ds.MaDauSach LIKE @kw OR ds.TenSach LIKE @kw OR tg.TenTacGia LIKE @kw)
                           ORDER BY ds.MaDauSach";

            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@maTL", SqlDbType.VarChar, 15) { Value = maTL },
                new SqlParameter("@kw", SqlDbType.NVarChar, 220) { Value = kw }
            };
            return db.Execute(sql, prms);
        }

        public DataTable LayDSTheLoai()
        {
            return db.Execute("SELECT MaTheLoai, TenTheLoai FROM THELOAI ORDER BY MaTheLoai");
        }

        public DataTable LayDSTacGia()
        {
            return db.Execute("SELECT MaTacGia, TenTacGia FROM TACGIA ORDER BY MaTacGia");
        }

        public DataTable LayDSNXB()
        {
            return db.Execute("SELECT MaNXB, TenNXB FROM NHAXUATBAN ORDER BY MaNXB");
        }

        public DataTable LayDSBanSachTheoDauSach(string index_ds)
        {
            string sql = @"SELECT MaBanSach, MaDauSach, TinhTrang, NgayNhap
                           FROM BANSACH
                           WHERE MaDauSach = @maDS
                           ORDER BY MaBanSach";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = index_ds }
            };
            return db.Execute(sql, prms);
        }

        /// <summary>
        /// Sinh mã đầu sách mới theo quy ước MaTheLoai.STT (VD: TL01.001).
        /// </summary>
        public string SinhMaDauSach(string index_tl)
        {
            string sql = "SELECT MaDauSach FROM DAUSACH WHERE MaTheLoai = @maTL";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@maTL", SqlDbType.VarChar, 15) { Value = index_tl }
            };
            DataTable dt = db.Execute(sql, prms);

            int maxStt = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string ma = dt.Rows[i]["MaDauSach"].ToString();
                int dotIdx = ma.LastIndexOf('.');
                if (dotIdx >= 0 && dotIdx < ma.Length - 1)
                {
                    int stt;
                    if (int.TryParse(ma.Substring(dotIdx + 1), out stt))
                    {
                        if (stt > maxStt)
                        {
                            maxStt = stt;
                        }
                    }
                }
            }
            return index_tl + "." + (maxStt + 1).ToString("D3");
        }

        /// <summary>
        /// Thêm đầu sách mới và tự động sinh bản sách vật lý (MaDauSach.01, .02...) trong Transaction.
        /// </summary>
        public string ThemDauSachVaBanSach(
            string tenSach, string index_tl, string index_tg, string index_nxb,
            int? namXuatBan, decimal giaBia, string moTa, int soLuongBanDau)
        {
            if (soLuongBanDau < 0)
            {
                throw new Exception("Số lượng bản sách ban đầu không được âm.");
            }

            try
            {
                db.BeginTran();

                string maDauSach = SinhMaDauSach(index_tl);

                string sqlInsertDS = @"INSERT INTO DAUSACH
                    (MaDauSach, TenSach, MaTheLoai, MaTacGia, MaNXB, NamXuatBan, GiaBia, MoTa, SoLuongTong, SoLuongSanSang)
                    VALUES (@maDS, @tenSach, @maTL, @maTG, @maNXB, @namXB, @giaBia, @moTa, @slTong, @slSanSang)";
                SqlParameter[] prmsDS = new SqlParameter[]
                {
                    new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = maDauSach },
                    new SqlParameter("@tenSach", SqlDbType.NVarChar, 200) { Value = tenSach.Trim() },
                    new SqlParameter("@maTL", SqlDbType.VarChar, 15) { Value = index_tl },
                    new SqlParameter("@maTG", SqlDbType.VarChar, 15) { Value = index_tg },
                    new SqlParameter("@maNXB", SqlDbType.VarChar, 15) { Value = index_nxb },
                    new SqlParameter("@namXB", SqlDbType.Int) { Value = namXuatBan.HasValue ? (object)namXuatBan.Value : DBNull.Value },
                    new SqlParameter("@giaBia", SqlDbType.Decimal) { Value = giaBia },
                    new SqlParameter("@moTa", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(moTa) ? (object)DBNull.Value : moTa.Trim() },
                    new SqlParameter("@slTong", SqlDbType.Int) { Value = soLuongBanDau },
                    new SqlParameter("@slSanSang", SqlDbType.Int) { Value = soLuongBanDau }
                };
                db.ExecuteNonQuery(sqlInsertDS, prmsDS);

                string sqlInsertBS = @"INSERT INTO BANSACH (MaBanSach, MaDauSach, TinhTrang, NgayNhap)
                                       VALUES (@maBS, @maDS, N'CoSan', @ngayNhap)";
                DateTime today = DateTime.Today;
                for (int i = 1; i <= soLuongBanDau; i++)
                {
                    string maBanSach = maDauSach + "." + i.ToString("D2");
                    SqlParameter[] prmsBS = new SqlParameter[]
                    {
                        new SqlParameter("@maBS", SqlDbType.VarChar, 25) { Value = maBanSach },
                        new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = maDauSach },
                        new SqlParameter("@ngayNhap", SqlDbType.Date) { Value = today }
                    };
                    db.ExecuteNonQuery(sqlInsertBS, prmsBS);
                }

                db.Commit();
                return maDauSach;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public void CapNhatDauSach(
            string index_ds, string tenSach, string index_tl, string index_tg,
            string index_nxb, int? namXuatBan, decimal giaBia, string moTa)
        {
            string sql = @"UPDATE DAUSACH
                           SET TenSach = @tenSach,
                               MaTheLoai = @maTL,
                               MaTacGia = @maTG,
                               MaNXB = @maNXB,
                               NamXuatBan = @namXB,
                               GiaBia = @giaBia,
                               MoTa = @moTa
                           WHERE MaDauSach = @maDS";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = index_ds },
                new SqlParameter("@tenSach", SqlDbType.NVarChar, 200) { Value = tenSach.Trim() },
                new SqlParameter("@maTL", SqlDbType.VarChar, 15) { Value = index_tl },
                new SqlParameter("@maTG", SqlDbType.VarChar, 15) { Value = index_tg },
                new SqlParameter("@maNXB", SqlDbType.VarChar, 15) { Value = index_nxb },
                new SqlParameter("@namXB", SqlDbType.Int) { Value = namXuatBan.HasValue ? (object)namXuatBan.Value : DBNull.Value },
                new SqlParameter("@giaBia", SqlDbType.Decimal) { Value = giaBia },
                new SqlParameter("@moTa", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(moTa) ? (object)DBNull.Value : moTa.Trim() }
            };
            db.ExecuteNonQuery(sql, prms);
        }

        /// <summary>
        /// Nhập bổ sung bản sách vật lý mới nối tiếp STT hiện có trong Transaction.
        /// </summary>
        public void NhapThemBanSach(string index_ds, int soLuongThem)
        {
            if (soLuongThem <= 0)
            {
                throw new Exception("Số lượng nhập thêm phải lớn hơn 0.");
            }

            try
            {
                db.BeginTran();

                DataTable dtExisting = db.Execute(
                    "SELECT MaBanSach FROM BANSACH WHERE MaDauSach = @maDS",
                    new SqlParameter[] { new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = index_ds } });

                int maxStt = 0;
                for (int i = 0; i < dtExisting.Rows.Count; i++)
                {
                    string ma = dtExisting.Rows[i]["MaBanSach"].ToString();
                    int dotIdx = ma.LastIndexOf('.');
                    if (dotIdx >= 0 && dotIdx < ma.Length - 1)
                    {
                        int stt;
                        if (int.TryParse(ma.Substring(dotIdx + 1), out stt))
                        {
                            if (stt > maxStt)
                            {
                                maxStt = stt;
                            }
                        }
                    }
                }

                DateTime today = DateTime.Today;
                string sqlInsert = @"INSERT INTO BANSACH (MaBanSach, MaDauSach, TinhTrang, NgayNhap)
                                     VALUES (@maBS, @maDS, N'CoSan', @ngayNhap)";
                for (int i = 1; i <= soLuongThem; i++)
                {
                    string maBanSach = index_ds + "." + (maxStt + i).ToString("D2");
                    SqlParameter[] prmsBS = new SqlParameter[]
                    {
                        new SqlParameter("@maBS", SqlDbType.VarChar, 25) { Value = maBanSach },
                        new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = index_ds },
                        new SqlParameter("@ngayNhap", SqlDbType.Date) { Value = today }
                    };
                    db.ExecuteNonQuery(sqlInsert, prmsBS);
                }

                string sqlUpdate = @"UPDATE DAUSACH
                                     SET SoLuongTong = SoLuongTong + @sl,
                                         SoLuongSanSang = SoLuongSanSang + @sl
                                     WHERE MaDauSach = @maDS";
                SqlParameter[] prmsUpd = new SqlParameter[]
                {
                    new SqlParameter("@sl", SqlDbType.Int) { Value = soLuongThem },
                    new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = index_ds }
                };
                db.ExecuteNonQuery(sqlUpdate, prmsUpd);

                db.Commit();
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Xóa đầu sách nếu chưa từng có lịch sử mượn trả và không có bản sách đang mượn/mất.
        /// </summary>
        public void XoaDauSach(string index_ds)
        {
            string sqlCheckLS = @"SELECT COUNT(*)
                                  FROM CHITIETPHIEUMUON ct
                                  INNER JOIN BANSACH bs ON ct.MaBanSach = bs.MaBanSach
                                  WHERE bs.MaDauSach = @maDS";
            object objLS = db.ExecuteScalar(sqlCheckLS, new SqlParameter[]
            {
                new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = index_ds }
            });
            int soLichSu = (objLS == null || objLS == DBNull.Value) ? 0 : Convert.ToInt32(objLS);
            if (soLichSu > 0)
            {
                throw new Exception("Không thể xóa đầu sách này vì đã phát sinh lịch sử mượn/trả (" + soLichSu + " lượt).");
            }

            string sqlCheckDangMuon = @"SELECT COUNT(*) FROM BANSACH
                                        WHERE MaDauSach = @maDS AND TinhTrang <> N'CoSan'";
            object objDM = db.ExecuteScalar(sqlCheckDangMuon, new SqlParameter[]
            {
                new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = index_ds }
            });
            int soKhongSan = (objDM == null || objDM == DBNull.Value) ? 0 : Convert.ToInt32(objDM);
            if (soKhongSan > 0)
            {
                throw new Exception("Không thể xóa đầu sách vì đang có bản sách được mượn hoặc báo mất.");
            }

            try
            {
                db.BeginTran();
                db.ExecuteNonQuery("DELETE FROM BANSACH WHERE MaDauSach = @maDS", new SqlParameter[]
                {
                    new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = index_ds }
                });
                db.ExecuteNonQuery("DELETE FROM DAUSACH WHERE MaDauSach = @maDS", new SqlParameter[]
                {
                    new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = index_ds }
                });
                db.Commit();
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }
    }
}
