using QuanLySieuThiMiniWeb;
using QuanLySieuThiMiniWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;


namespace QuanLySieuThiMiniWeb.Controllers
{
    [PhanQuyen(Quyen = "Admin")] // Chỉ Admin mới được truy cập vào Controller này
    public class NhapKhoController : Controller
    {
        QL_SieuThiMiniEntities db = new QL_SieuThiMiniEntities();

        public ActionResult Index(int? maNCC)
        {
            if (Session["MaNV"] == null)
            {
                return RedirectToAction("DangNhap", "Account");
            }
            var query = db.SanPham.AsQueryable(); 

            // 2. Nếu có chọn NCC thì lọc, không thì thôi
            if (maNCC != null)
            {
                query = query.Where(x => x.MaNCC == maNCC);
            }
            // Lấy danh sách sản phẩm
            ViewBag.ListSanPham = query.OrderBy(s => s.TenSP).ToList();

            ViewBag.NhaCungCap = new SelectList(db.NhaCungCap.ToList(), "MaNCC", "TenNCC", maNCC);
            ViewBag.MaNCCDaChon = maNCC;
            // Lấy phiếu nhập tạm từ Session
            var phieuNhap = Session["PhieuNhap"] as List<ChiTietNhapKho>;
            if (phieuNhap == null)
            {
                phieuNhap = new List<ChiTietNhapKho>();
                Session["PhieuNhap"] = phieuNhap;
            }
            ViewBag.PhieuNhap = phieuNhap;
            ViewBag.TongTien = phieuNhap.Sum(s => s.ThanhTien);

            return View();
        }

        // Thêm vào phiếu nhập (Có nhập giá nhập mới)
        [HttpPost]
        // 1. Thêm tham số "int maNCC" để nhận từ cái input hidden hồi nãy
        public ActionResult ThemVaoPhieu(int maSP, int soLuongNhap, int giaNhap, int maNCC)
        {
            var phieuNhap = Session["PhieuNhap"] as List<ChiTietNhapKho>;
            if (phieuNhap == null)
            {
                phieuNhap = new List<ChiTietNhapKho>();
                Session["PhieuNhap"] = phieuNhap;
            }

            var spTrongPhieu = phieuNhap.FirstOrDefault(s => s.MaSP == maSP);
            if (spTrongPhieu != null)
            {
                spTrongPhieu.SoLuong += soLuongNhap;
                spTrongPhieu.DonGiaNhap = giaNhap;
            }
            else
            {
                var spDB = db.SanPham.Find(maSP);
                phieuNhap.Add(new ChiTietNhapKho
                {
                    MaSP = spDB.MaSP,
                    TenSP = spDB.TenSP,
                    DonGiaNhap = giaNhap,
                    SoLuong = soLuongNhap
                });
            }

            // 2. QUAN TRỌNG NHẤT: Kèm theo maNCC khi quay về
            // Để trang Index biết là mình đang đứng ở nhà cung cấp nào
            return RedirectToAction("Index", new { maNCC = maNCC });
        }

        // Thêm tham số "int? maNCC"
        public ActionResult XoaKhoiPhieu(int maSP, int? maNCC)
        {
            var phieuNhap = Session["PhieuNhap"] as List<ChiTietNhapKho>;
            var item = phieuNhap.FirstOrDefault(s => s.MaSP == maSP);
            if (item != null) phieuNhap.Remove(item);

            // Quay về và nhớ mang theo maNCC
            return RedirectToAction("Index", new { maNCC = maNCC });
        }

        [HttpPost]
        public ActionResult LuuPhieuNhap(int maNCC)
        {
            var phieuNhap = Session["PhieuNhap"] as List<ChiTietNhapKho>;
            if (phieuNhap == null || phieuNhap.Count == 0) return RedirectToAction("Index");

            // 1. Kiểm tra đăng nhập
            if (Session["MaNV"] == null) return RedirectToAction("DangNhap", "Account");

            // 2. Tạo phiếu nhập
            PhieuNhap pn = new PhieuNhap();
            pn.NgayNhap = DateTime.Now;
            pn.MaNV = (int)Session["MaNV"]; // Lấy mã NV đang đăng nhập
            pn.MaNCC = maNCC; //
            db.PhieuNhap.Add(pn);
            db.SaveChanges();

            // 3. Lưu chi tiết
            foreach (var item in phieuNhap)
            {
                ChiTietPhieuNhap ctpn = new ChiTietPhieuNhap();
                ctpn.MaPN = pn.MaPN;
                ctpn.MaSP = item.MaSP;
                ctpn.SoLuongNhap = item.SoLuong;
                ctpn.GiaNhap = item.DonGiaNhap;
                db.ChiTietPhieuNhap.Add(ctpn);
            }
            db.SaveChanges(); // Trigger sẽ tự động CỘNG tồn kho

            Session["PhieuNhap"] = null;
            TempData["SuccessMessage"] = "Nhập kho thành công!";
            return RedirectToAction("Index");
        }
    }
}