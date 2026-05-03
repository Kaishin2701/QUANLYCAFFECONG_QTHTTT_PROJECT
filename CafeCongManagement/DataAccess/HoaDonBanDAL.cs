using System;
using System.Data;
using System.Data.SqlClient;
using CafeCongManagement.Helpers;
using CafeCongManagement.Models;

namespace CafeCongManagement.DataAccess
{
    public class HoaDonBanDAL
    {
        public bool CreateBill(HoaDonBan bill, out string maBillOut, out string thongBao)
        {
            maBillOut = string.Empty;
            thongBao = string.Empty;

            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                connection.Open();
                using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

                try
                {
                    if (!Exists(connection, transaction, "SELECT 1 FROM NHANVIEN WHERE MaNV = @MaNV",
                            new SqlParameter("@MaNV", SqlDbType.Char) { Value = bill.MaNV }))
                    {
                        transaction.Rollback();
                        thongBao = "Nhân viên không tồn tại.";
                        return false;
                    }

                    if (!string.IsNullOrWhiteSpace(bill.MaKH) &&
                        !Exists(connection, transaction, "SELECT 1 FROM KHACHHANG WHERE MaKH = @MaKH",
                            new SqlParameter("@MaKH", SqlDbType.Char) { Value = bill.MaKH }))
                    {
                        transaction.Rollback();
                        thongBao = "Khách hàng không tồn tại.";
                        return false;
                    }

                    using (var tableCommand = new SqlCommand("SELECT TrangThai FROM VITRI WHERE MSBan = @MSBan", connection, transaction))
                    {
                        tableCommand.Parameters.Add(new SqlParameter("@MSBan", SqlDbType.Char) { Value = bill.MSBAN });
                        var status = tableCommand.ExecuteScalar()?.ToString()?.Trim();
                        if (string.IsNullOrEmpty(status))
                        {
                            transaction.Rollback();
                            thongBao = "Bàn không tồn tại.";
                            return false;
                        }

                        if (!string.Equals(status, "Trống", StringComparison.OrdinalIgnoreCase))
                        {
                            transaction.Rollback();
                            thongBao = "Bàn này hiện không trống.";
                            return false;
                        }
                    }

                    maBillOut = GenerateBillCode(connection, transaction);

                    using (var insertCommand = new SqlCommand(@"INSERT INTO HOADON_BAN
(MaBILL, TongTien, PTThanhToan, TGBAN, MaKH, MaNV, MSBAN)
VALUES (@MaBILL, 0, @PTThanhToan, @TGBAN, @MaKH, @MaNV, @MSBAN)", connection, transaction))
                    {
                        insertCommand.Parameters.Add(new SqlParameter("@MaBILL", SqlDbType.Char, 10) { Value = maBillOut });
                        insertCommand.Parameters.Add(new SqlParameter("@PTThanhToan", SqlDbType.NVarChar, 50) { Value = bill.PTThanhToan });
                        insertCommand.Parameters.Add(new SqlParameter("@TGBAN", SqlDbType.DateTime) { Value = bill.TGBAN == default ? DateTime.Now : bill.TGBAN });
                        insertCommand.Parameters.Add(new SqlParameter("@MaKH", SqlDbType.Char, 10) { Value = string.IsNullOrWhiteSpace(bill.MaKH) ? DBNull.Value : bill.MaKH });
                        insertCommand.Parameters.Add(new SqlParameter("@MaNV", SqlDbType.Char, 10) { Value = bill.MaNV });
                        insertCommand.Parameters.Add(new SqlParameter("@MSBAN", SqlDbType.Char, 10) { Value = bill.MSBAN });
                        insertCommand.ExecuteNonQuery();
                    }

                    using (var updateCommand = new SqlCommand("UPDATE VITRI SET TrangThai = N'Có khách' WHERE MSBan = @MSBan", connection, transaction))
                    {
                        updateCommand.Parameters.Add(new SqlParameter("@MSBan", SqlDbType.Char, 10) { Value = bill.MSBAN });
                        updateCommand.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    thongBao = "Mở bàn và tạo hóa đơn bán thành công.";
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi tạo hóa đơn bán: " + ex.Message;
                return false;
            }
        }

        public bool AddItem(ChiTietHoaDonBan item, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_ThemCTHD_Ban", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaBill", item.MaBILL, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaSP", item.MaSP, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@SoLuong", item.SoLuong, SqlDbType.Int));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@DonGiaSP", item.DonGiaSP, SqlDbType.Decimal));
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
                thongBao = "Lỗi thêm món vào hóa đơn: " + ex.Message;
                return false;
            }
        }

        public bool RemoveItem(string maBill, string maSp, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_XoaChiTietHoaDonBan", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaBill", maBill, SqlDbType.Char));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaSP", maSp, SqlDbType.Char));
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
                thongBao = "Lỗi xóa món khỏi hóa đơn: " + ex.Message;
                return false;
            }
        }

        public bool CancelBill(string maBill, out string thongBao)
        {
            thongBao = string.Empty;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_XoaHoaDonBan", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@MaBill", maBill, SqlDbType.Char));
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
                thongBao = "Lỗi hủy hóa đơn bán: " + ex.Message;
                return false;
            }
        }

        public DataTable GetBillDetails(string maBill)
        {
            const string sql = @"SELECT c.MaBILL, c.MaSP, s.TenSP, c.SoLuong, c.DonGiaSP, c.ThanhTien
FROM CTHD_BAN c
LEFT JOIN SANPHAM s ON c.MaSP = s.MaSP
WHERE c.MaBILL = @MaBILL";
            return DbHelper.ExecuteSelectCommand(sql,
                StoredProcedureHelper.CreateInput("@MaBILL", maBill, SqlDbType.Char));
        }

        public DataTable GetOpenTables()
        {
            const string sql = "SELECT MSBan, KVBan, TrangThai FROM VITRI WHERE TrangThai = N'Trống' ORDER BY MSBan";
            return DbHelper.ExecuteSelectCommand(sql);
        }

        private static bool Exists(SqlConnection connection, SqlTransaction transaction, string sql, SqlParameter parameter)
        {
            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add(parameter);
            return command.ExecuteScalar() != null;
        }

        private static string GenerateBillCode(SqlConnection connection, SqlTransaction transaction)
        {
            using var command = new SqlCommand(@"SELECT MAX(CAST(SUBSTRING(MaBILL, 4, 7) AS INT))
FROM HOADON_BAN
WHERE MaBILL LIKE 'HDB[0-9][0-9][0-9][0-9][0-9][0-9][0-9]'", connection, transaction);
            var maxValue = command.ExecuteScalar();
            var next = maxValue == DBNull.Value || maxValue == null ? 1 : Convert.ToInt32(maxValue) + 1;
            if (next > 9999999)
                throw new InvalidOperationException("Đã hết dải mã hóa đơn bán HDB0000001-HDB9999999.");

            return "HDB" + next.ToString("D7");
        }
    }
}
