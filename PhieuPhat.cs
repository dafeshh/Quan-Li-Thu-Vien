using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyThuVien
{
    /// <summary>
    /// Lớp nghiệp vụ Quản lý Phiếu phạt & Xác nhận thu tiền phạt / bồi thường.
    /// </summary>
    public class PhieuPhat
    {
        private Database db;

        public PhieuPhat()
        {
            db = new Database();
        }

        public DataTable TimPhieuPhat(string tuKhoaDG, string loaiPhat, string trangThaiTT)
        {
            string kw = string.IsNullOrWhiteSpace(tuKhoaDG) ? "" : "%" + tuKhoaDG.Trim() + "%";
            string loai = string.IsNullOrWhiteSpace(loaiPhat) ? "" : loaiPhat.Trim();
            string tt = string.IsNullOrWhiteSpace(trangThaiTT) ? "" : trangThaiTT.Trim();

            string sql = @"SELECT pp.MaPhieuPhat, ct.MaPM, ct.MaBanSach, pp.MaDG, dg.HoTen AS TenDocGia,
                                  pp.LoaiPhat, pp.SoNgayTre, pp.SoTienPhat, pp.LyDo,
                                  pp.TrangThaiThanhToan, pp.NgayLap
                           FROM PHIEUPHAT pp
                           INNER JOIN DOCGIA dg ON pp.MaDG = dg.MaDG
                           INNER JOIN CHITIETPHIEUMUON ct ON pp.MaCTPM = ct.MaCTPM
                           WHERE (@kw = '' OR pp.MaDG LIKE @kw OR dg.HoTen LIKE @kw OR ct.MaPM LIKE @kw)
                             AND (@loai = '' OR pp.LoaiPhat = @loai)
                             AND (@tt = '' OR pp.TrangThaiThanhToan = @tt)
                           ORDER BY pp.NgayLap DESC";
            return db.Execute(sql, new SqlParameter[]
            {
                new SqlParameter("@kw", SqlDbType.NVarChar, 120) { Value = kw },
                new SqlParameter("@loai", SqlDbType.NVarChar, 20) { Value = loai },
                new SqlParameter("@tt", SqlDbType.NVarChar, 20) { Value = tt }
            });
        }

        public void XacNhanThanhToan(int index_pp)
        {
            int affected = db.ExecuteNonQuery(
                "UPDATE PHIEUPHAT SET TrangThaiThanhToan = N'DaThanhToan' WHERE MaPhieuPhat = @maPP AND TrangThaiThanhToan = N'ChuaThanhToan'",
                new SqlParameter[] { new SqlParameter("@maPP", SqlDbType.Int) { Value = index_pp } });
            if (affected == 0)
            {
                throw new Exception("Phiếu phạt không tồn tại hoặc đã được thanh toán trước đó.");
            }
        }

        public DataRow LayThongTinInPhieuPhat(int index_pp)
        {
            string sql = @"SELECT pp.MaPhieuPhat, ct.MaPM, ct.MaBanSach, ds.TenSach,
                                  pp.MaDG, dg.HoTen AS TenDocGia, dg.SoDienThoai,
                                  pp.LoaiPhat, pp.SoNgayTre, pp.SoTienPhat, pp.LyDo,
                                  pp.TrangThaiThanhToan, pp.NgayLap
                           FROM PHIEUPHAT pp
                           INNER JOIN DOCGIA dg ON pp.MaDG = dg.MaDG
                           INNER JOIN CHITIETPHIEUMUON ct ON pp.MaCTPM = ct.MaCTPM
                           INNER JOIN BANSACH bs ON ct.MaBanSach = bs.MaBanSach
                           INNER JOIN DAUSACH ds ON bs.MaDauSach = ds.MaDauSach
                           WHERE pp.MaPhieuPhat = @maPP";
            DataTable dt = db.Execute(sql, new SqlParameter[]
            {
                new SqlParameter("@maPP", SqlDbType.Int) { Value = index_pp }
            });
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }
    }
}
