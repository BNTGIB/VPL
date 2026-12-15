using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Microsoft.Data.SqlClient;

namespace BT_LAB1
{
    public static class SqlHelper
    {
        private static string connectionString = @"Data Source=DESKTOP-BM7LET6\SQLEXPRESS;Initial Catalog=QLSANPHAM;Integrated Security=True;Trust Server Certificate=True";
        private static string MasterConnectionString = @"Data Source=DESKTOP-BM7LET6\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;Trust Server Certificate=True";
        private static SqlConnection? conn {  get; set; }

        public static void Sql_Connect()
        {
            try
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
            catch (Exception ex)
            {
                throw;
            }
        }

        public static void Sql_Disconnect()
        {
            if (conn != null && conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }

        public static void Sql_EnsureData()
        {
            using (var master = new SqlConnection(MasterConnectionString))
            {
                master.Open();

                using var check = new SqlCommand("SELECT DB_ID('QLSANPHAM')", master);

                if (check.ExecuteScalar() is not DBNull)
                    return;

                using var createDbCmd = new SqlCommand("CREATE DATABASE QLSANPHAM;", master);
                createDbCmd.ExecuteNonQuery();
            }

            using var dbConn = new SqlConnection(connectionString);
            dbConn.Open();

            string createTableAndSeed = """
        CREATE TABLE dbo.SANPHAM
        (
            MaSP     VARCHAR(50)    NOT NULL PRIMARY KEY,
            TenSP    NVARCHAR(100)  NOT NULL,
            DonGia   DECIMAL(18, 2) NOT NULL DEFAULT 0,
            SL       INT            NOT NULL DEFAULT 0,
            DVT      NVARCHAR(50)   NOT NULL
        );

        INSERT INTO dbo.SANPHAM (MaSP, TenSP, DonGia, SL, DVT)
        VALUES
            ('SP001', N'Bút bi xanh',     5000,  100, N'Cái'),
            ('SP002', N'Nước suối 500ml', 6000,  48,  N'Chai'),
            ('SP003', N'Giấy A4 DoubleA', 75000, 20,  N'Ram');
        """;

            using var seedCmd = new SqlCommand(createTableAndSeed, dbConn);
            seedCmd.ExecuteNonQuery();
        }

        public static DataTable Query_Select(string query, CommandType type = CommandType.Text, params SqlParameter[] parameters)
        {
            DataTable res = new DataTable();

            Sql_Connect();

            using var cmd = new SqlCommand(query, conn);
            cmd.CommandType = type;

            if(parameters != null && parameters.Length>0)
                cmd.Parameters.AddRange(parameters);

            using var reader = cmd.ExecuteReader();
            res.Load(reader);

            return res;
        }

        public static int Query_NonQuery(string query, CommandType type = CommandType.Text, params SqlParameter[] parameters)
        {
            Sql_Connect();

            using var cmd = new SqlCommand(query, conn);
            cmd.CommandType = type;
            cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteNonQuery();
        }
    }
}
