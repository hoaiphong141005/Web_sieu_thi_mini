using QuanLySieuThiMiniWeb;
using System;
using System.Linq;
using System.Web.Mvc;
using QuanLySieuThiMiniWeb.Models; 

namespace QuanLySieuThiMiniWeb.Controllers
{
    public class AccountController : Controller
    {
        QL_SieuThiMiniEntities db = new QL_SieuThiMiniEntities();

        // ================= ĐĂNG KÝ =================
        //public ActionResult DangKy()
        //{
        //    return View();
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult DangKy(NhanVien nv)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        // Kiểm tra tên đăng nhập đã tồn tại chưa
        //        var check = db.NhanVien.FirstOrDefault(s => s.TenDangNhap == nv.TenDangNhap);
        //        if (check == null)
        //        {
        //            // Mặc định quyền là Nhân viên bình thường
        //            nv.Quyen = "NhanVien";
        //            db.NhanVien.Add(nv);
        //            db.SaveChanges();
        //            TempData["SuccessMessage"] = "Đăng ký thành công! Mời đăng nhập.";
        //            return RedirectToAction("DangNhap");
        //        }
        //        else
        //        {
        //            ViewBag.Error = "Tên đăng nhập này đã có người dùng!";
        //            return View();
        //        }
        //    }
        //    return View();
        //}

        // ================= ĐĂNG NHẬP =================
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangNhap(string TenDangNhap, string MatKhau)
        {
            if (ModelState.IsValid)
            {
                // Tìm nhân viên trong DB
                var data = db.NhanVien.FirstOrDefault(s => s.TenDangNhap.Equals(TenDangNhap) && s.MatKhau.Equals(MatKhau));

                if (data != null)
                {
                    // Lưu thông tin vào Session (Chiếc vé thông hành)
                    Session["User"] = data;
                    Session["HoTen"] = data.HoTen;
                    Session["MaNV"] = data.MaNV; // QUAN TRỌNG: Để dùng cho bán hàng/nhập kho

                    TempData["SuccessMessage"] = "Chào mừng " + data.HoTen + " quay trở lại!";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
                    return View();
                }
            }
            return View();
        }

        // ================= ĐĂNG XUẤT =================
        public ActionResult DangXuat()
        {
            Session.Clear(); // Xóa sạch Session
            return RedirectToAction("DangNhap");
        }

        public ActionResult HoSoCaNhan()
        {
            // Kiểm tra đăng nhập
            if (Session["User"] == null)
            {
                return RedirectToAction("DangNhap");
            }

            // Lấy ID từ Session
            int maNV = (int)Session["MaNV"];

            // Tìm thông tin nhân viên trong DB để hiển thị mới nhất
            var nv = db.NhanVien.Find(maNV);

            return View(nv);
        }

        // ================= ĐỔI MẬT KHẨU =================
        public ActionResult DoiMatKhau()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            int maNV = (int)Session["MaNV"];
            var nv = db.NhanVien.Find(maNV);

            // 1. Kiểm tra mật khẩu cũ
            if (nv.MatKhau != matKhauCu)
            {
                ViewBag.Error = "Mật khẩu cũ không đúng!";
                return View();
            }

            // 2. Kiểm tra xác nhận mật khẩu
            if (matKhauMoi != xacNhanMatKhau)
            {
                ViewBag.Error = "Xác nhận mật khẩu không khớp!";
                return View();
            }

            // 3. Lưu mật khẩu mới
            nv.MatKhau = matKhauMoi;
            db.SaveChanges();

            TempData["SuccessMessage"] = "Đổi mật khẩu thành công! Vui lòng đăng nhập lại.";
            Session.Clear(); // Đổi xong bắt đăng nhập lại cho bảo mật
            return RedirectToAction("DangNhap");
        }
    }
}