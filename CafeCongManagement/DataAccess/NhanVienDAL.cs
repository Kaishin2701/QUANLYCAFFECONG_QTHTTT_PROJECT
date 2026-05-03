using System;
using System.Data;
using System.Data.SqlClient;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;

namespace CafeCongManagement.DataAccess
{
    public class NhanVienDAL
    {
        public DataTable GetAllDecrypted()
        {
            return DbHelper.ExecuteStoredProcedure("sp_XemNhanVien_GiaiMa");
        }

        public bool Add(NhanVien nv, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_ThemNhanVien_MaHoa", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNV", nv.MaNV, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@TenNV", nv.TenNV, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@GioiTinh", nv.GioiTinh, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@NgaySinhNV", nv.NgaySinhNV, SqlDbType.DateTime));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@STK", nv.STK, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@SDTNV", nv.SDTNV, SqlDbType.NVarChar));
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
                thongBao = "Lỗi thêm nhân viên: " + ex.Message;
                return false;
            }
        }

        public bool Update(NhanVien nv, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_SuaNhanVien", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNV", nv.MaNV, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@TenNV", nv.TenNV, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@GioiTinh", nv.GioiTinh, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@NgaySinhNV", nv.NgaySinhNV, SqlDbType.DateTime));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@STK", nv.STK, SqlDbType.NVarChar));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@SDTNV", nv.SDTNV, SqlDbType.NVarChar));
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
                thongBao = "Lỗi sửa nhân viên: " + ex.Message;
                return false;
            }
        }

        public bool Delete(string maNv, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_XoaNhanVien", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNV", maNv, SqlDbType.Char));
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
                thongBao = "Lỗi xóa nhân viên: " + ex.Message;
                return false;
            }
        }
    }
}
