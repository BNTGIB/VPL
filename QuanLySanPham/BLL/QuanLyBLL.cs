using DAL;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BLL
{
    public static class QuanLyBLL
    {
        public static DataTable GetALl(out string err)
        {
            err = "";
            try
            {
                return QuanLyDAL.GetAll();
            }
            catch (Exception ex)
            {
                err = "Lỗi: " + ex.Message;
                return new DataTable();
            }
        }
        public static DataTable FindItem(string text,out string err)
        {
            err = "";
            try
            {
                return QuanLyDAL.Find(text.Trim());
            }
            catch (Exception ex)
            {
                err = "Lỗi: " + ex.Message;
                return new DataTable();
            }
        }
        public static bool AddItem(string ID, string Name, string price, string sl, string dvt,out string err)
        {
            err = "";
            try
            {
                int count_null = 0;
                if (string.IsNullOrWhiteSpace(Name)) count_null++;
                if (string.IsNullOrWhiteSpace(price)) count_null++;
                if (string.IsNullOrWhiteSpace(sl)) count_null++;
                if (count_null >= 3)
                {
                    return false;
                }
                if (count_null > 0)
                {
                    err = "Vui nhập đầy đủ thông tin!";
                    return false;
                }

                if (decimal.TryParse(price, out Decimal dongia) && int.TryParse(sl, out int soluong))
                {
                    bool ok = QuanLyDAL.AddItem(new DTO.SanPham
                    {
                        MaSP = ID.Trim(),
                        TenSP = Name.Trim(),
                        DonGia = dongia,
                        SL = soluong,
                        DVT = dvt.Trim()
                    });
                    err = ok ? "Thêm sản phẩm thành công!" : "Thêm sản phẩm Không thành công!";
                    return ok;
                }
                else
                {
                    err = "Vui lòng nhập đúng định dạng của [Đơn Giá] và [Số Lượng]";
                    return false;
                }
            }
            catch (Exception ex)
            {
                err = "Lỗi: " + ex.Message;
                return false;
            }
        }
        public static bool UpdateItem(string ID, string Name, string price, string sl, string dvt, out string err)
        {
            err = "";
            try
            {
                int count_null = 0;
                if (string.IsNullOrWhiteSpace(Name)) count_null++;
                if (string.IsNullOrWhiteSpace(price)) count_null++;
                if (string.IsNullOrWhiteSpace(sl)) count_null++;
                if (count_null >= 3)
                {
                    return true;
                }
                if (count_null > 0)
                {
                    err = "Vui nhập đầy đủ thông tin!";
                    return false;
                }

                if (decimal.TryParse(price, out Decimal dongia) && int.TryParse(sl, out int soluong))
                {
                    bool ok = QuanLyDAL.UpdateItem(new DTO.SanPham
                    {
                        MaSP = ID.Trim(),
                        TenSP = Name.Trim(),
                        DonGia = dongia,
                        SL = soluong,
                        DVT = dvt.Trim()
                    });
                    err = ok ? "Cập nhật sản phẩm thành công!" : "Cập nhật sản phẩm Không thành công!";
                    return ok;
                }
                else
                {
                    err = "Vui lòng nhập đúng định dạng của [Đơn Giá] và [Số Lượng]";
                    return false;
                }
            }
            catch (Exception ex)
            {
                err = "Lỗi: " + ex.Message;
                return false;
            }
        }
        public static bool DeleteItem(string ID, out string err)
        {
            err = "";
            try
            {
                bool ok = QuanLyDAL.DeleteItem(ID.Trim());
                err = ok ? "Xoá sản phẩm thành công!" : "Xoá sản phẩm Không thành công!";
                return ok;
            }
            catch (Exception ex)
            {
                err = "Lỗi: " + ex.Message;
                return false;
            }
        }
        public static string NewID()
        {
            int nextNumber = QuanLyDAL.NewestID() + 1;
            return $"SP{nextNumber:D3}";
        }
    }
}
