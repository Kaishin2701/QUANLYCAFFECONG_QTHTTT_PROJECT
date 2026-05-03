using System;
using System.Data;
using System.Data.SqlClient;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;

namespace CafeCongManagement.DataAccess
{
    public class LoaiSanPhamDAL
    {
        public DataTable GetAll()
        {
            const string sql = "SELECT MaLSP, TenLSP FROM LOAISANPHAM";
            return DbHelper.ExecuteSelectCommand(sql);
        }

        public DataTable Search(string keyword)
        {
            const string sql = @"SELECT MaLSP, TenLSP
FROM LOAISANPHAM
WHERE @keyword = '' OR MaLSP LIKE '%' + @keyword + '%' OR TenLSP LIKE '%' + @keyword + '%'";
            return DbHelper.ExecuteSelectCommand(sql,
                StoredProcedureHelper.CreateInput("@keyword", keyword ?? string.Empty, SqlDbType.NVarChar));
        }

        public DataTable SearchPaged(string keyword, int pageIndex, int pageSize, out int totalRows)
        {
            const string where = @"FROM LOAISANPHAM
WHERE @keyword = '' OR MaLSP LIKE '%' + @keyword + '%' OR TenLSP LIKE '%' + @keyword + '%'";
            totalRows = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) " + where,
                StoredProcedureHelper.CreateInput("@keyword", keyword ?? string.Empty, SqlDbType.NVarChar)) ?? 0);
            var offset = Math.Max(0, pageIndex - 1) * Math.Max(1, pageSize);
            var sql = @"SELECT MaLSP, TenLSP
" + where + @"
ORDER BY MaLSP
OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";
            return DbHelper.ExecuteSelectCommand(sql,
                StoredProcedureHelper.CreateInput("@keyword", keyword ?? string.Empty, SqlDbType.NVarChar),
                StoredProcedureHelper.CreateInput("@offset", offset, SqlDbType.Int),
                StoredProcedureHelper.CreateInput("@pageSize", pageSize, SqlDbType.Int));
        }

        public bool Add(LoaiSanPham loai, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                const string sql = "INSERT INTO LOAISANPHAM (MaLSP, TenLSP) VALUES (@MaLSP, @TenLSP)";
                DbHelper.ExecuteNonQuery(sql,
                    StoredProcedureHelper.CreateInput("@MaLSP", loai.MaLSP, SqlDbType.Char),
                    StoredProcedureHelper.CreateInput("@TenLSP", loai.TenLSP, SqlDbType.NVarChar));
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi thêm loại sản phẩm: " + ex.Message;
                return false;
            }
        }

        public bool Update(LoaiSanPham loai, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                const string sql = "UPDATE LOAISANPHAM SET TenLSP = @TenLSP WHERE MaLSP = @MaLSP";
                DbHelper.ExecuteNonQuery(sql,
                    StoredProcedureHelper.CreateInput("@TenLSP", loai.TenLSP, SqlDbType.NVarChar),
                    StoredProcedureHelper.CreateInput("@MaLSP", loai.MaLSP, SqlDbType.Char));
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi sửa loại sản phẩm: " + ex.Message;
                return false;
            }
        }

        public bool Delete(string maLSP, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                const string sql = "DELETE FROM LOAISANPHAM WHERE MaLSP = @MaLSP";
                DbHelper.ExecuteNonQuery(sql,
                    StoredProcedureHelper.CreateInput("@MaLSP", maLSP, SqlDbType.Char));
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi xóa loại sản phẩm: " + ex.Message;
                return false;
            }
        }
    }
}
