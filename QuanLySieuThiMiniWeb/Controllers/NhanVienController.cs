using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLySieuThiMiniWeb.Controllers
{
    [PhanQuyen(Quyen = "Admin")] // Chỉ Admin mới được truy cập vào Controller này
    public class NhanVienController : Controller
    {
        QL_SieuThiMiniEntities db = new QL_SieuThiMiniEntities();
        // GET: NhanVien
        public ActionResult Index()
        {
            var listNV = db.NhanVien.OrderBy(nv => nv.HoTen).ToList();
            return View(listNV);
        }

        public ActionResult Them()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Them(NhanVien nv)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra tên đăng nhập đã tồn tại chưa
                var check = db.NhanVien.FirstOrDefault(s => s.TenDangNhap == nv.TenDangNhap);
                if (check == null)
                {
                    db.NhanVien.Add(nv);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Đã cấp tài khoản thành công cho: " + nv.HoTen;
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Tên đăng nhập này đã có người dùng!";
                }
            }
            return View(nv);
        }

        public ActionResult Xoa(int id)
        {
            var nv = db.NhanVien.Find(id);
            // Không cho phép tự xóa chính mình (Admin đang đăng nhập)
            int currentID = (int)Session["MaNV"];
            if (nv.MaNV == currentID)
            {
                TempData["ErrorMessage"] = "Không thể tự xóa tài khoản của chính mình!";
                return RedirectToAction("Index");
            }

            db.NhanVien.Remove(nv);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Đã xóa nhân viên!";
            return RedirectToAction("Index");
        }
    }


}