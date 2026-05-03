using System;
using System.Data;
using System.Data.SqlClient;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;

namespace CafeCongManagement.DataAccess
{
    public class BanDAL
    {
        public DataTable GetAll()
        {
            const string sql = "SELECT MSBan, KVBan, TrangThai FROM VITRI";
            return DbHelper.ExecuteSelectCommand(sql);
        }

        public DataTable Search(string keyword, string khuVuc, string trangThai)
        {
            const string sql = @"SELECT MSBan, KVBan, TrangThai
FROM VITRI
WHERE (@keyword = '' OR MSBan LIKE '%' + @keyword + '%' OR KVBan LIKE '%' + @keyword + '%')
AND (@khuVuc = '' OR KVBan = @khuVuc)
AND (@trangThai = '' OR TrangThai = @trangThai)";
            return DbHelper.ExecuteSelectCommand(sql,
                StoredProcedureHelper.CreateInput("@keyword", keyword ?? string.Empty, SqlDbType.NVarChar),
                StoredProcedureHelper.CreateInput("@khuVuc", khuVuc ?? string.Empty, SqlDbType.NVarChar),
                StoredProcedureHelper.CreateInput("@trangThai", trangThai ?? string.Empty, SqlDbType.NVarChar));
        }

        public DataTable SearchPaged(string keyword, string khuVuc, string trangThai, int pageIndex, int pageSize, out int totalRows)
        {
            const string where = @"FROM VITRI
WHERE (@keyword = '' OR MSBan LIKE '%' + @keyword + '%' OR KVBan LIKE '%' + @keyword + '%')
AND (@khuVuc = '' OR KVBan = @khuVuc)
AND (@trangThai = '' OR TrangThai = @trangThai)";
            totalRows = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) " + where,
                StoredProcedureHelper.CreateInput("@keyword", keyword ?? string.Empty, SqlDbType.NVarChar),
                StoredProcedureHelper.CreateInput("@khuVuc", khuVuc ?? string.Empty, SqlDbType.NVarChar),
                StoredProcedureHelper.CreateInput("@trangThai", trangThai ?? string.Empty, SqlDbType.NVarChar)) ?? 0);
            var offset = Math.Max(0, pageIndex - 1) * Math.Max(1, pageSize);
            var sql = @"SELECT MSBan, KVBan, TrangThai
" + where + @"
ORDER BY MSBan
OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";
            return DbHelper.ExecuteSelectCommand(sql,
                StoredProcedureHelper.CreateInput("@keyword", keyword ?? string.Empty, SqlDbType.NVarChar),
                StoredProcedureHelper.CreateInput("@khuVuc", khuVuc ?? string.Empty, SqlDbType.NVarChar),
                StoredProcedureHelper.CreateInput("@trangThai", trangThai ?? string.Empty, SqlDbType.NVarChar),
                StoredProcedureHelper.CreateInput("@offset", offset, SqlDbType.Int),
                StoredProcedureHelper.CreateInput("@pageSize", pageSize, SqlDbType.Int));
        }

        public bool UpdateStatus(string maBan, string trangThai, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                const string sql = "UPDATE VITRI SET TrangThai = @TrangThai WHERE MSBan = @MSBan";
                DbHelper.ExecuteNonQuery(sql,
                    StoredProcedureHelper.CreateInput("@TrangThai", trangThai, SqlDbType.NVarChar),
                    StoredProcedureHelper.CreateInput("@MSBan", maBan, SqlDbType.Char));
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi cập nhật trạng thái bàn: " + ex.Message;
                return false;
            }
        }
    }
}
