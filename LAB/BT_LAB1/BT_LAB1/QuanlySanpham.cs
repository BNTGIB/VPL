using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;

namespace BT_LAB1
{
    internal static class QuanlySanpham
    {
        public static DataTable GetAll()
        {
            string cmdString = "sp_GetAll";
            return SqlHelper.Query_Select(cmdString, CommandType.StoredProcedure);
        }
        public static DataTable SelectItem(string text)
        {
            string queryCommand = "sp_Find";

            DataTable dt = SqlHelper.Query_Select(queryCommand, CommandType.StoredProcedure, 
                                      new SqlParameter { ParameterName = "@text", Value = text.Trim() });
            return dt;
        }
        public static bool AddItem(SanPham sanpham)
        {
            string queryCommand = "sp_Add";
            int n = SqlHelper.Query_NonQuery(queryCommand, CommandType.StoredProcedure,
                new SqlParameter { ParameterName = "@id", Value = sanpham.MaSP.Trim() },
                new SqlParameter { ParameterName = "@ten", Value = sanpham.TenSP.Trim() },
                new SqlParameter { ParameterName = "@dongia", Value = Convert.ToDecimal(sanpham.DonGia.Trim()) },
                new SqlParameter { ParameterName = "@sl", Value = Convert.ToInt64(sanpham.SL) },
                new SqlParameter { ParameterName = "@dvt", Value = sanpham.DVT }
                );
            return n > 0;
        }
        public static bool DeleteItem(string Id)
        {
            string queryCommand = "sp_Delete";
            int n = SqlHelper.Query_NonQuery(queryCommand, CommandType.StoredProcedure,
                new SqlParameter { ParameterName = "@Id", Value = Id.Trim() });

            return n > 0;
        }
        public static bool UpdateItem(SanPham sanpham)
        {
            string queryCommand = "sp_Update";
            int n = SqlHelper.Query_NonQuery(queryCommand, CommandType.StoredProcedure,
                new SqlParameter { ParameterName = "@id", Value = sanpham.MaSP.Trim() },
                new SqlParameter { ParameterName = "@ten", Value = sanpham.TenSP.Trim() },
                new SqlParameter { ParameterName = "@dongia", Value = Convert.ToDecimal(sanpham.DonGia.Trim()) },
                new SqlParameter { ParameterName = "@sl", Value = Convert.ToInt64(sanpham.SL) },
                new SqlParameter { ParameterName = "@dvt", Value = sanpham.DVT }
                );
            return n > 0;
        }
        public static string NewID()
        {
            string query = "sp_MaxID";

            DataTable dt = SqlHelper.Query_Select(query,CommandType.StoredProcedure);
            int maxNumber = 0;

            if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
            {
                maxNumber = Convert.ToInt32(dt.Rows[0][0]);
            }
            int nextNumber = maxNumber + 1;

            return $"SP{nextNumber:D3}";
        }
    }
}
