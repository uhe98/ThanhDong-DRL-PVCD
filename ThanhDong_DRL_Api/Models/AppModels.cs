using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThanhDong_DRL_MVC.Models
{
    // ==========================================
    // NHÓM 1: TỔ CHỨC, PHÂN QUYỀN & NGƯỜI DÙNG
    // ==========================================

    [Table("KHOA")]
    public class Khoa
    {
        [Key]
        [StringLength(20)]
        public string MaKhoa { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string TenKhoa { get; set; } = string.Empty;

        [StringLength(20)]
        public string? SoDienThoai { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public virtual ICollection<ChuyenNganh> ChuyenNganhs { get; set; } = new List<ChuyenNganh>();
    }

    [Table("CHUYEN_NGANH")]
    public class ChuyenNganh
    {
        [Key]
        [StringLength(20)]
        public string MaChuyenNganh { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string TenChuyenNganh { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string MaKhoa { get; set; } = string.Empty;

        [ForeignKey(nameof(MaKhoa))]
        public virtual Khoa? Khoa { get; set; }

        public virtual ICollection<LopHanhChinh> LopHanhChinhs { get; set; } = new List<LopHanhChinh>();
    }

    [Table("VAI_TRO")]
    public class VaiTro
    {
        [Key]
        [StringLength(50)]
        public string MaVaiTro { get; set; } = string.Empty; // 'Student', 'ActivityManager', 'Approver', 'Admin'

        [Required]
        [StringLength(100)]
        public string TenVaiTro { get; set; } = string.Empty;

        [StringLength(255)]
        public string? MoTa { get; set; }
    }

    [Table("CAU_LAC_BO")]
    public class CauLacBo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaCLB { get; set; }

        [Required]
        [StringLength(150)]
        public string TenCLB { get; set; } = string.Empty;

        [StringLength(500)]
        public string? MoTa { get; set; }

        public DateTime NgayThanhLap { get; set; } = DateTime.Now;

        public bool TrangThaiHoatDong { get; set; } = true;

        public virtual ICollection<NguoiDung> ChuNhiemCLBs { get; set; } = new List<NguoiDung>();
    }

    [Table("LOP_HANH_CHINH")]
    public class LopHanhChinh
    {
        [Key]
        [StringLength(20)]
        public string MaLop { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TenLop { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string KhoaHoc { get; set; } = string.Empty; // K14, K15...

        [Required]
        [StringLength(20)]
        public string MaChuyenNganh { get; set; } = string.Empty;

        [ForeignKey(nameof(MaChuyenNganh))]
        public virtual ChuyenNganh? ChuyenNganh { get; set; }

        public int? MaCoVanHocTap { get; set; }

        [ForeignKey(nameof(MaCoVanHocTap))]
        public virtual NguoiDung? CoVanHocTap { get; set; }

        public virtual ICollection<NguoiDung> SinhViens { get; set; } = new List<NguoiDung>();
    }

    [Table("NGUOI_DUNG")]
    public class NguoiDung
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaNguoiDung { get; set; }

        [Required]
        [StringLength(50)]
        public string MaDinhDanh { get; set; } = string.Empty; // Mã SV hoặc Mã Giảng viên/Cán bộ

        [Required]
        [StringLength(255)]
        public string MatKhauMaHoa { get; set; } = string.Empty; // BCrypt hash

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        public string? SoDienThoai { get; set; }

        [StringLength(500)]
        public string? AnhDaiDien { get; set; }

        [Required]
        [StringLength(50)]
        public string MaVaiTro { get; set; } = "Student"; // FK to VAI_TRO

        [ForeignKey(nameof(MaVaiTro))]
        public virtual VaiTro? VaiTro { get; set; }

        [StringLength(50)]
        public string? LoaiQuanLyPhu { get; set; } // 'BanCanSu', 'CoVanHocTap', 'BanChuNhiemCLB'

        [StringLength(20)]
        public string? MaLop { get; set; }

        [ForeignKey(nameof(MaLop))]
        public virtual LopHanhChinh? LopHanhChinh { get; set; }

        public int? MaCLBQuanLy { get; set; }

        [ForeignKey(nameof(MaCLBQuanLy))]
        public virtual CauLacBo? CauLacBo { get; set; }

        public bool DaDuyetQuyen { get; set; } = true; // ActivityManager cần Admin duyệt

        public bool TrangThaiHoatDong { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<PhieuRenLuyen> PhieuRenLuyens { get; set; } = new List<PhieuRenLuyen>();
        public virtual ICollection<ThamGiaHoatDong> ThamGiaHoatDongs { get; set; } = new List<ThamGiaHoatDong>();
        public virtual ICollection<DiemDieuChinh> DiemDieuChinhs { get; set; } = new List<DiemDieuChinh>();
        public virtual ICollection<KhieuNai> KhieuNais { get; set; } = new List<KhieuNai>();
    }

    // ==========================================
    // NHÓM 2: ĐỢT CHẤM & CÂY 5 TIÊU CHÍ ĐRL
    // ==========================================

    [Table("HOC_KY")]
    public class HocKy
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaHocKy { get; set; }

        [Required]
        [StringLength(100)]
        public string TenHocKy { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string NamHoc { get; set; } = string.Empty; // 2025-2026

        public int ThuTuHocKy { get; set; } // 1, 2, 3

        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }

        public DateTime HanSinhVienNop { get; set; }
        public DateTime HanLopDuyet { get; set; }
        public DateTime HanCVHTDuyet { get; set; }

        public bool DaKhoaSo { get; set; } = false; // 1: Cấm mọi chỉnh sửa
        public DateTime? NgayKhoaSo { get; set; }

        public int? NguoiKhoaSoId { get; set; }
        [ForeignKey(nameof(NguoiKhoaSoId))]
        public virtual NguoiDung? NguoiKhoaSo { get; set; }

        public virtual ICollection<PhieuRenLuyen> PhieuRenLuyens { get; set; } = new List<PhieuRenLuyen>();
        public virtual ICollection<HoatDong> HoatDongs { get; set; } = new List<HoatDong>();
    }

    [Table("NHOM_TIEU_CHI")]
    public class NhomTieuChi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaNhom { get; set; }

        public int ThuTu { get; set; } // 1..5

        [Required]
        [StringLength(255)]
        public string TenNhom { get; set; } = string.Empty;

        public int DiemToiDa { get; set; } // MaxScore trần từng nhóm (20, 25, 20, 25, 10)

        [StringLength(500)]
        public string? MoTa { get; set; }

        public bool KichHoat { get; set; } = true;

        public virtual ICollection<MucTieuChi> MucTieuChis { get; set; } = new List<MucTieuChi>();
    }

    [Table("MUC_TIEU_CHI")]
    public class MucTieuChi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaMuc { get; set; }

        public int MaNhom { get; set; }

        [ForeignKey(nameof(MaNhom))]
        public virtual NhomTieuChi? NhomTieuChi { get; set; }

        [Required]
        [StringLength(50)]
        public string KyHieuMuc { get; set; } = string.Empty; // TC1.1, TC1.2...

        [Required]
        [StringLength(350)]
        public string TenMuc { get; set; } = string.Empty;

        public int DiemToiDaMuc { get; set; }

        public int DiemMacDinh { get; set; } = 0;

        public bool BatBuocMinhChung { get; set; } = false;

        [StringLength(500)]
        public string? HuongDanMinhChung { get; set; }

        [StringLength(100)]
        public string? LoaiMinhChungGoiY { get; set; } // 'BangDiem', 'ChungChi', 'HienMau', 'GiayKhen', 'HoatDong'

        public bool KichHoat { get; set; } = true;

        public virtual ICollection<ChiTietPhieuRl> ChiTietPhieus { get; set; } = new List<ChiTietPhieuRl>();
    }

    // ==========================================
    // NHÓM 3: PHIẾU ĐRL, CHI TIẾT & DUYỆT 3 CẤP
    // ==========================================

    [Table("PHIEU_REN_LUYEN")]
    public class PhieuRenLuyen
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaPhieu { get; set; }

        public int MaSinhVien { get; set; }

        [ForeignKey(nameof(MaSinhVien))]
        public virtual NguoiDung? SinhVien { get; set; }

        public int MaHocKy { get; set; }

        [ForeignKey(nameof(MaHocKy))]
        public virtual HocKy? HocKy { get; set; }

        public double? DiemGPA { get; set; }

        public int TongDiemSinhVienCham { get; set; } = 0;
        public int TongDiemLopDuyet { get; set; } = 0;
        public int TongDiemCVHTDuyet { get; set; } = 0;
        public int TongDiemChinhThuc { get; set; } = 0; // Điểm cấp Trường chốt

        [StringLength(50)]
        public string? XepLoaiRenLuyen { get; set; } // XuatSac, Tot, Kha, TrungBinh, Yeu, Kem

        [Required]
        [StringLength(50)]
        public string TrangThaiPhieu { get; set; } = "Nhap"; 
        // 'Nhap', 'ChoLopDuyet', 'ChoCVHTDuyet', 'ChoTruongDuyet', 'DaDuyet', 'BiTraLai'

        [StringLength(500)]
        public string? LyDoTraLai { get; set; }

        public DateTime? NgaySinhVienNop { get; set; }
        public DateTime? NgayLopDuyet { get; set; }
        public int? NguoiLopDuyetId { get; set; }

        public DateTime? NgayCVHTDuyet { get; set; }
        public int? NguoiCVHTDuyetId { get; set; }

        public DateTime? NgayTruongDuyet { get; set; }
        public int? NguoiTruongDuyetId { get; set; }

        [StringLength(500)]
        public string? GhiChu { get; set; }

        public virtual ICollection<ChiTietPhieuRl> ChiTietPhieus { get; set; } = new List<ChiTietPhieuRl>();
        public virtual ICollection<KhieuNai> KhieuNais { get; set; } = new List<KhieuNai>();
    }

    [Table("CHI_TIET_PHIEU_RL")]
    public class ChiTietPhieuRl
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaChiTiet { get; set; }

        public int MaPhieu { get; set; }

        [ForeignKey(nameof(MaPhieu))]
        public virtual PhieuRenLuyen? PhieuRenLuyen { get; set; }

        public int MaMuc { get; set; }

        [ForeignKey(nameof(MaMuc))]
        public virtual MucTieuChi? MucTieuChi { get; set; }

        public int DiemSinhVien { get; set; } = 0;
        public int DiemLop { get; set; } = 0;
        public int DiemCVHT { get; set; } = 0;
        public int DiemTruong { get; set; } = 0;

        // Lưu trữ File minh chứng
        [StringLength(500)]
        public string? DuongDanMinhChung { get; set; }

        [StringLength(255)]
        public string? TenFileGoc { get; set; }

        [StringLength(64)]
        public string? MaBamTepMinhChung { get; set; } // SHA-256 chống trùng lặp

        // Kết quả AI OCR & Đối chiếu
        [StringLength(500)]
        public string? DuLieuTrichXuatAI { get; set; } // Họ tên, MSSV, GPA...

        public int? DiemGoiYTuAI { get; set; }

        public double? DoTinCayAI { get; set; }

        public bool? KhopThongTinAI { get; set; }

        [StringLength(500)]
        public string? CanhBaoAI { get; set; }

        public bool PhatHienTrungLapAI { get; set; } = false;

        public string? JsonRawAI { get; set; }

        public DateTime? NgayQuetAI { get; set; }

        [StringLength(300)]
        public string? GhiChu { get; set; }
    }

    [Table("DIEM_DIEU_CHINH")]
    public class DiemDieuChinh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaDieuChinh { get; set; }

        public int MaSinhVien { get; set; }

        [ForeignKey(nameof(MaSinhVien))]
        public virtual NguoiDung? SinhVien { get; set; }

        public int MaHocKy { get; set; }

        [ForeignKey(nameof(MaHocKy))]
        public virtual HocKy? HocKy { get; set; }

        public int MaNhom { get; set; }

        [ForeignKey(nameof(MaNhom))]
        public virtual NhomTieuChi? NhomTieuChi { get; set; }

        [Required]
        [StringLength(50)]
        public string LoaiDieuChinh { get; set; } = "KhenThuong"; // 'KhenThuong', 'KyLuat'

        public int SoDiem { get; set; } // Dương hoặc Âm

        [Required]
        [StringLength(500)]
        public string LyDo { get; set; } = string.Empty;

        [StringLength(255)]
        public string? SoQuyetDinh { get; set; }

        public int NguoiTaoId { get; set; }

        [ForeignKey(nameof(NguoiTaoId))]
        public virtual NguoiDung? NguoiTao { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;
    }

    [Table("KHIEU_NAI")]
    public class KhieuNai
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaKhieuNai { get; set; }

        public int MaPhieu { get; set; }

        [ForeignKey(nameof(MaPhieu))]
        public virtual PhieuRenLuyen? PhieuRenLuyen { get; set; }

        public int MaSinhVien { get; set; }

        [ForeignKey(nameof(MaSinhVien))]
        public virtual NguoiDung? SinhVien { get; set; }

        public int? MaMuc { get; set; }

        [Required]
        [StringLength(255)]
        public string TieuDe { get; set; } = string.Empty;

        [Required]
        public string NoiDungKhieuNai { get; set; } = string.Empty;

        [StringLength(500)]
        public string? TepDinhKemUrl { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; } = "MoiGui"; // 'MoiGui', 'DangXuLy', 'ChapNhan', 'TuChoi'

        public string? NoiDungPhanHoi { get; set; }

        public int? NguoiXuLyId { get; set; }

        [ForeignKey(nameof(NguoiXuLyId))]
        public virtual NguoiDung? NguoiXuLy { get; set; }

        public DateTime NgayGui { get; set; } = DateTime.Now;
        public DateTime? NgayPhanHoi { get; set; }
    }

    // ==========================================
    // NHÓM 4: HOẠT ĐỘNG PVCĐ, AI RAG & NHẬT KÝ
    // ==========================================

    [Table("HOAT_DONG")]
    public class HoatDong
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaHoatDong { get; set; }

        [Required]
        [StringLength(255)]
        public string TenHoatDong { get; set; } = string.Empty;

        public string? MoTa { get; set; }

        [Required]
        [StringLength(255)]
        public string DiaDiem { get; set; } = string.Empty;

        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public DateTime HanDangKy { get; set; }

        public int SoLuongToiDa { get; set; } = 100;

        public int DiemDRLQuyDoi { get; set; } = 0;
        public double SoGioQuyDinh { get; set; } = 0.0; // Giờ phục vụ cộng đồng (PVCĐ)

        public bool LaHoatDongNgoaiTruong { get; set; } = false;

        public int? MaMuc { get; set; }
        [ForeignKey(nameof(MaMuc))]
        public virtual MucTieuChi? MucTieuChi { get; set; }

        public int MaHocKy { get; set; }
        [ForeignKey(nameof(MaHocKy))]
        public virtual HocKy? HocKy { get; set; }

        public int NguoiTaoId { get; set; }
        [ForeignKey(nameof(NguoiTaoId))]
        public virtual NguoiDung? NguoiTao { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; } = "MoDangKy"; // 'MoDangKy', 'DongDangKy', 'DangDienRa', 'DaKetThuc', 'DaHuy'

        [StringLength(100)]
        public string? MaTokenQR { get; set; }
        public DateTime? ThoiGianTaoQR { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public virtual ICollection<ThamGiaHoatDong> ThamGiaHoatDongs { get; set; } = new List<ThamGiaHoatDong>();
    }

    [Table("THAM_GIA_HOAT_DONG")]
    public class ThamGiaHoatDong
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaThamGia { get; set; }

        public int MaHoatDong { get; set; }

        [ForeignKey(nameof(MaHoatDong))]
        public virtual HoatDong? HoatDong { get; set; }

        public int MaSinhVien { get; set; }

        [ForeignKey(nameof(MaSinhVien))]
        public virtual NguoiDung? SinhVien { get; set; }

        public DateTime ThoiGianDangKy { get; set; } = DateTime.Now;
        public DateTime? ThoiGianCheckIn { get; set; }
        public DateTime? ThoiGianCheckOut { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThaiXacNhan { get; set; } = "ChuaThamGia"; // 'ChuaThamGia', 'CheckIn', 'HoanThanh', 'Vang'

        [Required]
        [StringLength(50)]
        public string MucDoDongGop { get; set; } = "Dat";             // 'XuatSac' (x1.2), 'Dat' (x1.0), 'KhongHoanThanh' (0)

        public double SoGioDuocCong { get; set; } = 0.0;
        public int DiemDRLThucNhan { get; set; } = 0;

        // Minh chứng ngoài trường
        [StringLength(500)]
        public string? DuongDanMinhChung { get; set; }

        [StringLength(64)]
        public string? MaBamTepMinhChung { get; set; }

        [StringLength(255)]
        public string? DonViToChucNgoaiTruong { get; set; }

        [StringLength(500)]
        public string? KetQuaKiemTraAI { get; set; }

        [StringLength(500)]
        public string? CanhBaoAI { get; set; }

        public int? NguoiXacNhanId { get; set; }
        [ForeignKey(nameof(NguoiXacNhanId))]
        public virtual NguoiDung? NguoiXacNhan { get; set; }
    }

    [Table("TAI_LIEU_QUY_CHE_AI")]
    public class TaiLieuQuyCheAi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaTaiLieu { get; set; }

        [Required]
        [StringLength(200)]
        public string ChuDe { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string TieuDeVanBan { get; set; } = string.Empty;

        [StringLength(100)]
        public string? SoHieuVanBan { get; set; }

        [Required]
        public string NoiDungTrichDoan { get; set; } = string.Empty;

        [StringLength(500)]
        public string? TuKhoa { get; set; }

        public bool KichHoat { get; set; } = true;

        public DateTime NgayCapNhat { get; set; } = DateTime.Now;
    }

    [Table("LICH_SU_CHAT_AI")]
    public class LichSuChatAi
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaLichSu { get; set; }

        public int MaSinhVien { get; set; }

        [ForeignKey(nameof(MaSinhVien))]
        public virtual NguoiDung? SinhVien { get; set; }

        [Required]
        public string CauHoi { get; set; } = string.Empty;

        [Required]
        public string CauTraLoi { get; set; } = string.Empty;

        [StringLength(200)]
        public string? DanhSachMaTaiLieuThamKhao { get; set; }

        public DateTime ThoiGian { get; set; } = DateTime.Now;
    }

    [Table("NHAT_KY_HE_THONG")]
    public class NhatKyHeThong
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaNhatKy { get; set; }

        public int? MaNguoiDung { get; set; }

        [ForeignKey(nameof(MaNguoiDung))]
        public virtual NguoiDung? NguoiDung { get; set; }

        [Required]
        [StringLength(100)]
        public string HanhDong { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string DoiTuong { get; set; } = string.Empty;

        public int? MaDoiTuong { get; set; }

        public string? NoiDungChiTiet { get; set; }

        [StringLength(50)]
        public string? DiaChiIP { get; set; }

        public DateTime ThoiGian { get; set; } = DateTime.Now;
    }
}
