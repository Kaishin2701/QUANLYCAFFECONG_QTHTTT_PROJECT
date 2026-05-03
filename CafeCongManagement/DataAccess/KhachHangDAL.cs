using System;
using System.Data;
using System.Data.SqlClient;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;

namespace CafeCongManagement.DataAccess
{
    public class KhachHangDAL
    {
        public DataTable GetAllDecrypted()
        {
            return DbHelper.ExecuteStoredProcedure("sp_XemKhachHang_GiaiMa");
        }

        public bool Add(KhachHang kh, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_ThemKhachHang_MaHoa", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaKH", kh.MaKH, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@TenKH", kh.TenKH, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@NgaySinhKH", kh.NgaySinhKH, SqlDbType.Date));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@SDTKH", kh.SDTKH, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@DiaChiKH", kh.DiaChiKH, SqlDbType.NVarChar));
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
                thongBao = "Lỗi thêm khách hàng: " + ex.Message;
                return false;
            }
        }

        public bool Update(KhachHang kh, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_SuaKhachHang", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaKH", kh.MaKH, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@TenKH", kh.TenKH, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@NgaySinhKH", kh.NgaySinhKH, SqlDbType.Date));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@SDTKH", kh.SDTKH, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@DiaChiKH", kh.DiaChiKH, SqlDbType.NVarChar));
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
                thongBao = "Lỗi sửa khách hàng: " + ex.Message;
                return false;
            }
        }

        public bool Delete(string maKh, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_XoaKhachHang", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaKH", maKh, SqlDbType.Char));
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
                thongBao = "Lỗi xóa khách hàng: " + ex.Message;
                return false;
            }
        }
    }
}
