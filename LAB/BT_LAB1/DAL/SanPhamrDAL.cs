using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection.Metadata;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
using DTO;

namespace DAL
{
    public static class SanPhamrDAL
    {
        public static DataTable GetAll()
        {
            DataTable dt = null;
            string query = "sp_GetAll";
            dt = SqlHelper.Sql_SelectQuery(CommandType.StoredProcedure, query);
            return dt;
        }

        public static DataTable FindItem( string text )
        {
            DataTable dt = null;
            string query = "sp_Find";

            dt = SqlHelper.Sql_SelectQuery(CommandType.StoredProcedure,query,
                                           new SqlParameter {ParameterName = "@text", Value = text});
            return dt;
        }
        
        public static bool Exists(string id)
        {
            string query = "sp_ExistsID";
            int n = SqlHelper.Sql_NonQuery(CommandType.StoredProcedure, query,
                                           new SqlParameter { ParameterName = "@id", Value = id });
            return n > 0;
        }

        public static bool AddItem(SanPham sp)
        {

            string query = "sp_Add";
            int n = SqlHelper.Sql_NonQuery(CommandType.StoredProcedure, query,
                                           new SqlParameter { ParameterName = "@id", Value = sp.MaSP },
                                           new SqlParameter { ParameterName = "@ten", Value = sp.TenSP },
                                           new SqlParameter { ParameterName = "@dongia", Value = sp.DonGia },
                                           new SqlParameter { ParameterName = "@sl", Value = sp.SL },
                                           new SqlParameter { ParameterName = "@dvt", Value = sp.DVT });
            return n > 0;
        }

        public static bool DeleteItem(string Id)
        {
            string query = "sp_Delete";
            int n = SqlHelper.Sql_NonQuery(CommandType.StoredProcedure, query,
                new SqlParameter { ParameterName = "@Id", Value = Id });
            return n > 0;
        }

        public static bool UpdateItem(SanPham sanpham)
        {
            string queryCommand = "sp_Update";
            int n = SqlHelper.Sql_NonQuery(CommandType.StoredProcedure, queryCommand,
                new SqlParameter { ParameterName = "@id", Value = sanpham.MaSP},
                new SqlParameter { ParameterName = "@ten", Value = sanpham.TenSP},
                new SqlParameter { ParameterName = "@dongia", Value = sanpham.DonGia },
                new SqlParameter { ParameterName = "@sl", Value = sanpham.SL },
                new SqlParameter { ParameterName = "@dvt", Value = sanpham.DVT }
                );
            return n > 0;
        }

        public static int NewestId()
        {
            string query = "sp_MaxID";

            DataTable dt = SqlHelper.Sql_SelectQuery(CommandType.StoredProcedure, query);

            if (dt.Rows.Count == 0 || dt.Rows[0][0] == DBNull.Value)
                return 0;

            return Convert.ToInt32(dt.Rows[0][0]);
        }
    }
}
