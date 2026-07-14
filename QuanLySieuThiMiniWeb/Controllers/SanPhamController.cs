using QuanLySieuThiMiniWeb;
using QuanLySieuThiMiniWeb.Models; // <--- Nhớ đổi tên Project
using System;
using System.Collections.Generic;
using System.Data.Entity; // Cần cái này
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TenProjectCuaBan.Controllers
{
    [PhanQuyen(Quyen = "Admin")] 
    public class SanPhamController : Controller
    {
        QL_SieuThiMiniEntities db = new QL_SieuThiMiniEntities();

        // ==========================================
        // 1. DANH SÁCH (Dùng Proc tìm kiếm)
        // ==========================================
        // GET: SanPham
        // Thêm tham số: tuKhoa, filter (lọc), page (trang số mấy)
        public ActionResult Index(string tuKhoa, string filter, int? page)
        {
            // 1. GỌI PROC TÌM KIẾM (Lấy tất cả trước)
            var ketQuaSQL = db.sp_TimKiemSanPham(tuKhoa).ToList();

            // Chuyển đổi sang list SanPham chuẩn
            List<SanPham> listSP = new List<SanPham>();
            foreach (var item in ketQuaSQL)
            {
                listSP.Add(new SanPham
                {
                    MaSP = item.MaSP,
                    TenSP = item.TenSP,
                    DonViTinh = item.DonViTinh,
                    GiaNhap = item.GiaNhap,
                    GiaBan = item.GiaBan,
                    SoLuongTon = item.SoLuongTon,
                    MaNCC = item.MaNCC,
                    AnhSP = item.AnhSP,
                    DaXoa = item.DaXoa
                });
            }

            listSP = listSP.Where(x => x.DaXoa != true).ToList();

            // 2. XỬ LÝ LỌC "SẮP HẾT HÀNG"
            if (filter == "saphet")
            {
                // Chỉ lấy những món tồn < 10
                listSP = listSP.Where(s => s.SoLuongTon < 10).ToList();
            }

            // 3. XỬ LÝ PHÂN TRANG
            int pageSize = 5; // Số sản phẩm trên 1 trang (muốn hiện 10 thì sửa thành 10)
            int pageNumber = (page ?? 1); // Nếu null thì mặc định là trang 1

            // Tính tổng số trang
            int totalItems = listSP.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Cắt dữ liệu theo trang
            var listPhanTrang = listSP.OrderBy(s => s.MaSP).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            // 4. GỬI DỮ LIỆU SANG VIEW ĐỂ VẼ NÚT
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.Filter = filter;      // Để biết đang lọc hay không
            ViewBag.PageNumber = pageNumber; // Trang hiện tại
            ViewBag.TotalPages = totalPages; // Tổng số trang

            return View(listPhanTrang);
        }

        // ==========================================
        // 2. THÊM MỚI (Dùng Proc sp_ThemSanPham)
        // ==========================================
        public ActionResult Them()
        {
            ViewBag.MaNCC = new SelectList(db.NhaCungCap.ToList(), "MaNCC", "TenNCC");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // Thêm tham số "HttpPostedFileBase uploadhinh" để nhận file
        public ActionResult Them(SanPham sp, HttpPostedFileBase uploadhinh)
        {
            if (ModelState.IsValid)
            {
                // Xử lý lưu ảnh
                if (uploadhinh != null && uploadhinh.ContentLength > 0)
                {
                    // 1. Tạo tên file độc nhất (để ko bị trùng)
                    string _FileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + uploadhinh.FileName;
                    // 2. Đường dẫn lưu file
                    string path = System.IO.Path.Combine(Server.MapPath("~/Content/HinhAnh/"), _FileName);
                    // 3. Lưu file lên Server
                    uploadhinh.SaveAs(path);

                    // 4. Gán tên file vào đối tượng để lưu xuống SQL
                    sp.AnhSP = _FileName;
                }
                else
                {
                    sp.AnhSP = "default.png"; // Nếu ko up hình thì lấy hình mặc định
                }

                // Gọi Proc (Nhớ thêm tham số sp.AnhSP vào cuối)
                db.sp_ThemSanPham(
                    sp.TenSP, sp.DonViTinh, sp.GiaNhap, sp.GiaBan,
                    sp.SoLuongTon, sp.MaNCC,
                    sp.AnhSP // <--- Tham số mới
                );

                TempData["SuccessMessage"] = "Đã thêm thành công: " + sp.TenSP;
                return RedirectToAction("Index");
            }
            ViewBag.MaNCC = new SelectList(db.NhaCungCap.ToList(), "MaNCC", "TenNCC", sp.MaNCC);
            return View(sp);
        }
        // ==========================================
        // 3. CẬP NHẬT (Dùng Proc sp_CapNhatSanPham)
        // ==========================================
        public ActionResult Sua(int id)
        {
            var sp = db.SanPham.Find(id);
            if (sp == null) return HttpNotFound();

            ViewBag.MaNCC = new SelectList(db.NhaCungCap.ToList(), "MaNCC", "TenNCC", sp.MaNCC);
            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Sua(SanPham sp, HttpPostedFileBase uploadhinh)
        {
            if (ModelState.IsValid)
            {
                // Logic: Nếu có chọn ảnh mới thì lưu ảnh mới
                // Nếu không chọn thì giữ nguyên ảnh cũ (Lấy từ Hidden Field bên View)
                if (uploadhinh != null && uploadhinh.ContentLength > 0)
                {
                    string _FileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + uploadhinh.FileName;
                    string path = System.IO.Path.Combine(Server.MapPath("~/Content/HinhAnh/"), _FileName);
                    uploadhinh.SaveAs(path);
                    sp.AnhSP = _FileName; // Cập nhật ảnh mới
                }
                // (Nếu uploadhinh == null thì sp.AnhSP sẽ nhận giá trị từ hidden field bên View)

                db.sp_CapNhatSanPham(
                    sp.MaSP, sp.TenSP, sp.DonViTinh, sp.GiaNhap, sp.GiaBan,
                    sp.SoLuongTon, sp.MaNCC,
                    sp.AnhSP // <--- Tham số mới
                );

                TempData["SuccessMessage"] = "Cập nhật thành công: " + sp.TenSP;
                return RedirectToAction("Index");
            }
            ViewBag.MaNCC = new SelectList(db.NhaCungCap.ToList(), "MaNCC", "TenNCC", sp.MaNCC);
            return View(sp);
        }
        // ==========================================
        // 4. XÓA (Dùng Proc sp_XoaSanPham)
        // ==========================================
        public ActionResult Xoa(int id)
        {
            SanPham sp = db.SanPham.Find(id);

            // Thay vì xóa thật, ta chỉ đánh dấu
            sp.DaXoa = true;

            db.Entry(sp).State = System.Data.EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost, ActionName("Xoa")]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhanXoa(int id)
        {
            // GỌI STORED PROCEDURE
            db.sp_XoaSanPham(id);

            TempData["SuccessMessage"] = "Đã xóa sản phẩm thành công!";
            return RedirectToAction("Index");
        }
    }
}