using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhDong_DRL_MVC.Data;
using ThanhDong_DRL_MVC.Models;
using ThanhDong_DRL_MVC.Services;

namespace ThanhDong_DRL_MVC.Controllers
{
    [Authorize(Roles = "ActivityManager,Admin")]
    public class ManagerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IScoreCalculatorService _calculator;
        private readonly ILogger<ManagerController> _logger;

        public ManagerController(
            AppDbContext context,
            IScoreCalculatorService calculator,
            ILogger<ManagerController> logger)
        {
            _context = context;
            _calculator = calculator;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idClaim, out int userId) ? userId : 0;
        }

        private string GetLoaiQuanLyPhu()
        {
            return User.FindFirstValue("LoaiQuanLyPhu") ?? "";
        }

        private string GetMaLop()
        {
            return User.FindFirstValue("MaLop") ?? "";
        }

        // 1. MÀN HÌNH TỔNG QUAN (INDEX)
        public async Task<IActionResult> Index()
        {
            int userId = GetCurrentUserId();
            var manager = await _context.NguoiDungs
                .Include(u => u.LopHanhChinh)
                .Include(u => u.CauLacBo)
                .FirstOrDefaultAsync(u => u.MaNguoiDung == userId);

            if (manager == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!manager.DaDuyetQuyen)
            {
                return View("ChuaDuyetQuyen");
            }

            var hocKyHienTai = await _context.HocKys
                .OrderByDescending(h => h.NgayBatDau)
                .FirstOrDefaultAsync(h => !h.DaKhoaSo)
                ?? await _context.HocKys.OrderByDescending(h => h.NgayBatDau).FirstOrDefaultAsync();

            int maHocKy = hocKyHienTai?.MaHocKy ?? 0;
            string loaiQl = manager.LoaiQuanLyPhu ?? GetLoaiQuanLyPhu();
            string maLop = manager.MaLop ?? GetMaLop();

            ViewBag.Manager = manager;
            ViewBag.HocKy = hocKyHienTai;
            ViewBag.LoaiQuanLyPhu = loaiQl;

            if (loaiQl == "BanChuNhiemCLB")
            {
                // DÀNH CHO BAN CHỦ NHIỆM CLB
                var hoatDongs = await _context.HoatDongs
                    .Include(h => h.ThamGiaHoatDongs)
                    .Where(h => h.NguoiTaoId == userId || (manager.MaCLBQuanLy.HasValue && h.NguoiTao!.MaCLBQuanLy == manager.MaCLBQuanLy))
                    .OrderByDescending(h => h.NgayTao)
                    .ToListAsync();

                // Lấy danh sách lượt tham gia hoạt động cần xác nhận giờ PVCĐ
                var dsThamGia = await _context.ThamGiaHoatDongs
                    .Include(t => t.HoatDong)
                    .Include(t => t.SinhVien)
                    .Where(t => t.HoatDong!.NguoiTaoId == userId || (manager.MaCLBQuanLy.HasValue && t.HoatDong!.NguoiTao!.MaCLBQuanLy == manager.MaCLBQuanLy))
                    .OrderByDescending(t => t.ThoiGianDangKy)
                    .ToListAsync();

                ViewBag.HoatDongs = hoatDongs;
                ViewBag.DsThamGia = dsThamGia;
                return View("Index");
            }
            else
            {
                // DÀNH CHO BAN CÁN SỰ LỚP HOẶC CỐ VẤN HỌC TẬP
                var phieus = await _context.PhieuRenLuyens
                    .Include(p => p.SinhVien)
                    .Include(p => p.ChiTietPhieus)
                    .Where(p => p.SinhVien!.MaLop == maLop && p.MaHocKy == maHocKy)
                    .OrderBy(p => p.SinhVien!.MaDinhDanh)
                    .ToListAsync();

                // Khiếu nại cấp lớp
                var khieuNais = await _context.KhieuNais
                    .Include(k => k.SinhVien)
                    .Include(k => k.PhieuRenLuyen)
                    .Where(k => k.SinhVien!.MaLop == maLop && k.PhieuRenLuyen!.MaHocKy == maHocKy)
                    .OrderByDescending(k => k.NgayGui)
                    .ToListAsync();

                ViewBag.Phieus = phieus;
                ViewBag.KhieuNais = khieuNais;
                ViewBag.TongSvLop = await _context.NguoiDungs.CountAsync(u => u.MaLop == maLop && u.MaVaiTro == "Student");
                ViewBag.ChoDuyetLop = phieus.Count(p => p.TrangThaiPhieu == "ChoLopDuyet");
                ViewBag.ChoDuyetCVHT = phieus.Count(p => p.TrangThaiPhieu == "ChoCVHTDuyet");
                ViewBag.DaChuyenTruong = phieus.Count(p => p.TrangThaiPhieu == "ChoTruongDuyet" || p.TrangThaiPhieu == "DaDuyet");
                ViewBag.BiTraLai = phieus.Count(p => p.TrangThaiPhieu == "BiTraLai");

                return View("Index");
            }
        }

        // 2. MÀN HÌNH DUYỆT PHIẾU ĐRL LỚP CHI TIẾT
        public async Task<IActionResult> DuyetPhieuLop(string? trangThai)
        {
            int userId = GetCurrentUserId();
            var manager = await _context.NguoiDungs.FindAsync(userId);
            if (manager == null || !manager.DaDuyetQuyen) return RedirectToAction("Index");

            string maLop = manager.MaLop ?? GetMaLop();
            var hocKyHienTai = await _context.HocKys
                .OrderByDescending(h => h.NgayBatDau)
                .FirstOrDefaultAsync(h => !h.DaKhoaSo)
                ?? await _context.HocKys.OrderByDescending(h => h.NgayBatDau).FirstOrDefaultAsync();

            int maHocKy = hocKyHienTai?.MaHocKy ?? 0;

            var query = _context.PhieuRenLuyens
                .Include(p => p.SinhVien)
                .Include(p => p.ChiTietPhieus)
                    .ThenInclude(c => c.MucTieuChi)
                .Where(p => p.SinhVien!.MaLop == maLop && p.MaHocKy == maHocKy);

            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(p => p.TrangThaiPhieu == trangThai);
            }

            var phieus = await query.OrderBy(p => p.SinhVien!.MaDinhDanh).ToListAsync();

            ViewBag.Manager = manager;
            ViewBag.HocKy = hocKyHienTai;
            ViewBag.TrangThaiLoc = trangThai;
            return View(phieus);
        }

        // 3. API LẤY CHI TIẾT PHIẾU KÈM MINH CHỨNG & AI OCR ĐỂ MODAL POPUP HIỂN THỊ
        [HttpGet]
        public async Task<IActionResult> GetChiTietPhieu(int maPhieu)
        {
            var phieu = await _context.PhieuRenLuyens
                .Include(p => p.SinhVien)
                    .ThenInclude(s => s!.LopHanhChinh)
                .Include(p => p.ChiTietPhieus)
                    .ThenInclude(c => c.MucTieuChi)
                        .ThenInclude(m => m!.NhomTieuChi)
                .FirstOrDefaultAsync(p => p.MaPhieu == maPhieu);

            if (phieu == null) return Json(new { success = false, message = "Không tìm thấy phiếu rèn luyện." });

            var breakdown = await _calculator.LayChiTietDiemTheoNhomAsync(maPhieu);

            var chiTietsData = phieu.ChiTietPhieus.Select(c => new
            {
                maChiTiet = c.MaChiTiet,
                maMuc = c.MaMuc,
                kyHieuMuc = c.MucTieuChi?.KyHieuMuc,
                tenMuc = c.MucTieuChi?.TenMuc,
                diemToiDa = c.MucTieuChi?.DiemToiDaMuc ?? 0,
                batBuocMinhChung = c.MucTieuChi?.BatBuocMinhChung ?? false,
                nhomThuTu = c.MucTieuChi?.NhomTieuChi?.ThuTu ?? 1,
                tenNhom = c.MucTieuChi?.NhomTieuChi?.TenNhom ?? "",
                diemSinhVien = c.DiemSinhVien,
                diemLop = c.DiemLop,
                diemCVHT = c.DiemCVHT,
                diemTruong = c.DiemTruong,
                duongDanMinhChung = c.DuongDanMinhChung,
                tenFileGoc = c.TenFileGoc,
                maBamTep = c.MaBamTepMinhChung,
                duLieuAI = c.DuLieuTrichXuatAI,
                diemGoiYAI = c.DiemGoiYTuAI,
                doTinCayAI = c.DoTinCayAI.HasValue ? (c.DoTinCayAI.Value * 100).ToString("F0") + "%" : "-",
                khopThongTinAI = c.KhopThongTinAI,
                canhBaoAI = c.CanhBaoAI,
                trungLapAI = c.PhatHienTrungLapAI
            }).ToList();

            return Json(new
            {
                success = true,
                phieu = new
                {
                    maPhieu = phieu.MaPhieu,
                    hoTen = phieu.SinhVien?.HoTen,
                    maDinhDanh = phieu.SinhVien?.MaDinhDanh,
                    lop = phieu.SinhVien?.LopHanhChinh?.TenLop,
                    trangThai = phieu.TrangThaiPhieu,
                    lyDoTraLai = phieu.LyDoTraLai,
                    tongSv = breakdown.TongDiemSinhVien,
                    tongLop = breakdown.TongDiemLop,
                    tongCvht = breakdown.TongDiemCVHT,
                    tongTruong = breakdown.TongDiemChinhThuc,
                    xepLoai = breakdown.XepLoai
                },
                chiTiets = chiTietsData,
                nhomDiems = breakdown.NhomDiems
            });
        }

        // 4. CHẤM ĐIỂM TỪNG MỤC CẤP LỚP (BANCANSU HOẶC CVHT)
        [HttpPost]
        public async Task<IActionResult> ChamDiemMuc(int maChiTiet, int diem)
        {
            int userId = GetCurrentUserId();
            var manager = await _context.NguoiDungs.FindAsync(userId);
            var chiTiet = await _context.ChiTietPhieuRls
                .Include(c => c.MucTieuChi)
                .FirstOrDefaultAsync(c => c.MaChiTiet == maChiTiet);

            if (chiTiet == null || manager == null || chiTiet.MucTieuChi == null)
            {
                return Json(new { success = false, message = "Không tìm thấy dữ liệu mục chi tiết." });
            }

            if (diem < 0 || diem > chiTiet.MucTieuChi.DiemToiDaMuc)
            {
                return Json(new { success = false, message = $"Điểm phải nằm trong khoảng từ 0 đến {chiTiet.MucTieuChi.DiemToiDaMuc}." });
            }

            string loaiQl = manager.LoaiQuanLyPhu ?? GetLoaiQuanLyPhu();
            if (loaiQl == "BanCanSu")
            {
                chiTiet.DiemLop = diem;
            }
            else // CoVanHocTap
            {
                chiTiet.DiemCVHT = diem;
            }

            await _context.SaveChangesAsync();
            var breakdown = await _calculator.TinhVaCapNhatPhieuAsync(chiTiet.MaPhieu);

            return Json(new
            {
                success = true,
                tongLop = breakdown.TongDiemLop,
                tongCvht = breakdown.TongDiemCVHT,
                xepLoai = breakdown.XepLoai,
                breakdown = breakdown.NhomDiems
            });
        }

        // 5. DUYỆT CHUYỂN CẤP HOẶC TRẢ LẠI PHIẾU
        [HttpPost]
        public async Task<IActionResult> DuyetChuyenCap(int maPhieu, string hanhDong, string? lyDoTraLai)
        {
            int userId = GetCurrentUserId();
            var manager = await _context.NguoiDungs.FindAsync(userId);
            var phieu = await _context.PhieuRenLuyens
                .Include(p => p.ChiTietPhieus)
                .FirstOrDefaultAsync(p => p.MaPhieu == maPhieu);

            if (phieu == null || manager == null)
            {
                return Json(new { success = false, message = "Không tìm thấy phiếu." });
            }

            string loaiQl = manager.LoaiQuanLyPhu ?? GetLoaiQuanLyPhu();

            if (hanhDong == "TraLai")
            {
                if (string.IsNullOrWhiteSpace(lyDoTraLai))
                {
                    return Json(new { success = false, message = "Bắt buộc phải nhập lý do khi trả lại phiếu cho sinh viên." });
                }
                phieu.TrangThaiPhieu = "BiTraLai";
                phieu.LyDoTraLai = lyDoTraLai;
            }
            else if (hanhDong == "Duyet")
            {
                if (loaiQl == "BanCanSu")
                {
                    // Tự động sao chép điểm SV sang điểm Lớp cho các mục chưa chấm
                    foreach (var c in phieu.ChiTietPhieus)
                    {
                        if (c.DiemLop == 0 && c.DiemSinhVien > 0)
                        {
                            c.DiemLop = c.DiemSinhVien;
                        }
                    }

                    phieu.TrangThaiPhieu = "ChoCVHTDuyet";
                    phieu.NgayLopDuyet = DateTime.Now;
                    phieu.NguoiLopDuyetId = userId;
                    phieu.LyDoTraLai = null;
                }
                else // CoVanHocTap
                {
                    // Sao chép điểm Lớp sang CVHT cho các mục chưa chấm
                    foreach (var c in phieu.ChiTietPhieus)
                    {
                        if (c.DiemCVHT == 0)
                        {
                            c.DiemCVHT = c.DiemLop > 0 ? c.DiemLop : c.DiemSinhVien;
                        }
                    }

                    phieu.TrangThaiPhieu = "ChoTruongDuyet";
                    phieu.NgayCVHTDuyet = DateTime.Now;
                    phieu.NguoiCVHTDuyetId = userId;
                    phieu.LyDoTraLai = null;
                }
            }

            await _context.SaveChangesAsync();
            await _calculator.TinhVaCapNhatPhieuAsync(maPhieu);

            // Ghi vết vào NHAT_KY_HE_THONG
            try
            {
                _context.NhatKyHeThongs.Add(new NhatKyHeThong
                {
                    MaNguoiDung = userId,
                    HanhDong = hanhDong == "TraLai" ? "TraLaiPhieu" : "DuyetChuyenCap",
                    DoiTuong = "PHIEU_REN_LUYEN",
                    MaDoiTuong = maPhieu,
                    NoiDungChiTiet = $"{manager.HoTen} ({loaiQl}) đã { (hanhDong == "TraLai" ? "trả lại phiếu" : "duyệt chuyển cấp")} cho phiếu #{maPhieu}.",
                    ThoiGian = DateTime.Now
                });
                await _context.SaveChangesAsync();
            }
            catch { }

            return Json(new { success = true, message = "Cập nhật trạng thái phiếu thành công!" });
        }

        // 6. PHẢN HỒI KHIẾU NẠI CẤP LỚP
        [HttpPost]
        public async Task<IActionResult> PhanHoiKhieuNai(int maKhieuNai, string trangThai, string noiDungPhanHoi)
        {
            if (string.IsNullOrWhiteSpace(noiDungPhanHoi))
            {
                return Json(new { success = false, message = "Vui lòng nhập nội dung phản hồi cho sinh viên." });
            }

            int userId = GetCurrentUserId();
            var khieuNai = await _context.KhieuNais.FindAsync(maKhieuNai);
            if (khieuNai == null)
            {
                return Json(new { success = false, message = "Không tìm thấy khiếu nại." });
            }

            khieuNai.TrangThai = trangThai; // 'DangXuLy', 'ChapNhan', 'TuChoi'
            khieuNai.NoiDungPhanHoi = noiDungPhanHoi;
            khieuNai.NguoiXuLyId = userId;
            khieuNai.NgayPhanHoi = DateTime.Now;

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Đã gửi phản hồi khiếu nại thành công!" });
        }

        // 7. BAN CHỦ NHIỆM CLB: KHỞI TẠO HOẠT ĐỘNG MỚI (TÍNH GIỜ PVCĐ)
        [HttpPost]
        public async Task<IActionResult> TaoHoatDong(
            string tenHoatDong,
            string diaDiem,
            DateTime thoiGianBatDau,
            DateTime thoiGianKetThuc,
            DateTime hanDangKy,
            double soGioQuyDinh,
            int diemDRLQuyDoi,
            int soLuongToiDa,
            int? maMuc,
            string? moTa)
        {
            if (string.IsNullOrWhiteSpace(tenHoatDong) || string.IsNullOrWhiteSpace(diaDiem))
            {
                return Json(new { success = false, message = "Vui lòng nhập Tên hoạt động và Địa điểm." });
            }

            int userId = GetCurrentUserId();
            var hocKyHienTai = await _context.HocKys.FirstOrDefaultAsync(h => !h.DaKhoaSo)
                ?? await _context.HocKys.OrderByDescending(h => h.NgayBatDau).FirstOrDefaultAsync();

            if (hocKyHienTai == null)
            {
                return Json(new { success = false, message = "Chưa có học kỳ nào đang mở." });
            }

            var hd = new HoatDong
            {
                TenHoatDong = tenHoatDong,
                DiaDiem = diaDiem,
                ThoiGianBatDau = thoiGianBatDau,
                ThoiGianKetThuc = thoiGianKetThuc,
                HanDangKy = hanDangKy,
                SoGioQuyDinh = soGioQuyDinh,
                DiemDRLQuyDoi = diemDRLQuyDoi,
                SoLuongToiDa = soLuongToiDa > 0 ? soLuongToiDa : 100,
                MaMuc = maMuc,
                MoTa = moTa,
                NguoiTaoId = userId,
                MaHocKy = hocKyHienTai.MaHocKy,
                TrangThai = "MoDangKy",
                MaTokenQR = Guid.NewGuid().ToString("N")[..10].ToUpper(),
                ThoiGianTaoQR = DateTime.Now,
                NgayTao = DateTime.Now
            };

            _context.HoatDongs.Add(hd);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Khởi tạo hoạt động mới thành công!" });
        }

        // 8. BAN CHỦ NHIỆM CLB: XÁC NHẬN HOÀN THÀNH ĐỂ CỘNG GIỜ PVCĐ CHO SINH VIÊN
        [HttpPost]
        public async Task<IActionResult> XacNhanHoanThanhPVCD(int maThamGia, string mucDoDongGop)
        {
            var thamGia = await _context.ThamGiaHoatDongs
                .Include(t => t.HoatDong)
                .Include(t => t.SinhVien)
                .FirstOrDefaultAsync(t => t.MaThamGia == maThamGia);

            if (thamGia == null || thamGia.HoatDong == null)
            {
                return Json(new { success = false, message = "Không tìm thấy bản ghi đăng ký tham gia." });
            }

            int userId = GetCurrentUserId();
            thamGia.TrangThaiXacNhan = "HoanThanh";
            thamGia.MucDoDongGop = mucDoDongGop;
            thamGia.NguoiXacNhanId = userId;

            // Hệ số đóng góp: Xuất sắc x1.2, Đạt x1.0, Không hoàn thành x0
            double heSo = mucDoDongGop switch
            {
                "XuatSac" => 1.2,
                "Dat" => 1.0,
                _ => 0.0
            };

            thamGia.SoGioDuocCong = thamGia.HoatDong.SoGioQuyDinh * heSo;
            thamGia.DiemDRLThucNhan = (int)Math.Round(thamGia.HoatDong.DiemDRLQuyDoi * heSo);

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = $"Đã xác nhận hoàn thành cho sinh viên {thamGia.SinhVien?.HoTen}! Cộng {thamGia.SoGioDuocCong} giờ PVCĐ và {thamGia.DiemDRLThucNhan}đ ĐRL.",
                gioCong = thamGia.SoGioDuocCong,
                diemDrl = thamGia.DiemDRLThucNhan
            });
        }

        // =========================================================================
        // QUẢN LÝ THÀNH VIÊN LỚP (BAN CÁN SỰ LỚP & CỐ VẤN HỌC TẬP)
        // =========================================================================

        [HttpGet]
        public async Task<IActionResult> QuanLyLop(string? tuKhoa)
        {
            int userId = GetCurrentUserId();
            var manager = await _context.NguoiDungs
                .Include(u => u.LopHanhChinh)
                    .ThenInclude(l => l!.ChuyenNganh)
                        .ThenInclude(c => c!.Khoa)
                .FirstOrDefaultAsync(u => u.MaNguoiDung == userId);

            if (manager == null || string.IsNullOrEmpty(manager.MaLop))
            {
                TempData["Error"] = "Tài khoản chưa được phân công quản lý lớp hành chính.";
                return RedirectToAction("Index");
            }

            var hocKy = await _context.HocKys
                .OrderByDescending(h => h.NgayBatDau)
                .FirstOrDefaultAsync(h => !h.DaKhoaSo)
                ?? await _context.HocKys.OrderByDescending(h => h.NgayBatDau).FirstOrDefaultAsync();

            var query = _context.NguoiDungs
                .Include(u => u.PhieuRenLuyens)
                .Include(u => u.ThamGiaHoatDongs)
                .Where(u => u.MaLop == manager.MaLop && u.MaVaiTro == "Student")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var kw = tuKhoa.Trim().ToLower();
                query = query.Where(u => u.MaDinhDanh.ToLower().Contains(kw) || u.HoTen.ToLower().Contains(kw) || u.Email.ToLower().Contains(kw));
            }

            var sinhViens = await query.OrderBy(u => u.MaDinhDanh).ToListAsync();

            ViewBag.Manager = manager;
            ViewBag.HocKy = hocKy;
            ViewBag.TuKhoa = tuKhoa;
            return View(sinhViens);
        }

        [HttpPost]
        public async Task<IActionResult> ThemSinhVienLop(string maDinhDanh, string hoTen, string email, string? soDienThoai)
        {
            if (string.IsNullOrWhiteSpace(maDinhDanh) || string.IsNullOrWhiteSpace(hoTen))
            {
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ Mã sinh viên và Họ tên." });
            }

            int userId = GetCurrentUserId();
            var manager = await _context.NguoiDungs.FindAsync(userId);
            if (manager == null || string.IsNullOrEmpty(manager.MaLop))
            {
                return Json(new { success = false, message = "Bạn không có quyền quản lý lớp." });
            }

            string msv = maDinhDanh.Trim();
            string mail = string.IsNullOrWhiteSpace(email) ? $"{msv}@thanhdong.edu.vn" : email.Trim();

            bool tonTai = await _context.NguoiDungs.AnyAsync(u => u.MaDinhDanh == msv || u.Email == mail);
            if (tonTai)
            {
                return Json(new { success = false, message = $"Mã sinh viên '{msv}' hoặc Email '{mail}' đã tồn tại trên hệ thống!" });
            }

            var svMoi = new NguoiDung
            {
                MaDinhDanh = msv,
                HoTen = hoTen.Trim(),
                Email = mail,
                SoDienThoai = soDienThoai?.Trim(),
                MatKhauMaHoa = BCrypt.Net.BCrypt.HashPassword("123456"),
                MaVaiTro = "Student",
                MaLop = manager.MaLop,
                DaDuyetQuyen = true,
                TrangThaiHoatDong = true,
                NgayTao = DateTime.Now
            };

            _context.NguoiDungs.Add(svMoi);
            await _context.SaveChangesAsync();

            // Tự động khởi tạo Phiếu ĐRL học kỳ hiện hành kèm đủ các mục tiêu chí cho SV mới
            var hocKy = await _context.HocKys.OrderByDescending(h => h.NgayBatDau).FirstOrDefaultAsync(h => !h.DaKhoaSo);
            if (hocKy != null)
            {
                var phieu = new PhieuRenLuyen
                {
                    MaSinhVien = svMoi.MaNguoiDung,
                    MaHocKy = hocKy.MaHocKy,
                    TrangThaiPhieu = "Nhap"
                };
                _context.PhieuRenLuyens.Add(phieu);
                await _context.SaveChangesAsync();

                var mucs = await _context.MucTieuChis.Where(m => m.KichHoat).ToListAsync();
                foreach (var m in mucs)
                {
                    _context.ChiTietPhieuRls.Add(new ChiTietPhieuRl
                    {
                        MaPhieu = phieu.MaPhieu,
                        MaMuc = m.MaMuc,
                        DiemSinhVien = m.DiemMacDinh,
                        DiemLop = m.DiemMacDinh,
                        DiemCVHT = m.DiemMacDinh,
                        DiemTruong = m.DiemMacDinh
                    });
                }
                await _context.SaveChangesAsync();
                await _calculator.TinhVaCapNhatPhieuAsync(phieu.MaPhieu);
            }

            return Json(new { success = true, message = $"Đã thêm sinh viên {svMoi.HoTen} ({svMoi.MaDinhDanh}) vào lớp {manager.MaLop}! Mật khẩu mặc định: 123456." });
        }

        [HttpPost]
        public async Task<IActionResult> SuaSinhVienLop(int maNguoiDung, string hoTen, string email, string? soDienThoai, bool trangThaiHoatDong)
        {
            int userId = GetCurrentUserId();
            var manager = await _context.NguoiDungs.FindAsync(userId);
            var sv = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.MaNguoiDung == maNguoiDung && u.MaLop == manager!.MaLop && u.MaVaiTro == "Student");
            if (sv == null) return Json(new { success = false, message = "Không tìm thấy sinh viên trong lớp của bạn." });

            sv.HoTen = hoTen.Trim();
            sv.Email = email.Trim();
            sv.SoDienThoai = soDienThoai?.Trim();
            sv.TrangThaiHoatDong = trangThaiHoatDong;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Đã cập nhật thông tin sinh viên {sv.HoTen}." });
        }

        [HttpPost]
        public async Task<IActionResult> XoaSinhVienKhoiLop(int maNguoiDung)
        {
            int userId = GetCurrentUserId();
            var manager = await _context.NguoiDungs.FindAsync(userId);
            var sv = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.MaNguoiDung == maNguoiDung && u.MaLop == manager!.MaLop && u.MaVaiTro == "Student");
            if (sv == null) return Json(new { success = false, message = "Không tìm thấy sinh viên trong lớp của bạn." });

            sv.MaLop = null;
            sv.TrangThaiHoatDong = false;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Đã gỡ sinh viên {sv.HoTen} ({sv.MaDinhDanh}) khỏi danh sách lớp." });
        }
    }
}
