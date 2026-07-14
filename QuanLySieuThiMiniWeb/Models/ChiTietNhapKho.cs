using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLySieuThiMiniWeb.Models
{
    public class ChiTietNhapKho
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public int DonGiaNhap { get; set; } // Giá nhập (khác giá bán nha)
        public int SoLuong { get; set; }
        public int ThanhTien { get { return SoLuong * DonGiaNhap; } }
    }
}