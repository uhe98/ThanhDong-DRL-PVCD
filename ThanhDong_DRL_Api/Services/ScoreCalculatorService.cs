using Microsoft.EntityFrameworkCore;
using ThanhDong_DRL_MVC.Data;
using ThanhDong_DRL_MVC.Models;

namespace ThanhDong_DRL_MVC.Services
{
    public interface IScoreCalculatorService
    {
        string XepLoaiRenLuyen(int tongDiem, bool biKyLuatCanhCao = false);
        Task<ScoreBreakdownResult> TinhVaCapNhatPhieuAsync(int maPhieu);
        Task<ScoreBreakdownResult> LayChiTietDiemTheoNhomAsync(int maPhieu);
    }

    public class NhomDiemDto
    {
        public int MaNhom { get; set; }
        public int ThuTu { get; set; }
        public string TenNhom { get; set; } = string.Empty;
        public int DiemToiDa { get; set; } // MaxScore trần
        public int DiemSinhVienTho { get; set; }
        public int DiemSinhVienChot { get; set; } // Đã khống chế MaxScore
        public int DiemLopChot { get; set; }
        public int DiemCVHTChot { get; set; }
        public int DiemTruongChot { get; set; }
    }

    public class ScoreBreakdownResult
    {
        public int MaPhieu { get; set; }
        public List<NhomDiemDto> NhomDiems { get; set; } = new();
        public int TongDiemSinhVien { get; set; }
        public int TongDiemLop { get; set; }
        public int TongDiemCVHT { get; set; }
        public int TongDiemChinhThuc { get; set; }
        public int DiemThuongPhat { get; set; }
        public string XepLoai { get; set; } = "ChuaXepLoai";
    }

    public class ScoreCalculatorService : IScoreCalculatorService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ScoreCalculatorService> _logger;

        public ScoreCalculatorService(AppDbContext context, ILogger<ScoreCalculatorService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // 1. THUẬT TOÁN XẾP LOẠI RÈN LUYỆN CHUẨN ĐẠI HỌC THÀNH ĐÔNG
        public string XepLoaiRenLuyen(int tongDiem, bool biKyLuatCanhCao = false)
        {
            string xepLoai;

            if (tongDiem >= 90)
            {
                xepLoai = "XuatSac";
            }
            else if (tongDiem >= 80)
            {
                xepLoai = "Tot";
            }
            else if (tongDiem >= 65)
            {
                xepLoai = "Kha";
            }
            else if (tongDiem >= 50)
            {
                xepLoai = "TrungBinh";
            }
            else if (tongDiem >= 35)
            {
                xepLoai = "Yeu";
            }
            else
            {
                xepLoai = "Kem";
            }

            // Quy chế: Nếu bị kỷ luật từ mức cảnh cáo trở lên trong học kỳ thì không vượt quá loại Trung bình
            if (biKyLuatCanhCao && (xepLoai == "XuatSac" || xepLoai == "Tot" || xepLoai == "Kha"))
            {
                xepLoai = "TrungBinh";
            }

            return xepLoai;
        }

        // 2. GOM ĐIỂM 5 NHÓM VÀ KHỐNG CHẾ TRẦN MAXSCORE
        public async Task<ScoreBreakdownResult> LayChiTietDiemTheoNhomAsync(int maPhieu)
        {
            var phieu = await _context.PhieuRenLuyens
                .Include(p => p.ChiTietPhieus)
                    .ThenInclude(c => c.MucTieuChi)
                .FirstOrDefaultAsync(p => p.MaPhieu == maPhieu);

            if (phieu == null)
            {
                return new ScoreBreakdownResult();
            }

            var nhomTieuChis = await _context.NhomTieuChis
                .Where(n => n.KichHoat)
                .OrderBy(n => n.ThuTu)
                .ToListAsync();

            var result = new ScoreBreakdownResult { MaPhieu = maPhieu };

            int sumSv = 0;
            int sumLop = 0;
            int sumCvht = 0;
            int sumTruong = 0;

            foreach (var nhom in nhomTieuChis)
            {
                var chiTietsCuaNhom = phieu.ChiTietPhieus
                    .Where(c => c.MucTieuChi != null && c.MucTieuChi.MaNhom == nhom.MaNhom)
                    .ToList();

                int rawSv = chiTietsCuaNhom.Sum(c => c.DiemSinhVien);
                int rawLop = chiTietsCuaNhom.Sum(c => c.DiemLop);
                int rawCvht = chiTietsCuaNhom.Sum(c => c.DiemCVHT);
                int rawTruong = chiTietsCuaNhom.Sum(c => c.DiemTruong);

                // Khống chế trần điểm tối đa MaxScore của từng nhóm
                int cappedSv = Math.Clamp(rawSv, 0, nhom.DiemToiDa);
                int cappedLop = Math.Clamp(rawLop, 0, nhom.DiemToiDa);
                int cappedCvht = Math.Clamp(rawCvht, 0, nhom.DiemToiDa);
                int cappedTruong = Math.Clamp(rawTruong, 0, nhom.DiemToiDa);

                sumSv += cappedSv;
                sumLop += cappedLop;
                sumCvht += cappedCvht;
                sumTruong += cappedTruong;

                result.NhomDiems.Add(new NhomDiemDto
                {
                    MaNhom = nhom.MaNhom,
                    ThuTu = nhom.ThuTu,
                    TenNhom = nhom.TenNhom,
                    DiemToiDa = nhom.DiemToiDa,
                    DiemSinhVienTho = rawSv,
                    DiemSinhVienChot = cappedSv,
                    DiemLopChot = cappedLop,
                    DiemCVHTChot = cappedCvht,
                    DiemTruongChot = cappedTruong
                });
            }

            // Tính điểm khen thưởng / kỷ luật từ bảng DIEM_DIEU_CHINH
            var dieuChinhs = await _context.DiemDieuChinhs
                .Where(d => d.MaSinhVien == phieu.MaSinhVien && d.MaHocKy == phieu.MaHocKy)
                .ToListAsync();

            int deltaDiem = dieuChinhs.Sum(d => d.SoDiem);
            result.DiemThuongPhat = deltaDiem;

            // Khống chế tổng điểm trong khoảng [0, 100]
            sumSv = Math.Clamp(sumSv + deltaDiem, 0, 100);
            sumLop = Math.Clamp(sumLop + deltaDiem, 0, 100);
            sumCvht = Math.Clamp(sumCvht + deltaDiem, 0, 100);
            sumTruong = Math.Clamp(sumTruong + deltaDiem, 0, 100);

            result.TongDiemSinhVien = sumSv;
            result.TongDiemLop = sumLop;
            result.TongDiemCVHT = sumCvht;
            result.TongDiemChinhThuc = sumTruong;

            bool biKyLuatCanhCao = dieuChinhs.Any(d => d.LoaiDieuChinh == "KyLuat" && d.LyDo.Contains("cảnh cáo", StringComparison.OrdinalIgnoreCase));

            // Xác định điểm để xếp loại dựa vào tiến độ thẩm định
            int diemXepLoai = phieu.TrangThaiPhieu == "DaDuyet" ? sumTruong :
                              phieu.TrangThaiPhieu == "ChoTruongDuyet" ? sumCvht :
                              phieu.TrangThaiPhieu == "ChoCVHTDuyet" ? sumLop : sumSv;

            result.XepLoai = XepLoaiRenLuyen(diemXepLoai, biKyLuatCanhCao);

            return result;
        }

        // 3. TÍNH VÀ CẬP NHẬT TRỰC TIẾP VÀO CSDL (PHIEU_REN_LUYEN)
        public async Task<ScoreBreakdownResult> TinhVaCapNhatPhieuAsync(int maPhieu)
        {
            var phieu = await _context.PhieuRenLuyens.FindAsync(maPhieu);
            if (phieu == null) return new ScoreBreakdownResult();

            var breakdown = await LayChiTietDiemTheoNhomAsync(maPhieu);

            phieu.TongDiemSinhVienCham = breakdown.TongDiemSinhVien;
            phieu.TongDiemLopDuyet = breakdown.TongDiemLop;
            phieu.TongDiemCVHTDuyet = breakdown.TongDiemCVHT;
            phieu.TongDiemChinhThuc = breakdown.TongDiemChinhThuc;
            phieu.XepLoaiRenLuyen = breakdown.XepLoai;

            await _context.SaveChangesAsync();
            return breakdown;
        }
    }
}
