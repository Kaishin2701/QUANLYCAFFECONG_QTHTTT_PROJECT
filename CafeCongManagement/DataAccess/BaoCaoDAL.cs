using System.Data;
using System.Data.SqlClient;
using CafeCongManagement.Helpers;

namespace CafeCongManagement.DataAccess
{
    public class BaoCaoDAL
    {
        public DataTable GetDoanhThuTheoSanPham(DateTime fromDate, DateTime toDate, out string thongBao, out bool isOk)
        {
            thongBao = string.Empty;
            isOk = false;
            try
            {
                using var connection = DatabaseConnection.CreateConnection();
                using var command = new SqlCommand("sp_ThongKeDoanhThu_TungSanPham", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@TuNgay", fromDate, SqlDbType.DateTime));
                command.Parameters.Add(StoredProcedureHelper.CreateInput("@DenNgay", toDate, SqlDbType.DateTime));
                var outputThongBao = StoredProcedureHelper.CreateOutput("@thongBao", SqlDbType.NVarChar, 500);
                var outputCheck = StoredProcedureHelper.CreateOutput("@check", SqlDbType.Bit);
                command.Parameters.Add(outputThongBao);
                command.Parameters.Add(outputCheck);
                using var adapter = new SqlDataAdapter(command);
                var table = new DataTable();
                adapter.Fill(table);
                thongBao = outputThongBao.Value?.ToString() ?? string.Empty;
                isOk = outputCheck.Value is true || outputCheck.Value is 1;
                return table;
            }
            catch (System.Exception ex)
            {
                thongBao = "Lỗi thống kê doanh thu: " + ex.Message;
                return new DataTable();
            }
        }
    }
}
