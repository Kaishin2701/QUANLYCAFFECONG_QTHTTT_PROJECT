using System;
using System.Data;
using System.Data.SqlClient;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;

namespace CafeCongManagement.DataAccess
{
    public class NhaCungCapDAL
    {
        public DataTable GetAllDecrypted()
        {
            return DbHelper.ExecuteStoredProcedure("sp_XemNCC_GiaiMa");
        }

        public bool Add(NhaCungCap ncc, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_ThemNCC_MaHoa", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNCC", ncc.MaNCC, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@TenNCC", ncc.TenNCC, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@SDTNCC", ncc.SDTNCC, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@DiaChiNCC", ncc.DiaChiNCC, SqlDbType.NVarChar));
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
                thongBao = "Lỗi thêm nhà cung cấp: " + ex.Message;
                return false;
            }
        }

        public bool Update(NhaCungCap ncc, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_SuaNCC", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNCC", ncc.MaNCC, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@TenNCC", ncc.TenNCC, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@SDTNCC", ncc.SDTNCC, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@DiaChiNCC", ncc.DiaChiNCC, SqlDbType.NVarChar));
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
                thongBao = "Lỗi sửa nhà cung cấp: " + ex.Message;
                return false;
            }
        }

        public bool Delete(string maNcc, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_XoaNCC", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNCC", maNcc, SqlDbType.Char));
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
                thongBao = "Lỗi xóa nhà cung cấp: " + ex.Message;
                return false;
            }
        }
    }
}
