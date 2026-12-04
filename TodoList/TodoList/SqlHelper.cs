using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace TodoList
{
    internal static class SqlHelper
    {
        const string Server = @".\SQLEXPRESS";
        public static string ConnectionString =
         $"Server={Server};Database=ToDoList;Trusted_Connection=True;TrustServerCertificate=True";

        public static string MasterConnectionString =
         $"Server={Server};Database=master;Trusted_Connection=True;TrustServerCertificate=True";

        public static void EnsuredData()
        {
            using (var master = new SqlConnection(MasterConnectionString))
            {
                master.Open();
                using var check = new SqlCommand("SELECT DB_ID('ToDoList')", master);
                if (check.ExecuteScalar() is not DBNull) return;

                using var createDbcmd = new SqlCommand("CREATE DATABASE ToDoList", master);
                createDbcmd.ExecuteNonQuery();
            }

            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            string seed = """
                CREATE TABLE TodoList
                (
                    ID      INT IDENTITY  PRIMARY KEY,
                    Tittle  nvarchar(100)    Not null,
                    Description nvarchar(300) Not null,
                    Check   INT             Not null default 0
                );
                """;
            using var seedCmd = new SqlCommand(seed, conn);
            seedCmd.ExecuteNonQuery();
        }
        public static List<ToDo> GettAll()
        {
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            using var seedCmd = new SqlCommand("""
                SELECT ID, Tittle, Descrip, Checked
                FROM    TodoList
                """
                , conn);

            var list = new List<ToDo>();
            using var reader = seedCmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ToDo
                {
                    ID = reader.GetInt32(0),
                    tittle = reader.GetString(1),
                    description = reader.GetString(2),
                    check = reader.GetInt32(3) > 0
                });
            }
            return list;
        }

        public static int ExcuteNonQuery(string strincmd, params SqlParameter[] parameters)
        {
            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new SqlCommand(strincmd, conn);
            cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteNonQuery();
        }

    }
}
