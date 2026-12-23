using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyThuVien
{
    /// <summary>
    /// Lớp nghiệp vụ Báo cáo & Thống kê hoạt động thư viện (chỉ dành cho Admin).
    /// </summary>
    public class ThongKe
    {
        private Database db;

        public ThongKe()
        {
            db = new Database();
        }

        public DataRow LayTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            DateTime start = tuNgay.Date;
            DateTime endExclusive = denNgay.Date.AddDays(1);

            string sql = @"SELECT
                (SELECT COUNT(*) FROM PHIEUMUON WHERE NgayMuon >= @tungay AND NgayMuon < @denngay) AS TongPhieuMuon,
                (SELECT COUNT(*) FROM CHITIETPHIEUMUON ct
                 INNER JOIN PHIEUMUON pm ON ct.MaPM = pm.MaPM
                 WHERE pm.NgayMuon >= @tungay AND pm.NgayMuon < @denngay) AS TongLuotCuon,
                (SELECT COUNT(*) FROM CHITIETPHIEUMUON WHERE TinhTrangTra = N'ChuaTra') AS SachDangMuon,
                (SELECT COUNT(*) FROM CHITIETPHIEUMUON ct
                 INNER JOIN PHIEUMUON pm ON ct.MaPM = pm.MaPM
                 WHERE ct.TinhTrangTra = N'ChuaTra' AND pm.HanTra < CAST(GETDATE() AS DATE)) AS SachDangQuaHan,
                ISNULL((SELECT SUM(SoTienPhat) FROM PHIEUPHAT
                        WHERE TrangThaiThanhToan = N'DaThanhToan'
                          AND NgayLap >= @tungay AND NgayLap < @denngay), 0) AS TienPhatDaThu,
                ISNULL((SELECT SUM(SoTienPhat) FROM PHIEUPHAT
                        WHERE TrangThaiThanhToan = N'ChuaThanhToan'
                          AND NgayLap >= @tungay AND NgayLap < @denngay), 0) AS TienPhatChuaThu";

            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@tungay", SqlDbType.DateTime) { Value = start },
                new SqlParameter("@denngay", SqlDbType.DateTime) { Value = endExclusive }
            };
            DataTable dt = db.Execute(sql, prms);
            return dt.Rows[0];
        }

        public DataTable LayLuotMuonTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            DateTime start = tuNgay.Date;
            DateTime endExclusive = denNgay.Date.AddDays(1);

            string sql = @"SELECT pm.NgayMuon, COUNT(ct.MaCTPM) AS SoLuotCuon
                           FROM PHIEUMUON pm
                           INNER JOIN CHITIETPHIEUMUON ct ON pm.MaPM = ct.MaPM
                           WHERE pm.NgayMuon >= @tungay AND pm.NgayMuon < @denngay
                           GROUP BY pm.NgayMuon
                           ORDER BY pm.NgayMuon ASC";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@tungay", SqlDbType.DateTime) { Value = start },
                new SqlParameter("@denngay", SqlDbType.DateTime) { Value = endExclusive }
            };
            return db.Execute(sql, prms);
        }

        public DataTable LayTop10DauSach(DateTime tuNgay, DateTime denNgay)
        {
            DateTime start = tuNgay.Date;
            DateTime endExclusive = denNgay.Date.AddDays(1);

            string sql = @"SELECT TOP 10 ds.MaDauSach, ds.TenSach, tl.TenTheLoai, tg.TenTacGia,
                                  COUNT(ct.MaCTPM) AS SoLuotMuon, ds.SoLuongSanSang
                           FROM CHITIETPHIEUMUON ct
                           INNER JOIN PHIEUMUON pm ON ct.MaPM = pm.MaPM
                           INNER JOIN BANSACH bs ON ct.MaBanSach = bs.MaBanSach
                           INNER JOIN DAUSACH ds ON bs.MaDauSach = ds.MaDauSach
                           INNER JOIN THELOAI tl ON ds.MaTheLoai = tl.MaTheLoai
                           INNER JOIN TACGIA tg ON ds.MaTacGia = tg.MaTacGia
                           WHERE pm.NgayMuon >= @tungay AND pm.NgayMuon < @denngay
                           GROUP BY ds.MaDauSach, ds.TenSach, tl.TenTheLoai, tg.TenTacGia, ds.SoLuongSanSang
                           ORDER BY SoLuotMuon DESC, ds.TenSach ASC";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@tungay", SqlDbType.DateTime) { Value = start },
                new SqlParameter("@denngay", SqlDbType.DateTime) { Value = endExclusive }
            };
            return db.Execute(sql, prms);
        }

        public DataTable LayDSQuaHan()
        {
            string sql = @"SELECT pm.MaPM, pm.MaDG, dg.HoTen, dg.SoDienThoai,
                                  ct.MaBanSach, ds.TenSach, pm.HanTra,
                                  DATEDIFF(DAY, pm.HanTra, CAST(GETDATE() AS DATE)) AS SoNgayTre
                           FROM CHITIETPHIEUMUON ct
                           INNER JOIN PHIEUMUON pm ON ct.MaPM = pm.MaPM
                           INNER JOIN DOCGIA dg ON pm.MaDG = dg.MaDG
                           INNER JOIN BANSACH bs ON ct.MaBanSach = bs.MaBanSach
                           INNER JOIN DAUSACH ds ON bs.MaDauSach = ds.MaDauSach
                           WHERE ct.TinhTrangTra = N'ChuaTra' AND pm.HanTra < CAST(GETDATE() AS DATE)
                           ORDER BY SoNgayTre DESC, pm.HanTra ASC";
            return db.Execute(sql);
        }
    }
}
