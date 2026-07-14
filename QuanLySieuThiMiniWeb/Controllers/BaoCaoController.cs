using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QuanLySieuThiMiniWeb.Controllers
{
    [PhanQuyen(Quyen = "Admin")] // Chỉ Admin mới được xem báo cáo
    public class BaoCaoController : Controller
    {
        QL_SieuThiMiniEntities db = new QL_SieuThiMiniEntities();
        // GET: BaoCao
        // GET: BaoCao
        public ActionResult Index(DateTime? tuNgay, DateTime? denNgay)
        {
            // 1. Nếu chưa chọn ngày (mới vào trang), mặc định lấy tháng này
            if (tuNgay == null)
            {
                tuNgay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1); // Ngày 1 đầu tháng
            }
            if (denNgay == null)
            {
                denNgay = DateTime.Now; // Hôm nay
            }

            // 2. Gọi Proc với ngày đã chọn
            var ketQua = db.sp_BaoCaoDoanhThuNgay(tuNgay, denNgay).ToList();

            // 3. Xử lý dữ liệu vẽ biểu đồ (Code cũ)
            List<string> listNgay = new List<string>();
            List<int> listTien = new List<int>();

            foreach (var item in ketQua)
            {
                listNgay.Add(item.Ngay.Value.ToString("dd/MM"));
                listTien.Add((int)item.DoanhThu);
            }

            ViewBag.Labels = listNgay;
            ViewBag.Values = listTien;
            ViewBag.TongDoanhThu = listTien.Sum();

            // 4. Gửi ngược lại ngày đã chọn sang View để hiện lên ô input (Giữ trạng thái)
            // Lưu ý: Input type="date" bắt buộc định dạng "yyyy-MM-dd" mới hiện được
            ViewBag.TuNgay = tuNgay.Value.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = denNgay.Value.ToString("yyyy-MM-dd");

            return View();
        }
    }
}