using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public static class SqlHelper
    {
        private static string connectionString = @"Data Source=DESKTOP-BM7LET6\SQLEXPRESS;Initial Catalog=QUANLYSANPHAM;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
        private static SqlConnection conn = null;
        public static void Connect()
        {
            if (conn == null)
            {
                conn = new SqlConnection(connectionString);
            }
            if (conn.State != ConnectionState.Open)
            {
                conn.Open();
            }
        }
        public static void Close()
        {
            if (conn != null && conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        public static DataTable Sql_SelectQuery(CommandType cmdType, string query, params SqlParameter[] parameters)
        {
            Connect();
            DataTable dt = new();

            using var cmd = new SqlCommand(query, conn);
            cmd.CommandType = cmdType;
            cmd.Parameters.AddRange(parameters);

            dt.Load(cmd.ExecuteReader());
            return dt;
        }
        public static bool Sql_NonQuery(CommandType cmdType, string query, params SqlParameter[] parameters)
        {
            Connect();

            using var cmd = new SqlCommand(query, conn);
            cmd.CommandType = cmdType;
            cmd.Parameters.AddRange(parameters);

            int n = cmd.ExecuteNonQuery();
            return n > 0;
        }
    }
}
