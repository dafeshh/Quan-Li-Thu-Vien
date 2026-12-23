using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyThuVien
{
    /// <summary>
    /// Lớp nghiệp vụ Quản lý Quy định hoạt động thư viện (bảng QUYDINH).
    /// </summary>
    public class QuyDinh
    {
        private Database db;

        public QuyDinh()
        {
            db = new Database();
        }

        public DataRow LayQuyDinh()
        {
            DataTable dt = db.Execute(
                "SELECT TOP 1 MaQuyDinh, SoSachMuonToiDa, SoNgayMuonToiDa, MucPhatMoiNgay, TyLeBoiThuongMatSach FROM QUYDINH ORDER BY MaQuyDinh");
            if (dt.Rows.Count == 0)
            {
                throw new Exception("Chưa có dữ liệu cấu hình trong bảng QUYDINH.");
            }
            return dt.Rows[0];
        }

        public void CapNhatQuyDinh(int soSachMuonToiDa, int soNgayMuonToiDa, decimal mucPhatMoiNgay, decimal tyLeBoiThuongMatSach)
        {
            if (soSachMuonToiDa <= 0) throw new Exception("Số sách mượn tối đa phải lớn hơn 0.");
            if (soNgayMuonToiDa <= 0) throw new Exception("Số ngày mượn tối đa phải lớn hơn 0.");
            if (mucPhatMoiNgay < 0) throw new Exception("Mức phạt mỗi ngày không được âm.");
            if (tyLeBoiThuongMatSach < 0) throw new Exception("Tỷ lệ bồi thường mất sách không được âm.");

            string sql = @"UPDATE QUYDINH
                           SET SoSachMuonToiDa = @soSach,
                               SoNgayMuonToiDa = @soNgay,
                               MucPhatMoiNgay = @mucPhat,
                               TyLeBoiThuongMatSach = @tyLe
                           WHERE MaQuyDinh = 1";
            SqlParameter[] prms = new SqlParameter[]
            {
                new SqlParameter("@soSach", SqlDbType.Int) { Value = soSachMuonToiDa },
                new SqlParameter("@soNgay", SqlDbType.Int) { Value = soNgayMuonToiDa },
                new SqlParameter("@mucPhat", SqlDbType.Decimal) { Value = mucPhatMoiNgay },
                new SqlParameter("@tyLe", SqlDbType.Decimal) { Value = tyLeBoiThuongMatSach }
            };
            db.ExecuteNonQuery(sql, prms);
        }
    }
}
