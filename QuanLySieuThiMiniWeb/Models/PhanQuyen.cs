using QuanLySieuThiMiniWeb;
using System;
using System.Web;
using System.Web.Mvc;
using QuanLySieuThiMiniWeb.Models; //

namespace QuanLySieuThiMiniWeb // <--- Giữ namespace này trùng với project
{
    public class PhanQuyen : ActionFilterAttribute
    {
        public string Quyen { get; set; } // Cái này để mình truyền "Admin" hoặc "NhanVien" vào

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // 1. Lấy thông tin User từ Session
            var user = HttpContext.Current.Session["User"] as NhanVien;

            // 2. Nếu chưa đăng nhập -> Đá về trang Login
            if (user == null)
            {
                filterContext.Result = new RedirectResult("/Account/DangNhap");
                return;
            }

            // 3. Nếu có yêu cầu quyền cụ thể (ví dụ: Quyen="Admin") 
            // mà user hiện tại không phải Admin -> Đá về trang Báo lỗi hoặc Trang chủ
            if (!string.IsNullOrEmpty(Quyen) && user.Quyen != Quyen)
            {
                // Cách xử lý: Cho nó về trang Bán hàng (nơi ai cũng vào được) kèm thông báo
                var controller = filterContext.Controller as Controller;
                if (controller != null)
                {
                    controller.TempData["ErrorMessage"] = "Bạn không có quyền truy cập vào trang Quản trị!";
                }

                filterContext.Result = new RedirectResult("/BanHang/Index");
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}