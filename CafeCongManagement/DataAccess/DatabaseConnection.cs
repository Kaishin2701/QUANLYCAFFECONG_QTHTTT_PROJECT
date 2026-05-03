using System;
using System.Configuration;
using System.Data.SqlClient;

namespace CafeCongManagement.DataAccess
{
    public static class DatabaseConnection
    {
        public static string ConnectionString => ConfigurationManager.ConnectionStrings["QLY_CONGCAFFE"]?.ConnectionString ?? string.Empty;

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using var connection = CreateConnection();
                connection.Open();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể kết nối tới database: " + ex.Message;
                return false;
            }
        }
    }
}
