using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyThuVien
{
    /// <summary>
    /// Lớp nghiệp vụ Lập phiếu mượn, Tra cứu, Trả lẻ từng cuốn & Báo mất sách (Transaction-safe).
    /// </summary>
    public class PhieuMuon
    {
        private Database db;

        public PhieuMuon()
        {
            db = new Database();
        }

        public DataTable LayDSDocGia()
        {
            return db.Execute("SELECT MaDG, HoTen, TrangThaiThe, (MaDG + N' - ' + HoTen) AS HienThi FROM DOCGIA ORDER BY MaDG");
        }

        public int DemSoSachDangMuon(string index_dg)
        {
            string sql = @"SELECT COUNT(*)
                           FROM PHIEUMUON pm
                           INNER JOIN CHITIETPHIEUMUON ct ON pm.MaPM = ct.MaPM
                           WHERE pm.MaDG = @maDG AND ct.TinhTrangTra = N'ChuaTra'";
            object obj = db.ExecuteScalar(sql, new SqlParameter[]
            {
                new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = index_dg }
            });
            return (obj == null || obj == DBNull.Value) ? 0 : Convert.ToInt32(obj);
        }

        public DataTable LayDSBanSachCoSan(string tukhoa)
        {
            string kw = string.IsNullOrWhiteSpace(tukhoa) ? "" : "%" + tukhoa.Trim() + "%";
            string sql = @"SELECT bs.MaBanSach, bs.MaDauSach, ds.TenSach, tl.TenTheLoai, ds.GiaBia
                           FROM BANSACH bs
                           INNER JOIN DAUSACH ds ON bs.MaDauSach = ds.MaDauSach
                           INNER JOIN THELOAI tl ON ds.MaTheLoai = tl.MaTheLoai
                           WHERE bs.TinhTrang = N'CoSan'
                             AND (@kw = '' OR bs.MaBanSach LIKE @kw OR ds.TenSach LIKE @kw OR tl.TenTheLoai LIKE @kw)
                           ORDER BY bs.MaBanSach";
            return db.Execute(sql, new SqlParameter[]
            {
                new SqlParameter("@kw", SqlDbType.NVarChar, 220) { Value = kw }
            });
        }

        private string SinhMaPhieuMuon()
        {
            string prefix = "PM" + DateTime.Today.Year.ToString();
            DataTable dt = db.Execute(
                "SELECT MaPM FROM PHIEUMUON WHERE MaPM LIKE @prefix",
                new SqlParameter[] { new SqlParameter("@prefix", SqlDbType.VarChar, 20) { Value = prefix + "%" } });

            int maxStt = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string ma = dt.Rows[i]["MaPM"].ToString();
                if (ma.Length > prefix.Length)
                {
                    int stt;
                    if (int.TryParse(ma.Substring(prefix.Length), out stt) && stt > maxStt)
                    {
                        maxStt = stt;
                    }
                }
            }
            return prefix + (maxStt + 1).ToString("D4");
        }

        /// <summary>
        /// Lập phiếu mượn trong Transaction: kiểm tra thẻ hoạt động, giới hạn mượn toàn cục, trạng thái từng bản sách.
        /// </summary>
        public string LapPhieuMuon(string index_dg, string index_nv, DataTable dtGioMuon)
        {
            if (dtGioMuon == null || dtGioMuon.Rows.Count == 0)
            {
                throw new Exception("Danh sách sách chọn mượn đang trống.");
            }

            try
            {
                db.BeginTran();

                // Bước A: Đọc quy định hiện hành & kiểm tra trạng thái thẻ độc giả
                DataTable dtQD = db.Execute("SELECT TOP 1 SoSachMuonToiDa, SoNgayMuonToiDa FROM QUYDINH ORDER BY MaQuyDinh");
                if (dtQD.Rows.Count == 0)
                {
                    throw new Exception("Chưa có cấu hình trong bảng QUYDINH.");
                }
                int soSachToiDa = Convert.ToInt32(dtQD.Rows[0]["SoSachMuonToiDa"]);
                int soNgayToiDa = Convert.ToInt32(dtQD.Rows[0]["SoNgayMuonToiDa"]);

                object objTT = db.ExecuteScalar(
                    "SELECT TrangThaiThe FROM DOCGIA WHERE MaDG = @maDG",
                    new SqlParameter[] { new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = index_dg } });
                if (objTT == null || objTT == DBNull.Value || objTT.ToString() != "HoatDong")
                {
                    throw new Exception("Thẻ độc giả không tồn tại hoặc đang bị khóa, không được phép mượn sách.");
                }

                // Bước B: Kiểm tra tổng số sách chưa trả trên toàn bộ phiếu đang mở
                int dangMuon = DemSoSachDangMuon(index_dg);
                if (dangMuon + dtGioMuon.Rows.Count > soSachToiDa)
                {
                    throw new Exception("Độc giả đang mượn " + dangMuon + " cuốn. Chọn thêm " + dtGioMuon.Rows.Count
                        + " cuốn sẽ vượt giới hạn tối đa " + soSachToiDa + " cuốn.");
                }

                // Bước C: Thêm phiếu mượn
                string maPM = SinhMaPhieuMuon();
                DateTime ngayMuon = DateTime.Today;
                DateTime hanTra = ngayMuon.AddDays(soNgayToiDa);

                string sqlInsertPM = @"INSERT INTO PHIEUMUON (MaPM, MaDG, MaNV, NgayMuon, HanTra, TrangThai)
                                       VALUES (@maPM, @maDG, @maNV, @ngayMuon, @hanTra, N'DangMuon')";
                db.ExecuteNonQuery(sqlInsertPM, new SqlParameter[]
                {
                    new SqlParameter("@maPM", SqlDbType.VarChar, 20) { Value = maPM },
                    new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = index_dg },
                    new SqlParameter("@maNV", SqlDbType.VarChar, 15) { Value = index_nv },
                    new SqlParameter("@ngayMuon", SqlDbType.Date) { Value = ngayMuon },
                    new SqlParameter("@hanTra", SqlDbType.Date) { Value = hanTra }
                });

                // Bước D: Khóa từng bản sách (CoSan -> DangMuon), trừ SoLuongSanSang, thêm CHITIETPHIEUMUON
                for (int i = 0; i < dtGioMuon.Rows.Count; i++)
                {
                    string maBS = dtGioMuon.Rows[i]["MaBanSach"].ToString();
                    string maDS = dtGioMuon.Rows[i]["MaDauSach"].ToString();

                    int updatedBS = db.ExecuteNonQuery(
                        "UPDATE BANSACH SET TinhTrang = N'DangMuon' WHERE MaBanSach = @maBS AND TinhTrang = N'CoSan'",
                        new SqlParameter[] { new SqlParameter("@maBS", SqlDbType.VarChar, 25) { Value = maBS } });
                    if (updatedBS == 0)
                    {
                        throw new Exception("Bản sách [" + maBS + "] không còn ở trạng thái Có sẵn (có thể vừa được mượn ở quầy khác).");
                    }

                    int updatedDS = db.ExecuteNonQuery(
                        "UPDATE DAUSACH SET SoLuongSanSang = SoLuongSanSang - 1 WHERE MaDauSach = @maDS AND SoLuongSanSang > 0",
                        new SqlParameter[] { new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = maDS } });
                    if (updatedDS == 0)
                    {
                        throw new Exception("Đầu sách [" + maDS + "] đã hết số lượng sẵn sàng.");
                    }

                    db.ExecuteNonQuery(
                        "INSERT INTO CHITIETPHIEUMUON (MaPM, MaBanSach, NgayTraThucTe, TinhTrangTra) VALUES (@maPM, @maBS, NULL, N'ChuaTra')",
                        new SqlParameter[]
                        {
                            new SqlParameter("@maPM", SqlDbType.VarChar, 20) { Value = maPM },
                            new SqlParameter("@maBS", SqlDbType.VarChar, 25) { Value = maBS }
                        });
                }

                // Bước E: Commit
                db.Commit();
                return maPM;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public DataTable TimPhieuMuon(DateTime tuNgay, DateTime denNgay, string index_pm, string tuKhoaDG, string trangThai)
        {
            DateTime start = tuNgay.Date;
            DateTime endExclusive = denNgay.Date.AddDays(1);
            string maPM = string.IsNullOrWhiteSpace(index_pm) ? "" : "%" + index_pm.Trim() + "%";
            string dg = string.IsNullOrWhiteSpace(tuKhoaDG) ? "" : "%" + tuKhoaDG.Trim() + "%";
            string tt = string.IsNullOrWhiteSpace(trangThai) ? "" : trangThai.Trim();

            string sql = @"SELECT pm.MaPM, pm.MaDG, dg.HoTen AS TenDocGia, pm.MaNV, nv.HoTen AS TenNhanVien,
                                  pm.NgayMuon, pm.HanTra, pm.TrangThai,
                                  (SELECT COUNT(*) FROM CHITIETPHIEUMUON ct WHERE ct.MaPM = pm.MaPM) AS TongCuon,
                                  (SELECT COUNT(*) FROM CHITIETPHIEUMUON ct WHERE ct.MaPM = pm.MaPM AND ct.TinhTrangTra = N'ChuaTra') AS ChuaTra
                           FROM PHIEUMUON pm
                           INNER JOIN DOCGIA dg ON pm.MaDG = dg.MaDG
                           INNER JOIN NHANVIEN nv ON pm.MaNV = nv.MaNV
                           WHERE pm.NgayMuon >= @tungay AND pm.NgayMuon < @denngay
                             AND (@maPM = '' OR pm.MaPM LIKE @maPM)
                             AND (@dg = '' OR pm.MaDG LIKE @dg OR dg.HoTen LIKE @dg)
                             AND (@tt = '' OR pm.TrangThai = @tt)
                           ORDER BY pm.NgayMuon DESC, pm.MaPM DESC";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@tungay", SqlDbType.DateTime) { Value = start },
                new SqlParameter("@denngay", SqlDbType.DateTime) { Value = endExclusive },
                new SqlParameter("@maPM", SqlDbType.VarChar, 25) { Value = maPM },
                new SqlParameter("@dg", SqlDbType.NVarChar, 120) { Value = dg },
                new SqlParameter("@tt", SqlDbType.NVarChar, 20) { Value = tt }
            };
            return db.Execute(sql, prms);
        }

        public DataTable LayChiTietPhieuMuon(string index_pm)
        {
            string sql = @"SELECT ct.MaCTPM, ct.MaPM, ct.MaBanSach, bs.MaDauSach, ds.TenSach, ds.GiaBia,
                                  pm.HanTra, ct.NgayTraThucTe, ct.TinhTrangTra
                           FROM CHITIETPHIEUMUON ct
                           INNER JOIN PHIEUMUON pm ON ct.MaPM = pm.MaPM
                           INNER JOIN BANSACH bs ON ct.MaBanSach = bs.MaBanSach
                           INNER JOIN DAUSACH ds ON bs.MaDauSach = ds.MaDauSach
                           WHERE ct.MaPM = @maPM
                           ORDER BY ct.MaCTPM";
            return db.Execute(sql, new SqlParameter[]
            {
                new SqlParameter("@maPM", SqlDbType.VarChar, 20) { Value = index_pm }
            });
        }

        public DataTable LayThongTinInPhieuMuon(string index_pm)
        {
            string sql = @"SELECT pm.MaPM, pm.NgayMuon, pm.HanTra, pm.MaDG, dg.HoTen AS TenDocGia, dg.SoDienThoai,
                                  pm.MaNV, nv.HoTen AS TenNhanVien,
                                  ct.MaBanSach, ds.TenSach, ds.GiaBia
                           FROM PHIEUMUON pm
                           INNER JOIN DOCGIA dg ON pm.MaDG = dg.MaDG
                           INNER JOIN NHANVIEN nv ON pm.MaNV = nv.MaNV
                           INNER JOIN CHITIETPHIEUMUON ct ON pm.MaPM = ct.MaPM
                           INNER JOIN BANSACH bs ON ct.MaBanSach = bs.MaBanSach
                           INNER JOIN DAUSACH ds ON bs.MaDauSach = ds.MaDauSach
                           WHERE pm.MaPM = @maPM
                           ORDER BY ct.MaCTPM";
            return db.Execute(sql, new SqlParameter[]
            {
                new SqlParameter("@maPM", SqlDbType.VarChar, 20) { Value = index_pm }
            });
        }

        /// <summary>
        /// Trả lẻ từng cuốn sách trong Transaction; tự tính phạt quá hạn nếu trễ và tự hoàn tất phiếu khi hết sách chưa trả.
        /// Trả về thông báo kết quả (bao gồm thông tin phiếu phạt nếu có).
        /// </summary>
        public string TraMotCuonSach(int index_ctpm)
        {
            try
            {
                db.BeginTran();

                string sqlInfo = @"SELECT ct.MaCTPM, ct.MaPM, ct.MaBanSach, ct.TinhTrangTra,
                                          pm.MaDG, pm.HanTra, bs.MaDauSach, ds.TenSach
                                   FROM CHITIETPHIEUMUON ct
                                   INNER JOIN PHIEUMUON pm ON ct.MaPM = pm.MaPM
                                   INNER JOIN BANSACH bs ON ct.MaBanSach = bs.MaBanSach
                                   INNER JOIN DAUSACH ds ON bs.MaDauSach = ds.MaDauSach
                                   WHERE ct.MaCTPM = @maCTPM";
                DataTable dt = db.Execute(sqlInfo, new SqlParameter[]
                {
                    new SqlParameter("@maCTPM", SqlDbType.Int) { Value = index_ctpm }
                });
                if (dt.Rows.Count == 0)
                {
                    throw new Exception("Không tìm thấy chi tiết phiếu mượn.");
                }

                DataRow r = dt.Rows[0];
                if (r["TinhTrangTra"].ToString() != "ChuaTra")
                {
                    throw new Exception("Cuốn sách này đã được xử lý trả hoặc báo mất trước đó.");
                }

                string maPM = r["MaPM"].ToString();
                string maDG = r["MaDG"].ToString();
                string maBS = r["MaBanSach"].ToString();
                string maDS = r["MaDauSach"].ToString();
                string tenSach = r["TenSach"].ToString();
                DateTime hanTra = Convert.ToDateTime(r["HanTra"]).Date;
                DateTime ngayTra = DateTime.Today;
                int soNgayTre = (ngayTra - hanTra).Days;
                if (soNgayTre < 0) soNgayTre = 0;

                string tinhTrangMoi = soNgayTre > 0 ? "QuaHan" : "DaTra";

                db.ExecuteNonQuery(
                    "UPDATE CHITIETPHIEUMUON SET NgayTraThucTe = @ngayTra, TinhTrangTra = @tt WHERE MaCTPM = @maCTPM AND TinhTrangTra = N'ChuaTra'",
                    new SqlParameter[]
                    {
                        new SqlParameter("@ngayTra", SqlDbType.Date) { Value = ngayTra },
                        new SqlParameter("@tt", SqlDbType.NVarChar, 20) { Value = tinhTrangMoi },
                        new SqlParameter("@maCTPM", SqlDbType.Int) { Value = index_ctpm }
                    });

                db.ExecuteNonQuery(
                    "UPDATE BANSACH SET TinhTrang = N'CoSan' WHERE MaBanSach = @maBS",
                    new SqlParameter[] { new SqlParameter("@maBS", SqlDbType.VarChar, 25) { Value = maBS } });

                db.ExecuteNonQuery(
                    "UPDATE DAUSACH SET SoLuongSanSang = SoLuongSanSang + 1 WHERE MaDauSach = @maDS AND SoLuongSanSang < SoLuongTong",
                    new SqlParameter[] { new SqlParameter("@maDS", SqlDbType.VarChar, 20) { Value = maDS } });

                string thongBao = "Đã trả bản sách [" + maBS + " - " + tenSach + "] đúng hạn.";

                if (soNgayTre > 0)
                {
                    object objMucPhat = db.ExecuteScalar("SELECT TOP 1 MucPhatMoiNgay FROM QUYDINH ORDER BY MaQuyDinh");
                    decimal mucPhat = (objMucPhat == null || objMucPhat == DBNull.Value) ? 5000 : Convert.ToDecimal(objMucPhat);
                    decimal soTienPhat = soNgayTre * mucPhat;
                    string lyDo = "Trả trễ " + soNgayTre + " ngày bản sách " + maBS + " (" + tenSach + ")";

                    db.ExecuteNonQuery(
                        @"INSERT INTO PHIEUPHAT (MaCTPM, MaDG, LoaiPhat, SoNgayTre, SoTienPhat, LyDo, TrangThaiThanhToan, NgayLap)
                          VALUES (@maCTPM, @maDG, N'QuaHan', @ngayTre, @tien, @lyDo, N'ChuaThanhToan', GETDATE())",
                        new SqlParameter[]
                        {
                            new SqlParameter("@maCTPM", SqlDbType.Int) { Value = index_ctpm },
                            new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = maDG },
                            new SqlParameter("@ngayTre", SqlDbType.Int) { Value = soNgayTre },
                            new SqlParameter("@tien", SqlDbType.Decimal) { Value = soTienPhat },
                            new SqlParameter("@lyDo", SqlDbType.NVarChar, 255) { Value = lyDo }
                        });

                    thongBao = "Đã trả bản sách [" + maBS + "] (trễ " + soNgayTre + " ngày). Hệ thống đã lập phiếu phạt quá hạn: " + soTienPhat.ToString("N0") + " đ.";
                }

                // Kiểm tra hoàn tất phiếu mượn
                int conChuaTra = Convert.ToInt32(db.ExecuteScalar(
                    "SELECT COUNT(*) FROM CHITIETPHIEUMUON WHERE MaPM = @maPM AND TinhTrangTra = N'ChuaTra'",
                    new SqlParameter[] { new SqlParameter("@maPM", SqlDbType.VarChar, 20) { Value = maPM } }));
                if (conChuaTra == 0)
                {
                    db.ExecuteNonQuery(
                        "UPDATE PHIEUMUON SET TrangThai = N'HoanTat' WHERE MaPM = @maPM",
                        new SqlParameter[] { new SqlParameter("@maPM", SqlDbType.VarChar, 20) { Value = maPM } });
                    thongBao += "\nToàn bộ sách trong phiếu [" + maPM + "] đã xử lý xong → Phiếu chuyển trạng thái Hoàn tất.";
                }

                db.Commit();
                return thongBao;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Ghi nhận mất sách trong Transaction: giữ nguyên bản ghi BANSACH với TinhTrang='Mat', không tăng SoLuongSanSang, lập phiếu bồi thường.
        /// </summary>
        public string BaoMatSach(int index_ctpm)
        {
            try
            {
                db.BeginTran();

                string sqlInfo = @"SELECT ct.MaCTPM, ct.MaPM, ct.MaBanSach, ct.TinhTrangTra,
                                          pm.MaDG, ds.TenSach, ds.GiaBia
                                   FROM CHITIETPHIEUMUON ct
                                   INNER JOIN PHIEUMUON pm ON ct.MaPM = pm.MaPM
                                   INNER JOIN BANSACH bs ON ct.MaBanSach = bs.MaBanSach
                                   INNER JOIN DAUSACH ds ON bs.MaDauSach = ds.MaDauSach
                                   WHERE ct.MaCTPM = @maCTPM";
                DataTable dt = db.Execute(sqlInfo, new SqlParameter[]
                {
                    new SqlParameter("@maCTPM", SqlDbType.Int) { Value = index_ctpm }
                });
                if (dt.Rows.Count == 0)
                {
                    throw new Exception("Không tìm thấy chi tiết phiếu mượn.");
                }

                DataRow r = dt.Rows[0];
                if (r["TinhTrangTra"].ToString() != "ChuaTra")
                {
                    throw new Exception("Cuốn sách này đã được xử lý trước đó.");
                }

                string maPM = r["MaPM"].ToString();
                string maDG = r["MaDG"].ToString();
                string maBS = r["MaBanSach"].ToString();
                string tenSach = r["TenSach"].ToString();
                decimal giaBia = Convert.ToDecimal(r["GiaBia"]);

                object objTyLe = db.ExecuteScalar("SELECT TOP 1 TyLeBoiThuongMatSach FROM QUYDINH ORDER BY MaQuyDinh");
                decimal tyLe = (objTyLe == null || objTyLe == DBNull.Value) ? 1.00m : Convert.ToDecimal(objTyLe);
                decimal tienBoiThuong = Math.Round(giaBia * tyLe, 0);

                db.ExecuteNonQuery(
                    "UPDATE CHITIETPHIEUMUON SET NgayTraThucTe = @ngay, TinhTrangTra = N'MatSach' WHERE MaCTPM = @maCTPM AND TinhTrangTra = N'ChuaTra'",
                    new SqlParameter[]
                    {
                        new SqlParameter("@ngay", SqlDbType.Date) { Value = DateTime.Today },
                        new SqlParameter("@maCTPM", SqlDbType.Int) { Value = index_ctpm }
                    });

                // Chuyển bản sách sang Mat (không xóa để bảo toàn lịch sử, không cộng lại SoLuongSanSang)
                db.ExecuteNonQuery(
                    "UPDATE BANSACH SET TinhTrang = N'Mat' WHERE MaBanSach = @maBS",
                    new SqlParameter[] { new SqlParameter("@maBS", SqlDbType.VarChar, 25) { Value = maBS } });

                string lyDo = "Làm mất bản sách " + maBS + " (" + tenSach + ") - Đền " + (tyLe * 100m).ToString("0") + "% giá bìa";
                db.ExecuteNonQuery(
                    @"INSERT INTO PHIEUPHAT (MaCTPM, MaDG, LoaiPhat, SoNgayTre, SoTienPhat, LyDo, TrangThaiThanhToan, NgayLap)
                      VALUES (@maCTPM, @maDG, N'MatSach', 0, @tien, @lyDo, N'ChuaThanhToan', GETDATE())",
                    new SqlParameter[]
                    {
                        new SqlParameter("@maCTPM", SqlDbType.Int) { Value = index_ctpm },
                        new SqlParameter("@maDG", SqlDbType.VarChar, 15) { Value = maDG },
                        new SqlParameter("@tien", SqlDbType.Decimal) { Value = tienBoiThuong },
                        new SqlParameter("@lyDo", SqlDbType.NVarChar, 255) { Value = lyDo }
                    });

                string thongBao = "Đã ghi nhận mất bản sách [" + maBS + "]. Đã lập phiếu bồi thường: " + tienBoiThuong.ToString("N0") + " đ.";

                int conChuaTra = Convert.ToInt32(db.ExecuteScalar(
                    "SELECT COUNT(*) FROM CHITIETPHIEUMUON WHERE MaPM = @maPM AND TinhTrangTra = N'ChuaTra'",
                    new SqlParameter[] { new SqlParameter("@maPM", SqlDbType.VarChar, 20) { Value = maPM } }));
                if (conChuaTra == 0)
                {
                    db.ExecuteNonQuery(
                        "UPDATE PHIEUMUON SET TrangThai = N'HoanTat' WHERE MaPM = @maPM",
                        new SqlParameter[] { new SqlParameter("@maPM", SqlDbType.VarChar, 20) { Value = maPM } });
                    thongBao += "\nPhiếu mượn [" + maPM + "] đã chuyển sang trạng thái Hoàn tất.";
                }

                db.Commit();
                return thongBao;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }
    }
}
