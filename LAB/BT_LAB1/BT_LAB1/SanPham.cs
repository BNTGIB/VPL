using System;
using System.Collections.Generic;
using System.Text;

namespace BT_LAB1
{
    public class SanPham
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string DonGia { get; set; }
        public string DVT { get; set; }
        public int SL { get; set; }

        public string getMasp()
        {
            return MaSP;
        }
    }
}
