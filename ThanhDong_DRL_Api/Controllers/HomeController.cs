using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhDong_DRL_MVC.Data;
using ThanhDong_DRL_MVC.Models;

namespace ThanhDong_DRL_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // 1. TRANG INDEX ĐIỀU HƯỚNG TỔNG QUAN HỆ THỐNG
        public async Task<IActionResult> Index()
        {
            var hocKyHienTai = await _context.HocKys
                .OrderByDescending(h => h.NgayBatDau)
                .FirstOrDefaultAsync(h => !h.DaKhoaSo)
                ?? await _context.HocKys.OrderByDescending(h => h.NgayBatDau).FirstOrDefaultAsync();

            int tongSv = await _context.NguoiDungs.CountAsync(u => u.MaVaiTro == "Student");
            int tongPhieu = await _context.PhieuRenLuyens.CountAsync();
            int tongHoatDong = await _context.HoatDongs.CountAsync();

            var hoatDongNoiBat = await _context.HoatDongs
                .Where(h => h.TrangThai != "DaHuy" && !h.LaHoatDongNgoaiTruong)
                .OrderByDescending(h => h.NgayTao)
                .Take(6)
                .ToListAsync();

            var quyCheNoiBat = await _context.TaiLieuQuyCheAis
                .Where(q => q.KichHoat)
                .OrderByDescending(q => q.NgayCapNhat)
                .Take(4)
                .ToListAsync();

            ViewBag.HocKy = hocKyHienTai;
            ViewBag.TongSv = tongSv;
            ViewBag.TongPhieu = tongPhieu;
            ViewBag.TongHoatDong = tongHoatDong;
            ViewBag.HoatDongNoiBat = hoatDongNoiBat;
            ViewBag.QuyCheNoiBat = quyCheNoiBat;

            return View();
        }

        // 2. TÍNH NĂNG ĐĂNG NHẬP NHANH 1-CLICK (QUICK LOGIN TIỆN DỤNG KHI TEST / CHẤM ĐỒ ÁN)
        [HttpPost]
        public async Task<IActionResult> QuickLogin(string maDinhDanh)
        {
            if (string.IsNullOrWhiteSpace(maDinhDanh))
            {
                return RedirectToAction("Index");
            }

            var user = await _context.NguoiDungs
                .Include(u => u.LopHanhChinh)
                .Include(u => u.VaiTro)
                .FirstOrDefaultAsync(u => u.MaDinhDanh == maDinhDanh.Trim());

            if (user == null)
            {
                TempData["Error"] = $"Không tìm thấy tài khoản '{maDinhDanh}' trong CSDL.";
                return RedirectToAction("Index");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.MaNguoiDung.ToString()),
                new Claim(ClaimTypes.Name, user.HoTen),
                new Claim("MaDinhDanh", user.MaDinhDanh),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.MaVaiTro)
            };

            if (!string.IsNullOrEmpty(user.LoaiQuanLyPhu))
            {
                claims.Add(new Claim("LoaiQuanLyPhu", user.LoaiQuanLyPhu));
            }

            if (!string.IsNullOrEmpty(user.MaLop))
            {
                claims.Add(new Claim("MaLop", user.MaLop));
            }

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // Ghi nhật ký hệ thống
            try
            {
                _context.NhatKyHeThongs.Add(new NhatKyHeThong
                {
                    MaNguoiDung = user.MaNguoiDung,
                    HanhDong = "DangNhapNhanh",
                    DoiTuong = "NGUOI_DUNG",
                    MaDoiTuong = user.MaNguoiDung,
                    NoiDungChiTiet = $"Đăng nhập nhanh vào vai trò {user.MaVaiTro} ({user.HoTen}).",
                    DiaChiIP = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    ThoiGian = DateTime.Now
                });
                await _context.SaveChangesAsync();
            }
            catch { }

            // Tự động chuyển hướng đến Dashboard tương ứng của vai trò
            return user.MaVaiTro switch
            {
                "Admin" => RedirectToAction("Index", "Admin"),
                "Approver" => RedirectToAction("Index", "Approver"),
                "ActivityManager" => RedirectToAction("Index", "Manager"),
                _ => RedirectToAction("Dashboard", "Student")
            };
        }
    }
}
