using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhDong_DRL_MVC.Data;
using ThanhDong_DRL_MVC.Models;

namespace ThanhDong_DRL_MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(AppDbContext context, ILogger<AdminController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idClaim, out int userId) ? userId : 0;
        }

        // 1. MÀN HÌNH QUẢN TRỊ TRUNG TÂM (INDEX)
        public async Task<IActionResult> Index()
        {
            var hocKys = await _context.HocKys
                .OrderByDescending(h => h.NgayBatDau)
                .ToListAsync();

            var usersChoDuyet = await _context.NguoiDungs
                .Include(u => u.LopHanhChinh)
                .Include(u => u.CauLacBo)
                .Where(u => u.MaVaiTro == "ActivityManager" && !u.DaDuyetQuyen)
                .OrderByDescending(u => u.NgayTao)
                .ToListAsync();

            var quyChes = await _context.TaiLieuQuyCheAis
                .OrderByDescending(q => q.NgayCapNhat)
                .ToListAsync();

            var logs = await _context.NhatKyHeThongs
                .Include(l => l.NguoiDung)
                .OrderByDescending(l => l.ThoiGian)
                .Take(50)
                .ToListAsync();

            var cayTieuChi = await _context.NhomTieuChis
                .Include(n => n.MucTieuChis)
                .OrderBy(n => n.ThuTu)
                .ToListAsync();

            ViewBag.HocKys = hocKys;
            ViewBag.UsersChoDuyet = usersChoDuyet;
            ViewBag.QuyChes = quyChes;
            ViewBag.Logs = logs;
            ViewBag.CayTieuChi = cayTieuChi;

            ViewBag.TongNguoiDung = await _context.NguoiDungs.CountAsync();
            ViewBag.TongSinhVien = await _context.NguoiDungs.CountAsync(u => u.MaVaiTro == "Student");
            ViewBag.TongHoatDong = await _context.HoatDongs.CountAsync();

            return View();
        }

        // 2. TẠO HỌC KỲ MỚI
        [HttpPost]
        public async Task<IActionResult> TaoHocKy(
            string tenHocKy,
            string namHoc,
            int thuTuHocKy,
            DateTime ngayBatDau,
            DateTime ngayKetThuc,
            DateTime hanSinhVienNop,
            DateTime hanLopDuyet,
            DateTime hanCVHTDuyet)
        {
            if (string.IsNullOrWhiteSpace(tenHocKy) || string.IsNullOrWhiteSpace(namHoc))
            {
                return Json(new { success = false, message = "Vui lòng nhập Tên học kỳ và Năm học." });
            }

            var hk = new HocKy
            {
                TenHocKy = tenHocKy,
                NamHoc = namHoc,
                ThuTuHocKy = thuTuHocKy,
                NgayBatDau = ngayBatDau,
                NgayKetThuc = ngayKetThuc,
                HanSinhVienNop = hanSinhVienNop,
                HanLopDuyet = hanLopDuyet,
                HanCVHTDuyet = hanCVHTDuyet,
                DaKhoaSo = false
            };

            _context.HocKys.Add(hk);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Khởi tạo đợt đánh giá học kỳ mới thành công!" });
        }

        // 3. MỞ / KHÓA SỔ HỌC KỲ
        [HttpPost]
        public async Task<IActionResult> ToggleKhoaSoHocKy(int maHocKy)
        {
            var hk = await _context.HocKys.FindAsync(maHocKy);
            if (hk == null) return Json(new { success = false, message = "Không tìm thấy học kỳ." });

            int userId = GetCurrentUserId();
            hk.DaKhoaSo = !hk.DaKhoaSo;
            hk.NgayKhoaSo = hk.DaKhoaSo ? DateTime.Now : null;
            hk.NguoiKhoaSoId = hk.DaKhoaSo ? userId : null;

            await _context.SaveChangesAsync();

            return Json(new { 
                success = true, 
                message = hk.DaKhoaSo ? "Đã khóa sổ học kỳ!" : "Đã mở khóa học kỳ thành công!" 
            });
        }

        // 4. DUYỆT HOẶC HỦY KÍCH HOẠT QUYỀN ACTIVITY MANAGER
        [HttpPost]
        public async Task<IActionResult> PheDuyetQuyen(int maNguoiDung, bool duyet)
        {
            var user = await _context.NguoiDungs.FindAsync(maNguoiDung);
            if (user == null) return Json(new { success = false, message = "Không tìm thấy người dùng." });

            user.DaDuyetQuyen = duyet;
            await _context.SaveChangesAsync();

            return Json(new { 
                success = true, 
                message = duyet ? $"Đã kích hoạt cấp quyền ActivityManager cho {user.HoTen}!" : "Đã hủy quyền tài khoản." 
            });
        }

        // 5. THÊM / CẬP NHẬT TRI THỨC VĂN BẢN QUY CHẾ CHO RAG AI
        [HttpPost]
        public async Task<IActionResult> LuuQuyCheAI(int maTaiLieu, string chuDe, string tieuDeVanBan, string? soHieuVanBan, string noiDungTrichDoan, string? tuKhoa, bool kichHoat)
        {
            if (string.IsNullOrWhiteSpace(tieuDeVanBan) || string.IsNullOrWhiteSpace(noiDungTrichDoan))
            {
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ Tiêu đề và Nội dung trích đoạn." });
            }

            if (maTaiLieu == 0)
            {
                var doc = new TaiLieuQuyCheAi
                {
                    ChuDe = chuDe,
                    TieuDeVanBan = tieuDeVanBan,
                    SoHieuVanBan = soHieuVanBan,
                    NoiDungTrichDoan = noiDungTrichDoan,
                    TuKhoa = tuKhoa,
                    KichHoat = kichHoat,
                    NgayCapNhat = DateTime.Now
                };
                _context.TaiLieuQuyCheAis.Add(doc);
            }
            else
            {
                var existing = await _context.TaiLieuQuyCheAis.FindAsync(maTaiLieu);
                if (existing != null)
                {
                    existing.ChuDe = chuDe;
                    existing.TieuDeVanBan = tieuDeVanBan;
                    existing.SoHieuVanBan = soHieuVanBan;
                    existing.NoiDungTrichDoan = noiDungTrichDoan;
                    existing.TuKhoa = tuKhoa;
                    existing.KichHoat = kichHoat;
                    existing.NgayCapNhat = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Đã lưu văn bản quy chế! Kho tri thức của Trợ lý AI đã được đồng bộ." });
        }
    }
}
