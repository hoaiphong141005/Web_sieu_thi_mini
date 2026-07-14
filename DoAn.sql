-- =============================================
-- 1. KHỞI TẠO MÔI TRƯỜNG (LÀM SẠCH CŨ, TẠO MỚI)

CREATE DATABASE QL_SieuThiMini
GO

USE QL_SieuThiMini
GO

-- =============================================
-- 2. TẠO CẤU TRÚC BẢNG (TABLES)
-- =============================================

-- 2.1. Nhà cung cấp
CREATE TABLE NhaCungCap (
    MaNCC INT IDENTITY(1,1) PRIMARY KEY,
    TenNCC NVARCHAR(255) NOT NULL,
    DiaChi NVARCHAR(255),
    SoDienThoai VARCHAR(15)
);
GO

-- 2.2. Nhân viên
CREATE TABLE NhanVien (
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(50) NOT NULL, 
    Quyen NVARCHAR(50) NOT NULL -- 'Admin' hoặc 'NhanVien'
);
GO

-- 2.3. Sản phẩm
CREATE TABLE SanPham (
    MaSP INT IDENTITY(1,1) PRIMARY KEY,
    TenSP NVARCHAR(255) NOT NULL,
    DonViTinh NVARCHAR(50),
    GiaNhap INT NOT NULL CHECK (GiaNhap >= 0),
    GiaBan INT NOT NULL CHECK (GiaBan >= 0),
    SoLuongTon INT NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    MaNCC INT,
    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC)
);
GO

-- 2.4. Phiếu nhập (Quản lý nhập kho)
CREATE TABLE PhieuNhap (
    MaPN INT IDENTITY(1,1) PRIMARY KEY,
    NgayNhap DATETIME NOT NULL DEFAULT GETDATE(),
    MaNV INT,
    MaNCC INT,
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC)
);
GO

-- 2.5. Chi tiết phiếu nhập
CREATE TABLE ChiTietPhieuNhap (
    MaPN INT,
    MaSP INT,
    SoLuongNhap INT NOT NULL CHECK (SoLuongNhap > 0),
    GiaNhap INT NOT NULL CHECK (GiaNhap >= 0),
    PRIMARY KEY (MaPN, MaSP),
    FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
GO

-- 2.6. Hóa đơn (Quản lý bán hàng)
CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    MaNV INT,
    TongTien INT DEFAULT 0 CHECK (TongTien >= 0),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO

-- 2.7. Chi tiết hóa đơn
CREATE TABLE ChiTietHoaDon (
    MaHD INT,
    MaSP INT,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia INT NOT NULL CHECK (DonGia >= 0),
    PRIMARY KEY (MaHD, MaSP),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
GO

-- =============================================
-- 3. DỮ LIỆU MẪU (SEED DATA)
-- =============================================
INSERT INTO NhaCungCap (TenNCC, DiaChi, SoDienThoai) VALUES
(N'Công ty Acecook Việt Nam', N'KCN Tân Bình, TPHCM', '02838154064'),
(N'Công ty TNHH Orion Vina', N'Bình Dương', '02743567070');

INSERT INTO NhanVien (HoTen, TenDangNhap, MatKhau, Quyen) VALUES
(N'Nguyễn Văn An', 'admin', '123', 'Admin'),
(N'Trần Thị Bích', 'nhanvien', '123', 'NhanVien');

-- Tạo sản phẩm (Ban đầu kho = 0 hoặc set sẵn để test)
INSERT INTO SanPham (TenSP, DonViTinh, GiaNhap, GiaBan, SoLuongTon, MaNCC) VALUES
(N'Mì Hảo Hảo Tôm Chua Cay', N'Gói', 3000, 4500, 100, 1),
(N'Phở Đệ Nhất', N'Gói', 6000, 8000, 50, 1),
(N'Bánh Chocopie', N'Hộp', 45000, 55000, 30, 2), -- Món dùng để test
(N'Nước ngọt Coca Cola', N'Lon', 7000, 10000, 150, 2),
(N'Nước suối Aquafina', N'Chai', 4000, 7000, 200, 2);
GO

-- =============================================
-- 4. HÀM HỖ TRỢ (FUNCTIONS)
-- =============================================

-- 4.1. Lấy giá bán hiện tại
CREATE FUNCTION fn_LayGiaBan(@MaSP INT)
RETURNS INT
AS
BEGIN
    DECLARE @GiaBan INT;
    SELECT @GiaBan = GiaBan FROM SanPham WHERE MaSP = @MaSP;
    RETURN ISNULL(@GiaBan, 0);
END
GO

-- 4.2. Kiểm tra tồn kho (trả về 1 nếu đủ, 0 nếu thiếu)
CREATE FUNCTION fn_KiemTraTonKho(@MaSP INT, @SoLuongYeuCau INT)
RETURNS BIT
AS
BEGIN
    DECLARE @KQ BIT = 0;
    IF EXISTS (SELECT 1 FROM SanPham WHERE MaSP = @MaSP AND SoLuongTon >= @SoLuongYeuCau)
        SET @KQ = 1;
    RETURN @KQ;
END
GO

-- =============================================
-- 5. NGHIỆP VỤ QUẢN LÝ SẢN PHẨM
-- =============================================
CREATE PROCEDURE sp_ThemSanPham
    @TenSP NVARCHAR(255), @DonViTinh NVARCHAR(50),
    @GiaNhap INT, @GiaBan INT, @SoLuongTon INT, @MaNCC INT
AS
BEGIN
    INSERT INTO SanPham (TenSP, DonViTinh, GiaNhap, GiaBan, SoLuongTon, MaNCC)
    VALUES (@TenSP, @DonViTinh, @GiaNhap, @GiaBan, @SoLuongTon, @MaNCC);
END
GO

CREATE PROCEDURE sp_CapNhatSanPham
    @MaSP INT, @TenSP NVARCHAR(255), @DonViTinh NVARCHAR(50),
    @GiaNhap INT, @GiaBan INT, @SoLuongTon INT, @MaNCC INT
AS
BEGIN
    UPDATE SanPham
    SET TenSP = @TenSP, DonViTinh = @DonViTinh, GiaNhap = @GiaNhap,
        GiaBan = @GiaBan, SoLuongTon = @SoLuongTon, MaNCC = @MaNCC
    WHERE MaSP = @MaSP;
END
GO

CREATE PROCEDURE sp_XoaSanPham @MaSP INT
AS
BEGIN
    DELETE FROM SanPham WHERE MaSP = @MaSP;
END
GO

CREATE PROCEDURE sp_TimKiemSanPham
    @TuKhoa NVARCHAR(255) = NULL
AS
BEGIN
    SELECT * FROM SanPham
    WHERE (@TuKhoa IS NULL OR TenSP LIKE N'%' + @TuKhoa + N'%');
END
GO

-- =============================================
-- 6. NGHIỆP VỤ NHẬP KHO
-- =============================================

-- 6.1. Trigger: Cập nhật kho khi Nhập hàng
-- (Logic: Tồn mới = Tồn cũ + (Mới nhập - Cũ nhập))
CREATE TRIGGER trg_CapNhatTonKho_NhapHang
ON ChiTietPhieuNhap
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE SanPham
    SET SoLuongTon = SoLuongTon + (ISNULL(i.SoLuongNhap, 0) - ISNULL(d.SoLuongNhap, 0))
    FROM SanPham sp
    FULL JOIN inserted i ON sp.MaSP = i.MaSP
    FULL JOIN deleted d ON sp.MaSP = d.MaSP
    WHERE i.MaSP IS NOT NULL OR d.MaSP IS NOT NULL;
END
GO

-- 6.2. Proc: Thêm chi tiết phiếu nhập
CREATE PROCEDURE sp_ThemChiTietPhieuNhap
    @MaPN INT, @MaSP INT, @SoLuongNhap INT, @GiaNhap INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM ChiTietPhieuNhap WHERE MaPN = @MaPN AND MaSP = @MaSP)
    BEGIN
        UPDATE ChiTietPhieuNhap 
        SET SoLuongNhap = SoLuongNhap + @SoLuongNhap 
        WHERE MaPN = @MaPN AND MaSP = @MaSP;
    END
    ELSE
    BEGIN
        INSERT INTO ChiTietPhieuNhap (MaPN, MaSP, SoLuongNhap, GiaNhap)
        VALUES (@MaPN, @MaSP, @SoLuongNhap, @GiaNhap);
    END
END
GO

-- =============================================
-- 7. NGHIỆP VỤ BÁN HÀNG (QUAN TRỌNG NHẤT)
-- =============================================

-- 7.1. Trigger: TRỪ KHO KHI BÁN 
-- Logic: Tồn mới = Tồn cũ - (Số lượng mua Mới - Số lượng mua Cũ)
-- Xử lý đúng cả 3 trường hợp: Thêm vào giỏ, Sửa số lượng, Xóa khỏi giỏ
CREATE TRIGGER trg_GiamTonKho_BanHang
ON ChiTietHoaDon
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE SanPham
    SET SoLuongTon = SoLuongTon - (ISNULL(i.SoLuong, 0) - ISNULL(d.SoLuong, 0))
    FROM SanPham sp
    FULL JOIN inserted i ON sp.MaSP = i.MaSP
    FULL JOIN deleted d ON sp.MaSP = d.MaSP
    WHERE i.MaSP IS NOT NULL OR d.MaSP IS NOT NULL;
END
GO

-- 7.2. Trigger: TỰ ĐỘNG TÍNH TỔNG TIỀN HÓA ĐƠN
CREATE TRIGGER trg_CapNhatTongTien_HoaDon
ON ChiTietHoaDon
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MaHD INT;
    
    -- Lấy MaHD bị thay đổi
    SELECT TOP 1 @MaHD = ISNULL(i.MaHD, d.MaHD)
    FROM inserted i FULL JOIN deleted d ON i.MaHD = d.MaHD AND i.MaSP = d.MaSP;

    -- Tính lại tổng tiền và update vào bảng cha
    UPDATE HoaDon
    SET TongTien = (SELECT ISNULL(SUM(SoLuong * DonGia), 0) FROM ChiTietHoaDon WHERE MaHD = @MaHD)
    WHERE MaHD = @MaHD;
END
GO

-- 7.3. Proc: Tạo hóa đơn mới (Giỏ hàng)
CREATE PROCEDURE sp_TaoHoaDon
    @MaNV INT,
    @MaHD_Moi INT OUTPUT
AS
BEGIN
    INSERT INTO HoaDon (NgayLap, MaNV, TongTien) VALUES (GETDATE(), @MaNV, 0);
    SET @MaHD_Moi = SCOPE_IDENTITY();
END
GO

-- 7.4. Proc: Thêm sản phẩm vào hóa đơn
-- (Chỉ thêm nếu đủ kho, không báo lỗi đỏ)
CREATE PROCEDURE sp_ThemSPVaoHoaDon
    @MaHD INT, @MaSP INT, @SoLuong INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra đủ hàng không?
    IF dbo.fn_KiemTraTonKho(@MaSP, @SoLuong) = 1
    BEGIN
        DECLARE @DonGia INT;
        SET @DonGia = dbo.fn_LayGiaBan(@MaSP);

        -- Nếu đã có trong giỏ thì cộng dồn
        IF EXISTS (SELECT 1 FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaSP = @MaSP)
        BEGIN
            UPDATE ChiTietHoaDon SET SoLuong = SoLuong + @SoLuong 
            WHERE MaHD = @MaHD AND MaSP = @MaSP;
        END
        ELSE -- Chưa có thì thêm mới
        BEGIN
            INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia)
            VALUES (@MaHD, @MaSP, @SoLuong, @DonGia);
        END
    END
END
GO

-- =============================================
-- 8. BÁO CÁO THỐNG KÊ
-- =============================================

-- 8.1. Doanh thu theo ngày
CREATE PROCEDURE sp_BaoCaoDoanhThuNgay
    @TuNgay DATE, @DenNgay DATE
AS
BEGIN
    SELECT 
        CAST(NgayLap AS DATE) AS Ngay,
        COUNT(MaHD) AS SoLuongDonHang,
        SUM(TongTien) AS DoanhThu
    FROM HoaDon
    WHERE CAST(NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
    GROUP BY CAST(NgayLap AS DATE)
    ORDER BY CAST(NgayLap AS DATE) DESC;
END
GO

-- 8.2. Doanh thu theo tháng
CREATE PROCEDURE sp_BaoCaoDoanhThuThang @Nam INT
AS
BEGIN
    SELECT 
        MONTH(NgayLap) AS Thang,
        COUNT(MaHD) AS SoLuongDonHang,
        SUM(TongTien) AS DoanhThu
    FROM HoaDon
    WHERE YEAR(NgayLap) = @Nam
    GROUP BY MONTH(NgayLap)
    ORDER BY MONTH(NgayLap);
END
GO

PRINT N'=== CÀI ĐẶT CSDL SIÊU THỊ MINI HOÀN TẤT ===';

GO

-- Sửa lại Proc này để nó trả về thẳng Mã Hóa Đơn (ID) cho C# dễ lấy
ALTER PROCEDURE sp_TaoHoaDon
    @MaNV INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- 1. Thêm dòng hóa đơn mới
    INSERT INTO HoaDon (NgayLap, MaNV, TongTien)
    VALUES (GETDATE(), @MaNV, 0);

    -- 2. Trả về ngay cái ID vừa sinh ra (Ví dụ: 105)
    SELECT CAST(SCOPE_IDENTITY() AS INT); 
END
GO

-- 1. Thêm cột AnhSP vào bảng SanPham
ALTER TABLE SanPham ADD AnhSP NVARCHAR(MAX);
GO

-- 2. Cập nhật Proc Thêm Mới (Thêm tham số @AnhSP)
ALTER PROCEDURE sp_ThemSanPham
    @TenSP NVARCHAR(255),
    @DonViTinh NVARCHAR(50),
    @GiaNhap INT,
    @GiaBan INT,
    @SoLuongTon INT,
    @MaNCC INT,
    @AnhSP NVARCHAR(MAX) = NULL -- Thêm tham số này (Cho phép null)
AS
BEGIN
    INSERT INTO SanPham (TenSP, DonViTinh, GiaNhap, GiaBan, SoLuongTon, MaNCC, AnhSP)
    VALUES (@TenSP, @DonViTinh, @GiaNhap, @GiaBan, @SoLuongTon, @MaNCC, @AnhSP);
END
GO

-- 3. Cập nhật Proc Cập Nhật (Thêm tham số @AnhSP)
ALTER PROCEDURE sp_CapNhatSanPham
    @MaSP INT,
    @TenSP NVARCHAR(255),
    @DonViTinh NVARCHAR(50),
    @GiaNhap INT,
    @GiaBan INT,
    @SoLuongTon INT,
    @MaNCC INT,
    @AnhSP NVARCHAR(MAX) = NULL
AS
BEGIN
    UPDATE SanPham
    SET TenSP = @TenSP,
        DonViTinh = @DonViTinh,
        GiaNhap = @GiaNhap,
        GiaBan = @GiaBan,
        SoLuongTon = @SoLuongTon,
        MaNCC = @MaNCC,
        AnhSP = @AnhSP -- Cập nhật luôn ảnh
    WHERE MaSP = @MaSP;
END
GO
ALTER PROCEDURE sp_TimKiemSanPham
    @TenSP NVARCHAR(255) = NULL
AS
BEGIN
    -- Đảm bảo có chọn cột AnhSP
    SELECT MaSP, TenSP, DonViTinh, GiaNhap, GiaBan, SoLuongTon, MaNCC, AnhSP 
    FROM SanPham
    WHERE (@TenSP IS NULL OR TenSP LIKE '%' + @TenSP + '%')
END
GO

INSERT INTO NhaCungCap (TenNCC, DiaChi, SoDienThoai) 
VALUES (N'Công ty Nước Giải Khát', N'Đồng Nai', '0987654321');
INSERT INTO NhaCungCap (TenNCC, DiaChi, SoDienThoai) 
VALUES (N'Nintendo Company', N'Tokyo', '0987654322');

ALTER TABLE SanPham
ADD DaXoa BIT DEFAULT 0; -- 0: Chưa xóa (Hiện), 1: Đã xóa (Ẩn)

CREATE PROCEDURE sp_BackupCSDL
	@DuongDanLuu NVARCHAR(500) -- Nhận vào thư mục muốn lưu (VD: D:\Backups)
AS
BEGIN
	-- 1. Khai báo biến
	DECLARE @TenDB NVARCHAR(100) = DB_NAME(); -- Lấy tên DB hiện tại (QL_SieuThiMini)
	DECLARE @TenFile NVARCHAR(200);
	DECLARE @CauLenhSQL NVARCHAR(MAX);
	
	-- 2. Tạo tên file theo định dạng: TenDB_yyyyMMdd_HHmmss.bak
	-- Ví dụ: QL_SieuThiMini_20251209_103000.bak
	SET @TenFile = @TenDB + '_' + FORMAT(GETDATE(), 'yyyyMMdd_HHmmss') + '.bak';

	-- 3. Xử lý đường dẫn (Thêm dấu \ vào cuối nếu thiếu)
	IF RIGHT(@DuongDanLuu, 1) <> '\' 
		SET @DuongDanLuu = @DuongDanLuu + '\';

	-- 4. Tạo câu lệnh Dynamic SQL
	SET @CauLenhSQL = 'BACKUP DATABASE [' + @TenDB + '] ' +
					  'TO DISK = ''' + @DuongDanLuu + @TenFile + ''' ' +
					  'WITH FORMAT, INIT, NAME = ''Full Backup created via Web App''';

	-- 5. Thực thi lệnh
	EXEC (@CauLenhSQL);

	-- 6. Trả về tên file đã lưu để Web hiển thị thông báo
	SELECT @DuongDanLuu + @TenFile AS DuongDanFile;
END
GO