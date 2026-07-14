using QuanLySieuThiMiniWeb;
using QuanLySieuThiMiniWeb.Models; // <--- Nhớ đổi tên Project nha
using System;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace QuanLySieuThiMiniWeb.Controllers
{
    // Bắt buộc đăng nhập mới được xem trang chủ
    [PhanQuyen]
    public class HomeController : Controller
    {
        QL_SieuThiMiniEntities db = new QL_SieuThiMiniEntities();

        public ActionResult Index()
        {
            DateTime homNay = DateTime.Today;

            // 1. Doanh thu (Code chuẩn)
            var doanhThu = db.HoaDon.Where(h => h.NgayLap >= homNay).Sum(h => (long?)h.TongTien) ?? 0;

            // 2. Số đơn hàng
            var soDonHang = db.HoaDon.Count(h => h.NgayLap >= homNay);

            // 3. Tổng SP
            var tongSanPham = db.SanPham.Count(s=>s.DaXoa == false || s.DaXoa == null);

            // 4. Sắp hết hàng
            var listSapHet = db.SanPham
                   .Where(s => s.SoLuongTon < 10 && (s.DaXoa == false || s.DaXoa == null)) // Bắt trọn cả False lẫn Null
                   .OrderBy(s => s.SoLuongTon)
                   .ToList();

            ViewBag.ListSapHet = listSapHet;
            ViewBag.SapHetHang = listSapHet.Count;

            // 5. Giao dịch gần nhất
            var giaoDichGanNhat = db.HoaDon.OrderByDescending(h => h.NgayLap).Take(5).ToList();

            ViewBag.DoanhThu = doanhThu;
            ViewBag.SoDonHang = soDonHang;
            ViewBag.TongSanPham = tongSanPham;

            return View(giaoDichGanNhat);
        }

        [HttpPost]
        public ActionResult BackupDatabase()
        {
            try
            {
                // --- CẤU HÌNH ĐƯỜNG DẪN LINH HOẠT ---
                
                string backupDir = Server.MapPath("~/App_Data/Backups");

                // Tự tạo thư mục nếu chưa có
                if (!Directory.Exists(backupDir))
                {
                    Directory.CreateDirectory(backupDir);
                }
                var result = db.Database.SqlQuery<string>(
            "EXEC sp_BackupCSDL @p0", backupDir
        ).FirstOrDefault();

                TempData["Message"] = "Backup thành công! File lưu tại: " + result;
            }
            catch (Exception ex)
            {
                
                TempData["Error"] = "Lỗi backup: " + ex.Message;
            }

            return RedirectToAction("Index", "Home");
        }


    }
}
    