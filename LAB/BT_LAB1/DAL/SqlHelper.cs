using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection.Metadata;
using System.Text;

namespace DAL
{
    internal class SqlHelper
    {
        private static string connectionString = @"Data Source=DESKTOP-BM7LET6\SQLEXPRESS;Initial Catalog=QLSANPHAM;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
        private static SqlConnection conn { get; set; }

        public static void Sql_Connect()
        {
            if (conn == null)
                conn = new SqlConnection(connectionString);
            
            if (conn.State != ConnectionState.Open)
                conn.Open();
        }
        public static void Sql_Disconnect()
        {
            if (conn != null && conn.State == ConnectionState.Open)
                conn.Close();
        }

        public static DataTable Sql_SelectQuery(CommandType cmdType, string query, params SqlParameter[] parameters)
        {
            Sql_Connect();

            DataTable dt = new DataTable();
            using var cmd = new SqlCommand(query, conn);
            cmd.CommandType = cmdType;
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }

        public static int Sql_NonQuery(CommandType cmdType, string query, params SqlParameter[] parameters)
        {
            Sql_Connect();
            using var cmd = new SqlCommand(query, conn);
            cmd.CommandType = cmdType;
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteNonQuery();
        }

    }
}
