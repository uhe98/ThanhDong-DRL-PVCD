using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhDong_DRL_MVC.Data;
using ThanhDong_DRL_MVC.Models;
using ThanhDong_DRL_MVC.Services;

namespace ThanhDong_DRL_MVC.Controllers
{
    [Authorize(Roles = "Approver,Admin")]
    public class ApproverController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IScoreCalculatorService _calculator;
        private readonly IReportService _reportService;
        private readonly ILogger<ApproverController> _logger;

        public ApproverController(
            AppDbContext context,
            IScoreCalculatorService calculator,
            IReportService reportService,
            ILogger<ApproverController> logger)
        {
            _context = context;
            _calculator = calculator;
            _reportService = reportService;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idClaim, out int userId) ? userId : 0;
        }

        // 1. MÀN HÌNH TỔNG QUAN PHÒNG GDCT & CTSV (INDEX)
        public async Task<IActionResult> Index(string? maKhoa, string? maLop, string? trangThai, bool? chiXemCanhBaoAi)
        {
            var hocKyHienTai = await _context.HocKys
                .OrderByDescending(h => h.NgayBatDau)
                .FirstOrDefaultAsync(h => !h.DaKhoaSo)
                ?? await _context.HocKys.OrderByDescending(h => h.NgayBatDau).FirstOrDefaultAsync();

            int maHocKy = hocKyHienTai?.MaHocKy ?? 0;

            // Thống kê nhanh toàn trường
            int tongSv = await _context.NguoiDungs.CountAsync(u => u.MaVaiTro == "Student");
            int phieuDaNop = await _context.PhieuRenLuyens.CountAsync(p => p.MaHocKy == maHocKy && p.TrangThaiPhieu != "Nhap");
            int phieuChoTruong = await _context.PhieuRenLuyens.CountAsync(p => p.MaHocKy == maHocKy && p.TrangThaiPhieu == "ChoTruongDuyet");
            int phieuDaDuyet = await _context.PhieuRenLuyens.CountAsync(p => p.MaHocKy == maHocKy && p.TrangThaiPhieu == "DaDuyet");
            int phieuCanhBaoAi = await _context.ChiTietPhieuRls
                .Include(c => c.PhieuRenLuyen)
                .CountAsync(c => c.PhieuRenLuyen!.MaHocKy == maHocKy && (c.PhatHienTrungLapAI || c.KhopThongTinAI == false));

            // Query danh sách lọc
            var query = _context.PhieuRenLuyens
                .Include(p => p.SinhVien)
                    .ThenInclude(s => s!.LopHanhChinh)
                        .ThenInclude(l => l!.ChuyenNganh)
                            .ThenInclude(c => c!.Khoa)
                .Include(p => p.ChiTietPhieus)
                .Where(p => p.MaHocKy == maHocKy && p.TrangThaiPhieu != "Nhap");

            if (!string.IsNullOrEmpty(maKhoa))
            {
                query = query.Where(p => p.SinhVien!.LopHanhChinh!.ChuyenNganh!.MaKhoa == maKhoa);
            }

            if (!string.IsNullOrEmpty(maLop))
            {
                query = query.Where(p => p.SinhVien!.MaLop == maLop);
            }

            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(p => p.TrangThaiPhieu == trangThai);
            }

            if (chiXemCanhBaoAi == true)
            {
                query = query.Where(p => p.ChiTietPhieus.Any(c => c.PhatHienTrungLapAI || c.KhopThongTinAI == false));
            }

            var phieus = await query.OrderBy(p => p.SinhVien!.MaDinhDanh).ToListAsync();

            ViewBag.HocKy = hocKyHienTai;
            ViewBag.TongSv = tongSv;
            ViewBag.PhieuDaNop = phieuDaNop;
            ViewBag.PhieuChoTruong = phieuChoTruong;
            ViewBag.PhieuDaDuyet = phieuDaDuyet;
            ViewBag.PhieuCanhBaoAi = phieuCanhBaoAi;

            ViewBag.Khoas = await _context.Khoas.ToListAsync();
            ViewBag.Lops = await _context.LopHanhChinhs.ToListAsync();
            ViewBag.Nhoms = await _context.NhomTieuChis.Where(n => n.KichHoat).ToListAsync();
            ViewBag.MaKhoaChon = maKhoa;
            ViewBag.MaLopChon = maLop;
            ViewBag.TrangThaiChon = trangThai;
            ViewBag.ChiXemCanhBaoAi = chiXemCanhBaoAi;

            return View(phieus);
        }

        // 2. PHÊ DUYỆT CHỐT ĐIỂM CẤP TRƯỜNG ('DaDuyet')
        [HttpPost]
        public async Task<IActionResult> DuyetChotDiem(int maPhieu, string hanhDong, string? lyDoTraLai)
        {
            int userId = GetCurrentUserId();
            var approver = await _context.NguoiDungs.FindAsync(userId);
            var phieu = await _context.PhieuRenLuyens
                .Include(p => p.ChiTietPhieus)
                .FirstOrDefaultAsync(p => p.MaPhieu == maPhieu);

            if (phieu == null || approver == null)
            {
                return Json(new { success = false, message = "Không tìm thấy hồ sơ phiếu rèn luyện." });
            }

            if (hanhDong == "ChotDuyet")
            {
                // Tự động sao chép điểm CVHT hoặc điểm Lớp sang điểm Trường chốt nếu chưa nhập
                foreach (var c in phieu.ChiTietPhieus)
                {
                    if (c.DiemTruong == 0)
                    {
                        c.DiemTruong = c.DiemCVHT > 0 ? c.DiemCVHT : (c.DiemLop > 0 ? c.DiemLop : c.DiemSinhVien);
                    }
                }

                phieu.TrangThaiPhieu = "DaDuyet";
                phieu.NgayTruongDuyet = DateTime.Now;
                phieu.NguoiTruongDuyetId = userId;
                phieu.LyDoTraLai = null;
            }
            else // TraLai
            {
                if (string.IsNullOrWhiteSpace(lyDoTraLai))
                {
                    return Json(new { success = false, message = "Bắt buộc phải nhập lý do khi từ chối / trả lại hồ sơ." });
                }
                phieu.TrangThaiPhieu = "BiTraLai";
                phieu.LyDoTraLai = lyDoTraLai;
            }

            await _context.SaveChangesAsync();
            await _calculator.TinhVaCapNhatPhieuAsync(maPhieu);

            // Ghi nhật ký hệ thống (NHAT_KY_HE_THONG)
            try
            {
                _context.NhatKyHeThongs.Add(new NhatKyHeThong
                {
                    MaNguoiDung = userId,
                    HanhDong = hanhDong == "ChotDuyet" ? "ChotDiem" : "TraLaiPhieu",
                    DoiTuong = "PHIEU_REN_LUYEN",
                    MaDoiTuong = maPhieu,
                    NoiDungChiTiet = $"Cán bộ {approver.HoTen} đã {(hanhDong == "ChotDuyet" ? "DUYỆT CHỐT ĐIỂM CHÍNH THỨC" : "TRẢ LẠI")} cho phiếu #{maPhieu}.",
                    DiaChiIP = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    ThoiGian = DateTime.Now
                });
                await _context.SaveChangesAsync();
            }
            catch { }

            return Json(new { success = true, message = "Cập nhật quyết định thẩm định thành công!" });
        }

        // 3. NHẬP ĐIỂM THƯỞNG ĐẶC BIỆT / ĐIỂM KỶ LUẬT (DIEM_DIEU_CHINH)
        [HttpPost]
        public async Task<IActionResult> NhapDiemDieuChinh(string maDinhDanh, int maNhom, string loaiDieuChinh, int soDiem, string lyDo, string? soQuyetDinh)
        {
            if (string.IsNullOrWhiteSpace(maDinhDanh) || string.IsNullOrWhiteSpace(lyDo))
            {
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ Mã sinh viên và Lý do." });
            }

            var sv = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.MaDinhDanh == maDinhDanh.Trim());
            if (sv == null)
            {
                return Json(new { success = false, message = $"Không tìm thấy sinh viên có mã '{maDinhDanh}'." });
            }

            var hocKyHienTai = await _context.HocKys.FirstOrDefaultAsync(h => !h.DaKhoaSo)
                ?? await _context.HocKys.OrderByDescending(h => h.NgayBatDau).FirstOrDefaultAsync();

            if (hocKyHienTai == null)
            {
                return Json(new { success = false, message = "Chưa có học kỳ nào đang mở." });
            }

            int userId = GetCurrentUserId();
            int diemThucTe = (loaiDieuChinh == "KyLuat") ? -Math.Abs(soDiem) : Math.Abs(soDiem);

            var dieuChinh = new DiemDieuChinh
            {
                MaSinhVien = sv.MaNguoiDung,
                MaHocKy = hocKyHienTai.MaHocKy,
                MaNhom = maNhom,
                LoaiDieuChinh = loaiDieuChinh,
                SoDiem = diemThucTe,
                LyDo = lyDo,
                SoQuyetDinh = soQuyetDinh,
                NguoiTaoId = userId,
                NgayTao = DateTime.Now
            };

            _context.DiemDieuChinhs.Add(dieuChinh);
            await _context.SaveChangesAsync();

            // Tính lại điểm rèn luyện nếu sinh viên đã có phiếu
            var phieu = await _context.PhieuRenLuyens
                .FirstOrDefaultAsync(p => p.MaSinhVien == sv.MaNguoiDung && p.MaHocKy == hocKyHienTai.MaHocKy);

            if (phieu != null)
            {
                await _calculator.TinhVaCapNhatPhieuAsync(phieu.MaPhieu);
            }

            // Ghi Audit Log
            try
            {
                _context.NhatKyHeThongs.Add(new NhatKyHeThong
                {
                    MaNguoiDung = userId,
                    HanhDong = loaiDieuChinh == "KyLuat" ? "KyLuatSV" : "KhenThuongSV",
                    DoiTuong = "DIEM_DIEU_CHINH",
                    MaDoiTuong = dieuChinh.MaDieuChinh,
                    NoiDungChiTiet = $"Nhập điểm {loaiDieuChinh} ({diemThucTe}đ) cho sinh viên {sv.HoTen} ({sv.MaDinhDanh}). Lý do: {lyDo}.",
                    ThoiGian = DateTime.Now
                });
                await _context.SaveChangesAsync();
            }
            catch { }

            return Json(new { success = true, message = "Đã lưu quyết định điều chỉnh điểm thành công!" });
        }

        // 4. KHÓA ĐỢT ĐÁNH GIÁ HỌC KỲ (DaKhoaSo = 1)
        [HttpPost]
        public async Task<IActionResult> KhoaHocKy(int maHocKy)
        {
            var hocKy = await _context.HocKys.FindAsync(maHocKy);
            if (hocKy == null) return Json(new { success = false, message = "Không tìm thấy học kỳ." });

            int userId = GetCurrentUserId();
            hocKy.DaKhoaSo = true;
            hocKy.NgayKhoaSo = DateTime.Now;
            hocKy.NguoiKhoaSoId = userId;

            await _context.SaveChangesAsync();

            try
            {
                _context.NhatKyHeThongs.Add(new NhatKyHeThong
                {
                    MaNguoiDung = userId,
                    HanhDong = "KhoaSo",
                    DoiTuong = "HOC_KY",
                    MaDoiTuong = maHocKy,
                    NoiDungChiTiet = $"Cán bộ đã KHÓA SỔ học kỳ {hocKy.TenHocKy}. Toàn bộ điểm rèn luyện đã được niêm phong.",
                    DiaChiIP = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    ThoiGian = DateTime.Now
                });
                await _context.SaveChangesAsync();
            }
            catch { }

            return Json(new { success = true, message = "Khóa sổ học kỳ thành công! Dữ liệu điểm rèn luyện đã được chốt và bảo vệ an toàn." });
        }
    }
}
