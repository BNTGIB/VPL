using DTO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL
{
    public static class QuanLyDAL
    {
        private static CommandType cmdType = CommandType.StoredProcedure;

        public static DataTable GetAll()
        {
            string query = "sp_GetAll";
            return SqlHelper.Sql_SelectQuery(cmdType, query);
        }
        public static DataTable Find(string text)
        {
            string query = "sp_Find";
            return SqlHelper.Sql_SelectQuery(cmdType, query, new SqlParameter { ParameterName = "@text", Value = text });
        }
        public static bool AddItem(SanPham sp)
        {
            string query = "sp_add";
            return SqlHelper.Sql_NonQuery(cmdType, query,
                new SqlParameter { ParameterName = "@id", Value = sp.MaSP },
                new SqlParameter { ParameterName = "@ten", Value = sp.TenSP },
                new SqlParameter { ParameterName = "@dongia", Value = sp.DonGia },
                new SqlParameter { ParameterName = "@sl", Value = sp.SL },
                new SqlParameter { ParameterName = "@dvt", Value = sp.DVT }
            );
        }
        public static bool UpdateItem(SanPham sp)
        {
            string query = "sp_update";
            return SqlHelper.Sql_NonQuery(cmdType, query,
                new SqlParameter { ParameterName = "@id", Value = sp.MaSP },
                new SqlParameter { ParameterName = "@ten", Value = sp.TenSP },
                new SqlParameter { ParameterName = "@dongia", Value = sp.DonGia },
                new SqlParameter { ParameterName = "@sl", Value = sp.SL },
                new SqlParameter { ParameterName = "@dvt", Value = sp.DVT }
            );
        }
        public static bool DeleteItem(string id)
        {
            string query = "sp_delete";
            return SqlHelper.Sql_NonQuery(cmdType, query, new SqlParameter { ParameterName = "@id", Value = id });
        }
        public static int NewestID()
        {
            DataTable dt = new DataTable();
            string query = "sp_MaxID";
            dt = (SqlHelper.Sql_SelectQuery(cmdType, query));
            if(dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                return  Convert.ToInt32(dt.Rows[0][0].ToString());
            else return 0;
        }
    }
}
