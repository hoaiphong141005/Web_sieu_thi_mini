using QuanLySieuThiMiniWeb;
using System;
using System.Linq;
using System.Web.Mvc;
using QuanLySieuThiMiniWeb.Models;

namespace TenProjectCuaBan.Controllers
{
    [PhanQuyen(Quyen = "Admin")] // Chỉ chủ tiệm mới được coi sổ sách
    public class LichSuController : Controller
    {
        QL_SieuThiMiniEntities db = new QL_SieuThiMiniEntities();

        // 1. LỊCH SỬ BÁN HÀNG (Xem hóa đơn)
        public ActionResult BanHang()
        {
            // Lấy tất cả hóa đơn, sắp xếp mới nhất lên đầu
            var listHD = db.HoaDon.OrderByDescending(x => x.NgayLap).ToList();
            return View(listHD);
        }

        // Xem chi tiết 1 hóa đơn bán hàng (Bán những món gì)
        public ActionResult ChiTietBanHang(int id)
        {
            var hd = db.HoaDon.Find(id);
            return View(hd);
        }

        // 2. LỊCH SỬ NHẬP KHO (Xem phiếu nhập)
        public ActionResult NhapKho()
        {
            var listPN = db.PhieuNhap.OrderByDescending(x => x.NgayNhap).ToList();
            return View(listPN);
        }

        // Xem chi tiết 1 phiếu nhập (Nhập món gì)
        public ActionResult ChiTietNhapKho(int id)
        {
            var pn = db.PhieuNhap.Find(id);
            return View(pn);
        }
    }
}