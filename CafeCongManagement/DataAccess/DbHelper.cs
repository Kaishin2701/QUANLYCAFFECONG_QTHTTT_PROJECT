using System;
using System.Data;
using System.Data.SqlClient;

namespace CafeCongManagement.DataAccess
{
    public static class DbHelper
    {
        public static DataTable ExecuteSelectCommand(string sql, params SqlParameter[] parameters)
        {
            var table = new DataTable();
            using var connection = DatabaseConnection.CreateConnection();
            using var command = new SqlCommand(sql, connection);
            command.CommandType = CommandType.Text;
            command.Parameters.AddRange(parameters);
            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }

        public static DataTable ExecuteStoredProcedure(string procedureName, params SqlParameter[] parameters)
        {
            var table = new DataTable();
            using var connection = DatabaseConnection.CreateConnection();
            using var command = new SqlCommand(procedureName, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddRange(parameters);
            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(table);
            return table;
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using var connection = DatabaseConnection.CreateConnection();
            using var command = new SqlCommand(sql, connection);
            command.CommandType = CommandType.Text;
            command.Parameters.AddRange(parameters);
            connection.Open();
            return command.ExecuteNonQuery();
        }

        public static int ExecuteNonQueryStoredProcedure(string procedureName, params SqlParameter[] parameters)
        {
            using var connection = DatabaseConnection.CreateConnection();
            using var command = new SqlCommand(procedureName, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddRange(parameters);
            connection.Open();
            return command.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using var connection = DatabaseConnection.CreateConnection();
            using var command = new SqlCommand(sql, connection);
            command.CommandType = CommandType.Text;
            command.Parameters.AddRange(parameters);
            connection.Open();
            return command.ExecuteScalar();
        }
    }
}
