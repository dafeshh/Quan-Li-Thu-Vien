-- ============================================================================
-- KỊCH BẢN TẠO CƠ SỞ DỮ LIỆU & DỮ LIỆU MẪU
-- Đề tài: PHẦN MỀM QUẢN LÝ THƯ VIỆN TƯ NHÂN (QuanLyThuVien)
-- Hệ quản trị: Microsoft SQL Server 2019 / 2022
-- Lưu ý: Có kiểm tra tồn tại, có thể chạy lại nhiều lần không báo lỗi.
-- ============================================================================

IF DB_ID(N'QuanLyThuVien') IS NULL
BEGIN
    CREATE DATABASE QuanLyThuVien;
END
GO

USE QuanLyThuVien;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ============================================================================
-- PHẦN 1: TẠO 12 BẢNG VỚI KHÓA CHÍNH (PK_), RÀNG BUỘC DUY NHẤT (UQ_) & CHECK (CK_)
-- ============================================================================

-- 1. Bảng QUYDINH: Tham số hóa quy định hoạt động thư viện
IF OBJECT_ID(N'dbo.QUYDINH', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.QUYDINH (
        MaQuyDinh            INT            NOT NULL,
        SoSachMuonToiDa      INT            NOT NULL CONSTRAINT DF_QUYDINH_SoSach DEFAULT 5,
        SoNgayMuonToiDa      INT            NOT NULL CONSTRAINT DF_QUYDINH_SoNgay DEFAULT 14,
        MucPhatMoiNgay       DECIMAL(12, 0) NOT NULL CONSTRAINT DF_QUYDINH_MucPhat DEFAULT 5000,
        TyLeBoiThuongMatSach DECIMAL(4, 2)  NOT NULL CONSTRAINT DF_QUYDINH_TyLe DEFAULT 1.00,
        CONSTRAINT PK_QUYDINH PRIMARY KEY (MaQuyDinh),
        CONSTRAINT CK_QUYDINH_SoSach CHECK (SoSachMuonToiDa > 0),
        CONSTRAINT CK_QUYDINH_SoNgay CHECK (SoNgayMuonToiDa > 0),
        CONSTRAINT CK_QUYDINH_MucPhat CHECK (MucPhatMoiNgay >= 0),
        CONSTRAINT CK_QUYDINH_TyLe CHECK (TyLeBoiThuongMatSach >= 0)
    );
END
GO

-- 2. Bảng TAIKHOAN: Quản lý đăng nhập & phân quyền (Admin, Staff, Reader), băm PBKDF2 + Salt
IF OBJECT_ID(N'dbo.TAIKHOAN', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TAIKHOAN (
        MaTK        INT           IDENTITY(1,1) NOT NULL,
        TenDangNhap VARCHAR(50)   NOT NULL,
        MatKhauHash VARCHAR(255)  NOT NULL,
        MatKhauSalt VARCHAR(255)  NOT NULL,
        VaiTro      NVARCHAR(20)  NOT NULL,
        TrangThai   BIT           NOT NULL CONSTRAINT DF_TAIKHOAN_TrangThai DEFAULT 1,
        NgayTao     DATETIME      NOT NULL CONSTRAINT DF_TAIKHOAN_NgayTao DEFAULT GETDATE(),
        CONSTRAINT PK_TAIKHOAN PRIMARY KEY (MaTK),
        CONSTRAINT UQ_TAIKHOAN_TenDangNhap UNIQUE (TenDangNhap),
        CONSTRAINT CK_TAIKHOAN_VaiTro CHECK (VaiTro IN (N'Admin', N'Staff', N'Reader'))
    );
END
GO

-- 3. Bảng NHANVIEN: Hồ sơ quản trị viên & nhân viên thư viện
IF OBJECT_ID(N'dbo.NHANVIEN', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NHANVIEN (
        MaNV        VARCHAR(15)   NOT NULL,
        MaTK        INT           NULL,
        HoTen       NVARCHAR(100) NOT NULL,
        NgaySinh    DATE          NULL,
        SoDienThoai VARCHAR(15)   NULL,
        DiaChi      NVARCHAR(200) NULL,
        NgayVaoLam  DATE          NOT NULL CONSTRAINT DF_NHANVIEN_NgayVaoLam DEFAULT CAST(GETDATE() AS DATE),
        TrangThai   BIT           NOT NULL CONSTRAINT DF_NHANVIEN_TrangThai DEFAULT 1,
        CONSTRAINT PK_NHANVIEN PRIMARY KEY (MaNV)
    );
END
GO

-- 4. Bảng DOCGIA: Hồ sơ độc giả & trạng thái thẻ (HoatDong / Khoa)
IF OBJECT_ID(N'dbo.DOCGIA', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DOCGIA (
        MaDG         VARCHAR(15)   NOT NULL,
        MaTK         INT           NULL,
        HoTen        NVARCHAR(100) NOT NULL,
        NgaySinh     DATE          NULL,
        SoDienThoai  VARCHAR(15)   NULL,
        DiaChi       NVARCHAR(200) NULL,
        NgayDangKy   DATE          NOT NULL CONSTRAINT DF_DOCGIA_NgayDangKy DEFAULT CAST(GETDATE() AS DATE),
        TrangThaiThe NVARCHAR(20)  NOT NULL CONSTRAINT DF_DOCGIA_TrangThaiThe DEFAULT N'HoatDong',
        CONSTRAINT PK_DOCGIA PRIMARY KEY (MaDG),
        CONSTRAINT CK_DOCGIA_TrangThaiThe CHECK (TrangThaiThe IN (N'HoatDong', N'Khoa'))
    );
END
GO

-- 5. Bảng THELOAI: Danh mục thể loại sách
IF OBJECT_ID(N'dbo.THELOAI', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.THELOAI (
        MaTheLoai  VARCHAR(15)   NOT NULL,
        TenTheLoai NVARCHAR(100) NOT NULL,
        MoTa       NVARCHAR(255) NULL,
        CONSTRAINT PK_THELOAI PRIMARY KEY (MaTheLoai)
    );
END
GO

-- 6. Bảng TACGIA: Danh mục tác giả
IF OBJECT_ID(N'dbo.TACGIA', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TACGIA (
        MaTacGia  VARCHAR(15)   NOT NULL,
        TenTacGia NVARCHAR(100) NOT NULL,
        TieuSu    NVARCHAR(500) NULL,
        CONSTRAINT PK_TACGIA PRIMARY KEY (MaTacGia)
    );
END
GO

-- 7. Bảng NHAXUATBAN: Danh mục nhà xuất bản
IF OBJECT_ID(N'dbo.NHAXUATBAN', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NHAXUATBAN (
        MaNXB       VARCHAR(15)   NOT NULL,
        TenNXB      NVARCHAR(150) NOT NULL,
        DiaChi      NVARCHAR(200) NULL,
        SoDienThoai VARCHAR(15)   NULL,
        CONSTRAINT PK_NHAXUATBAN PRIMARY KEY (MaNXB)
    );
END
GO

-- 8. Bảng DAUSACH: Thông tin đầu sách & số lượng tổng / sẵn sàng
IF OBJECT_ID(N'dbo.DAUSACH', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DAUSACH (
        MaDauSach      VARCHAR(20)    NOT NULL,
        TenSach        NVARCHAR(200)  NOT NULL,
        MaTheLoai      VARCHAR(15)    NOT NULL,
        MaTacGia       VARCHAR(15)    NOT NULL,
        MaNXB          VARCHAR(15)    NOT NULL,
        NamXuatBan     INT            NULL,
        GiaBia         DECIMAL(12, 0) NOT NULL CONSTRAINT DF_DAUSACH_GiaBia DEFAULT 0,
        MoTa           NVARCHAR(500)  NULL,
        SoLuongTong    INT            NOT NULL CONSTRAINT DF_DAUSACH_SLTong DEFAULT 0,
        SoLuongSanSang INT            NOT NULL CONSTRAINT DF_DAUSACH_SLSanSang DEFAULT 0,
        CONSTRAINT PK_DAUSACH PRIMARY KEY (MaDauSach),
        CONSTRAINT CK_DAUSACH_NamXB CHECK (NamXuatBan IS NULL OR (NamXuatBan BETWEEN 1900 AND 2100)),
        CONSTRAINT CK_DAUSACH_GiaBia CHECK (GiaBia >= 0),
        CONSTRAINT CK_DAUSACH_SLTong CHECK (SoLuongTong >= 0),
        CONSTRAINT CK_DAUSACH_SLSanSang CHECK (SoLuongSanSang >= 0),
        CONSTRAINT CK_DAUSACH_SLHopLe CHECK (SoLuongSanSang <= SoLuongTong)
    );
END
GO

-- 9. Bảng BANSACH: Từng cuốn sách vật lý (CoSan, DangMuon, Mat)
IF OBJECT_ID(N'dbo.BANSACH', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BANSACH (
        MaBanSach VARCHAR(25)  NOT NULL,
        MaDauSach VARCHAR(20)  NOT NULL,
        TinhTrang NVARCHAR(20) NOT NULL CONSTRAINT DF_BANSACH_TinhTrang DEFAULT N'CoSan',
        NgayNhap  DATE         NOT NULL CONSTRAINT DF_BANSACH_NgayNhap DEFAULT CAST(GETDATE() AS DATE),
        CONSTRAINT PK_BANSACH PRIMARY KEY (MaBanSach),
        CONSTRAINT CK_BANSACH_TinhTrang CHECK (TinhTrang IN (N'CoSan', N'DangMuon', N'Mat'))
    );
END
GO

-- 10. Bảng PHIEUMUON: Phiếu mượn sách tại quầy
IF OBJECT_ID(N'dbo.PHIEUMUON', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PHIEUMUON (
        MaPM      VARCHAR(20)  NOT NULL,
        MaDG      VARCHAR(15)  NOT NULL,
        MaNV      VARCHAR(15)  NOT NULL,
        NgayMuon  DATE         NOT NULL CONSTRAINT DF_PHIEUMUON_NgayMuon DEFAULT CAST(GETDATE() AS DATE),
        HanTra    DATE         NOT NULL,
        TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_PHIEUMUON_TrangThai DEFAULT N'DangMuon',
        CONSTRAINT PK_PHIEUMUON PRIMARY KEY (MaPM),
        CONSTRAINT CK_PHIEUMUON_TrangThai CHECK (TrangThai IN (N'DangMuon', N'HoanTat')),
        CONSTRAINT CK_PHIEUMUON_HanTra CHECK (HanTra >= NgayMuon)
    );
END
GO

-- 11. Bảng CHITIETPHIEUMUON: Chi tiết từng cuốn trong phiếu (hỗ trợ trả lẻ từng cuốn)
IF OBJECT_ID(N'dbo.CHITIETPHIEUMUON', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CHITIETPHIEUMUON (
        MaCTPM        INT          IDENTITY(1,1) NOT NULL,
        MaPM          VARCHAR(20)  NOT NULL,
        MaBanSach     VARCHAR(25)  NOT NULL,
        NgayTraThucTe DATE         NULL,
        TinhTrangTra  NVARCHAR(20) NOT NULL CONSTRAINT DF_CTPM_TinhTrang DEFAULT N'ChuaTra',
        CONSTRAINT PK_CHITIETPHIEUMUON PRIMARY KEY (MaCTPM),
        CONSTRAINT CK_CTPM_TinhTrang CHECK (TinhTrangTra IN (N'ChuaTra', N'DaTra', N'QuaHan', N'MatSach'))
    );
END
GO

-- 12. Bảng PHIEUPHAT: Phiếu phạt quá hạn & bồi thường mất sách
IF OBJECT_ID(N'dbo.PHIEUPHAT', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PHIEUPHAT (
        MaPhieuPhat        INT            IDENTITY(1,1) NOT NULL,
        MaCTPM             INT            NOT NULL,
        MaDG               VARCHAR(15)    NOT NULL,
        LoaiPhat           NVARCHAR(20)   NOT NULL,
        SoNgayTre          INT            NOT NULL CONSTRAINT DF_PHIEUPHAT_NgayTre DEFAULT 0,
        SoTienPhat         DECIMAL(12, 0) NOT NULL,
        LyDo               NVARCHAR(255)  NULL,
        TrangThaiThanhToan NVARCHAR(20)   NOT NULL CONSTRAINT DF_PHIEUPHAT_TT DEFAULT N'ChuaThanhToan',
        NgayLap            DATETIME       NOT NULL CONSTRAINT DF_PHIEUPHAT_NgayLap DEFAULT GETDATE(),
        CONSTRAINT PK_PHIEUPHAT PRIMARY KEY (MaPhieuPhat),
        CONSTRAINT CK_PHIEUPHAT_Loai CHECK (LoaiPhat IN (N'QuaHan', N'MatSach')),
        CONSTRAINT CK_PHIEUPHAT_NgayTre CHECK (SoNgayTre >= 0),
        CONSTRAINT CK_PHIEUPHAT_Tien CHECK (SoTienPhat >= 0),
        CONSTRAINT CK_PHIEUPHAT_TT CHECK (TrangThaiThanhToan IN (N'ChuaThanhToan', N'DaThanhToan'))
    );
END
GO

-- ============================================================================
-- PHẦN 2: THÊM KHÓA NGOẠI BẰNG ALTER TABLE (KHÔNG DÙNG ON DELETE CASCADE)
-- ============================================================================

-- Khóa ngoại NHANVIEN -> TAIKHOAN
IF OBJECT_ID(N'dbo.FK_NHANVIEN_TAIKHOAN', N'F') IS NULL
    ALTER TABLE dbo.NHANVIEN
    ADD CONSTRAINT FK_NHANVIEN_TAIKHOAN FOREIGN KEY (MaTK) REFERENCES dbo.TAIKHOAN(MaTK);

-- Khóa ngoại DOCGIA -> TAIKHOAN
IF OBJECT_ID(N'dbo.FK_DOCGIA_TAIKHOAN', N'F') IS NULL
    ALTER TABLE dbo.DOCGIA
    ADD CONSTRAINT FK_DOCGIA_TAIKHOAN FOREIGN KEY (MaTK) REFERENCES dbo.TAIKHOAN(MaTK);

-- Khóa ngoại DAUSACH -> THELOAI, TACGIA, NHAXUATBAN
IF OBJECT_ID(N'dbo.FK_DAUSACH_THELOAI', N'F') IS NULL
    ALTER TABLE dbo.DAUSACH
    ADD CONSTRAINT FK_DAUSACH_THELOAI FOREIGN KEY (MaTheLoai) REFERENCES dbo.THELOAI(MaTheLoai);

IF OBJECT_ID(N'dbo.FK_DAUSACH_TACGIA', N'F') IS NULL
    ALTER TABLE dbo.DAUSACH
    ADD CONSTRAINT FK_DAUSACH_TACGIA FOREIGN KEY (MaTacGia) REFERENCES dbo.TACGIA(MaTacGia);

IF OBJECT_ID(N'dbo.FK_DAUSACH_NHAXUATBAN', N'F') IS NULL
    ALTER TABLE dbo.DAUSACH
    ADD CONSTRAINT FK_DAUSACH_NHAXUATBAN FOREIGN KEY (MaNXB) REFERENCES dbo.NHAXUATBAN(MaNXB);

-- Khóa ngoại BANSACH -> DAUSACH
IF OBJECT_ID(N'dbo.FK_BANSACH_DAUSACH', N'F') IS NULL
    ALTER TABLE dbo.BANSACH
    ADD CONSTRAINT FK_BANSACH_DAUSACH FOREIGN KEY (MaDauSach) REFERENCES dbo.DAUSACH(MaDauSach);

-- Khóa ngoại PHIEUMUON -> DOCGIA, NHANVIEN
IF OBJECT_ID(N'dbo.FK_PHIEUMUON_DOCGIA', N'F') IS NULL
    ALTER TABLE dbo.PHIEUMUON
    ADD CONSTRAINT FK_PHIEUMUON_DOCGIA FOREIGN KEY (MaDG) REFERENCES dbo.DOCGIA(MaDG);

IF OBJECT_ID(N'dbo.FK_PHIEUMUON_NHANVIEN', N'F') IS NULL
    ALTER TABLE dbo.PHIEUMUON
    ADD CONSTRAINT FK_PHIEUMUON_NHANVIEN FOREIGN KEY (MaNV) REFERENCES dbo.NHANVIEN(MaNV);

-- Khóa ngoại CHITIETPHIEUMUON -> PHIEUMUON, BANSACH
IF OBJECT_ID(N'dbo.FK_CTPM_PHIEUMUON', N'F') IS NULL
    ALTER TABLE dbo.CHITIETPHIEUMUON
    ADD CONSTRAINT FK_CTPM_PHIEUMUON FOREIGN KEY (MaPM) REFERENCES dbo.PHIEUMUON(MaPM);

IF OBJECT_ID(N'dbo.FK_CTPM_BANSACH', N'F') IS NULL
    ALTER TABLE dbo.CHITIETPHIEUMUON
    ADD CONSTRAINT FK_CTPM_BANSACH FOREIGN KEY (MaBanSach) REFERENCES dbo.BANSACH(MaBanSach);

-- Khóa ngoại PHIEUPHAT -> CHITIETPHIEUMUON, DOCGIA
IF OBJECT_ID(N'dbo.FK_PHIEUPHAT_CTPM', N'F') IS NULL
    ALTER TABLE dbo.PHIEUPHAT
    ADD CONSTRAINT FK_PHIEUPHAT_CTPM FOREIGN KEY (MaCTPM) REFERENCES dbo.CHITIETPHIEUMUON(MaCTPM);

IF OBJECT_ID(N'dbo.FK_PHIEUPHAT_DOCGIA', N'F') IS NULL
    ALTER TABLE dbo.PHIEUPHAT
    ADD CONSTRAINT FK_PHIEUPHAT_DOCGIA FOREIGN KEY (MaDG) REFERENCES dbo.DOCGIA(MaDG);
GO

-- ============================================================================
-- PHẦN 3: CHỈ MỤC DUY NHẤT (1 - 0..1 CHO MaTK) & CHỈ MỤC TRA CỨU NHANH
-- ============================================================================

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_NHANVIEN_MaTK' AND object_id = OBJECT_ID(N'dbo.NHANVIEN'))
    CREATE UNIQUE INDEX UQ_NHANVIEN_MaTK ON dbo.NHANVIEN(MaTK) WHERE MaTK IS NOT NULL;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_DOCGIA_MaTK' AND object_id = OBJECT_ID(N'dbo.DOCGIA'))
    CREATE UNIQUE INDEX UQ_DOCGIA_MaTK ON dbo.DOCGIA(MaTK) WHERE MaTK IS NOT NULL;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DAUSACH_TheLoai' AND object_id = OBJECT_ID(N'dbo.DAUSACH'))
    CREATE INDEX IX_DAUSACH_TheLoai ON dbo.DAUSACH(MaTheLoai);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_BANSACH_DauSach_TinhTrang' AND object_id = OBJECT_ID(N'dbo.BANSACH'))
    CREATE INDEX IX_BANSACH_DauSach_TinhTrang ON dbo.BANSACH(MaDauSach, TinhTrang);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PHIEUMUON_MaDG_TrangThai' AND object_id = OBJECT_ID(N'dbo.PHIEUMUON'))
    CREATE INDEX IX_PHIEUMUON_MaDG_TrangThai ON dbo.PHIEUMUON(MaDG, TrangThai);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CTPM_MaPM_TinhTrang' AND object_id = OBJECT_ID(N'dbo.CHITIETPHIEUMUON'))
    CREATE INDEX IX_CTPM_MaPM_TinhTrang ON dbo.CHITIETPHIEUMUON(MaPM, TinhTrangTra);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PHIEUPHAT_MaDG_TT' AND object_id = OBJECT_ID(N'dbo.PHIEUPHAT'))
    CREATE INDEX IX_PHIEUPHAT_MaDG_TT ON dbo.PHIEUPHAT(MaDG, TrangThaiThanhToan);
GO

-- ============================================================================
-- PHẦN 4: CHÈN DỮ LIỆU MẪU BAN ĐẦU
-- Lưu ý: Chưa chèn tài khoản Admin/Staff vì mật khẩu được băm bằng PBKDF2
--        trong C# khi khởi chạy ứng dụng lần đầu.
-- ============================================================================

-- 4.1. Quy định mặc định (tối đa 5 cuốn, hạn 14 ngày, phạt 5.000đ/ngày, đền 100% giá bìa)
IF NOT EXISTS (SELECT 1 FROM dbo.QUYDINH WHERE MaQuyDinh = 1)
BEGIN
    INSERT INTO dbo.QUYDINH (MaQuyDinh, SoSachMuonToiDa, SoNgayMuonToiDa, MucPhatMoiNgay, TyLeBoiThuongMatSach)
    VALUES (1, 5, 14, 5000, 1.00);
END
GO

-- 4.2. 5 Thể loại
IF NOT EXISTS (SELECT 1 FROM dbo.THELOAI)
BEGIN
    INSERT INTO dbo.THELOAI (MaTheLoai, TenTheLoai, MoTa) VALUES
        ('TL01', N'Công nghệ thông tin', N'Lập trình, kiến trúc phần mềm, cơ sở dữ liệu'),
        ('TL02', N'Văn học Việt Nam',    N'Tiểu thuyết, truyện dài, truyện ngắn Việt Nam'),
        ('TL03', N'Kinh tế - Kỹ năng',   N'Kỹ năng sống, giao tiếp, quản trị'),
        ('TL04', N'Khoa học - Lịch sử',  N'Khoa học thường thức, lịch sử nhân loại'),
        ('TL05', N'Văn học nước ngoài',  N'Tiểu thuyết kinh điển và hiện đại quốc tế');
END
GO

-- 4.3. 6 Tác giả
IF NOT EXISTS (SELECT 1 FROM dbo.TACGIA)
BEGIN
    INSERT INTO dbo.TACGIA (MaTacGia, TenTacGia, TieuSu) VALUES
        ('TG01', N'Nguyễn Nhật Ánh',   N'Nhà văn Việt Nam nổi tiếng với tác phẩm tuổi học trò'),
        ('TG02', N'Robert C. Martin',  N'Chuyên gia kỹ nghệ phần mềm, tác giả Clean Code và Clean Architecture'),
        ('TG03', N'Dale Carnegie',     N'Nhà văn và diễn giả người Mỹ về nghệ thuật giao tiếp'),
        ('TG04', N'Yuval Noah Harari', N'Nhà sử học người Israel, tác giả Sapiens'),
        ('TG05', N'Paulo Coelho',      N'Tiểu thuyết gia Brazil, tác giả Nhà Giả Kim'),
        ('TG06', N'Tô Hoài',           N'Nhà văn Việt Nam, tác giả Dế Mèn Phiêu Lưu Ký');
END
GO

-- 4.4. 4 Nhà xuất bản
IF NOT EXISTS (SELECT 1 FROM dbo.NHAXUATBAN)
BEGIN
    INSERT INTO dbo.NHAXUATBAN (MaNXB, TenNXB, DiaChi, SoDienThoai) VALUES
        ('NXB01', N'NXB Trẻ',               N'161B Lý Chính Thắng, Q.3, TP.HCM', '02839316289'),
        ('NXB02', N'NXB Khoa Học Kỹ Thuật', N'70 Trần Hưng Đạo, Hà Nội',         '02438220686'),
        ('NXB03', N'NXB Kim Đồng',          N'55 Quang Trung, Hà Nội',           '02439434730'),
        ('NXB04', N'NXB Tổng Hợp TP.HCM',   N'62 Nguyễn Thị Minh Khai, Q.1',     '02838225340');
END
GO

-- 4.5. 7 Đầu sách & 20 Bản sách vật lý (khớp tuyệt đối SoLuongTong = SoLuongSanSang)
IF NOT EXISTS (SELECT 1 FROM dbo.DAUSACH)
BEGIN
    INSERT INTO dbo.DAUSACH (MaDauSach, TenSach, MaTheLoai, MaTacGia, MaNXB, NamXuatBan, GiaBia, MoTa, SoLuongTong, SoLuongSanSang) VALUES
        ('TL01.001', N'Clean Code - Mã sạch',             'TL01', 'TG02', 'NXB02', 2021, 250000, N'Hướng dẫn viết mã nguồn sạch, dễ bảo trì',                4, 4),
        ('TL01.002', N'Clean Architecture',               'TL01', 'TG02', 'NXB02', 2022, 280000, N'Nguyên lý thiết kế kiến trúc phần mềm bền vững',          3, 3),
        ('TL02.001', N'Mắt Biếc',                         'TL02', 'TG01', 'NXB01', 2019, 110000, N'Tiểu thuyết tình cảm lãng mạn của Nguyễn Nhật Ánh',       3, 3),
        ('TL02.002', N'Dế Mèn Phiêu Lưu Ký',              'TL02', 'TG06', 'NXB03', 2020,  85000, N'Tác phẩm văn học thiếu nhi kinh điển Việt Nam',           2, 2),
        ('TL03.001', N'Đắc Nhân Tâm',                     'TL03', 'TG03', 'NXB04', 2021,  95000, N'Nghệ thuật thu phục lòng người và giao tiếp hiệu quả',    3, 3),
        ('TL04.001', N'Sapiens - Lược sử loài người',     'TL04', 'TG04', 'NXB01', 2022, 210000, N'Khái quát lịch sử tiến hóa và phát triển của nhân loại',  3, 3),
        ('TL05.001', N'Nhà Giả Kim',                      'TL05', 'TG05', 'NXB01', 2020,  79000, N'Hành trình theo đuổi vận mệnh của chàng chăn cừu Santiago', 2, 2);

    INSERT INTO dbo.BANSACH (MaBanSach, MaDauSach, TinhTrang, NgayNhap) VALUES
        ('TL01.001.01', 'TL01.001', N'CoSan', '20250115'),
        ('TL01.001.02', 'TL01.001', N'CoSan', '20250115'),
        ('TL01.001.03', 'TL01.001', N'CoSan', '20250115'),
        ('TL01.001.04', 'TL01.001', N'CoSan', '20250610'),
        ('TL01.002.01', 'TL01.002', N'CoSan', '20250220'),
        ('TL01.002.02', 'TL01.002', N'CoSan', '20250220'),
        ('TL01.002.03', 'TL01.002', N'CoSan', '20250220'),
        ('TL02.001.01', 'TL02.001', N'CoSan', '20250120'),
        ('TL02.001.02', 'TL02.001', N'CoSan', '20250120'),
        ('TL02.001.03', 'TL02.001', N'CoSan', '20250120'),
        ('TL02.002.01', 'TL02.002', N'CoSan', '20250305'),
        ('TL02.002.02', 'TL02.002', N'CoSan', '20250305'),
        ('TL03.001.01', 'TL03.001', N'CoSan', '20250312'),
        ('TL03.001.02', 'TL03.001', N'CoSan', '20250312'),
        ('TL03.001.03', 'TL03.001', N'CoSan', '20250312'),
        ('TL04.001.01', 'TL04.001', N'CoSan', '20250401'),
        ('TL04.001.02', 'TL04.001', N'CoSan', '20250401'),
        ('TL04.001.03', 'TL04.001', N'CoSan', '20250401'),
        ('TL05.001.01', 'TL05.001', N'CoSan', '20250518'),
        ('TL05.001.02', 'TL05.001', N'CoSan', '20250518');
END
GO

-- 4.6. 5 Độc giả mẫu (chưa gắn tài khoản đăng nhập - có thể cấp hoặc tạo độc giả mới kèm tài khoản trên phần mềm)
IF NOT EXISTS (SELECT 1 FROM dbo.DOCGIA)
BEGIN
    INSERT INTO dbo.DOCGIA (MaDG, MaTK, HoTen, NgaySinh, SoDienThoai, DiaChi, NgayDangKy, TrangThaiThe) VALUES
        ('DG001', NULL, N'Nguyễn Văn An',      '20030412', '0912345001', N'Quận 1, TP.HCM',     '20251001', N'HoatDong'),
        ('DG002', NULL, N'Phạm Thị Bích Ngọc', '20020925', '0912345002', N'Quận 5, TP.HCM',     '20251015', N'HoatDong'),
        ('DG003', NULL, N'Lê Minh Khôi',       '20011203', '0912345003', N'Quận 10, TP.HCM',    '20251101', N'HoatDong'),
        ('DG004', NULL, N'Võ Hoàng Yến',       '20040619', '0912345004', N'TP. Thủ Đức, TP.HCM','20251201', N'HoatDong'),
        ('DG005', NULL, N'Đặng Quốc Huy',      '20000228', '0912345005', N'Gò Vấp, TP.HCM',     '20250901', N'Khoa');
END
GO

-- Kiểm tra nhanh số dòng của 12 bảng sau khi chạy
SELECT N'QUYDINH'          AS TenBang, COUNT(*) AS SoDong FROM dbo.QUYDINH
UNION ALL SELECT N'TAIKHOAN',          COUNT(*) FROM dbo.TAIKHOAN
UNION ALL SELECT N'NHANVIEN',          COUNT(*) FROM dbo.NHANVIEN
UNION ALL SELECT N'DOCGIA',            COUNT(*) FROM dbo.DOCGIA
UNION ALL SELECT N'THELOAI',           COUNT(*) FROM dbo.THELOAI
UNION ALL SELECT N'TACGIA',            COUNT(*) FROM dbo.TACGIA
UNION ALL SELECT N'NHAXUATBAN',        COUNT(*) FROM dbo.NHAXUATBAN
UNION ALL SELECT N'DAUSACH',           COUNT(*) FROM dbo.DAUSACH
UNION ALL SELECT N'BANSACH',           COUNT(*) FROM dbo.BANSACH
UNION ALL SELECT N'PHIEUMUON',         COUNT(*) FROM dbo.PHIEUMUON
UNION ALL SELECT N'CHITIETPHIEUMUON',  COUNT(*) FROM dbo.CHITIETPHIEUMUON
UNION ALL SELECT N'PHIEUPHAT',         COUNT(*) FROM dbo.PHIEUPHAT;
GO
