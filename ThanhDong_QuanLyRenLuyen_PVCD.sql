-- ===================================================================================
-- TRƯỜNG ĐẠI HỌC THÀNH ĐÔNG
-- ĐỀ TÀI: HỆ THỐNG QUẢN LÝ, CHẤM ĐIỂM RÈN LUYỆN VÀ TÍNH GIỜ PHỤC VỤ CỘNG ĐỒNG
-- TÍCH HỢP AI HỖ TRỢ KIỂM DUYỆT MINH CHỨNG CHO SINH VIÊN
-- TÊN CSDL: ThanhDong_QuanLyRenLuyen_PVCD (18 BẢNG TIẾNG VIỆT CHUẨN ĐẶC TẢ)
-- ===================================================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'ThanhDong_QuanLyRenLuyen_PVCD')
BEGIN
    CREATE DATABASE ThanhDong_QuanLyRenLuyen_PVCD COLLATE Vietnamese_CI_AS;
END
GO

USE ThanhDong_QuanLyRenLuyen_PVCD;
GO

-- 1. BẢNG KHOA
IF OBJECT_ID(N'KHOA', N'U') IS NULL
CREATE TABLE KHOA (
    MaKhoa VARCHAR(20) PRIMARY KEY,
    TenKhoa NVARCHAR(150) NOT NULL,
    SoDienThoai VARCHAR(20) NULL,
    Email VARCHAR(100) NULL,
    NgayTao DATETIME DEFAULT GETDATE()
);
GO

-- 2. BẢNG CHUYÊN NGÀNH
IF OBJECT_ID(N'CHUYEN_NGANH', N'U') IS NULL
CREATE TABLE CHUYEN_NGANH (
    MaChuyenNganh VARCHAR(20) PRIMARY KEY,
    TenChuyenNganh NVARCHAR(150) NOT NULL,
    MaKhoa VARCHAR(20) NOT NULL,
    CONSTRAINT FK_ChuyenNganh_Khoa FOREIGN KEY (MaKhoa) REFERENCES KHOA(MaKhoa)
);
GO

-- 3. BẢNG VAI TRÒ
IF OBJECT_ID(N'VAI_TRO', N'U') IS NULL
CREATE TABLE VAI_TRO (
    MaVaiTro VARCHAR(50) PRIMARY KEY, -- 'Student', 'ActivityManager', 'Approver', 'Admin'
    TenVaiTro NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255) NULL
);
GO

-- 4. BẢNG CÂU LẠC BỘ
IF OBJECT_ID(N'CAU_LAC_BO', N'U') IS NULL
CREATE TABLE CAU_LAC_BO (
    MaCLB INT IDENTITY(1,1) PRIMARY KEY,
    TenCLB NVARCHAR(150) NOT NULL,
    MoTa NVARCHAR(500) NULL,
    NgayThanhLap DATETIME DEFAULT GETDATE(),
    TrangThaiHoatDong BIT NOT NULL DEFAULT 1
);
GO

-- 5. BẢNG LỚP HÀNH CHÍNH
IF OBJECT_ID(N'LOP_HANH_CHINH', N'U') IS NULL
CREATE TABLE LOP_HANH_CHINH (
    MaLop VARCHAR(20) PRIMARY KEY,
    TenLop NVARCHAR(100) NOT NULL,
    KhoaHoc NVARCHAR(50) NOT NULL, -- Ví dụ: K14, K15
    MaChuyenNganh VARCHAR(20) NOT NULL,
    MaCoVanHocTap INT NULL, -- FK trỏ tới NGUOI_DUNG
    CONSTRAINT FK_Lop_ChuyenNganh FOREIGN KEY (MaChuyenNganh) REFERENCES CHUYEN_NGANH(MaChuyenNganh)
);
GO

-- 6. BẢNG NGƯỜI DÙNG (TÀI KHOẢN TOÀN HỆ THỐNG - RBAC 4 VAI TRÒ)
IF OBJECT_ID(N'NGUOI_DUNG', N'U') IS NULL
CREATE TABLE NGUOI_DUNG (
    MaNguoiDung INT IDENTITY(1,1) PRIMARY KEY,
    MaDinhDanh VARCHAR(50) NOT NULL UNIQUE, -- Mã SV hoặc Mã Giảng viên/Cán bộ
    MatKhauMaHoa NVARCHAR(255) NOT NULL,   -- BCrypt hash
    HoTen NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    SoDienThoai VARCHAR(20) NULL,
    AnhDaiDien NVARCHAR(500) NULL,
    MaVaiTro VARCHAR(50) NOT NULL DEFAULT 'Student',
    LoaiQuanLyPhu VARCHAR(50) NULL,        -- 'BanCanSu', 'CoVanHocTap', 'BanChuNhiemCLB'
    MaLop VARCHAR(20) NULL,
    MaCLBQuanLy INT NULL,
    DaDuyetQuyen BIT NOT NULL DEFAULT 1,    -- ActivityManager cần Admin duyệt kích hoạt
    TrangThaiHoatDong BIT NOT NULL DEFAULT 1,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_NguoiDung_VaiTro FOREIGN KEY (MaVaiTro) REFERENCES VAI_TRO(MaVaiTro),
    CONSTRAINT FK_NguoiDung_Lop FOREIGN KEY (MaLop) REFERENCES LOP_HANH_CHINH(MaLop),
    CONSTRAINT FK_NguoiDung_CLB FOREIGN KEY (MaCLBQuanLy) REFERENCES CAU_LAC_BO(MaCLB)
);
GO

-- Thêm Foreign Key từ LOP_HANH_CHINH tới NGUOI_DUNG cho Cố vấn học tập
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Lop_CoVanHocTap')
BEGIN
    ALTER TABLE LOP_HANH_CHINH ADD CONSTRAINT FK_Lop_CoVanHocTap 
    FOREIGN KEY (MaCoVanHocTap) REFERENCES NGUOI_DUNG(MaNguoiDung);
END
GO

-- 7. BẢNG HỌC KỲ (CÓ CỜ ĐÃ KHÓA SỔ)
IF OBJECT_ID(N'HOC_KY', N'U') IS NULL
CREATE TABLE HOC_KY (
    MaHocKy INT IDENTITY(1,1) PRIMARY KEY,
    TenHocKy NVARCHAR(100) NOT NULL, -- Ví dụ: Học kỳ 1 Năm học 2025-2026
    NamHoc NVARCHAR(50) NOT NULL,    -- 2025-2026
    ThuTuHocKy INT NOT NULL,         -- 1, 2, 3
    NgayBatDau DATETIME NOT NULL,
    NgayKetThuc DATETIME NOT NULL,
    HanSinhVienNop DATETIME NOT NULL,
    HanLopDuyet DATETIME NOT NULL,
    HanCVHTDuyet DATETIME NOT NULL,
    DaKhoaSo BIT NOT NULL DEFAULT 0, -- Khóa sổ học kỳ (ngăn chặn mọi chỉnh sửa)
    NgayKhoaSo DATETIME NULL,
    NguoiKhoaSoId INT NULL,
    CONSTRAINT FK_HocKy_NguoiKhoaSo FOREIGN KEY (NguoiKhoaSoId) REFERENCES NGUOI_DUNG(MaNguoiDung)
);
GO

-- 8. BẢNG NHÓM TIÊU CHÍ (5 NHÓM LỚN THEO QUY CHẾ ĐH THÀNH ĐÔNG - TỔNG 100Đ)
IF OBJECT_ID(N'NHOM_TIEU_CHI', N'U') IS NULL
CREATE TABLE NHOM_TIEU_CHI (
    MaNhom INT IDENTITY(1,1) PRIMARY KEY,
    ThuTu INT NOT NULL,              -- 1 đến 5
    TenNhom NVARCHAR(255) NOT NULL,
    DiemToiDa INT NOT NULL,          -- MaxScore trần từng nhóm (20, 25, 20, 25, 10)
    MoTa NVARCHAR(500) NULL,
    KichHoat BIT NOT NULL DEFAULT 1
);
GO

-- 9. BẢNG MỤC TIÊU CHI (MỤC CON TRONG TỪNG NHÓM)
IF OBJECT_ID(N'MUC_TIEU_CHI', N'U') IS NULL
CREATE TABLE MUC_TIEU_CHI (
    MaMuc INT IDENTITY(1,1) PRIMARY KEY,
    MaNhom INT NOT NULL,
    KyHieuMuc VARCHAR(50) NOT NULL,  -- TC1.1, TC1.2, TC4.1...
    TenMuc NVARCHAR(350) NOT NULL,
    DiemToiDaMuc INT NOT NULL,
    DiemMacDinh INT NOT NULL DEFAULT 0,
    BatBuocMinhChung BIT NOT NULL DEFAULT 0, -- 1: bắt buộc đính kèm minh chứng
    HuongDanMinhChung NVARCHAR(500) NULL,
    LoaiMinhChungGoiY NVARCHAR(100) NULL,    -- 'BangDiem', 'ChungChi', 'HienMau', 'GiayKhen', 'HoatDong'
    KichHoat BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_MucTC_Nhom FOREIGN KEY (MaNhom) REFERENCES NHOM_TIEU_CHI(MaNhom)
);
GO

-- 10. BẢNG PHIẾU RÈN LUYỆN (DUYỆT 3 CẤP & KHỐNG CHẾ ĐIỂM)
IF OBJECT_ID(N'PHIEU_REN_LUYEN', N'U') IS NULL
CREATE TABLE PHIEU_REN_LUYEN (
    MaPhieu INT IDENTITY(1,1) PRIMARY KEY,
    MaSinhVien INT NOT NULL,
    MaHocKy INT NOT NULL,
    DiemGPA FLOAT NULL,                      -- Điểm trung bình học kỳ hệ 4.0
    TongDiemSinhVienCham INT NOT NULL DEFAULT 0,
    TongDiemLopDuyet INT NOT NULL DEFAULT 0,
    TongDiemCVHTDuyet INT NOT NULL DEFAULT 0,
    TongDiemChinhThuc INT NOT NULL DEFAULT 0, -- Điểm cấp Trường chốt
    XepLoaiRenLuyen NVARCHAR(50) NULL,       -- 'XuatSac', 'Tot', 'Kha', 'TrungBinh', 'Yeu', 'Kem'
    TrangThaiPhieu NVARCHAR(50) NOT NULL DEFAULT 'Nhap',
    -- 'Nhap', 'ChoLopDuyet', 'ChoCVHTDuyet', 'ChoTruongDuyet', 'DaDuyet', 'BiTraLai'
    LyDoTraLai NVARCHAR(500) NULL,
    NgaySinhVienNop DATETIME NULL,
    NgayLopDuyet DATETIME NULL,
    NguoiLopDuyetId INT NULL,
    NgayCVHTDuyet DATETIME NULL,
    NguoiCVHTDuyetId INT NULL,
    NgayTruongDuyet DATETIME NULL,
    NguoiTruongDuyetId INT NULL,
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT FK_Phieu_SinhVien FOREIGN KEY (MaSinhVien) REFERENCES NGUOI_DUNG(MaNguoiDung),
    CONSTRAINT FK_Phieu_HocKy FOREIGN KEY (MaHocKy) REFERENCES HOC_KY(MaHocKy),
    CONSTRAINT UQ_Phieu_SV_HocKy UNIQUE (MaSinhVien, MaHocKy)
);
GO

-- 11. BẢNG CHI TIẾT PHIẾU RÈN LUYỆN (LƯU MINH CHỨNG & AI OCR TIỀN KIỂM)
IF OBJECT_ID(N'CHI_TIET_PHIEU_RL', N'U') IS NULL
CREATE TABLE CHI_TIET_PHIEU_RL (
    MaChiTiet INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieu INT NOT NULL,
    MaMuc INT NOT NULL,
    DiemSinhVien INT NOT NULL DEFAULT 0,
    DiemLop INT NOT NULL DEFAULT 0,
    DiemCVHT INT NOT NULL DEFAULT 0,
    DiemTruong INT NOT NULL DEFAULT 0,
    
    -- File Minh Chứng
    DuongDanMinhChung NVARCHAR(500) NULL,
    TenFileGoc NVARCHAR(255) NULL,
    MaBamTepMinhChung VARCHAR(64) NULL,      -- Mã băm SHA-256 chống trùng toàn trường

    -- Báo cáo trích xuất AI OCR từ Gemini Vision
    DuLieuTrichXuatAI NVARCHAR(500) NULL,    -- Họ tên, MSSV, GPA, Chứng chỉ đọc được
    DiemGoiYTuAI INT NULL,
    DoTinCayAI FLOAT NULL,                   -- 0.0 đến 1.0
    KhopThongTinAI BIT NULL,
    CanhBaoAI NVARCHAR(500) NULL,
    PhatHienTrungLapAI BIT NOT NULL DEFAULT 0,
    JsonRawAI NVARCHAR(MAX) NULL,
    NgayQuetAI DATETIME NULL,
    GhiChu NVARCHAR(300) NULL,

    CONSTRAINT FK_CTP_Phieu FOREIGN KEY (MaPhieu) REFERENCES PHIEU_REN_LUYEN(MaPhieu) ON DELETE CASCADE,
    CONSTRAINT FK_CTP_Muc FOREIGN KEY (MaMuc) REFERENCES MUC_TIEU_CHI(MaMuc)
);
CREATE NONCLUSTERED INDEX IX_CTP_SHA256 ON CHI_TIET_PHIEU_RL(MaBamTepMinhChung);
GO

-- 12. BẢNG ĐIỂM ĐIỀU CHỈNH (KHEN THƯỞNG / KỶ LUẬT TỪ PHÒNG CTSV)
IF OBJECT_ID(N'DIEM_DIEU_CHINH', N'U') IS NULL
CREATE TABLE DIEM_DIEU_CHINH (
    MaDieuChinh INT IDENTITY(1,1) PRIMARY KEY,
    MaSinhVien INT NOT NULL,
    MaHocKy INT NOT NULL,
    MaNhom INT NOT NULL,
    LoaiDieuChinh NVARCHAR(50) NOT NULL,     -- 'KhenThuong' (dương) hoặc 'KyLuat' (âm)
    SoDiem INT NOT NULL,
    LyDo NVARCHAR(500) NOT NULL,
    SoQuyetDinh NVARCHAR(255) NULL,
    NguoiTaoId INT NOT NULL,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_DDC_SinhVien FOREIGN KEY (MaSinhVien) REFERENCES NGUOI_DUNG(MaNguoiDung),
    CONSTRAINT FK_DDC_HocKy FOREIGN KEY (MaHocKy) REFERENCES HOC_KY(MaHocKy),
    CONSTRAINT FK_DDC_Nhom FOREIGN KEY (MaNhom) REFERENCES NHOM_TIEU_CHI(MaNhom),
    CONSTRAINT FK_DDC_NguoiTao FOREIGN KEY (NguoiTaoId) REFERENCES NGUOI_DUNG(MaNguoiDung)
);
GO

-- 13. BẢNG KHIẾU NẠI ĐIỂM RÈN LUYỆN
IF OBJECT_ID(N'KHIEU_NAI', N'U') IS NULL
CREATE TABLE KHIEU_NAI (
    MaKhieuNai INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieu INT NOT NULL,
    MaSinhVien INT NOT NULL,
    MaMuc INT NULL,
    TieuDe NVARCHAR(255) NOT NULL,
    NoiDungKhieuNai NVARCHAR(MAX) NOT NULL,
    TepDinhKemUrl NVARCHAR(500) NULL,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT 'MoiGui', -- 'MoiGui', 'DangXuLy', 'ChapNhan', 'TuChoi'
    NoiDungPhanHoi NVARCHAR(MAX) NULL,
    NguoiXuLyId INT NULL,
    NgayGui DATETIME NOT NULL DEFAULT GETDATE(),
    NgayPhanHoi DATETIME NULL,
    CONSTRAINT FK_KN_Phieu FOREIGN KEY (MaPhieu) REFERENCES PHIEU_REN_LUYEN(MaPhieu),
    CONSTRAINT FK_KN_SinhVien FOREIGN KEY (MaSinhVien) REFERENCES NGUOI_DUNG(MaNguoiDung),
    CONSTRAINT FK_KN_NguoiXuLy FOREIGN KEY (NguoiXuLyId) REFERENCES NGUOI_DUNG(MaNguoiDung)
);
GO

-- 14. BẢNG HOẠT ĐỘNG (PHONG TRÀO / TÌNH NGUYỆN / TÍNH GIỜ PVCĐ)
IF OBJECT_ID(N'HOAT_DONG', N'U') IS NULL
CREATE TABLE HOAT_DONG (
    MaHoatDong INT IDENTITY(1,1) PRIMARY KEY,
    TenHoatDong NVARCHAR(255) NOT NULL,
    MoTa NVARCHAR(MAX) NULL,
    DiaDiem NVARCHAR(255) NOT NULL,
    ThoiGianBatDau DATETIME NOT NULL,
    ThoiGianKetThuc DATETIME NOT NULL,
    HanDangKy DATETIME NOT NULL,
    SoLuongToiDa INT NOT NULL DEFAULT 100,
    DiemDRLQuyDoi INT NOT NULL DEFAULT 0,
    SoGioQuyDinh FLOAT NOT NULL DEFAULT 0.0, -- Định mức giờ Phục Vụ Cộng Đồng (PVCĐ)
    LaHoatDongNgoaiTruong BIT NOT NULL DEFAULT 0,
    MaMuc INT NULL,                          -- Tự động map vào tiêu chí ĐRL tương ứng
    MaHocKy INT NOT NULL,
    NguoiTaoId INT NOT NULL,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT 'MoDangKy', -- 'MoDangKy', 'DongDangKy', 'DangDienRa', 'DaKetThuc', 'DaHuy'
    MaTokenQR NVARCHAR(100) NULL,
    ThoiGianTaoQR DATETIME NULL,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_HD_Muc FOREIGN KEY (MaMuc) REFERENCES MUC_TIEU_CHI(MaMuc),
    CONSTRAINT FK_HD_HocKy FOREIGN KEY (MaHocKy) REFERENCES HOC_KY(MaHocKy),
    CONSTRAINT FK_HD_NguoiTao FOREIGN KEY (NguoiTaoId) REFERENCES NGUOI_DUNG(MaNguoiDung)
);
GO

-- 15. BẢNG THAM GIA HOẠT ĐỘNG (XÁC NHẬN CỘNG GIỜ PVCĐ & TIỀN KIỂM AI NGOÀI TRƯỜNG)
IF OBJECT_ID(N'THAM_GIA_HOAT_DONG', N'U') IS NULL
CREATE TABLE THAM_GIA_HOAT_DONG (
    MaThamGia INT IDENTITY(1,1) PRIMARY KEY,
    MaHoatDong INT NOT NULL,
    MaSinhVien INT NOT NULL,
    ThoiGianDangKy DATETIME NOT NULL DEFAULT GETDATE(),
    ThoiGianCheckIn DATETIME NULL,
    ThoiGianCheckOut DATETIME NULL,
    TrangThaiXacNhan NVARCHAR(50) NOT NULL DEFAULT 'ChuaThamGia', -- 'ChuaThamGia', 'CheckIn', 'HoanThanh', 'Vang'
    MucDoDongGop NVARCHAR(50) NOT NULL DEFAULT 'Dat',             -- 'XuatSac' (x1.2), 'Dat' (x1.0), 'KhongHoanThanh' (0)
    SoGioDuocCong FLOAT NOT NULL DEFAULT 0.0,                     -- Giờ PVCĐ thực nhận
    DiemDRLThucNhan INT NOT NULL DEFAULT 0,

    -- Minh chứng hoạt động ngoài trường
    DuongDanMinhChung NVARCHAR(500) NULL,
    MaBamTepMinhChung VARCHAR(64) NULL,
    DonViToChucNgoaiTruong NVARCHAR(255) NULL,
    KetQuaKiemTraAI NVARCHAR(500) NULL,
    CanhBaoAI NVARCHAR(500) NULL,
    NguoiXacNhanId INT NULL,

    CONSTRAINT FK_TGHD_HoatDong FOREIGN KEY (MaHoatDong) REFERENCES HOAT_DONG(MaHoatDong) ON DELETE CASCADE,
    CONSTRAINT FK_TGHD_SinhVien FOREIGN KEY (MaSinhVien) REFERENCES NGUOI_DUNG(MaNguoiDung),
    CONSTRAINT FK_TGHD_NguoiXacNhan FOREIGN KEY (NguoiXacNhanId) REFERENCES NGUOI_DUNG(MaNguoiDung),
    CONSTRAINT UQ_TGHD_SV_HD UNIQUE (MaHoatDong, MaSinhVien)
);
CREATE NONCLUSTERED INDEX IX_TGHD_SHA256 ON THAM_GIA_HOAT_DONG(MaBamTepMinhChung);
GO

-- 16. BẢNG TÀI LIỆU QUY CHẾ AI (KNOWLEDGE BASE CHO RAG CHATBOT ĐH THÀNH ĐÔNG)
IF OBJECT_ID(N'TAI_LIEU_QUY_CHE_AI', N'U') IS NULL
CREATE TABLE TAI_LIEU_QUY_CHE_AI (
    MaTaiLieu INT IDENTITY(1,1) PRIMARY KEY,
    ChuDe NVARCHAR(200) NOT NULL,
    TieuDeVanBan NVARCHAR(300) NOT NULL,
    SoHieuVanBan NVARCHAR(100) NULL,
    NoiDungTrichDoan NVARCHAR(MAX) NOT NULL,
    TuKhoa NVARCHAR(500) NULL,
    KichHoat BIT NOT NULL DEFAULT 1,
    NgayCapNhat DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- 17. BẢNG LỊCH SỬ CHAT AI (RAG AUDIT LOG)
IF OBJECT_ID(N'LICH_SU_CHAT_AI', N'U') IS NULL
CREATE TABLE LICH_SU_CHAT_AI (
    MaLichSu INT IDENTITY(1,1) PRIMARY KEY,
    MaSinhVien INT NOT NULL,
    CauHoi NVARCHAR(MAX) NOT NULL,
    CauTraLoi NVARCHAR(MAX) NOT NULL,
    DanhSachMaTaiLieuThamKhao NVARCHAR(200) NULL,
    ThoiGian DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_LSCA_SinhVien FOREIGN KEY (MaSinhVien) REFERENCES NGUOI_DUNG(MaNguoiDung)
);
GO

-- 18. BẢNG NHẬT KÝ HỆ THỐNG (SYSTEM AUDIT LOG)
IF OBJECT_ID(N'NHAT_KY_HE_THONG', N'U') IS NULL
CREATE TABLE NHAT_KY_HE_THONG (
    MaNhatKy INT IDENTITY(1,1) PRIMARY KEY,
    MaNguoiDung INT NULL,
    HanhDong NVARCHAR(100) NOT NULL, -- 'DangNhap', 'DuyetPhieu', 'KhoaSo', 'ChotDiem', 'KiemTraAI'
    DoiTuong NVARCHAR(100) NOT NULL, -- 'PHIEU_REN_LUYEN', 'HOC_KY', 'HOAT_DONG'
    MaDoiTuong INT NULL,
    NoiDungChiTiet NVARCHAR(MAX) NULL,
    DiaChiIP VARCHAR(50) NULL,
    ThoiGian DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_NKHT_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES NGUOI_DUNG(MaNguoiDung)
);
GO

-- ===================================================================================
-- SEED DATA MẪU KHỞI TẠO HỆ THỐNG
-- ===================================================================================

-- 1. Vai trò chuẩn
IF NOT EXISTS (SELECT 1 FROM VAI_TRO WHERE MaVaiTro = 'Admin')
BEGIN
    INSERT INTO VAI_TRO (MaVaiTro, TenVaiTro, MoTa) VALUES
    ('Admin', N'Quản trị viên hệ thống', N'Quản lý danh mục, cấu hình, người dùng và nhật ký'),
    ('Approver', N'Cán bộ Phòng GDCT & CTSV', N'Thẩm định, duyệt chốt ĐRL, khóa sổ và xuất báo cáo cấp Trường'),
    ('ActivityManager', N'Ban Cán sự / CVHT / BCN CLB', N'Quản lý duyệt cấp Lớp và xác nhận hoạt động phong trào CLB'),
    ('Student', N'Sinh viên', N'Tự kê khai phiếu ĐRL, nộp minh chứng AI, tích lũy giờ PVCĐ và khiếu nại');
END

-- 2. Khoa & Chuyên ngành & Lớp
IF NOT EXISTS (SELECT 1 FROM KHOA WHERE MaKhoa = 'CNTT')
BEGIN
    INSERT INTO KHOA (MaKhoa, TenKhoa, SoDienThoai, Email) 
    VALUES ('CNTT', N'Khoa Công nghệ Thông tin', '0220.3559.888', 'cntt@thanhdong.edu.vn');
END

IF NOT EXISTS (SELECT 1 FROM CHUYEN_NGANH WHERE MaChuyenNganh = '7480201')
BEGIN
    INSERT INTO CHUYEN_NGANH (MaChuyenNganh, TenChuyenNganh, MaKhoa) 
    VALUES ('7480201', N'Công nghệ thông tin', 'CNTT');
END

IF NOT EXISTS (SELECT 1 FROM LOP_HANH_CHINH WHERE MaLop = 'K14-CNTT01')
BEGIN
    INSERT INTO LOP_HANH_CHINH (MaLop, TenLop, KhoaHoc, MaChuyenNganh) 
    VALUES ('K14-CNTT01', N'Đại học CNTT K14 Lớp 1', 'K14', '7480201');
END

-- 3. Câu lạc bộ
IF NOT EXISTS (SELECT 1 FROM CAU_LAC_BO WHERE TenCLB LIKE N'%Tình nguyện%')
BEGIN
    INSERT INTO CAU_LAC_BO (TenCLB, MoTa, TrangThaiHoatDong)
    VALUES 
    (N'CLB Tình nguyện Hoa Sen ĐH Thành Đông', N'Tổ chức các chiến dịch thiện nguyện, hiến máu nhân đạo và phục vụ cộng đồng', 1),
    (N'CLB Tin học & Sáng tạo Trẻ', N'Tổ chức hội thảo công nghệ, hỗ trợ kỹ thuật và phong trào số', 1);
END

-- 4. Tài khoản mẫu cho 4 vai trò (Mật khẩu mặc định: '123456')
-- BCrypt Hash của '123456': $2a$11$1iK/Yc7uX/R49iUu7m3w5.xJ.vWk5vQeA/T/rO3f2WbFm8.b0Aty6
IF NOT EXISTS (SELECT 1 FROM NGUOI_DUNG WHERE MaDinhDanh = 'admin')
BEGIN
    INSERT INTO NGUOI_DUNG (MaDinhDanh, MatKhauMaHoa, HoTen, Email, SoDienThoai, MaVaiTro, DaDuyetQuyen, TrangThaiHoatDong)
    VALUES ('admin', '$2a$11$1iK/Yc7uX/R49iUu7m3w5.xJ.vWk5vQeA/T/rO3f2WbFm8.b0Aty6', N'Quản trị viên Hệ thống', 'admin@thanhdong.edu.vn', '0912345678', 'Admin', 1, 1);
END

IF NOT EXISTS (SELECT 1 FROM NGUOI_DUNG WHERE MaDinhDanh = 'ctsv01')
BEGIN
    INSERT INTO NGUOI_DUNG (MaDinhDanh, MatKhauMaHoa, HoTen, Email, SoDienThoai, MaVaiTro, DaDuyetQuyen, TrangThaiHoatDong)
    VALUES ('ctsv01', '$2a$11$1iK/Yc7uX/R49iUu7m3w5.xJ.vWk5vQeA/T/rO3f2WbFm8.b0Aty6', N'Nguyễn Văn Thẩm Định (Phòng CTSV)', 'ctsv@thanhdong.edu.vn', '0987654321', 'Approver', 1, 1);
END

IF NOT EXISTS (SELECT 1 FROM NGUOI_DUNG WHERE MaDinhDanh = 'cvht01')
BEGIN
    INSERT INTO NGUOI_DUNG (MaDinhDanh, MatKhauMaHoa, HoTen, Email, SoDienThoai, MaVaiTro, LoaiQuanLyPhu, MaLop, DaDuyetQuyen, TrangThaiHoatDong)
    VALUES ('cvht01', '$2a$11$1iK/Yc7uX/R49iUu7m3w5.xJ.vWk5vQeA/T/rO3f2WbFm8.b0Aty6', N'TS. Trần Cố Vấn', 'covan@thanhdong.edu.vn', '0933112233', 'ActivityManager', 'CoVanHocTap', 'K14-CNTT01', 1, 1);
    
    DECLARE @CvhtId INT = SCOPE_IDENTITY();
    UPDATE LOP_HANH_CHINH SET MaCoVanHocTap = @CvhtId WHERE MaLop = 'K14-CNTT01';
END

IF NOT EXISTS (SELECT 1 FROM NGUOI_DUNG WHERE MaDinhDanh = 'bcs01')
BEGIN
    INSERT INTO NGUOI_DUNG (MaDinhDanh, MatKhauMaHoa, HoTen, Email, SoDienThoai, MaVaiTro, LoaiQuanLyPhu, MaLop, DaDuyetQuyen, TrangThaiHoatDong)
    VALUES ('bcs01', '$2a$11$1iK/Yc7uX/R49iUu7m3w5.xJ.vWk5vQeA/T/rO3f2WbFm8.b0Aty6', N'Lê Thị Lớp Trưởng', 'loptruong@thanhdong.edu.vn', '0944556677', 'ActivityManager', 'BanCanSu', 'K14-CNTT01', 1, 1);
END

IF NOT EXISTS (SELECT 1 FROM NGUOI_DUNG WHERE MaDinhDanh = 'clb01')
BEGIN
    INSERT INTO NGUOI_DUNG (MaDinhDanh, MatKhauMaHoa, HoTen, Email, SoDienThoai, MaVaiTro, LoaiQuanLyPhu, MaCLBQuanLy, DaDuyetQuyen, TrangThaiHoatDong)
    VALUES ('clb01', '$2a$11$1iK/Yc7uX/R49iUu7m3w5.xJ.vWk5vQeA/T/rO3f2WbFm8.b0Aty6', N'Phạm Chủ Nhiệm CLB', 'clbhoasen@thanhdong.edu.vn', '0966778899', 'ActivityManager', 'BanChuNhiemCLB', 1, 1, 1);
END

IF NOT EXISTS (SELECT 1 FROM NGUOI_DUNG WHERE MaDinhDanh = '2110001')
BEGIN
    INSERT INTO NGUOI_DUNG (MaDinhDanh, MatKhauMaHoa, HoTen, Email, SoDienThoai, MaVaiTro, MaLop, DaDuyetQuyen, TrangThaiHoatDong)
    VALUES ('2110001', '$2a$11$1iK/Yc7uX/R49iUu7m3w5.xJ.vWk5vQeA/T/rO3f2WbFm8.b0Aty6', N'Nguyễn Hoàng Long', 'longnh@thanhdong.edu.vn', '0977889900', 'Student', 'K14-CNTT01', 1, 1);
END

-- 5. Học kỳ mẫu
IF NOT EXISTS (SELECT 1 FROM HOC_KY WHERE NamHoc = '2025-2026' AND ThuTuHocKy = 1)
BEGIN
    INSERT INTO HOC_KY (TenHocKy, NamHoc, ThuTuHocKy, NgayBatDau, NgayKetThuc, HanSinhVienNop, HanLopDuyet, HanCVHTDuyet, DaKhoaSo)
    VALUES (N'Học kỳ 1 Năm học 2025 - 2026', '2025-2026', 1, '2025-09-01', '2026-01-20', '2026-01-10 23:59:59', '2026-01-14 23:59:59', '2026-01-18 23:59:59', 0);
END

-- 6. Cây 5 Nhóm Tiêu chí chuẩn theo quy định ĐH Thành Đông (Tổng 100đ)
IF NOT EXISTS (SELECT 1 FROM NHOM_TIEU_CHI WHERE ThuTu = 1)
BEGIN
    INSERT INTO NHOM_TIEU_CHI (ThuTu, TenNhom, DiemToiDa, MoTa)
    VALUES 
    (1, N'Ý thức tham gia học tập', 20, N'Đánh giá tinh thần học tập, kết quả học kỳ, nghiên cứu khoa học và chứng chỉ'),
    (2, N'Ý thức chấp hành nội quy, quy chế, quy định trong nhà trường', 25, N'Đánh giá việc chấp hành nội quy học đường, quy chế thi cử và đóng học phí'),
    (3, N'Ý thức tham gia các hoạt động chính trị, xã hội, văn hóa, thể thao', 20, N'Đánh giá việc tham gia phong trào Đoàn - Hội, văn thể mỹ và hoạt động CLB'),
    (4, N'Ý thức công dân trong quan hệ cộng đồng (Phục vụ cộng đồng)', 25, N'Đánh giá giờ phục vụ cộng đồng, hiến máu, tình nguyện và nghĩa vụ công dân'),
    (5, N'Ý thức và kết quả tham gia phụ trách lớp, các đoàn thể, tổ chức', 10, N'Đánh giá vai trò cán sự lớp, ban chấp hành Đoàn - Hội và thành viên tích cực CLB');
END

-- Mục chi tiết cho 5 nhóm
IF NOT EXISTS (SELECT 1 FROM MUC_TIEU_CHI WHERE KyHieuMuc = 'TC1.1')
BEGIN
    DECLARE @Nhom1 INT = (SELECT MaNhom FROM NHOM_TIEU_CHI WHERE ThuTu = 1);
    DECLARE @Nhom2 INT = (SELECT MaNhom FROM NHOM_TIEU_CHI WHERE ThuTu = 2);
    DECLARE @Nhom3 INT = (SELECT MaNhom FROM NHOM_TIEU_CHI WHERE ThuTu = 3);
    DECLARE @Nhom4 INT = (SELECT MaNhom FROM NHOM_TIEU_CHI WHERE ThuTu = 4);
    DECLARE @Nhom5 INT = (SELECT MaNhom FROM NHOM_TIEU_CHI WHERE ThuTu = 5);

    -- Nhóm 1 (Max 20đ)
    INSERT INTO MUC_TIEU_CHI (MaNhom, KyHieuMuc, TenMuc, DiemToiDaMuc, DiemMacDinh, BatBuocMinhChung, HuongDanMinhChung, LoaiMinhChungGoiY)
    VALUES 
    (@Nhom1, 'TC1.1', N'Ý thức và thái độ trong học tập (Đi học đầy đủ, đúng giờ, chuẩn bị bài)', 5, 5, 0, N'Mặc định 5đ nếu không vi phạm hoặc bị giảng viên nhắc nhở', NULL),
    (@Nhom1, 'TC1.2', N'Kết quả học tập: Điểm trung bình học kỳ (ĐTB >= 3.6: 10đ; 3.2-3.59: 8đ; 2.5-3.19: 6đ; 2.0-2.49: 4đ; < 2.0: 0đ)', 10, 0, 1, N'Bắt buộc tải ảnh chụp/PDF Bảng điểm học kỳ. AI sẽ tự động đọc GPA và gợi ý điểm.', 'BangDiem'),
    (@Nhom1, 'TC1.3', N'Tham gia NCKH, thi tay nghề, Olympic, đạt chứng chỉ tiếng Anh / Tin học chuẩn đầu ra', 5, 0, 1, N'Tải ảnh chứng chỉ ngoại ngữ (TOEIC, IELTS) hoặc quyết định NCKH. AI sẽ đối chiếu họ tên và cấp điểm.', 'ChungChi');

    -- Nhóm 2 (Max 25đ)
    INSERT INTO MUC_TIEU_CHI (MaNhom, KyHieuMuc, TenMuc, DiemToiDaMuc, DiemMacDinh, BatBuocMinhChung, HuongDanMinhChung, LoaiMinhChungGoiY)
    VALUES 
    (@Nhom2, 'TC2.1', N'Chấp hành nghiêm chỉnh nội quy, quy chế đào tạo và quy chế thi cử', 15, 15, 0, N'Mặc định 15đ, trừ điểm nếu vi phạm quy chế thi hoặc kỷ luật học vụ', NULL),
    (@Nhom2, 'TC2.2', N'Đóng học phí và các khoản nghĩa vụ đúng thời hạn của Nhà trường', 5, 5, 0, N'Mặc định 5đ, trừ điểm nếu nợ đọng học phí kéo dài', NULL),
    (@Nhom2, 'TC2.3', N'Bảo vệ tài sản công và giữ gìn môi trường văn hóa học đường', 5, 5, 0, N'Mặc định 5đ, nêu cao ý thức giữ gìn vệ sinh và tài sản nhà trường', NULL);

    -- Nhóm 3 (Max 20đ)
    INSERT INTO MUC_TIEU_CHI (MaNhom, KyHieuMuc, TenMuc, DiemToiDaMuc, DiemMacDinh, BatBuocMinhChung, HuongDanMinhChung, LoaiMinhChungGoiY)
    VALUES 
    (@Nhom3, 'TC3.1', N'Tham gia tuần sinh hoạt công dân đầu năm, học tập nghị quyết, sinh hoạt chính trị', 8, 0, 1, N'Tải minh chứng xác nhận tham gia hoặc ảnh giấy chứng nhận hoàn thành', 'HoatDong'),
    (@Nhom3, 'TC3.2', N'Tham gia các hoạt động văn hóa, văn nghệ, thể dục thể thao cấp Trường/Khoa/CLB', 6, 0, 1, N'Tải giấy khen hoặc giấy xác nhận từ Ban tổ chức giải thể thao / văn nghệ', 'HoatDong'),
    (@Nhom3, 'TC3.3', N'Tham gia các cuộc thi trực tuyến, tìm hiểu pháp luật, an toàn giao thông', 6, 0, 1, N'Tải ảnh chụp màn hình chứng nhận hoàn thành bài thi trực tuyến', 'ChungChi');

    -- Nhóm 4 (Max 25đ - Phục vụ cộng đồng)
    INSERT INTO MUC_TIEU_CHI (MaNhom, KyHieuMuc, TenMuc, DiemToiDaMuc, DiemMacDinh, BatBuocMinhChung, HuongDanMinhChung, LoaiMinhChungGoiY)
    VALUES 
    (@Nhom4, 'TC4.1', N'Tham gia hiến máu nhân đạo (Mỗi lần hiến máu tính 10đ ĐRL và cộng 8 giờ PVCĐ)', 10, 0, 1, N'Bắt buộc tải Giấy chứng nhận hiến máu tình nguyện có dấu đỏ. AI sẽ đọc thể tích máu và kiểm tra trùng lặp.', 'HienMau'),
    (@Nhom4, 'TC4.2', N'Tham gia các chiến dịch tình nguyện: Mùa hè xanh, Tiếp sức mùa thi, Áo ấm vùng cao', 10, 0, 1, N'Tải giấy xác nhận tham gia chiến dịch tình nguyện từ Đoàn trường hoặc Hội Sinh viên', 'HoatDong'),
    (@Nhom4, 'TC4.3', N'Chấp hành tốt pháp luật về an toàn giao thông, đăng ký tạm trú, bảo hiểm y tế bắt buộc', 5, 5, 0, N'Mặc định 5đ nếu hoàn thành tốt nghĩa vụ công dân nơi cư trú', NULL);

    -- Nhóm 5 (Max 10đ)
    INSERT INTO MUC_TIEU_CHI (MaNhom, KyHieuMuc, TenMuc, DiemToiDaMuc, DiemMacDinh, BatBuocMinhChung, HuongDanMinhChung, LoaiMinhChungGoiY)
    VALUES 
    (@Nhom5, 'TC5.1', N'Đảm nhiệm tốt vai trò Cán sự lớp, BCH Đoàn - Hội, Ban chủ nhiệm CLB', 5, 0, 1, N'Tải quyết định công nhận hoặc xác nhận của Đoàn Khoa / Cố vấn học tập', 'GiayKhen'),
    (@Nhom5, 'TC5.2', N'Được biểu dương, khen thưởng cấp Trường, Tỉnh, Bộ hoặc đạt thành tích xuất sắc', 5, 0, 1, N'Tải Giấy khen, Bằng khen hoặc Quyết định khen thưởng', 'GiayKhen');
END

-- 7. Hoạt động phong trào mẫu (Tích lũy giờ PVCĐ)
IF NOT EXISTS (SELECT 1 FROM HOAT_DONG WHERE TenHoatDong LIKE N'%Hiến máu%')
BEGIN
    DECLARE @AdId INT = (SELECT MaNguoiDung FROM NGUOI_DUNG WHERE MaDinhDanh = 'admin');
    DECLARE @HkId INT = (SELECT TOP 1 MaHocKy FROM HOC_KY WHERE DaKhoaSo = 0);
    DECLARE @MucHienMau INT = (SELECT TOP 1 MaMuc FROM MUC_TIEU_CHI WHERE KyHieuMuc = 'TC4.1');
    DECLARE @MucTinhNguyen INT = (SELECT TOP 1 MaMuc FROM MUC_TIEU_CHI WHERE KyHieuMuc = 'TC4.2');

    INSERT INTO HOAT_DONG (TenHoatDong, MoTa, DiaDiem, ThoiGianBatDau, ThoiGianKetThuc, HanDangKy, SoLuongToiDa, DiemDRLQuyDoi, SoGioQuyDinh, MaMuc, MaHocKy, NguoiTaoId, TrangThai)
    VALUES 
    (N'Ngày hội Hiến máu nhân đạo "Giọt hồng Thành Đông 2026"', 
     N'Hiến máu tình nguyện cứu người, mỗi lượt hiến máu được tính 8 giờ PVCĐ và cộng 10đ ĐRL Tiêu chí 4.', 
     N'Hội trường lớn Tòa nhà A - ĐH Thành Đông', 
     DATEADD(DAY, 3, GETDATE()), DATEADD(DAY, 3, DATEADD(HOUR, 6, GETDATE())), DATEADD(DAY, 2, GETDATE()), 
     200, 10, 8.0, @MucHienMau, @HkId, @AdId, 'MoDangKy'),

    (N'Chiến dịch Tình nguyện "Tiếp sức mùa thi & Dọn dẹp môi trường giảng đường"', 
     N'Hỗ trợ thí sinh và phụ huynh trong đợt tuyển sinh và vệ sinh môi trường khuôn viên trường học.', 
     N'Khuôn viên Trường Đại học Thành Đông', 
     DATEADD(DAY, 7, GETDATE()), DATEADD(DAY, 8, GETDATE()), DATEADD(DAY, 6, GETDATE()), 
     80, 5, 12.0, @MucTinhNguyen, @HkId, @AdId, 'MoDangKy');
END

-- 8. Văn bản Quy chế cho Chatbot RAG AI
IF NOT EXISTS (SELECT 1 FROM TAI_LIEU_QUY_CHE_AI WHERE ChuDe = 'QuyDinhDiemRenLuyen')
BEGIN
    INSERT INTO TAI_LIEU_QUY_CHE_AI (ChuDe, TieuDeVanBan, SoHieuVanBan, NoiDungTrichDoan, TuKhoa)
    VALUES 
    ('QuyDinhDiemRenLuyen', N'Quy định đánh giá kết quả rèn luyện sinh viên Trường Đại học Thành Đông', '125/QĐ-ĐHTĐ',
     N'Điểm rèn luyện của sinh viên được đánh giá theo 5 tiêu chí: 1. Ý thức học tập (tối đa 20 điểm); 2. Ý thức chấp hành nội quy (tối đa 25 điểm); 3. Hoạt động chính trị, văn thể (tối đa 20 điểm); 4. Ý thức công dân và phục vụ cộng đồng (tối đa 25 điểm); 5. Tham gia công tác cán bộ lớp, đoàn thể (tối đa 10 điểm). Tổng điểm tối đa là 100 điểm. Khung xếp loại: Xuất sắc: 90-100đ; Tốt: 80-89đ; Khá: 65-79đ; Trung bình: 50-64đ; Yếu: 35-49đ; Kém: dưới 35đ. Sinh viên bị kỷ luật từ mức cảnh cáo trở lên trong học kỳ thì điểm rèn luyện không được vượt quá loại Trung bình.',
     N'điểm rèn luyện, 5 tiêu chí, xếp loại, xuất sắc, tốt, khá, trung bình, kỷ luật, tối đa 100 điểm'),

    ('QuyDinhGioPhucVuCongDong', N'Quy định về chuẩn đầu ra giờ Phục vụ cộng đồng (PVCĐ) tốt nghiệp', '45/QĐ-ĐHTĐ-CTSV',
     N'Mỗi sinh viên hệ chính quy Trường Đại học Thành Đông bắt buộc phải tích lũy tối thiểu 60 giờ Phục vụ cộng đồng (PVCĐ) trong toàn khóa học để đủ điều kiện xét công nhận tốt nghiệp ra trường. Các hoạt động được tính giờ PVCĐ gồm: 1. Hiến máu nhân đạo: 8 giờ/lần; 2. Tiếp sức mùa thi: 12-20 giờ/đợt; 3. Chiến dịch Mùa hè xanh: 30-50 giờ/đợt; 4. Các hoạt động tình nguyện dọn dẹp vệ sinh môi trường, hỗ trợ cộng đồng: 2-5 giờ/buổi. Sinh viên tham gia hoạt động thiện nguyện ngoài trường cần nộp minh chứng có xác nhận của địa phương để Phòng CTSV thẩm định cộng giờ.',
     N'giờ phục vụ cộng đồng, PVCĐ, hiến máu, mùa hè xanh, tiếp sức mùa thi, tốt nghiệp, 60 giờ, điều kiện tốt nghiệp'),

    ('QuyTrinhKhieuNai', N'Quy trình giải quyết khiếu nại kết quả rèn luyện', '12/HD-CTSV',
     N'Trong thời hạn 05 ngày làm việc kể từ ngày công bố điểm rèn luyện dự kiến trên hệ thống, sinh viên có quyền gửi đơn khiếu nại trực tuyến kèm tệp minh chứng giải trình bổ sung. Cố vấn học tập và Phòng GDCT&CTSV có trách nhiệm kiểm tra, thẩm định lại và phản hồi trực tiếp cho sinh viên trong vòng 03 ngày làm việc trên hệ thống web.',
     N'khiếu nại, thời hạn khiếu nại, 5 ngày, giải trình, minh chứng bổ sung, hội đồng đánh giá');
END
GO
