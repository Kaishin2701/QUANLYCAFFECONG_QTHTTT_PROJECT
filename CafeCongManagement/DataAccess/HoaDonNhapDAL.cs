using System;
using System.Data;
using System.Data.SqlClient;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;

namespace CafeCongManagement.DataAccess
{
    public class HoaDonNhapDAL
    {
        public bool CreateReceipt(HoaDonNhap receipt, out string maHdOut, out string thongBao)
        {
            maHdOut = string.Empty;
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_ThemHoaDonNhap", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNV", receipt.MaNV, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNCC", receipt.MaNCC, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@NgayLap", receipt.NgayLap, SqlDbType.DateTime));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@PTThanhToan", receipt.PTThanhToan, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@ThueVAT", receipt.ThueVAT, SqlDbType.Decimal));
                var outputMaHd = StoredProcedureHelper.CreateOutput("@MaHD_NH_Out", SqlDbType.Char, 10);
                var outputThongBao = StoredProcedureHelper.CreateOutput("@thongBao", SqlDbType.NVarChar, 500);
                var outputCheck = StoredProcedureHelper.CreateOutput("@check", SqlDbType.Bit);
                command.Parameters.Add(outputMaHd);
                command.Parameters.Add(outputThongBao);
                command.Parameters.Add(outputCheck);
                connection.Open();
                command.ExecuteNonQuery();
                maHdOut = outputMaHd.Value?.ToString() ?? string.Empty;
                thongBao = outputThongBao.Value?.ToString() ?? string.Empty;
                return outputCheck.Value is true || outputCheck.Value is 1;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi tạo hóa đơn nhập: " + ex.Message;
                return false;
            }
        }

        public bool AddItem(ChiTietHoaDonNhap item, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_ThemCTHD_Nhap", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaHD_NH", item.MaHD_NH, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNVL", item.MaNVL, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@SoLuong", item.SoLuong, SqlDbType.Int));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@HSD", item.HSD, SqlDbType.DateTime));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@DonGiaNVL", item.DonGiaNVL, SqlDbType.Decimal));
                var outputThongBao = StoredProcedureHelper.CreateOutput("@thongBao", SqlDbType.NVarChar, 500);
                var outputCheck = StoredProcedureHelper.CreateOutput("@check", SqlDbType.Bit);
                command.Parameters.Add(outputThongBao);
                command.Parameters.Add(outputCheck);
                connection.Open();
                command.ExecuteNonQuery();
                thongBao = outputThongBao.Value?.ToString() ?? string.Empty;
                return outputCheck.Value is true || outputCheck.Value is 1;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi thêm chi tiết hóa đơn nhập: " + ex.Message;
                return false;
            }
        }

        public bool RemoveItem(string maHd, string maNvl, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_XoaChiTietHoaDonNhap", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaHD_NH", maHd, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaNVL", maNvl, SqlDbType.Char));
                var outputThongBao = StoredProcedureHelper.CreateOutput("@thongBao", SqlDbType.NVarChar, 500);
                var outputCheck = StoredProcedureHelper.CreateOutput("@check", SqlDbType.Bit);
                command.Parameters.Add(outputThongBao);
                command.Parameters.Add(outputCheck);
                connection.Open();
                command.ExecuteNonQuery();
                thongBao = outputThongBao.Value?.ToString() ?? string.Empty;
                return outputCheck.Value is true || outputCheck.Value is 1;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi xóa chi tiết hóa đơn nhập: " + ex.Message;
                return false;
            }
        }

        public bool CancelReceipt(string maHd, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_XoaHoaDonNhap", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaHD_NH", maHd, SqlDbType.Char));
                var outputThongBao = StoredProcedureHelper.CreateOutput("@thongBao", SqlDbType.NVarChar, 500);
                var outputCheck = StoredProcedureHelper.CreateOutput("@check", SqlDbType.Bit);
                command.Parameters.Add(outputThongBao);
                command.Parameters.Add(outputCheck);
                connection.Open();
                command.ExecuteNonQuery();
                thongBao = outputThongBao.Value?.ToString() ?? string.Empty;
                return outputCheck.Value is true || outputCheck.Value is 1;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi xóa hóa đơn nhập: " + ex.Message;
                return false;
            }
        }

        public DataTable GetReceiptDetails(string maHd)
        {
            const string sql = @"SELECT c.MaHD_NH, c.MaNVL, n.TenNVL, c.SoLuong, c.HSD, c.DonGiaNVL, c.ThanhTien
FROM CTHD_NHAP c
LEFT JOIN NVL n ON c.MaNVL = n.MaNVL
WHERE c.MaHD_NH = @MaHD_NH";
            return DbHelper.ExecuteSelectCommand(sql,
                StoredProcedureHelper.CreateInput("@MaHD_NH", maHd, SqlDbType.Char));
        }
    }
}
