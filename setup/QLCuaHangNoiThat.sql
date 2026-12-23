USE master;
GO
IF DB_ID(N'QLCuaHangNoiThat') IS NOT NULL
BEGIN
    ALTER DATABASE QLCuaHangNoiThat SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLCuaHangNoiThat;
END
GO
CREATE DATABASE QLCuaHangNoiThat COLLATE Vietnamese_CI_AS;
GO
USE QLCuaHangNoiThat;
GO

-- 1. NHAN_VIEN (MaNV, HoTen, ChucVu, SDT)
CREATE TABLE NHAN_VIEN (
    MaNV    VARCHAR(10)   NOT NULL,
    HoTen   NVARCHAR(100) NOT NULL,
    ChucVu  NVARCHAR(50)  NOT NULL,
    SDT     VARCHAR(15)   NOT NULL,
    CONSTRAINT PK_NHAN_VIEN PRIMARY KEY (MaNV)
);
GO

-- 2. KHACH_HANG (MaKH, HoTen, SDT, DiaChi)
CREATE TABLE KHACH_HANG (
    MaKH    VARCHAR(10)   NOT NULL,
    HoTen   NVARCHAR(100) NOT NULL,
    SDT     VARCHAR(15)   NOT NULL,
    DiaChi  NVARCHAR(200) NOT NULL,
    CONSTRAINT PK_KHACH_HANG PRIMARY KEY (MaKH)
);
GO

-- 3. DANH_MUC (MaDM, TenDM, MoTa)
CREATE TABLE DANH_MUC (
    MaDM    VARCHAR(10)   NOT NULL,
    TenDM   NVARCHAR(100) NOT NULL,
    MoTa    NVARCHAR(500) NULL,
    CONSTRAINT PK_DANH_MUC PRIMARY KEY (MaDM)
);
GO

-- 4. NHA_CCAP (MaNCC, TenNCC, SDT, DiaChi)
CREATE TABLE NHA_CCAP (
    MaNCC   VARCHAR(10)   NOT NULL,
    TenNCC  NVARCHAR(100) NOT NULL,
    SDT     VARCHAR(15)   NOT NULL,
    DiaChi  NVARCHAR(200) NOT NULL,
    CONSTRAINT PK_NHA_CCAP PRIMARY KEY (MaNCC)
);
GO

-- 5. SAN_PHAM (MaSP, TenSP, GiaSP, ChatLieu, KichThuoc, MauSac, SoLuongTon, MaDM, MaNCC, ThoiDiemCC, SoLuongCC)
CREATE TABLE SAN_PHAM (
    MaSP        VARCHAR(10)   NOT NULL,
    TenSP       NVARCHAR(150) NOT NULL,
    GiaSP       DECIMAL(18,0) NOT NULL,
    ChatLieu    NVARCHAR(100) NOT NULL,
    KichThuoc   NVARCHAR(100) NOT NULL,
    MauSac      NVARCHAR(50)  NOT NULL,
    SoLuongTon  INT           NOT NULL CONSTRAINT DF_SAN_PHAM_SoLuongTon DEFAULT 0,
    MaDM        VARCHAR(10)   NOT NULL,
    MaNCC       VARCHAR(10)   NOT NULL,
    ThoiDiemCC  DATETIME      NOT NULL CONSTRAINT DF_SAN_PHAM_ThoiDiemCC DEFAULT GETDATE(),
    SoLuongCC   INT           NOT NULL CONSTRAINT DF_SAN_PHAM_SoLuongCC DEFAULT 0,
    CONSTRAINT PK_SAN_PHAM PRIMARY KEY (MaSP),
    CONSTRAINT FK_SAN_PHAM_DANH_MUC FOREIGN KEY (MaDM)  REFERENCES DANH_MUC(MaDM),
    CONSTRAINT FK_SAN_PHAM_NHA_CCAP FOREIGN KEY (MaNCC) REFERENCES NHA_CCAP(MaNCC),
    CONSTRAINT CK_SAN_PHAM_GiaSP      CHECK (GiaSP >= 0),
    CONSTRAINT CK_SAN_PHAM_SoLuongTon CHECK (SoLuongTon >= 0),
    CONSTRAINT CK_SAN_PHAM_SoLuongCC  CHECK (SoLuongCC >= 0)
);
GO

-- 6. DON_HANG (MaDH, NgayLap, TongTien, TrangThaiDH, MaNV, MaKH)
CREATE TABLE DON_HANG (
    MaDH        VARCHAR(10)   NOT NULL,
    NgayLap     DATETIME      NOT NULL CONSTRAINT DF_DON_HANG_NgayLap DEFAULT GETDATE(),
    TongTien    DECIMAL(18,0) NOT NULL CONSTRAINT DF_DON_HANG_TongTien DEFAULT 0,
    TrangThaiDH NVARCHAR(30)  NOT NULL CONSTRAINT DF_DON_HANG_TrangThaiDH DEFAULT N'Chờ xử lý',
    MaNV        VARCHAR(10)   NOT NULL,
    MaKH        VARCHAR(10)   NOT NULL,
    CONSTRAINT PK_DON_HANG PRIMARY KEY (MaDH),
    CONSTRAINT FK_DON_HANG_NHAN_VIEN  FOREIGN KEY (MaNV) REFERENCES NHAN_VIEN(MaNV),
    CONSTRAINT FK_DON_HANG_KHACH_HANG FOREIGN KEY (MaKH) REFERENCES KHACH_HANG(MaKH),
    CONSTRAINT CK_DON_HANG_TongTien   CHECK (TongTien >= 0),
    CONSTRAINT CK_DON_HANG_TrangThai  CHECK (TrangThaiDH IN (N'Chờ xử lý', N'Đang giao', N'Đã giao', N'Đã hủy'))
);
GO

-- 7. CHI_TIET_DON_HANG (MaDH, MaSP, SoLuong, DonGia, ThanhTien)
CREATE TABLE CHI_TIET_DON_HANG (
    MaDH      VARCHAR(10)   NOT NULL,
    MaSP      VARCHAR(10)   NOT NULL,
    SoLuong   INT           NOT NULL,
    DonGia    DECIMAL(18,0) NOT NULL,
    ThanhTien DECIMAL(18,0) NOT NULL,
    CONSTRAINT PK_CHI_TIET_DON_HANG PRIMARY KEY (MaDH, MaSP),
    CONSTRAINT FK_CTDH_DON_HANG FOREIGN KEY (MaDH) REFERENCES DON_HANG(MaDH) ON DELETE CASCADE,
    CONSTRAINT FK_CTDH_SAN_PHAM FOREIGN KEY (MaSP) REFERENCES SAN_PHAM(MaSP),
    CONSTRAINT CK_CTDH_SoLuong   CHECK (SoLuong > 0),
    CONSTRAINT CK_CTDH_DonGia    CHECK (DonGia >= 0),
    CONSTRAINT CK_CTDH_ThanhTien CHECK (ThanhTien >= 0)
);
GO

-- Trigger tru ton kho khi them chi tiet don hang
CREATE TRIGGER trg_CHI_TIET_DON_HANG_TruKho
ON CHI_TIET_DON_HANG
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE sp
    SET sp.SoLuongTon = sp.SoLuongTon - x.SL
    FROM SAN_PHAM sp
    INNER JOIN (SELECT MaSP, SUM(SoLuong) AS SL FROM inserted GROUP BY MaSP) x
            ON sp.MaSP = x.MaSP;
END
GO

-- Trigger hoan kho khi huy don hang va chan khoi phuc don da huy
CREATE TRIGGER trg_DON_HANG_Huy
ON DON_HANG
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(TrangThaiDH)
    BEGIN
        IF EXISTS (SELECT 1 FROM inserted i INNER JOIN deleted d ON i.MaDH = d.MaDH
                   WHERE d.TrangThaiDH = N'Đã hủy' AND i.TrangThaiDH <> N'Đã hủy')
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50001, N'Đơn hàng đã hủy không thể khôi phục!', 1;
        END

        UPDATE sp
        SET sp.SoLuongTon = sp.SoLuongTon + x.SL
        FROM SAN_PHAM sp
        INNER JOIN (SELECT ct.MaSP, SUM(ct.SoLuong) AS SL
                    FROM CHI_TIET_DON_HANG ct
                    INNER JOIN inserted i ON ct.MaDH = i.MaDH
                    INNER JOIN deleted  d ON ct.MaDH = d.MaDH
                    WHERE i.TrangThaiDH = N'Đã hủy' AND d.TrangThaiDH <> N'Đã hủy'
                    GROUP BY ct.MaSP) x
                ON sp.MaSP = x.MaSP;
    END
END
GO

-- Du lieu mau (giu nguyen boi canh nhan su & khach hang tu QuanLyCuaHangVatTuNongNghiep)
INSERT INTO NHAN_VIEN (MaNV, HoTen, ChucVu, SDT) VALUES
('NV001', N'Lê Tấn Được',        N'Quản lý',                   '0901000001'),
('NV002', N'Nguyễn Trường Hưng', N'Nhân viên bán hàng chính',  '0901000002'),
('NV003', N'Nguyễn Đức Thọ',     N'Nhân viên bán hàng phụ',    '0901000003');

INSERT INTO KHACH_HANG (MaKH, HoTen, SDT, DiaChi) VALUES
('KH001', N'Nguyễn Tấn Lộc',   '0912000001', N'Đường Sơn Thông, Phường Trà Vinh, Tỉnh Vĩnh Long'),
('KH002', N'Nguyễn Quốc Thái', '0912000002', N'Trung tâm, Phường Nguyệt Hóa, Tỉnh Vĩnh Long');

INSERT INTO DANH_MUC (MaDM, TenDM, MoTa) VALUES
('DM001', N'Sofa & Ghế thư giãn', N'Sofa phòng khách, ghế đôn, ghế đọc sách'),
('DM002', N'Bàn & Kệ tivi',       N'Bàn trà, bàn ăn, kệ tivi gỗ tự nhiên và công nghiệp'),
('DM003', N'Giường & Tủ quần áo', N'Nội thất phòng ngủ hiện đại'),
('DM004', N'Đèn & Đồ trang trí',  N'Đèn thả trần, tranh treo tường, bình gốm decor');

INSERT INTO NHA_CCAP (MaNCC, TenNCC, SDT, DiaChi) VALUES
('NCC001', N'Nội thất Hòa Phát',    '02838123456', N'KCN Sóng Thần, Bình Dương'),
('NCC002', N'Gỗ An Cường',          '02838654321', N'Thủ Dầu Một, Bình Dương'),
('NCC003', N'TNDecoVN Workshop',    '02943855666', N'TP. Trà Vinh, Trà Vinh');

INSERT INTO SAN_PHAM (MaSP, TenSP, GiaSP, ChatLieu, KichThuoc, MauSac, SoLuongTon, MaDM, MaNCC, ThoiDiemCC, SoLuongCC) VALUES
('SP001', N'Sofa góc L Bắc Âu',          12500000, N'Vải nỉ & Gỗ sồi',  N'240x160x85 cm', N'Xám nhạt',   15, 'DM001', 'NCC001', '2026-01-10', 20),
('SP002', N'Bàn trà mặt đá Marble',       3800000, N'Đá nhân tạo & Sắt', N'120x60x45 cm',  N'Trắng vân',  25, 'DM002', 'NCC002', '2026-01-15', 30),
('SP003', N'Kệ tivi gỗ MDF chống ẩm',     4200000, N'Gỗ MDF An Cường',  N'180x40x50 cm',  N'Vân sồi',    18, 'DM002', 'NCC002', '2026-02-01', 20),
('SP004', N'Giường ngủ 1m8 có hộc kéo',   8900000, N'Gỗ sồi tự nhiên',  N'200x180x100 cm',N'Nâu óc chó', 10, 'DM003', 'NCC001', '2026-02-12', 12),
('SP005', N'Đèn thả trần pha lê 3 vòng',  2450000, N'Hợp kim & Pha lê', N'D60xH80 cm',    N'Vàng đồng',  30, 'DM004', 'NCC003', '2026-03-05', 35);

INSERT INTO DON_HANG (MaDH, NgayLap, TongTien, TrangThaiDH, MaNV, MaKH) VALUES
('DH001', '2026-03-10 09:30:00', 16300000, N'Đã giao',  'NV002', 'KH001'),
('DH002', '2026-04-02 14:15:00',  4200000, N'Đang giao','NV001', 'KH002');

INSERT INTO CHI_TIET_DON_HANG (MaDH, MaSP, SoLuong, DonGia, ThanhTien) VALUES
('DH001', 'SP001', 1, 12500000, 12500000),
('DH001', 'SP002', 1,  3800000,  3800000),
('DH002', 'SP003', 1,  4200000,  4200000);
GO
