using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyThuVien
{
    /// <summary>
    /// Lớp truy cập dữ liệu lõi (Data Access Layer) dùng ADO.NET (System.Data.SqlClient).
    /// Quản lý kết nối SQL Server và giao dịch (Transaction) an toàn.
    /// </summary>
    public class Database
    {
        private string strCnn;
        private SqlConnection sqlConn;
        private SqlTransaction sqlTran;

        public Database()
        {
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["QuanLyThuVien"];
            if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                strCnn = setting.ConnectionString;
            }
            else
            {
                strCnn = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyThuVien;Integrated Security=True;TrustServerCertificate=True;";
            }
        }

        public string ConnectionString
        {
            get { return strCnn; }
        }

        /// <summary>
        /// Bắt đầu một Transaction mới trên kết nối nội bộ.
        /// </summary>
        public void BeginTran()
        {
            if (sqlTran != null)
            {
                throw new InvalidOperationException("Đang có một giao dịch (Transaction) chưa kết thúc.");
            }
            sqlConn = new SqlConnection(strCnn);
            sqlConn.Open();
            sqlTran = sqlConn.BeginTransaction();
        }

        /// <summary>
        /// Xác nhận Transaction và đóng kết nối an toàn.
        /// </summary>
        public void Commit()
        {
            try
            {
                if (sqlTran != null)
                {
                    sqlTran.Commit();
                }
            }
            finally
            {
                CloseTranResources();
            }
        }

        /// <summary>
        /// Hoàn tác Transaction khi xảy ra lỗi và đóng kết nối an toàn.
        /// </summary>
        public void Rollback()
        {
            try
            {
                if (sqlTran != null)
                {
                    sqlTran.Rollback();
                }
            }
            catch
            {
                // Bỏ qua lỗi phụ khi kết nối đã bị ngắt trước lúc Rollback
            }
            finally
            {
                CloseTranResources();
            }
        }

        private void CloseTranResources()
        {
            if (sqlTran != null)
            {
                sqlTran.Dispose();
                sqlTran = null;
            }
            if (sqlConn != null)
            {
                if (sqlConn.State != ConnectionState.Closed)
                {
                    sqlConn.Close();
                }
                sqlConn.Dispose();
                sqlConn = null;
            }
        }

        private void AttachParameters(SqlCommand cmd, SqlParameter[] parameters)
        {
            if (parameters != null && parameters.Length > 0)
            {
                for (int i = 0; i < parameters.Length; i++)
                {
                    if (parameters[i] != null)
                    {
                        if (parameters[i].Value == null)
                        {
                            parameters[i].Value = DBNull.Value;
                        }
                        cmd.Parameters.Add(parameters[i]);
                    }
                }
            }
        }

        /// <summary>
        /// Thực thi truy vấn SELECT và trả về DataTable.
        /// </summary>
        public DataTable Execute(string sql, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            if (sqlTran != null && sqlConn != null)
            {
                using (SqlCommand cmd = new SqlCommand(sql, sqlConn, sqlTran))
                {
                    AttachParameters(cmd, parameters);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                return dt;
            }

            using (SqlConnection conn = new SqlConnection(strCnn))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    AttachParameters(cmd, parameters);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        /// <summary>
        /// Thực thi INSERT, UPDATE, DELETE và trả về số dòng bị ảnh hưởng.
        /// </summary>
        public int ExecuteNonQuery(string sql, SqlParameter[] parameters = null)
        {
            if (sqlTran != null && sqlConn != null)
            {
                using (SqlCommand cmd = new SqlCommand(sql, sqlConn, sqlTran))
                {
                    AttachParameters(cmd, parameters);
                    return cmd.ExecuteNonQuery();
                }
            }

            using (SqlConnection conn = new SqlConnection(strCnn))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    AttachParameters(cmd, parameters);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Thực thi truy vấn trả về 1 giá trị đơn (COUNT, SUM, SCOPE_IDENTITY...).
        /// </summary>
        public object ExecuteScalar(string sql, SqlParameter[] parameters = null)
        {
            if (sqlTran != null && sqlConn != null)
            {
                using (SqlCommand cmd = new SqlCommand(sql, sqlConn, sqlTran))
                {
                    AttachParameters(cmd, parameters);
                    return cmd.ExecuteScalar();
                }
            }

            using (SqlConnection conn = new SqlConnection(strCnn))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    AttachParameters(cmd, parameters);
                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}
