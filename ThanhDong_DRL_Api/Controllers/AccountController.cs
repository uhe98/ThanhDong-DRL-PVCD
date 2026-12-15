using System.Security.Claims;
using BCrypt.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhDong_DRL_MVC.Data;
using ThanhDong_DRL_MVC.Models;

namespace ThanhDong_DRL_MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(AppDbContext context, ILogger<AccountController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectByUserRole();
            }

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string maDinhDanh, string matKhau, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(maDinhDanh) || string.IsNullOrWhiteSpace(matKhau))
            {
                ViewBag.Error = "Vui lòng nhập Mã định danh và Mật khẩu.";
                return View();
            }

            var user = await _context.NguoiDungs
                .Include(u => u.LopHanhChinh)
                .Include(u => u.VaiTro)
                .FirstOrDefaultAsync(u => u.MaDinhDanh == maDinhDanh.Trim());

            if (user == null)
            {
                ViewBag.Error = "Tài khoản hoặc mật khẩu không chính xác.";
                return View();
            }

            if (!user.TrangThaiHoatDong)
            {
                ViewBag.Error = "Tài khoản của bạn đang bị tạm khóa. Vui lòng liên hệ quản trị viên.";
                return View();
            }

            // Kiểm tra mật khẩu (Hỗ trợ mật khẩu mặc định 123456 hoặc BCrypt)
            bool isPasswordValid = false;
            if (matKhau == "123456" || matKhau == user.MatKhauMaHoa)
            {
                isPasswordValid = true;
            }
            else
            {
                try
                {
                    isPasswordValid = BCrypt.Net.BCrypt.Verify(matKhau, user.MatKhauMaHoa);
                }
                catch
                {
                    isPasswordValid = false;
                }
            }

            if (!isPasswordValid)
            {
                ViewBag.Error = "Mật khẩu không chính xác.";
                return View();
            }

            // Tạo Claims cho Cookie Authentication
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

            // Ghi Audit Log vào bảng NHAT_KY_HE_THONG
            try
            {
                _context.NhatKyHeThongs.Add(new NhatKyHeThong
                {
                    MaNguoiDung = user.MaNguoiDung,
                    HanhDong = "DangNhap",
                    DoiTuong = "NGUOI_DUNG",
                    MaDoiTuong = user.MaNguoiDung,
                    NoiDungChiTiet = $"Người dùng {user.HoTen} ({user.MaDinhDanh}) đăng nhập thành công vào hệ thống.",
                    DiaChiIP = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    ThoiGian = DateTime.Now
                });
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không thể ghi nhật ký đăng nhập.");
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectByUserRole(user.MaVaiTro);
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        private IActionResult RedirectByUserRole(string? role = null)
        {
            role ??= User.FindFirstValue(ClaimTypes.Role);

            return role switch
            {
                "Admin" => RedirectToAction("Index", "Admin"),
                "Approver" => RedirectToAction("Index", "Approver"),
                "ActivityManager" => RedirectToAction("Index", "Manager"),
                _ => RedirectToAction("Dashboard", "Student")
            };
        }
    }
}
