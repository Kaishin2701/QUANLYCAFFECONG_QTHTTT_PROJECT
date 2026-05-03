using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;

namespace CafeCongManagement.DataAccess
{
    public class SanPhamDAL
    {
        public DataTable GetAllWithLoai()
        {
            const string sql = @"SELECT s.MaSP, s.TenSP, s.MaLSP, l.TenLSP, s.GiaSP
FROM SANPHAM s
LEFT JOIN LOAISANPHAM l ON s.MaLSP = l.MaLSP";
            return DbHelper.ExecuteSelectCommand(sql);
        }

        public DataTable SearchPaged(string keyword, string maLsp, int pageIndex, int pageSize, out int totalRows)
        {
            const string where = @"FROM SANPHAM s
LEFT JOIN LOAISANPHAM l ON s.MaLSP = l.MaLSP
WHERE (@keyword = '' OR (s.MaSP LIKE '%' + @keyword + '%' OR s.TenSP LIKE '%' + @keyword + '%' OR l.TenLSP LIKE '%' + @keyword + '%'))
AND (@maLsp = '' OR s.MaLSP = @maLsp)";
            var parameters = new[]
            {
                StoredProcedureHelper.CreateInput("@keyword", keyword ?? string.Empty, SqlDbType.NVarChar),
                StoredProcedureHelper.CreateInput("@maLsp", maLsp ?? string.Empty, SqlDbType.Char)
            };

            totalRows = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) " + where, parameters) ?? 0);
            var offset = Math.Max(0, pageIndex - 1) * Math.Max(1, pageSize);
            var sql = @"SELECT s.MaSP, s.TenSP, s.MaLSP, l.TenLSP, s.GiaSP
" + where + @"
ORDER BY s.MaSP
OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

            return DbHelper.ExecuteSelectCommand(sql,
                StoredProcedureHelper.CreateInput("@keyword", keyword ?? string.Empty, SqlDbType.NVarChar),
                StoredProcedureHelper.CreateInput("@maLsp", maLsp ?? string.Empty, SqlDbType.Char),
                StoredProcedureHelper.CreateInput("@offset", offset, SqlDbType.Int),
                StoredProcedureHelper.CreateInput("@pageSize", pageSize, SqlDbType.Int));
        }

        public DataTable Search(string keyword, string maLsp)
        {
            const string sql = @"SELECT s.MaSP, s.TenSP, s.MaLSP, l.TenLSP, s.GiaSP
FROM SANPHAM s
LEFT JOIN LOAISANPHAM l ON s.MaLSP = l.MaLSP
WHERE (@keyword = '' OR (s.MaSP LIKE '%' + @keyword + '%' OR s.TenSP LIKE '%' + @keyword + '%'))
AND (@maLsp = '' OR s.MaLSP = @maLsp)";
            return DbHelper.ExecuteSelectCommand(sql,
                StoredProcedureHelper.CreateInput("@keyword", keyword ?? string.Empty, SqlDbType.NVarChar),
                StoredProcedureHelper.CreateInput("@maLsp", maLsp ?? string.Empty, SqlDbType.Char));
        }

        public bool Add(SanPham sanPham, out string thongBao, out bool isOk)
        {
            thongBao = string.Empty;
            isOk = false;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_ThemSanPham", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaSP", sanPham.MaSP, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@TenSP", sanPham.TenSP, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaLSP", sanPham.MaLSP, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@GiaSP", sanPham.GiaSP, SqlDbType.Decimal));
                var outputThongBao = StoredProcedureHelper.CreateOutput("@thongBao", SqlDbType.NVarChar, 500);
                var outputCheck = StoredProcedureHelper.CreateOutput("@check", SqlDbType.Bit);
                command.Parameters.Add(outputThongBao);
                command.Parameters.Add(outputCheck);
                connection.Open();
                command.ExecuteNonQuery();
                thongBao = outputThongBao.Value?.ToString() ?? string.Empty;
                isOk = outputCheck.Value is true || outputCheck.Value is 1;
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi thêm sản phẩm: " + ex.Message;
                return false;
            }
        }

        public bool Update(SanPham sanPham, out string thongBao, out bool isOk)
        {
            thongBao = string.Empty;
            isOk = false;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_SuaSanPham", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaSP", sanPham.MaSP, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@TenSP", sanPham.TenSP, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaLSP", sanPham.MaLSP, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@GiaSP", sanPham.GiaSP, SqlDbType.Decimal));
                var outputThongBao = StoredProcedureHelper.CreateOutput("@thongBao", SqlDbType.NVarChar, 500);
                var outputCheck = StoredProcedureHelper.CreateOutput("@check", SqlDbType.Bit);
                command.Parameters.Add(outputThongBao);
                command.Parameters.Add(outputCheck);
                connection.Open();
                command.ExecuteNonQuery();
                thongBao = outputThongBao.Value?.ToString() ?? string.Empty;
                isOk = outputCheck.Value is true || outputCheck.Value is 1;
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi sửa sản phẩm: " + ex.Message;
                return false;
            }
        }

        public bool Delete(string maSp, out string thongBao, out bool isOk)
        {
            thongBao = string.Empty;
            isOk = false;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_XoaSanPham", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaSP", maSp, SqlDbType.Char));
                var outputThongBao = StoredProcedureHelper.CreateOutput("@thongBao", SqlDbType.NVarChar, 500);
                var outputCheck = StoredProcedureHelper.CreateOutput("@check", SqlDbType.Bit);
                command.Parameters.Add(outputThongBao);
                command.Parameters.Add(outputCheck);
                connection.Open();
                command.ExecuteNonQuery();
                thongBao = outputThongBao.Value?.ToString() ?? string.Empty;
                isOk = outputCheck.Value is true || outputCheck.Value is 1;
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi xóa sản phẩm: " + ex.Message;
                return false;
            }
        }
    }
}
