# Website quản lý siêu thị mini

Ứng dụng web hỗ trợ siêu thị mini bán hàng tại quầy, nhập kho và theo dõi doanh thu.

Đồ án môn Hệ quản trị cơ sở dữ liệu, thực hiện cá nhân bởi **Nguyễn Hoài Phong** (HUIT).



## Công nghệ

- **Backend:** C#, ASP.NET MVC 5 (.NET Framework 4.7.2), Entity Framework 5 (Database First)
- **Giao diện:** Razor, Bootstrap 5, jQuery
- **Cơ sở dữ liệu:** SQL Server (stored procedure, function, trigger)

## Chức năng

- **Bán hàng:** tìm sản phẩm, thêm vào giỏ, kiểm tra tồn kho, thanh toán và in hóa đơn
- **Nhập kho:** lập phiếu nhập từ nhà cung cấp
- **Quản lý:** sản phẩm, nhà cung cấp, nhân viên
- **Báo cáo:** doanh thu theo khoảng ngày; trang tổng quan hiện doanh thu trong ngày và hàng sắp hết
- **Lịch sử:** tra cứu hóa đơn bán và phiếu nhập
- **Sao lưu** cơ sở dữ liệu ngay trên web

## Điểm kỹ thuật

Phần lớn nghiệp vụ dữ liệu được xử lý trong SQL Server:

| Thành phần | Ví dụ |
|---|---|
| Trigger | Tự cộng tồn kho khi nhập, trừ tồn kho khi bán, tính lại tổng tiền hóa đơn |
| Stored procedure | Thêm món vào hóa đơn, tìm kiếm sản phẩm, báo cáo doanh thu, sao lưu CSDL |
| Function | Lấy giá bán, kiểm tra đủ tồn kho |

Phân quyền Admin / Nhân viên được viết bằng một Action Filter riêng (`Models/PhanQuyen.cs`).

## Cài đặt

Yêu cầu: Visual Studio 2022 (workload *ASP.NET and web development*) và SQL Server.

1. Tải mã nguồn:

   ```bash
   git clone https://github.com/hoaiphong141005/Web_sieu_thi_mini.git
   ```

2. Mở `DoAn.sql` bằng SQL Server Management Studio và chạy để tạo cơ sở dữ liệu `QL_SieuThiMini` kèm dữ liệu mẫu.

3. Mở `QuanLySieuThiMiniWeb.sln`. Trong `QuanLySieuThiMiniWeb/Web.config`, sửa `data source=...` thành tên SQL Server của bạn, ví dụ `.\SQLEXPRESS`.

4. Nhấn **Ctrl + F5** để chạy, rồi đăng nhập ở `/Account/DangNhap`.

### Tài khoản mẫu (chỉ dùng khi chạy trên máy cá nhân)

| Vai trò | Tên đăng nhập | Mật khẩu |
|---|---|---|
| Admin | `admin` | `123` |
| Nhân viên | `nhanvien` | `123` |

## Cấu trúc thư mục

```
├── QuanLySieuThiMiniWeb.sln
├── DoAn.sql                    # Bảng, stored procedure, function, trigger, dữ liệu mẫu
└── QuanLySieuThiMiniWeb/
    ├── Controllers/
    ├── Models/                 # Giỏ hàng, phiếu nhập, phân quyền
    ├── Views/
    └── QLSieuThiModel.edmx     # Mô hình Entity Framework
```

## Giới hạn hiện tại

- Mật khẩu trong CSDL chưa được băm
- Để sao lưu được, tài khoản chạy SQL Server cần quyền ghi vào thư mục `App_Data/Backups`
