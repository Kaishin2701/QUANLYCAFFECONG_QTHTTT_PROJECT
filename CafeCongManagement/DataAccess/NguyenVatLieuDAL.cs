using System;
using System.Data;
using System.Data.SqlClient;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;

namespace CafeCongManagement.DataAccess
{
    public class NguyenVatLieuDAL
    {
        public DataTable GetAll()
        {
            const string sql = "SELECT MaNVL, TenNVL, DVT FROM NVL";
            return DbHelper.ExecuteSelectCommand(sql);
        }

        public DataTable Search(string keyword)
        {
            const string sql = @"SELECT MaNVL, TenNVL, DVT
FROM NVL
WHERE @keyword = '' OR MaNVL LIKE '%' + @keyword + '%' OR TenNVL LIKE '%' + @keyword + '%' OR DVT LIKE '%' + @keyword + '%'";
            return DbHelper.ExecuteSelectCommand(sql,
                StoredProcedureHelper.CreateInput("@keyword", keyword ?? string.Empty, SqlDbType.NVarChar));
        }

        public DataTable SearchPaged(string keyword, int pageIndex, int pageSize, out int totalRows)
        {
            const string where = @"FROM NVL
WHERE @keyword = '' OR MaNVL LIKE '%' + @keyword + '%' OR TenNVL LIKE '%' + @keyword + '%' OR DVT LIKE '%' + @keyword + '%'";
            totalRows = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) " + where,
                StoredProcedureHelper.CreateInput("@keyword", keyword ?? string.Empty, SqlDbType.NVarChar)) ?? 0);
            var offset = Math.Max(0, pageIndex - 1) * Math.Max(1, pageSize);
            var sql = @"SELECT MaNVL, TenNVL, DVT
" + where + @"
ORDER BY MaNVL
OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";
            return DbHelper.ExecuteSelectCommand(sql,
                StoredProcedureHelper.CreateInput("@keyword", keyword ?? string.Empty, SqlDbType.NVarChar),
                StoredProcedureHelper.CreateInput("@offset", offset, SqlDbType.Int),
                StoredProcedureHelper.CreateInput("@pageSize", pageSize, SqlDbType.Int));
        }

        public bool Add(NguyenVatLieu nguyenVatLieu, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_ThemNVL", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNVL", nguyenVatLieu.MaNVL, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@TenNVL", nguyenVatLieu.TenNVL, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@DVT", nguyenVatLieu.DVT, SqlDbType.NVarChar));
                var outputThongBao = StoredProcedureHelper.CreateOutput("@thongBao", SqlDbType.NVarChar, 500);
                var outputCheck = StoredProcedureHelper.CreateOutput("@check", SqlDbType.Bit);
                command.Parameters.Add(outputThongBao);
                command.Parameters.Add(outputCheck);
                connection.Open();
                command.ExecuteNonQuery();
                thongBao = outputThongBao.Value?.ToString() ?? string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi thêm nguyên vật liệu: " + ex.Message;
                return false;
            }
        }

        public bool Update(NguyenVatLieu nguyenVatLieu, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_SuaNVL", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNVL", nguyenVatLieu.MaNVL, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@TenNVL", nguyenVatLieu.TenNVL, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@DVT", nguyenVatLieu.DVT, SqlDbType.NVarChar));
                var outputThongBao = StoredProcedureHelper.CreateOutput("@thongBao", SqlDbType.NVarChar, 500);
                var outputCheck = StoredProcedureHelper.CreateOutput("@check", SqlDbType.Bit);
                command.Parameters.Add(outputThongBao);
                command.Parameters.Add(outputCheck);
                connection.Open();
                command.ExecuteNonQuery();
                thongBao = outputThongBao.Value?.ToString() ?? string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi sửa nguyên vật liệu: " + ex.Message;
                return false;
            }
        }

        public bool Delete(string maNvl, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_XoaNVL", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNVL", maNvl, SqlDbType.Char));
                var outputThongBao = StoredProcedureHelper.CreateOutput("@thongBao", SqlDbType.NVarChar, 500);
                var outputCheck = StoredProcedureHelper.CreateOutput("@check", SqlDbType.Bit);
                command.Parameters.Add(outputThongBao);
                command.Parameters.Add(outputCheck);
                connection.Open();
                command.ExecuteNonQuery();
                thongBao = outputThongBao.Value?.ToString() ?? string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi xóa nguyên vật liệu: " + ex.Message;
                return false;
            }
        }
    }
}
