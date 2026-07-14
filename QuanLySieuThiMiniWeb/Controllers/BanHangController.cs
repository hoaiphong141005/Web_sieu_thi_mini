using QuanLySieuThiMiniWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Transactions;
namespace QuanLySieuThiMiniWeb.Controllers
{
    public class BanHangController : Controller
    {
        // GET: BanHang
        QL_SieuThiMiniEntities db = new QL_SieuThiMiniEntities();
        public ActionResult Index(string tuKhoa)
        {
            if (Session["MaNV"] == null)
            {
                return RedirectToAction("DangNhap", "Account");
            }
            var ketquaSQL = db.sp_TimKiemSanPham(tuKhoa).ToList();
            List<SanPham> listSP = new List<SanPham>();

            foreach (var item in ketquaSQL)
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

            var gioHang = Session["GioHang"] as List<ChiTietGioHang>;
            if (gioHang == null)
            {
                gioHang = new List<ChiTietGioHang>();
                Session["GioHang"] = gioHang;
            }
            ViewBag.ListSanPham = listSP;
            ViewBag.GioHang = gioHang;

            // Tính tổng tiền để hiển thị
            ViewBag.ListSanPham = listSP; // List đã lọc
            ViewBag.GioHang = gioHang;
            ViewBag.TongTien = gioHang.Sum(s => s.ThanhTien);
            ViewBag.TuKhoa = tuKhoa;

            return View();
        }




        public ActionResult ThemVaoGio(int maSP, int soluongmua)
        {
            var gioHang = Session["GioHang"] as List<ChiTietGioHang>;
            if (gioHang == null)
            {
                gioHang = new List<ChiTietGioHang>();
                Session["GioHang"] = gioHang;
            }

            // 1. Lấy thông tin sản phẩm thực tế từ Database để check kho
            var spDB = db.SanPham.Find(maSP);
            if (spDB == null) return HttpNotFound();

            // 2. Tìm xem món này đã có trong giỏ chưa
            var spTrongGio = gioHang.FirstOrDefault(s => s.MaSP == maSP);

            // 3. Tính tổng số lượng khách muốn mua (Hiện tại trong giỏ + 1 cái định mua thêm)
            int soLuongHienTaiTrongGio = (spTrongGio != null) ? spTrongGio.SoLuong : 0;
            int soLuongMuonMua = soLuongHienTaiTrongGio + 1;

            // 4. SO SÁNH VỚI KHO: Nếu muốn mua nhiều hơn kho -> CHẶN LUÔN
            if (soLuongMuonMua > spDB.SoLuongTon)
            {
                TempData["ErrorMessage"] = "Kho chỉ còn " + spDB.SoLuongTon + " món. Không thể bán thêm!";
                return RedirectToAction("Index");
            }

            // --- NẾU ĐỦ HÀNG THÌ MỚI CHO CHẠY TIẾP ---

            if (spTrongGio != null)
            {
                spTrongGio.SoLuong = soLuongMuonMua;
            }
            else
            {
                gioHang.Add(new ChiTietGioHang
                {
                    MaSP = spDB.MaSP,
                    TenSP = spDB.TenSP,
                    DonGia = spDB.GiaBan,
                    SoLuong = soluongmua
                });
            }

            return RedirectToAction("Index");
        }

        // 3. XÓA KHỎI GIỎ 
        public ActionResult XoaKhoiGio(int maSP)
        {
            var gioHang = Session["GioHang"] as List<ChiTietGioHang>;
            if (gioHang != null)
            {
                var spCanXoa = gioHang.FirstOrDefault(s => s.MaSP == maSP);
                if (spCanXoa != null)
                {
                    gioHang.Remove(spCanXoa);
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult ThanhToan()
        {
            // 1. Kiểm tra giỏ hàng
            var gioHang = Session["GioHang"] as List<ChiTietGioHang>;
            if (gioHang == null || gioHang.Count == 0)
            {
                TempData["ErrorMessage"] = "Giỏ hàng trống!";
                return RedirectToAction("Index");
            }

            // 2. Lấy Mã NV (Nếu mất session thì lấy đỡ ông số 1)
            int maNV = 1;
            if (Session["MaNV"] != null) maNV = (int)Session["MaNV"];

            // =======================================================
            // BƯỚC 1: TẠO HÓA ĐƠN (Dùng C# thuần cho nó chắc ăn, lấy được ID ngay)
            // =======================================================
            HoaDon hd = new HoaDon();
            hd.NgayLap = DateTime.Now;
            hd.MaNV = maNV;
            hd.TongTien = 0; // Tạm để 0, Trigger tự tính lại sau

            db.HoaDon.Add(hd);
            db.SaveChanges(); 

            int maHD = hd.MaHD; // Lấy ID xịn vừa tạo

            foreach (var item in gioHang)
            {
                // Gọi Proc thêm từng món
                db.sp_ThemSPVaoHoaDon(maHD, item.MaSP, item.SoLuong);
            }

            // Lưu lại lần cuối để chốt sổ
            db.SaveChanges();

            Session["GioHang"] = null;
            return RedirectToAction("InHoaDon", new { id = maHD });
        }

        public ActionResult InHoaDon(int id)
        {
            // Tìm hóa đơn theo ID vừa tạo
            var hd = db.HoaDon.Find(id);

            if (hd == null)
            {
                return HttpNotFound();
            }

            return View(hd);
        }

    }
}
