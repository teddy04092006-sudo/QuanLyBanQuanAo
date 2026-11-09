-- =========================================================================
-- SCRIPT 4: BỔ SUNG ĐẦY ĐỦ CÁC BẢNG, CỘT, DỮ LIỆU VÀ TRIGGER THEO ĐỀ BÀI
-- Quản lý cửa hàng bán quần áo (Môn Lập trình trực quan)
-- An toàn, có thể chạy nhiều lần, không làm mất 200 sản phẩm và 200 ảnh cũ.
-- =========================================================================

USE QuanLyBanQuanAo;
GO

-- 1. BẢNG CÔNG VIỆC
IF OBJECT_ID('tblCongViec', 'U') IS NULL
BEGIN
    CREATE TABLE tblCongViec (
        MaCV NVARCHAR(20) NOT NULL PRIMARY KEY,
        TenCV NVARCHAR(100) NOT NULL
    );
    INSERT INTO tblCongViec VALUES 
        (N'CV01', N'Quản trị hệ thống (Admin)'),
        (N'CV02', N'Quản lý cửa hàng'),
        (N'CV03', N'Nhân viên bán hàng & thu ngân'),
        (N'CV04', N'Thủ kho & Nhập hàng');
END
GO

-- Cập nhật cột MaCV vào tblNhanVien nếu chưa có
IF COL_LENGTH('tblNhanVien', 'MaCV') IS NULL
BEGIN
    ALTER TABLE tblNhanVien ADD MaCV NVARCHAR(20) NULL;
END
GO
UPDATE tblNhanVien SET MaCV = N'CV02' WHERE MaNhanVien = N'NV01' AND (MaCV IS NULL OR MaCV = '');
UPDATE tblNhanVien SET MaCV = N'CV03' WHERE MaNhanVien = N'NV02' AND (MaCV IS NULL OR MaCV = '');
UPDATE tblNhanVien SET MaCV = N'CV04' WHERE MaNhanVien = N'NV03' AND (MaCV IS NULL OR MaCV = '');
GO

-- 2. BẢNG MÙA
IF OBJECT_ID('tblMua', 'U') IS NULL
BEGIN
    CREATE TABLE tblMua (
        MaMua NVARCHAR(20) NOT NULL PRIMARY KEY,
        TenMua NVARCHAR(100) NOT NULL
    );
    INSERT INTO tblMua VALUES 
        (N'MUA01', N'Mùa Xuân'),
        (N'MUA02', N'Mùa Hạ (Hè)'),
        (N'MUA03', N'Mùa Thu'),
        (N'MUA04', N'Mùa Đông'),
        (N'MUA05', N'Bốn mùa (All Seasons)');
END
GO

-- 3. BẢNG ĐỐI TƯỢNG
IF OBJECT_ID('tblDoiTuong', 'U') IS NULL
BEGIN
    CREATE TABLE tblDoiTuong (
        MaDoiTuong NVARCHAR(20) NOT NULL PRIMARY KEY,
        TenDoiTuong NVARCHAR(100) NOT NULL
    );
    INSERT INTO tblDoiTuong VALUES 
        (N'DT01', N'Nam giới'),
        (N'DT02', N'Nữ giới'),
        (N'DT03', N'Trẻ em'),
        (N'DT04', N'Unisex (Nam & Nữ)');
END
GO

-- 4. BẢNG NƠI SẢN XUẤT (NSX)
IF OBJECT_ID('tblNoiSanXuat', 'U') IS NULL
BEGIN
    CREATE TABLE tblNoiSanXuat (
        MaNSX NVARCHAR(20) NOT NULL PRIMARY KEY,
        TenNSX NVARCHAR(100) NOT NULL
    );
    INSERT INTO tblNoiSanXuat VALUES 
        (N'NSX01', N'Việt Nam (Xưởng may Hà Nội)'),
        (N'NSX02', N'Hàn Quốc (Korea Fashion)'),
        (N'NSX03', N'Nhật Bản (Tokyo Style)'),
        (N'NSX04', N'Quảng Châu cao cấp');
END
GO

-- 5. BẢNG CỠ
IF OBJECT_ID('tblCo', 'U') IS NULL
BEGIN
    CREATE TABLE tblCo (
        MaCo NVARCHAR(20) NOT NULL PRIMARY KEY,
        TenCo NVARCHAR(50) NOT NULL
    );
    INSERT INTO tblCo VALUES 
        (N'S', N'Size S'),
        (N'M', N'Size M'),
        (N'L', N'Size L'),
        (N'XL', N'Size XL'),
        (N'XXL', N'Size XXL');
END
GO

-- 6. BẢNG MÀU
IF OBJECT_ID('tblMau', 'U') IS NULL
BEGIN
    CREATE TABLE tblMau (
        MaMau NVARCHAR(20) NOT NULL PRIMARY KEY,
        TenMau NVARCHAR(50) NOT NULL
    );
    INSERT INTO tblMau VALUES 
        (N'MAU01', N'Trắng'),
        (N'MAU02', N'Đen'),
        (N'MAU03', N'Xanh Navy'),
        (N'MAU04', N'Be (Kem)'),
        (N'MAU05', N'Xám khói'),
        (N'MAU06', N'Đỏ đô'),
        (N'MAU07', N'Xanh rêu'),
        (N'MAU08', N'Nâu Tây'),
        (N'MAU09', N'Hồng Pastel'),
        (N'MAU10', N'Xanh Dương');
END
GO

-- 7. BỔ SUNG CỘT VÀO tblQuanAo (Sản phẩm)
IF COL_LENGTH('tblQuanAo', 'MaMua') IS NULL ALTER TABLE tblQuanAo ADD MaMua NVARCHAR(20) NULL;
IF COL_LENGTH('tblQuanAo', 'MaDoiTuong') IS NULL ALTER TABLE tblQuanAo ADD MaDoiTuong NVARCHAR(20) NULL;
IF COL_LENGTH('tblQuanAo', 'MaNSX') IS NULL ALTER TABLE tblQuanAo ADD MaNSX NVARCHAR(20) NULL;
IF COL_LENGTH('tblQuanAo', 'MaCo') IS NULL ALTER TABLE tblQuanAo ADD MaCo NVARCHAR(20) NULL;
IF COL_LENGTH('tblQuanAo', 'MaMau') IS NULL ALTER TABLE tblQuanAo ADD MaMau NVARCHAR(20) NULL;
GO

-- Đồng bộ dữ liệu các cột mới cho 200 sản phẩm cũ
UPDATE tblQuanAo SET 
    MaCo = CASE WHEN KichCo IN ('S','M','L','XL','XXL') THEN KichCo ELSE 'M' END,
    MaMau = CASE 
        WHEN MauSac LIKE N'%Trắng%' THEN 'MAU01'
        WHEN MauSac LIKE N'%Đen%' THEN 'MAU02'
        WHEN MauSac LIKE N'%Navy%' THEN 'MAU03'
        WHEN MauSac LIKE N'%Be%' OR MauSac LIKE N'%Kem%' THEN 'MAU04'
        WHEN MauSac LIKE N'%Xám%' OR MauSac LIKE N'%khói%' THEN 'MAU05'
        WHEN MauSac LIKE N'%Đỏ%' THEN 'MAU06'
        WHEN MauSac LIKE N'%rêu%' THEN 'MAU07'
        WHEN MauSac LIKE N'%Nâu%' THEN 'MAU08'
        WHEN MauSac LIKE N'%Hồng%' THEN 'MAU09'
        ELSE 'MAU10'
    END,
    MaMua = CASE 
        WHEN MaLoai IN ('L01','L06') THEN 'MUA02' -- Hè
        WHEN MaLoai IN ('L04','L08') THEN 'MUA04' -- Đông
        WHEN MaLoai IN ('L03','L05') THEN 'MUA01' -- Xuân
        ELSE 'MUA03'                             -- Thu
    END,
    MaDoiTuong = CASE 
        WHEN TenQuanAo LIKE N'%nữ%' OR MaLoai = 'L03' THEN 'DT02'
        WHEN TenQuanAo LIKE N'%nam%' THEN 'DT01'
        WHEN TenQuanAo LIKE N'%Unisex%' OR TenQuanAo LIKE N'%trẻ%' THEN 'DT04'
        ELSE 'DT01'
    END,
    MaNSX = CASE 
        WHEN CAST(SUBSTRING(MaQuanAo, 3, 3) AS INT) % 4 = 1 THEN 'NSX01'
        WHEN CAST(SUBSTRING(MaQuanAo, 3, 3) AS INT) % 4 = 2 THEN 'NSX02'
        WHEN CAST(SUBSTRING(MaQuanAo, 3, 3) AS INT) % 4 = 3 THEN 'NSX03'
        ELSE 'NSX04'
    END
WHERE MaMua IS NULL OR MaDoiTuong IS NULL OR MaNSX IS NULL;
GO

-- 8. BẢNG NHÀ CUNG CẤP
IF OBJECT_ID('tblNCC', 'U') IS NULL
BEGIN
    CREATE TABLE tblNCC (
        MaNCC NVARCHAR(20) NOT NULL PRIMARY KEY,
        TenNCC NVARCHAR(150) NOT NULL,
        DiaChi NVARCHAR(200) NOT NULL,
        DienThoai NVARCHAR(20) NOT NULL
    );
    INSERT INTO tblNCC VALUES 
        (N'NCC01', N'Tổng công ty May 10', N'Sài Đồng, Long Biên, Hà Nội', N'02438271536'),
        (N'NCC02', N'Xưởng Dệt May Việt Tiến', N'7 Lê Minh Xuân, Tân Bình, TP.HCM', N'02838640800'),
        (N'NCC03', N'Tập đoàn Thời trang Phong Phú', N'48 Tăng Nhơn Phú, TP.Thủ Đức', N'02838963533'),
        (N'NCC04', N'Xưởng gia công thời trang Seoul Style', N'Khu công nghiệp VSIP Bắc Ninh', N'0912888999');
END
GO

-- 9. BẢNG HÓA ĐƠN NHẬP
IF OBJECT_ID('tblHDNhap', 'U') IS NULL
BEGIN
    CREATE TABLE tblHDNhap (
        SoHDN NVARCHAR(30) NOT NULL PRIMARY KEY,
        MaNhanVien NVARCHAR(20) NULL,
        NgayNhap DATETIME NOT NULL DEFAULT GETDATE(),
        MaNCC NVARCHAR(20) NOT NULL,
        TongTien FLOAT NOT NULL DEFAULT 0,
        GhiChu NVARCHAR(255) NULL,
        CONSTRAINT FK_HDNhap_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES tblNhanVien(MaNhanVien),
        CONSTRAINT FK_HDNhap_NCC FOREIGN KEY (MaNCC) REFERENCES tblNCC(MaNCC)
    );
END
GO

-- 10. BẢNG CHI TIẾT HÓA ĐƠN NHẬP
IF OBJECT_ID('tblChiTietHDNhap', 'U') IS NULL
BEGIN
    CREATE TABLE tblChiTietHDNhap (
        SoHDN NVARCHAR(30) NOT NULL,
        MaQuanAo NVARCHAR(20) NOT NULL,
        SoLuong INT NOT NULL,
        DonGia FLOAT NOT NULL,
        GiamGia FLOAT NOT NULL DEFAULT 0,
        ThanhTien FLOAT NOT NULL,
        CONSTRAINT PK_ChiTietHDNhap PRIMARY KEY (SoHDN, MaQuanAo),
        CONSTRAINT FK_ChiTiet_HDNhap FOREIGN KEY (SoHDN) REFERENCES tblHDNhap(SoHDN) ON DELETE CASCADE,
        CONSTRAINT FK_ChiTiet_QuanAo_Nhap FOREIGN KEY (MaQuanAo) REFERENCES tblQuanAo(MaQuanAo)
    );
END
GO

-- 11. TRIGGER TỰ ĐỘNG CẬP NHẬT KHO, GIÁ NHẬP VÀ GIÁ BÁN = 110% KHI NHẬP HÀNG
-- (Đáp ứng Mục 1, 2, 3 của đề bài)
IF OBJECT_ID('trg_ChiTietHDNhap_Insert_Update', 'TR') IS NOT NULL DROP TRIGGER trg_ChiTietHDNhap_Insert_Update;
GO
CREATE TRIGGER trg_ChiTietHDNhap_Insert_Update
ON tblChiTietHDNhap
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Cập nhật số lượng tồn kho (cộng thêm chênh lệch giữa inserted và deleted)
    -- và cập nhật đơn giá nhập, đơn giá bán = 110% đơn giá nhập trong bảng Sản phẩm (tblQuanAo)
    UPDATE qa
    SET 
        qa.SoLuong = qa.SoLuong + (i.SoLuong - ISNULL(d.SoLuong, 0)),
        qa.DonGiaNhap = i.DonGia,
        qa.DonGiaBan = ROUND(i.DonGia * 1.1, 0)
    FROM tblQuanAo qa
    INNER JOIN inserted i ON qa.MaQuanAo = i.MaQuanAo
    LEFT JOIN deleted d ON i.SoHDN = d.SoHDN AND i.MaQuanAo = d.MaQuanAo;

    -- 2. Cập nhật lại Tổng tiền của Hóa đơn nhập (tblHDNhap)
    UPDATE hd
    SET hd.TongTien = ISNULL((SELECT SUM(ct.ThanhTien) FROM tblChiTietHDNhap ct WHERE ct.SoHDN = hd.SoHDN), 0)
    FROM tblHDNhap hd
    WHERE hd.SoHDN IN (SELECT DISTINCT SoHDN FROM inserted);
END
GO

IF OBJECT_ID('trg_ChiTietHDNhap_Delete', 'TR') IS NOT NULL DROP TRIGGER trg_ChiTietHDNhap_Delete;
GO
CREATE TRIGGER trg_ChiTietHDNhap_Delete
ON tblChiTietHDNhap
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Trừ lại số lượng tồn kho khi xóa chi tiết nhập
    UPDATE qa
    SET qa.SoLuong = qa.SoLuong - d.SoLuong
    FROM tblQuanAo qa
    INNER JOIN deleted d ON qa.MaQuanAo = d.MaQuanAo;

    -- 2. Cập nhật lại Tổng tiền của Hóa đơn nhập (tblHDNhap)
    UPDATE hd
    SET hd.TongTien = ISNULL((SELECT SUM(ct.ThanhTien) FROM tblChiTietHDNhap ct WHERE ct.SoHDN = hd.SoHDN), 0)
    FROM tblHDNhap hd
    WHERE hd.SoHDN IN (SELECT DISTINCT SoHDN FROM deleted);
END
GO

-- 12. TRIGGER TỰ ĐỘNG TRỪ KHO KHI BÁN HÀNG (tblChiTietHDBan)
IF OBJECT_ID('trg_ChiTietHDBan_Insert_Update', 'TR') IS NOT NULL DROP TRIGGER trg_ChiTietHDBan_Insert_Update;
GO
CREATE TRIGGER trg_ChiTietHDBan_Insert_Update
ON tblChiTietHDBan
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Trừ tồn kho khi thêm chi tiết bán
    UPDATE qa
    SET qa.SoLuong = qa.SoLuong - (i.SoLuong - ISNULL(d.SoLuong, 0))
    FROM tblQuanAo qa
    INNER JOIN inserted i ON qa.MaQuanAo = i.MaQuanAo
    LEFT JOIN deleted d ON i.MaHDBan = d.MaHDBan AND i.MaQuanAo = d.MaQuanAo;

    -- Cập nhật tổng tiền hóa đơn bán
    UPDATE hd
    SET hd.TongTien = ISNULL((SELECT SUM(ct.ThanhTien) FROM tblChiTietHDBan ct WHERE ct.MaHDBan = hd.MaHDBan), 0)
    FROM tblHDBan hd
    WHERE hd.MaHDBan IN (SELECT DISTINCT MaHDBan FROM inserted);
END
GO

IF OBJECT_ID('trg_ChiTietHDBan_Delete', 'TR') IS NOT NULL DROP TRIGGER trg_ChiTietHDBan_Delete;
GO
CREATE TRIGGER trg_ChiTietHDBan_Delete
ON tblChiTietHDBan
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Cộng hoàn kho khi xóa chi tiết bán
    UPDATE qa
    SET qa.SoLuong = qa.SoLuong + d.SoLuong
    FROM tblQuanAo qa
    INNER JOIN deleted d ON qa.MaQuanAo = d.MaQuanAo;

    -- Cập nhật tổng tiền hóa đơn bán
    UPDATE hd
    SET hd.TongTien = ISNULL((SELECT SUM(ct.ThanhTien) FROM tblChiTietHDBan ct WHERE ct.MaHDBan = hd.MaHDBan), 0)
    FROM tblHDBan hd
    WHERE hd.MaHDBan IN (SELECT DISTINCT MaHDBan FROM deleted);
END
GO

-- 13. NẠP VÀI HÓA ĐƠN NHẬP MẪU ĐỂ CÓ SẴN SỐ LIỆU CHO BÁO CÁO NHẬP HÀNG TỪ NCC
IF NOT EXISTS (SELECT 1 FROM tblHDNhap WHERE SoHDN = N'HDN_20261015_090000')
BEGIN
    INSERT INTO tblHDNhap (SoHDN, MaNhanVien, NgayNhap, MaNCC, TongTien, GhiChu)
    VALUES (N'HDN_20261015_090000', N'NV03', '2026-10-15 09:00:00', N'NCC01', 8000000, N'Nhập sơ mi và quần âu vụ Thu Đông');
    INSERT INTO tblChiTietHDNhap (SoHDN, MaQuanAo, SoLuong, DonGia, GiamGia, ThanhTien)
    VALUES (N'HDN_20261015_090000', N'QA001', 25, 160000, 0, 4000000);
    INSERT INTO tblChiTietHDNhap (SoHDN, MaQuanAo, SoLuong, DonGia, GiamGia, ThanhTien)
    VALUES (N'HDN_20261015_090000', N'QA151', 20, 200000, 0, 4000000);
END

IF NOT EXISTS (SELECT 1 FROM tblHDNhap WHERE SoHDN = N'HDN_20261020_143000')
BEGIN
    INSERT INTO tblHDNhap (SoHDN, MaNhanVien, NgayNhap, MaNCC, TongTien, GhiChu)
    VALUES (N'HDN_20261020_143000', N'NV03', '2026-10-20 14:30:00', N'NCC02', 12500000, N'Nhập bổ sung Jeans và Hoodie');
    INSERT INTO tblChiTietHDNhap (SoHDN, MaQuanAo, SoLuong, DonGia, GiamGia, ThanhTien)
    VALUES (N'HDN_20261020_143000', N'QA026', 30, 220000, 0, 6600000);
    INSERT INTO tblChiTietHDNhap (SoHDN, MaQuanAo, SoLuong, DonGia, GiamGia, ThanhTien)
    VALUES (N'HDN_20261020_143000', N'QA076', 25, 236000, 0, 5900000);
END
GO
