using System;
using System.Linq;
using System.Web.Mvc;
using QuanLySieuThiMiniWeb.Models; // Nhớ đổi namespace cho đúng của ní

namespace QuanLySieuThiMiniWeb.Controllers
{
    public class NhaCungCapController : Controller
    {
        // Khai báo kết nối CSDL
        QL_SieuThiMiniEntities db = new QL_SieuThiMiniEntities();

        // 1. TRANG DANH SÁCH (INDEX)
        public ActionResult Index()
        {
            // Lấy hết danh sách NCC lên
            var listNCC = db.NhaCungCap.ToList();
            return View(listNCC);
        }

        // 2. TRANG THÊM MỚI (CREATE) - Hiện cái Form
        public ActionResult Create()
        {
            return View();
        }

        // 3. XỬ LÝ LƯU DỮ LIỆU (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(NhaCungCap ncc)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra tên trùng (Optional: Làm kỹ thì thêm cái này)
                var check = db.NhaCungCap.FirstOrDefault(x => x.TenNCC == ncc.TenNCC);
                if (check == null)
                {
                    db.NhaCungCap.Add(ncc);
                    db.SaveChanges(); // Lưu xuống SQL
                    TempData["Message"] = "Thêm nhà cung cấp thành công!";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Tên nhà cung cấp này đã tồn tại!";
                }
            }
            return View(ncc);
        }

        // 4. XÓA NHÀ CUNG CẤP (Xóa mềm hoặc cứng tùy ní, đây làm xóa cứng cho lẹ)
        public ActionResult Delete(int id)
        {
            var ncc = db.NhaCungCap.Find(id);
            try
            {
                db.NhaCungCap.Remove(ncc);
                db.SaveChanges();
            }
            catch
            {
                TempData["Error"] = "Không thể xóa NCC này vì đã có hàng hóa liên quan!";
            }
            return RedirectToAction("Index");
        }
    }
}