using System.Data;
using System.Data.SqlClient;

namespace CafeCongManagement.Helpers
{
    public static class StoredProcedureHelper
    {
        public static SqlParameter CreateInput(string parameterName, object value, SqlDbType dbType)
        {
            return new SqlParameter(parameterName, dbType) { Value = value ?? DBNull.Value };
        }

        public static SqlParameter CreateOutput(string parameterName, SqlDbType dbType, int size = 0)
        {
            var parameter = new SqlParameter(parameterName, dbType)
            {
                Direction = ParameterDirection.Output
            };

            if (size > 0)
            {
                parameter.Size = size;
            }

            return parameter;
        }
    }
}
