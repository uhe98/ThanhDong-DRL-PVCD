using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhDong_DRL_MVC.Data;
using ThanhDong_DRL_MVC.Models;
using ThanhDong_DRL_MVC.Services;

namespace ThanhDong_DRL_MVC.Controllers
{
    [Authorize(Roles = "Student,Admin")]
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IAiService _aiService;
        private readonly IScoreCalculatorService _scoreService;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<StudentController> _logger;

        public StudentController(
            AppDbContext context,
            IAiService aiService,
            IScoreCalculatorService scoreService,
            IWebHostEnvironment env,
            ILogger<StudentController> logger)
        {
            _context = context;
            _aiService = aiService;
            _scoreService = scoreService;
            _env = env;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idClaim, out int userId))
            {
                return userId;
            }
            return 0;
        }

        // 1. MÀN HÌNH DASHBOARD CÁ NHÂN (MOBILE-FIRST)
        public async Task<IActionResult> Dashboard()
        {
            int userId = GetCurrentUserId();
            var sinhVien = await _context.NguoiDungs
                .Include(u => u.LopHanhChinh)
                    .ThenInclude(l => l!.ChuyenNganh)
                        .ThenInclude(c => c!.Khoa)
                .FirstOrDefaultAsync(u => u.MaNguoiDung == userId);

            if (sinhVien == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var hocKyHienTai = await _context.HocKys
                .OrderByDescending(h => h.NgayBatDau)
                .FirstOrDefaultAsync(h => !h.DaKhoaSo) 
                ?? await _context.HocKys.OrderByDescending(h => h.NgayBatDau).FirstOrDefaultAsync();

            PhieuRenLuyen? phieuHienTai = null;
            ScoreBreakdownResult? scoreBreakdown = null;

            if (hocKyHienTai != null)
            {
                phieuHienTai = await _context.PhieuRenLuyens
                    .Include(p => p.ChiTietPhieus)
                    .FirstOrDefaultAsync(p => p.MaSinhVien == userId && p.MaHocKy == hocKyHienTai.MaHocKy);

                if (phieuHienTai != null)
                {
                    scoreBreakdown = await _scoreService.LayChiTietDiemTheoNhomAsync(phieuHienTai.MaPhieu);
                }
            }

            // Tính tổng số giờ Phục vụ cộng đồng (PVCĐ) tích lũy toàn khóa học
            var tongGioPvcd = await _context.ThamGiaHoatDongs
                .Where(t => t.MaSinhVien == userId && (t.TrangThaiXacNhan == "HoanThanh" || t.TrangThaiXacNhan == "CheckIn"))
                .SumAsync(t => t.SoGioDuocCong);

            int soMinhChungDaNop = 0;
            if (phieuHienTai != null)
            {
                soMinhChungDaNop = phieuHienTai.ChiTietPhieus
                    .Count(c => !string.IsNullOrEmpty(c.DuongDanMinhChung));
            }

            var hoatDongSapToi = await _context.HoatDongs
                .Where(h => h.ThoiGianKetThuc >= DateTime.Now && h.TrangThai != "DaHuy")
                .OrderBy(h => h.ThoiGianBatDau)
                .Take(3)
                .ToListAsync();

            // Lịch sử hoạt động Phục vụ cộng đồng của sinh viên
            var lichSuThamGia = await _context.ThamGiaHoatDongs
                .Include(t => t.HoatDong)
                .Where(t => t.MaSinhVien == userId)
                .OrderByDescending(t => t.ThoiGianDangKy)
                .Take(6)
                .ToListAsync();

            ViewBag.SinhVien = sinhVien;
            ViewBag.HocKyHienTai = hocKyHienTai;
            ViewBag.PhieuHienTai = phieuHienTai;
            ViewBag.ScoreBreakdown = scoreBreakdown;
            ViewBag.TongGioPvcd = tongGioPvcd;
            ViewBag.SoMinhChungDaNop = soMinhChungDaNop;
            ViewBag.HoatDongSapToi = hoatDongSapToi;
            ViewBag.LichSuThamGia = lichSuThamGia;

            return View();
        }

        // 2. MÀN HÌNH ĐIỀN PHIẾU ĐÁNH GIÁ RÈN LUYỆN
        public async Task<IActionResult> PhieuRenLuyen(int? maHocKy)
        {
            int userId = GetCurrentUserId();

            var hocKys = await _context.HocKys
                .OrderByDescending(h => h.NgayBatDau)
                .ToListAsync();

            var hocKyChon = maHocKy.HasValue
                ? hocKys.FirstOrDefault(h => h.MaHocKy == maHocKy.Value)
                : hocKys.FirstOrDefault(h => !h.DaKhoaSo) ?? hocKys.FirstOrDefault();

            if (hocKyChon == null)
            {
                return View("ThongBao", "Hệ thống chưa thiết lập học kỳ.");
            }

            var phieu = await _context.PhieuRenLuyens
                .Include(p => p.ChiTietPhieus)
                .FirstOrDefaultAsync(p => p.MaSinhVien == userId && p.MaHocKy == hocKyChon.MaHocKy);

            if (phieu == null)
            {
                phieu = new PhieuRenLuyen
                {
                    MaSinhVien = userId,
                    MaHocKy = hocKyChon.MaHocKy,
                    TrangThaiPhieu = "Nhap",
                    TongDiemSinhVienCham = 0,
                    TongDiemLopDuyet = 0,
                    TongDiemCVHTDuyet = 0,
                    TongDiemChinhThuc = 0
                };
                _context.PhieuRenLuyens.Add(phieu);
                await _context.SaveChangesAsync();

                var mucTieuChis = await _context.MucTieuChis.Where(m => m.KichHoat).ToListAsync();
                foreach (var muc in mucTieuChis)
                {
                    _context.ChiTietPhieuRls.Add(new ChiTietPhieuRl
                    {
                        MaPhieu = phieu.MaPhieu,
                        MaMuc = muc.MaMuc,
                        DiemSinhVien = muc.DiemMacDinh,
                        DiemLop = muc.DiemMacDinh,
                        DiemCVHT = muc.DiemMacDinh,
                        DiemTruong = muc.DiemMacDinh
                    });
                }
                await _context.SaveChangesAsync();
                await _scoreService.TinhVaCapNhatPhieuAsync(phieu.MaPhieu);
            }

            var cayTieuChi = await _context.NhomTieuChis
                .Where(n => n.KichHoat)
                .OrderBy(n => n.ThuTu)
                .Include(n => n.MucTieuChis.Where(m => m.KichHoat))
                .ToListAsync();

            var chiTiets = await _context.ChiTietPhieuRls
                .Where(c => c.MaPhieu == phieu.MaPhieu)
                .ToDictionaryAsync(c => c.MaMuc);

            var breakdown = await _scoreService.LayChiTietDiemTheoNhomAsync(phieu.MaPhieu);

            ViewBag.HocKys = hocKys;
            ViewBag.HocKyChon = hocKyChon;
            ViewBag.Phieu = phieu;
            ViewBag.CayTieuChi = cayTieuChi;
            ViewBag.ChiTiets = chiTiets;
            ViewBag.Breakdown = breakdown;

            return View();
        }

        // 3. AJAX TẢI LÊN MINH CHỨNG & AI OCR TIỀN KIỂM (TÍNH SHA-256 CHỐNG GIAN LẬN)
        [HttpPost]
        public async Task<IActionResult> UploadMinhChungAI(int maChiTiet, IFormFile fileMinhChung)
        {
            if (fileMinhChung == null || fileMinhChung.Length == 0)
            {
                return Json(new { success = false, message = "Vui lòng chọn tệp ảnh hoặc PDF minh chứng." });
            }

            int userId = GetCurrentUserId();
            var chiTiet = await _context.ChiTietPhieuRls
                .Include(c => c.PhieuRenLuyen)
                .Include(c => c.MucTieuChi)
                .FirstOrDefaultAsync(c => c.MaChiTiet == maChiTiet && c.PhieuRenLuyen != null && c.PhieuRenLuyen.MaSinhVien == userId);

            if (chiTiet == null)
            {
                return Json(new { success = false, message = "Không tìm thấy mục tiêu chí tương ứng." });
            }

            if (chiTiet.PhieuRenLuyen!.TrangThaiPhieu == "DaDuyet" || chiTiet.PhieuRenLuyen.TrangThaiPhieu == "ChoTruongDuyet")
            {
                return Json(new { success = false, message = "Phiếu rèn luyện đã được chốt hoặc đang được Phòng CTSV thẩm định, không thể chỉnh sửa." });
            }

            var extension = Path.GetExtension(fileMinhChung.FileName).ToLowerInvariant();
            var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
            if (!allowedExts.Contains(extension))
            {
                return Json(new { success = false, message = "Chỉ chấp nhận định dạng JPG, PNG hoặc PDF." });
            }

            var sinhVien = await _context.NguoiDungs.FindAsync(userId);
            if (sinhVien == null) return Json(new { success = false, message = "Lỗi xác thực người dùng." });

            // 1. Tính mã băm SHA-256 từ file Stream
            using var fileStream = fileMinhChung.OpenReadStream();
            string sha256 = _aiService.TinhMaBamSha256(fileStream);

            // 2. Kiểm tra trùng lặp trên toàn hệ thống trường
            bool biTrungLap = await _aiService.KiemTraTrungLapSha256Async(sha256, chiTiet.MaChiTiet);

            // 3. Lưu file vào thư mục Uploads/MinhChung
            var uploadDir = Path.Combine(_env.ContentRootPath, "Uploads", "MinhChung");
            if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

            var uniqueFileName = $"{sinhVien.MaDinhDanh}_{chiTiet.MaMuc}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
            var fullPath = Path.Combine(uploadDir, uniqueFileName);

            using (var destinationStream = new FileStream(fullPath, FileMode.Create))
            {
                fileStream.Position = 0;
                await fileStream.CopyToAsync(destinationStream);
            }

            var relativeUrl = $"/uploads/MinhChung/{uniqueFileName}";

            // 4. Gọi Gemini Vision API bóc tách JSON và đối chiếu
            fileStream.Position = 0;
            var aiResult = await _aiService.KiemTraMinhChungAsync(
                fileStream,
                fileMinhChung.FileName,
                fileMinhChung.ContentType,
                sinhVien.HoTen,
                sinhVien.MaDinhDanh,
                chiTiet.MucTieuChi?.TenMuc ?? "",
                chiTiet.MucTieuChi?.DiemToiDaMuc ?? 0);

            // 5. Lưu kết quả vào bảng CHI_TIET_PHIEU_RL
            chiTiet.DuongDanMinhChung = relativeUrl;
            chiTiet.TenFileGoc = fileMinhChung.FileName;
            chiTiet.MaBamTepMinhChung = sha256;
            chiTiet.DuLieuTrichXuatAI = aiResult.GiaTriChinh;
            chiTiet.DiemGoiYTuAI = aiResult.DiemGoiY;
            chiTiet.DoTinCayAI = aiResult.DoTinCay;
            chiTiet.KhopThongTinAI = aiResult.KhopThongTin;
            chiTiet.PhatHienTrungLapAI = biTrungLap;
            chiTiet.CanhBaoAI = biTrungLap 
                ? "CẢNH BÁO: Tệp minh chứng này có mã SHA-256 trùng khớp với một minh chứng khác trong toàn trường!" 
                : aiResult.CanhBao;
            chiTiet.JsonRawAI = aiResult.JsonRaw;
            chiTiet.NgayQuetAI = DateTime.Now;

            // Nếu thông tin khớp và không trùng tệp, tự động gán điểm tự chấm theo gợi ý của AI
            if (aiResult.KhopThongTin && !biTrungLap)
            {
                chiTiet.DiemSinhVien = aiResult.DiemGoiY;
            }

            await _context.SaveChangesAsync();
            await _scoreService.TinhVaCapNhatPhieuAsync(chiTiet.MaPhieu);

            return Json(new
            {
                success = true,
                message = "Đã tải lên và tiền kiểm tra bằng AI thành công!",
                fileUrl = relativeUrl,
                tenFile = fileMinhChung.FileName,
                sha256 = sha256,
                ai = new
                {
                    hoTen = aiResult.HoTenDocDuoc,
                    maSv = aiResult.MaSvDocDuoc,
                    giaTri = aiResult.GiaTriChinh,
                    khop = aiResult.KhopThongTin,
                    diemGoiY = aiResult.DiemGoiY,
                    doTinCay = (aiResult.DoTinCay * 100).ToString("F0") + "%",
                    trungLap = biTrungLap,
                    canhBao = chiTiet.CanhBaoAI
                }
            });
        }

        // 4. AJAX LƯU ĐIỂM TỰ CHẤM
        [HttpPost]
        public async Task<IActionResult> LuuDiemTuCham(int maChiTiet, int diem)
        {
            int userId = GetCurrentUserId();
            var chiTiet = await _context.ChiTietPhieuRls
                .Include(c => c.PhieuRenLuyen)
                .Include(c => c.MucTieuChi)
                .FirstOrDefaultAsync(c => c.MaChiTiet == maChiTiet && c.PhieuRenLuyen != null && c.PhieuRenLuyen.MaSinhVien == userId);

            if (chiTiet == null || chiTiet.MucTieuChi == null)
            {
                return Json(new { success = false, message = "Không tìm thấy dữ liệu mục tiêu chí." });
            }

            if (diem < 0 || diem > chiTiet.MucTieuChi.DiemToiDaMuc)
            {
                return Json(new { success = false, message = $"Điểm phải nằm trong khoảng từ 0 đến {chiTiet.MucTieuChi.DiemToiDaMuc} điểm." });
            }

            chiTiet.DiemSinhVien = diem;
            await _context.SaveChangesAsync();

            var breakdown = await _scoreService.TinhVaCapNhatPhieuAsync(chiTiet.MaPhieu);

            return Json(new
            {
                success = true,
                tongDiem = breakdown.TongDiemSinhVien,
                xepLoai = breakdown.XepLoai,
                breakdown = breakdown.NhomDiems
            });
        }

        // 5. NỘP PHIẾU ĐÁNH GIÁ (CHUYỂN CẤP CHO LỚP DUYỆT)
        [HttpPost]
        public async Task<IActionResult> NopPhieu(int maPhieu)
        {
            int userId = GetCurrentUserId();
            var phieu = await _context.PhieuRenLuyens
                .Include(p => p.ChiTietPhieus)
                    .ThenInclude(c => c.MucTieuChi)
                .Include(p => p.HocKy)
                .FirstOrDefaultAsync(p => p.MaPhieu == maPhieu && p.MaSinhVien == userId);

            if (phieu == null)
            {
                return Json(new { success = false, message = "Không tìm thấy phiếu rèn luyện." });
            }

            if (phieu.HocKy != null && DateTime.Now > phieu.HocKy.HanSinhVienNop)
            {
                return Json(new { success = false, message = "Đã quá hạn chót nộp phiếu rèn luyện của học kỳ này!" });
            }

            // Kiểm tra các mục bắt buộc minh chứng
            var thieuMinhChung = phieu.ChiTietPhieus
                .Where(c => c.MucTieuChi != null && c.MucTieuChi.BatBuocMinhChung && c.DiemSinhVien > 0 && string.IsNullOrEmpty(c.DuongDanMinhChung))
                .Select(c => c.MucTieuChi!.TenMuc)
                .ToList();

            if (thieuMinhChung.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "Bạn chưa đính kèm minh chứng cho các mục bắt buộc sau:\n- " + string.Join("\n- ", thieuMinhChung)
                });
            }

            phieu.TrangThaiPhieu = "ChoLopDuyet";
            phieu.NgaySinhVienNop = DateTime.Now;
            phieu.LyDoTraLai = null;

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Nộp phiếu rèn luyện thành công! Phiếu đã được chuyển tới Ban Cán sự Lớp để xét duyệt." });
        }

        // 6. HOẠT ĐỘNG & GIỜ PHỤC VỤ CỘNG ĐỒNG (PVCĐ)
        public async Task<IActionResult> HoatDongPVCD()
        {
            int userId = GetCurrentUserId();

            var hoatDongs = await _context.HoatDongs
                .Include(h => h.NguoiTao)
                .OrderByDescending(h => h.ThoiGianBatDau)
                .ToListAsync();

            var daDangKys = await _context.ThamGiaHoatDongs
                .Where(t => t.MaSinhVien == userId)
                .ToDictionaryAsync(t => t.MaHoatDong);

            var tongGio = daDangKys.Values
                .Where(t => t.TrangThaiXacNhan == "HoanThanh" || t.TrangThaiXacNhan == "CheckIn")
                .Sum(t => t.SoGioDuocCong);

            ViewBag.HoatDongs = hoatDongs;
            ViewBag.DaDangKys = daDangKys;
            ViewBag.TongGio = tongGio;

            return View();
        }

        // ĐĂNG KÝ HOẶC HỦY ĐĂNG KÝ HOẠT ĐỘNG
        [HttpPost]
        public async Task<IActionResult> ToggleDangKyHoatDong(int maHoatDong)
        {
            int userId = GetCurrentUserId();
            var hoatDong = await _context.HoatDongs.FindAsync(maHoatDong);
            if (hoatDong == null) return Json(new { success = false, message = "Không tìm thấy hoạt động." });

            var thamGia = await _context.ThamGiaHoatDongs
                .FirstOrDefaultAsync(t => t.MaHoatDong == maHoatDong && t.MaSinhVien == userId);

            if (thamGia != null)
            {
                if (thamGia.TrangThaiXacNhan != "ChuaThamGia")
                {
                    return Json(new { success = false, message = "Hoạt động đã được điểm danh, không thể hủy." });
                }

                _context.ThamGiaHoatDongs.Remove(thamGia);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Đã hủy đăng ký thành công." });
            }
            else
            {
                if (DateTime.Now > hoatDong.HanDangKy)
                {
                    return Json(new { success = false, message = "Đã hết hạn đăng ký hoạt động này." });
                }

                int soLuongHienTai = await _context.ThamGiaHoatDongs.CountAsync(t => t.MaHoatDong == maHoatDong);
                if (soLuongHienTai >= hoatDong.SoLuongToiDa)
                {
                    return Json(new { success = false, message = "Hoạt động đã đủ số lượng tham gia tối đa." });
                }

                _context.ThamGiaHoatDongs.Add(new ThamGiaHoatDong
                {
                    MaHoatDong = maHoatDong,
                    MaSinhVien = userId,
                    ThoiGianDangKy = DateTime.Now,
                    TrangThaiXacNhan = "ChuaThamGia",
                    MucDoDongGop = "Dat",
                    SoGioDuocCong = hoatDong.SoGioQuyDinh,
                    DiemDRLThucNhan = hoatDong.DiemDRLQuyDoi
                });
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Đăng ký tham gia hoạt động thành công!" });
            }
        }

        // 7. GỬI KHIẾU NẠI ĐIỂM RÈN LUYỆN
        [HttpPost]
        public async Task<IActionResult> GuiKhieuNai(int maPhieu, string tieuDe, string noiDung, IFormFile? fileDinhKem)
        {
            if (string.IsNullOrWhiteSpace(tieuDe) || string.IsNullOrWhiteSpace(noiDung))
            {
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ tiêu đề và nội dung khiếu nại." });
            }

            int userId = GetCurrentUserId();
            var phieu = await _context.PhieuRenLuyens.FirstOrDefaultAsync(p => p.MaPhieu == maPhieu && p.MaSinhVien == userId);
            if (phieu == null) return Json(new { success = false, message = "Không tìm thấy phiếu rèn luyện." });

            string? fileUrl = null;
            if (fileDinhKem != null && fileDinhKem.Length > 0)
            {
                var uploadDir = Path.Combine(_env.ContentRootPath, "Uploads", "KhieuNai");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

                var ext = Path.GetExtension(fileDinhKem.FileName);
                var fName = $"KN_{userId}_{DateTime.Now:yyyyMMddHHmmss}{ext}";
                using var fs = new FileStream(Path.Combine(uploadDir, fName), FileMode.Create);
                await fileDinhKem.CopyToAsync(fs);
                fileUrl = $"/uploads/KhieuNai/{fName}";
            }

            _context.KhieuNais.Add(new KhieuNai
            {
                MaPhieu = maPhieu,
                MaSinhVien = userId,
                TieuDe = tieuDe,
                NoiDungKhieuNai = noiDung,
                TepDinhKemUrl = fileUrl,
                TrangThai = "MoiGui",
                NgayGui = DateTime.Now
            });
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Gửi khiếu nại thành công! Cố vấn học tập và Phòng CTSV sẽ xử lý trong 03 ngày làm việc." });
        }

        // 8. CHATBOT RAG AI TƯ VẤN QUY CHẾ
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> HoiChatbotAI([FromBody] ChatbotRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.CauHoi))
            {
                return Json(new { success = false, message = "Vui lòng nhập câu hỏi." });
            }

            int userId = GetCurrentUserId();
            string cauTraLoi = await _aiService.HoiTroLyQuyCheAsync(request.CauHoi, userId);
            return Json(new { success = true, cauTraLoi = cauTraLoi, traLoi = cauTraLoi });
        }

        // 9. HỒ SƠ CÁ NHÂN & LỊCH SỬ KHIẾU NẠI SINH VIÊN
        [HttpGet]
        public async Task<IActionResult> HoSo()
        {
            int userId = GetCurrentUserId();
            var sinhVien = await _context.NguoiDungs
                .Include(u => u.LopHanhChinh)
                    .ThenInclude(l => l!.ChuyenNganh)
                        .ThenInclude(c => c!.Khoa)
                .Include(u => u.LopHanhChinh)
                    .ThenInclude(l => l!.CoVanHocTap)
                .FirstOrDefaultAsync(u => u.MaNguoiDung == userId);

            if (sinhVien == null) return RedirectToAction("Login", "Account");

            var phieuHienTai = await _context.PhieuRenLuyens
                .Include(p => p.HocKy)
                .Where(p => p.MaSinhVien == userId)
                .OrderByDescending(p => p.MaPhieu)
                .FirstOrDefaultAsync();

            var khieuNais = await _context.KhieuNais
                .Where(k => k.MaSinhVien == userId)
                .OrderByDescending(k => k.NgayGui)
                .ToListAsync();

            ViewBag.SinhVien = sinhVien;
            ViewBag.PhieuHienTai = phieuHienTai;
            ViewBag.KhieuNais = khieuNais;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CapNhatHoSo(string? soDienThoai, string? email, IFormFile? anhDaiDien)
        {
            int userId = GetCurrentUserId();
            var user = await _context.NguoiDungs.FindAsync(userId);
            if (user == null) return Json(new { success = false, message = "Không tìm thấy tài khoản." });

            if (!string.IsNullOrWhiteSpace(email)) user.Email = email.Trim();
            user.SoDienThoai = soDienThoai?.Trim();

            if (anhDaiDien != null && anhDaiDien.Length > 0)
            {
                var ext = Path.GetExtension(anhDaiDien.FileName).ToLowerInvariant();
                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".webp")
                {
                    var uploadDir = Path.Combine(_env.ContentRootPath, "Uploads", "Avatars");
                    if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                    var fileName = $"AVT_{userId}_{DateTime.Now:yyyyMMddHHmmss}{ext}";
                    using var fs = new FileStream(Path.Combine(uploadDir, fileName), FileMode.Create);
                    await anhDaiDien.CopyToAsync(fs);
                    user.AnhDaiDien = $"/uploads/Avatars/{fileName}";
                }
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Cập nhật thông tin hồ sơ cá nhân thành công!" });
        }

        // 10. NỘP MINH CHỨNG HOẠT ĐỘNG CỘNG ĐỒNG NGOÀI TRƯỜNG (HIẾN MÁU, THIỆN NGUYỆN...) + AI OCR
        [HttpPost]
        public async Task<IActionResult> NopMinhChungNgoaiTruong(string tenHoatDong, string diaDiem, double soGioDeXuat, IFormFile fileMinhChung)
        {
            if (string.IsNullOrWhiteSpace(tenHoatDong) || fileMinhChung == null || fileMinhChung.Length == 0)
            {
                return Json(new { success = false, message = "Vui lòng nhập tên hoạt động và đính kèm ảnh/PDF giấy chứng nhận." });
            }

            int userId = GetCurrentUserId();
            var user = await _context.NguoiDungs.FindAsync(userId);
            var hocKy = await _context.HocKys.OrderByDescending(h => h.NgayBatDau).FirstOrDefaultAsync();
            if (user == null || hocKy == null)
            {
                return Json(new { success = false, message = "Không tìm thấy thông tin sinh viên hoặc học kỳ hiện hành." });
            }

            // 1. Tính mã băm SHA-256 và kiểm tra trùng lặp
            using var fileStream = fileMinhChung.OpenReadStream();
            string sha256 = _aiService.TinhMaBamSha256(fileStream);
            bool biTrungLap = await _aiService.KiemTraTrungLapSha256Async(sha256);

            // 2. Lưu file minh chứng
            var uploadDir = Path.Combine(_env.ContentRootPath, "Uploads", "MinhChung");
            if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
            var ext = Path.GetExtension(fileMinhChung.FileName).ToLowerInvariant();
            var fileName = $"PVCD_NT_{userId}_{DateTime.Now:yyyyMMddHHmmss}{ext}";
            var fullPath = Path.Combine(uploadDir, fileName);

            using (var fs = new FileStream(fullPath, FileMode.Create))
            {
                fileStream.Position = 0;
                await fileStream.CopyToAsync(fs);
            }

            // 3. Chạy AI Vision OCR
            fileStream.Position = 0;
            var aiResult = await _aiService.KiemTraMinhChungAsync(
                fileStream,
                fileMinhChung.FileName,
                fileMinhChung.ContentType,
                user.HoTen,
                user.MaDinhDanh,
                $"Hoạt động PVCĐ ngoài trường: {tenHoatDong}",
                10);

            var hoatDong = new HoatDong
            {
                TenHoatDong = $"[Ngoài trường] {tenHoatDong.Trim()}",
                MoTa = "Sinh viên tự kê khai minh chứng hoạt động cộng đồng ngoài trường.",
                DiaDiem = string.IsNullOrWhiteSpace(diaDiem) ? "Ngoài trường" : diaDiem.Trim(),
                ThoiGianBatDau = DateTime.Now,
                ThoiGianKetThuc = DateTime.Now,
                HanDangKy = DateTime.Now,
                SoLuongToiDa = 1,
                DiemDRLQuyDoi = 5,
                SoGioQuyDinh = Math.Clamp(soGioDeXuat, 1, 20),
                LaHoatDongNgoaiTruong = true,
                MaHocKy = hocKy.MaHocKy,
                NguoiTaoId = userId,
                TrangThai = "DaKetThuc",
                NgayTao = DateTime.Now
            };
            _context.HoatDongs.Add(hoatDong);
            await _context.SaveChangesAsync();

            var thamGia = new ThamGiaHoatDong
            {
                MaHoatDong = hoatDong.MaHoatDong,
                MaSinhVien = userId,
                ThoiGianDangKy = DateTime.Now,
                TrangThaiXacNhan = "ChuaThamGia",
                MucDoDongGop = "Dat",
                SoGioDuocCong = 0,
                DiemDRLThucNhan = 0,
                DuongDanMinhChung = $"/uploads/MinhChung/{fileName}",
                MaBamTepMinhChung = sha256,
                KetQuaKiemTraAI = $"{aiResult.GiaTriChinh} (Khớp SV: {(aiResult.KhopThongTin ? "Có" : "Không")}, Độ tin cậy: {aiResult.DoTinCay:P0})",
                CanhBaoAI = biTrungLap ? "CẢNH BÁO: Tệp minh chứng trùng mã băm SHA-256 trên hệ thống!" : aiResult.CanhBao
            };
            _context.ThamGiaHoatDongs.Add(thamGia);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = biTrungLap
                    ? "Đã nộp minh chứng, nhưng AI phát hiện tệp trùng mã SHA-256. Vui lòng kiểm tra lại!"
                    : "Nộp minh chứng hoạt động ngoài trường thành công! Hồ sơ đang chờ CLB/Đoàn Trường duyệt cộng giờ PVCĐ."
            });
        }
    }

    public class ChatbotRequest
    {
        public string CauHoi { get; set; } = string.Empty;
    }
}
