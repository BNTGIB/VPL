using DAL;
using DTO;
using System.Data;
using System.Xml.Linq;

namespace BLL
{
    public static class SanPhamBLL
    {
        public static string[] ErrorMessage =
        {
            "Mã sản phẩm đã tồn tại!",
            "Vui lòng nhập đúng định dạng số của Đơn giá",
            "Vui lòng nhập đúng định dạng số của Số lượng"
        };

        public static string NewID()
        {
            int nextNumber = SanPhamrDAL.NewestId() + 1;
            return $"SP{nextNumber:D3}";
        }
        
        public static DataTable GetAll(out string err)
        {
            err = "";
            try
            {
                return SanPhamrDAL.GetAll();
            }
            catch (Exception e)
            {
                err ="Lỗi: " + e.Message;
                return new DataTable();
            }
        }

        public static DataTable FindItem(string text, out string err)
        {
            err = "";
            try
            {
                return SanPhamrDAL.FindItem(text.Trim());
            }
            catch (Exception e)
            {
                err = "Lỗi: " + e.Message;
                return new DataTable();
            }
        }

        public static bool AddItem(string ID, string Name, string Price, string sl, string dvt, out string err)
        {
            try
            {
                int count_null = 0;
                if (string.IsNullOrWhiteSpace(Name)) count_null++;
                if (string.IsNullOrWhiteSpace(Price)) count_null++;
                if (string.IsNullOrWhiteSpace(sl)) count_null++;

                if (count_null >= 3)
                {
                    err = "";
                    return false;
                }
                else if(count_null > 0)
                {
                    err = "Vui lòng nhập đầy đủ thông tin!";
                    return false;
                }
                if (Check(ID, Price, sl) < 3)
                {
                    err = ErrorMessage[Check(ID, Price, sl)];
                    return false;
                }
                else
                {
                    SanPham sp = new()
                    {
                        MaSP = ID.Trim(),
                        TenSP = Name.Trim(),
                        DonGia = Convert.ToDecimal(Price.Trim()),
                        SL = Convert.ToInt32(sl),
                        DVT = dvt.Trim()
                    };
                    bool success = SanPhamrDAL.AddItem(sp);
                    err = success ? "Thêm sản phẩm thành công!" : "Thêm sản phẩm thành công!";
                    return success;
                }
            }
            catch (Exception e)
            {
                err = "Lỗi: " + e.Message;
                return false;
            }
        }

        public static bool UpdateItem(string ID, string Name, string Price, string sl, string dvt, out string err)
        {
            try
            {
                int count_null = 0;
                if (string.IsNullOrWhiteSpace(Name)) count_null++;
                if (string.IsNullOrWhiteSpace(Price)) count_null++;
                if (string.IsNullOrWhiteSpace(sl)) count_null++;

                if (count_null >= 3)
                {
                    err = "";
                    return false;
                }
                else if (count_null > 0)
                {
                    err = "Vui lòng nhập đầy đủ thông tin!";
                    return false;
                }
                else if (Check(ID, Price, sl) < 3 && Check(ID, Price, sl) > 0)
                {
                    err = ErrorMessage[Check(ID, Price, sl)];
                    return false;
                }
                else
                {
                    SanPham sp = new()
                    {
                        MaSP = ID.Trim(),
                        TenSP = Name.Trim(),
                        DonGia = Convert.ToDecimal(Price.Trim()),
                        SL = Convert.ToInt32(sl),
                        DVT = dvt.Trim()
                    };

                    bool success = SanPhamrDAL.UpdateItem(sp);
                    err = success ? "Sửa sản phẩm thành công!" : "Sửa sản phẩm không thành công!";
                    return success;

                }
            }
            catch (Exception e)
            {
                err = "Lỗi: " + e.Message;
                return false;
            }
        }

        public static bool DeleteItem(string ID, out string err)
        {
            try
            {
                bool success = SanPhamrDAL.DeleteItem(ID.Trim());
                err = success ? "Xoá sản phẩm thành công!" : "Xoá sản phẩm không thành công!";
                return success;
            }
            catch (Exception e)
            {
                err = "Lỗi: " + e.Message;
                return false;
            }
        }

        private static int Check(string ID, string Price, string sl)
        {
            if (FindItem(ID,out string err).Rows.Count > 0) return 0;
            if (!Decimal.TryParse(Price, out decimal num1)) return 1;
            if (!int.TryParse(sl, out int num2)) return 2;
            return 3;
        }
    }
}
