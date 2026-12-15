using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Drawing;
using ThanhDong_DRL_MVC.Data;
using ThanhDong_DRL_MVC.Models;

namespace ThanhDong_DRL_MVC.Services
{
    public interface IReportService
    {
        Task<byte[]> XuatPhieuDrlPdfAsync(int maPhieu);
        Task<byte[]> XuatBaoCaoLopExcelAsync(string maLop, int maHocKy);
        Task<byte[]> XuatBaoCaoToanTruongExcelAsync(int maHocKy);
    }

    public class ReportService : IReportService
    {
        private readonly AppDbContext _context;
        private readonly IScoreCalculatorService _scoreService;

        public ReportService(AppDbContext context, IScoreCalculatorService scoreService)
        {
            _context = context;
            _scoreService = scoreService;
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        // 1. XUẤT PHIẾU ĐÁNH GIÁ RÈN LUYỆN RA FILE PDF (QUESTPDF CHUẨN BIỂU MẪU ĐH THÀNH ĐÔNG)
        public async Task<byte[]> XuatPhieuDrlPdfAsync(int maPhieu)
        {
            var phieu = await _context.PhieuRenLuyens
                .Include(p => p.SinhVien)
                    .ThenInclude(s => s!.LopHanhChinh)
                        .ThenInclude(l => l!.ChuyenNganh)
                            .ThenInclude(c => c!.Khoa)
                .Include(p => p.HocKy)
                .Include(p => p.ChiTietPhieus)
                    .ThenInclude(c => c.MucTieuChi)
                .FirstOrDefaultAsync(p => p.MaPhieu == maPhieu);

            if (phieu == null)
            {
                throw new Exception("Không tìm thấy phiếu rèn luyện.");
            }

            var breakdown = await _scoreService.LayChiTietDiemTheoNhomAsync(maPhieu);
            var nhomTieuChis = await _context.NhomTieuChis
                .Where(n => n.KichHoat)
                .OrderBy(n => n.ThuTu)
                .Include(n => n.MucTieuChis.Where(m => m.KichHoat))
                .ToListAsync();

            var sv = phieu.SinhVien;
            var hk = phieu.HocKy;

            // Tra cứu nhanh điểm SV và điểm Lớp theo KyHieuMuc (VD: "1.1.1", "4.1", ...)
            var mapDiem = phieu.ChiTietPhieus
                .Where(c => c.MucTieuChi != null)
                .GroupBy(c => c.MucTieuChi!.KyHieuMuc)
                .ToDictionary(g => g.Key, g => g.First());

            string GetSv(string code) => mapDiem.TryGetValue(code, out var c) && c.DiemSinhVien > 0 ? c.DiemSinhVien.ToString() : "";
            string GetLop(string code) => mapDiem.TryGetValue(code, out var c) && c.DiemLop > 0 ? c.DiemLop.ToString() : "";
            int GetSvInt(string code) => mapDiem.TryGetValue(code, out var c) ? c.DiemSinhVien : 0;
            int GetLopInt(string code) => mapDiem.TryGetValue(code, out var c) ? c.DiemLop : 0;

            int gpaSv = GetSvInt("1.1.4");
            int gpaLop = GetLopInt("1.1.4");

            static IContainer CellBorder(IContainer c) => c.Border(0.6f).BorderColor(Colors.Black).PaddingVertical(3.5f).PaddingHorizontal(5f);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.MarginTop(32);
                    page.MarginBottom(32);
                    page.MarginLeft(42);
                    page.MarginRight(36);
                    page.DefaultTextStyle(x => x.FontFamily("Times New Roman").FontSize(10.5f).FontColor(Colors.Black));

                    page.Content().Column(col =>
                    {
                        // 1. QUỐC HIỆU / TIÊU ĐỀ TRƯỜNG ĐH THÀNH ĐÔNG CHUẨN BẢN WORD
                        col.Item().AlignCenter().Text("TRƯỜNG ĐẠI HỌC THÀNH ĐÔNG").FontSize(12);
                        col.Item().AlignCenter().PaddingTop(2).Text($"KHOA: {(sv?.LopHanhChinh?.ChuyenNganh?.Khoa?.TenKhoa ?? "........................................").ToUpper()}").FontSize(12).Bold();
                        col.Item().AlignCenter().PaddingTop(6).PaddingBottom(8).Text("PHIẾU ĐÁNH GIÁ KẾT QUẢ RÈN LUYỆN SINH VIÊN").FontSize(12.5f).Bold();

                        // 2. THÔNG TIN SINH VIÊN 2 CỘT GIỐNG BẢN WORD
                        col.Item().PaddingBottom(6).Column(info =>
                        {
                            info.Spacing(3);
                            info.Item().Row(r =>
                            {
                                r.RelativeItem(5).Text($"Học kỳ: {hk?.ThuTuHocKy.ToString() ?? "...................."}").FontSize(10.5f);
                                r.RelativeItem(7).Text($"Năm học: {hk?.NamHoc ?? "......................."}").FontSize(10.5f);
                            });
                            info.Item().Row(r =>
                            {
                                r.RelativeItem(5).Text($"Họ Tên: {sv?.HoTen ?? "..................................."}").FontSize(10.5f);
                                r.RelativeItem(7).Text($"MSSV: {sv?.MaDinhDanh ?? "........................."}").FontSize(10.5f);
                            });
                            info.Item().Row(r =>
                            {
                                r.RelativeItem(5).Text($"Lớp: {sv?.LopHanhChinh?.TenLop ?? sv?.MaLop ?? ".........................."}").FontSize(10.5f);
                                r.RelativeItem(7).Text($"Khóa: {sv?.LopHanhChinh?.KhoaHoc ?? "..........................."}").FontSize(10.5f);
                            });
                        });

                        // 3. BẢNG ĐÁNH GIÁ 5 CỘT CHUẨN BẢN WORD
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(5.8f); // Nội dung đánh giá
                                columns.ConstantColumn(48);   // Quy định
                                columns.ConstantColumn(52);   // SV tự đánh giá
                                columns.ConstantColumn(44);   // Lớp SV
                                columns.ConstantColumn(56);   // Ghi chú
                            });

                            // HEADER 2 TẦNG (NỘI DUNG ĐÁNH GIÁ | ĐIỂM (Quy định | SV tự đánh giá | Lớp SV) | Ghi chú)
                            table.Header(header =>
                            {
                                header.Cell().RowSpan(2).Element(CellBorder).AlignMiddle().AlignCenter().Text("NỘI DUNG ĐÁNH GIÁ").Bold();
                                header.Cell().ColumnSpan(3).Element(CellBorder).AlignMiddle().AlignCenter().Text("ĐIỂM").Bold();
                                header.Cell().RowSpan(2).Element(CellBorder).AlignMiddle().AlignCenter().Text("Ghi chú");

                                header.Cell().Element(CellBorder).AlignMiddle().AlignCenter().Text("Quy\nđịnh");
                                header.Cell().Element(CellBorder).AlignMiddle().AlignCenter().Text("SV tự\nđánh\ngiá");
                                header.Cell().Element(CellBorder).AlignMiddle().AlignCenter().Text("Lớp\nSV");
                            });

                            void AddGroupRow(string title, string maxText)
                            {
                                table.Cell().Element(CellBorder).Text(title).Bold();
                                table.Cell().ColumnSpan(4).Element(CellBorder).AlignMiddle().AlignCenter().Text(maxText).Bold();
                            }

                            void AddSubGroupRow(string title, string maxText)
                            {
                                table.Cell().Element(CellBorder).Text(title);
                                table.Cell().ColumnSpan(4).Element(CellBorder).AlignMiddle().AlignCenter().Text(maxText);
                            }

                            void AddItemRow(string text, string quyDinh, string svDiem, string lopDiem, string ghiChu = "")
                            {
                                table.Cell().Element(CellBorder).Text(text);
                                table.Cell().Element(CellBorder).AlignMiddle().AlignCenter().Text(quyDinh);
                                table.Cell().Element(CellBorder).AlignMiddle().AlignCenter().Text(svDiem);
                                table.Cell().Element(CellBorder).AlignMiddle().AlignCenter().Text(lopDiem);
                                table.Cell().Element(CellBorder).AlignMiddle().AlignCenter().Text(ghiChu);
                            }

                            // === NHÓM 1 ===
                            AddGroupRow("1. ĐÁNH GIÁ VỀ Ý THỨC HỌC TẬP", "Thang điểm tối đa: 20 điểm");
                            AddSubGroupRow("1.1. Ý thức học tập", "Tối đa 15 điểm");
                            AddItemRow("-   Tham gia các buổi thảo luận, học thuật của GV, CLB học thuật", "3", GetSv("1.1.1"), GetLop("1.1.1"));
                            AddItemRow("-   Đến lớp đầy đủ, chuyên cần học tập", "2", GetSv("1.1.2"), GetLop("1.1.2"));
                            AddItemRow("-   Không bị cảnh báo kết quả học tập", "2", GetSv("1.1.3"), GetLop("1.1.3"));
                            AddItemRow("-   Kết quả học tập", "", "", "");
                            AddItemRow("    Đạt kết quả học tập trung bình", "5", gpaSv == 5 ? "5" : "", gpaLop == 5 ? "5" : "");
                            AddItemRow("    Đạt kết quả học tập khá", "6", gpaSv == 6 ? "6" : "", gpaLop == 6 ? "6" : "");
                            AddItemRow("    Đạt kết quả học tập giỏi", "7", gpaSv == 7 ? "7" : "", gpaLop == 7 ? "7" : "");
                            AddItemRow("    Đạt kết quả học tập xuất sắc", "8", gpaSv >= 8 ? "8" : "", gpaLop >= 8 ? "8" : "");

                            AddSubGroupRow("1.2. Tham gia NCKH, các hoạt động học thuật, tọa đàm, tham gia dự thi sinh viên giỏi ở các cấp (chọn 1)", "Tối đa 5 điểm");
                            AddItemRow("-   Tham gia NCKH, học thuật, tọa đàm cấp Khoa", "3", GetSv("1.2.1"), GetLop("1.2.1"));
                            AddItemRow("-   Tham gia NCKH, học thuật, tọa đàm cấp Trường; Là thành viên đội tuyển Olympic các môn cấp Trường, Thành phố", "4", GetSv("1.2.2"), GetLop("1.2.2"));
                            AddItemRow("-   Được vào đội tuyển Olympic các môn cấp Bộ, Quốc tế", "5", GetSv("1.2.3"), GetLop("1.2.3"));
                            AddItemRow("-   Đạt giải KK trở lên cấp Khoa, Trường; KK cấp Tỉnh (TP), Bộ", "1 -> 3", GetSv("1.2.4"), GetLop("1.2.4"), "Cộng\nthêm");

                            // === NHÓM 2 ===
                            AddGroupRow("2. ĐÁNH GIÁ VỀ Ý THỨC KẾT QUẢ CHẤP HÀNH NỘI QUY, QUY CHẾ TRONG NHÀ TRƯỜNG", "Thang điểm tối đa: 25 điểm");
                            AddSubGroupRow("2.1. Thực hiện đúng nội quy, quy định của Trường", "15 điểm");
                            AddItemRow("-   Không vi phạm nội quy của lớp, của Khoa, Thư viện, KTX, ...", "4", GetSv("2.1.1"), GetLop("2.1.1"));
                            AddItemRow("-   Không vi phạm quy chế thi và kiểm tra", "5", GetSv("2.1.2"), GetLop("2.1.2"));
                            AddItemRow("-   Tham gia lấy ý kiến phản hồi từ người học", "6", GetSv("2.1.3"), GetLop("2.1.3"));
                            AddSubGroupRow("2.2. Quy định về nếp sống văn minh học đường", "10 điểm");
                            AddItemRow("-   Trang phục lịch sự, đúng quy định, đeo thẻ SV khi đến trường", "3", GetSv("2.2.1"), GetLop("2.2.1"));
                            AddItemRow("-   Không nói tục, chửi thề, không gây mất trật tự trong lớp học, không hút thuốc trong khuôn viên Trường", "2", GetSv("2.2.2"), GetLop("2.2.2"));
                            AddItemRow("-   Giữ gìn vệ sinh chung trong lớp học và khuôn viên Trường", "2", GetSv("2.2.3"), GetLop("2.2.3"));
                            AddItemRow("-   Thực hiện nếp sống văn minh, tôn trọng, lễ phép với cán bộ, giảng viên", "3", GetSv("2.2.4"), GetLop("2.2.4"));

                            // === NHÓM 3 ===
                            AddGroupRow("3. ĐÁNH GIÁ VỀ Ý THỨC VÀ KẾT QUẢ THAM GIA CÁC HOẠT ĐỘNG CHÍNH TRỊ - XÃ HỘI, VĂN HÓA, VĂN NGHỆ, THỂ THAO, PHÒNG CHỐNG TỆ NẠN XÃ HỘI", "Thang điểm tối đa: 20 điểm");
                            AddSubGroupRow("3.1. Tham gia các hoạt động chính trị xã hội", "10 điểm");
                            AddItemRow("-   Tham gia đầy đủ sinh hoạt chính trị đầu khóa, đầu năm học", "2", GetSv("3.1.1"), GetLop("3.1.1"));
                            AddItemRow("-   Học tập các NQ của Đoàn, Hội (kiểm tra dưới TB sẽ không có điểm)", "2", GetSv("3.1.2"), GetLop("3.1.2"));
                            AddItemRow("-   Tham gia các ngày hoạt động xã hội đóng góp cho cộng đồng, các hoạt động tình nguyện...(HĐ dưới 5 ngày = 1 đ, HĐ trên 5 ngày = 2đ; HĐ dưới 15 ngày = 4 đ, HĐ trên 15 ngày = 6 đ, tối đa 6đ)", "2 -> 6", GetSv("3.1.3"), GetLop("3.1.3"));
                            AddSubGroupRow("3.2. Tham gia các hoạt động phong trào", "10 điểm");
                            AddItemRow("-   Tham gia các hoạt động văn hóa, văn nghệ, thể thao cấp Khoa, CLB đội nhóm, sở thích (4 đ), cấp Trường (5 đ)", "4 -> 5", GetSv("3.2.1"), GetLop("3.2.1"));
                            AddItemRow("-   Tham gia các hoạt động ở địa phương nơi cư trú hoặc KTX", "2", GetSv("3.2.2"), GetLop("3.2.2"));
                            AddItemRow("-   Được khen thưởng do có thành tích trong các hoạt động văn hóa, văn nghệ, thể thao cấp Khoa, Trường (1đ); Tỉnh, TP (2đ); Toàn quốc (3đ) (có giấy khen, giấy chứng nhận kèm theo)", "1 -> 3", GetSv("3.2.3"), GetLop("3.2.3"));

                            // === NHÓM 4 ===
                            AddGroupRow("4. ĐÁNH GIÁ VỀ PHẨM CHẤT CÔNG DÂN VÀ QUAN HỆ VỚI CỘNG ĐỒNG", "Thang điểm tối đa: 25 điểm");
                            AddItemRow("4.1. Chấp hành chủ trương, chính sách, pháp luật của Đảng, Nhà nước và địa phương nơi cư trú", "5", GetSv("4.1"), GetLop("4.1"));
                            AddItemRow("4.2. Tham gia tuyên truyền về những chủ trương của Đảng, CS PL Nhà nước", "5", GetSv("4.2"), GetLop("4.2"));
                            AddItemRow("4.3. Tích cực tham gia giữ gìn trật tự, an toàn xã hội xây dựng thành phố văn minh, hiện đại, có thành tích được ghi nhận, khen thưởng", "5", GetSv("4.3"), GetLop("4.3"));
                            AddItemRow("4.4. Có lối sống lành mạnh, có mối quan hệ tốt và giúp đỡ bạn bè trong lớp, trong trường và cộng đồng, người khó khăn, hoạn nạn", "5", GetSv("4.4"), GetLop("4.4"));
                            AddItemRow("4.5. Tham gia các buổi sinh hoạt do Khoa, Đoàn-Hội và Nhà trường huy động (mỗi buổi tham gia được cộng 1 đ)", "5", GetSv("4.5"), GetLop("4.5"));

                            // === NHÓM 5 ===
                            AddGroupRow("5. ĐÁNH GIÁ VỀ Ý THỨC VÀ KẾT QUẢ THAM GIA CÔNG TÁC PHỤ TRÁCH LỚP, ĐOÀN THỂ, TỔ CHỨC TRONG NHÀ TRƯỜNG (Chọn 1)", "Thang điểm tối đa: 10 điểm");
                            AddItemRow("5.1. Là thành viên của BCH Đoàn – Hội cấp Trường, cấp Khoa; Ban cán sự lớp; Chi ủy; BCH Chi đoàn; BCH Chi hội, BCN Câu lạc bộ hoàn thành xuất sắc nhiệm vụ", "10", GetSv("5.1"), GetLop("5.1"));
                            AddItemRow("5.2. Là thành viên của BCH Đoàn – Hội cấp Trường, cấp Khoa; Ban cán sự lớp; Chi ủy; BCH Chi đoàn; BCH Chi hội; BCN Câu lạc bộ hoàn thành tốt nhiệm vụ", "8", GetSv("5.2"), GetLop("5.2"));
                            AddItemRow("5.3. Là SV 5 tốt; ĐVUT; Đảng viên HT XSNV (KQ năm học liền kề)", "10", GetSv("5.3"), GetLop("5.3"));
                            AddItemRow("5.4. Là Đoàn viên XS; Đảng viên HT tốt NV (KQ năm học liền kề)", "8", GetSv("5.4"), GetLop("5.4"));
                            AddItemRow("5.5. Là Đoàn viên khá (KQ năm học liền kề)", "6", GetSv("5.5"), GetLop("5.5"));
                            AddItemRow("Thực hiện tốt quy định tại KTX và địa phương nơi cư trú có giấy khen", "+ 5", GetSv("5.6"), GetLop("5.6"), "Cộng\nthêm");

                            // === TỔNG CỘNG ===
                            table.Cell().Element(CellBorder).PaddingLeft(12).Text("TỔNG CỘNG:").Bold();
                            table.Cell().Element(CellBorder).AlignCenter().Text("");
                            table.Cell().Element(CellBorder).AlignCenter().Text($"{breakdown.TongDiemSinhVien}").Bold();
                            table.Cell().Element(CellBorder).AlignCenter().Text($"{breakdown.TongDiemLop}").Bold();
                            table.Cell().Element(CellBorder).AlignCenter().Text("");

                            // === MỤC 6 & MỤC 7 ===
                            table.Cell().ColumnSpan(5).Element(CellBorder).AlignCenter().Text(t =>
                            {
                                t.Span("6. NÂNG BẬC DO CÓ THÀNH TÍCH XUẤT SẮC (tương đương + 10 điểm): ").Bold();
                                t.Span("Phòng GDCT&CTSV thực hiện.");
                            });
                            table.Cell().ColumnSpan(5).Element(CellBorder).AlignCenter().Text(t =>
                            {
                                t.Span("7. HẠ BẬC DO BỊ KỈ LUẬT (tương đương – 10 điểm): ").Bold();
                                t.Span("Phòng GDCT&CTSV thực hiện");
                            });

                            // === ĐẠT LOẠI RÈN LUYỆN ===
                            string xl = breakdown.XepLoai ?? phieu.XepLoaiRenLuyen ?? "";
                            table.Cell().ColumnSpan(5).Element(CellBorder).AlignCenter().Text(t =>
                            {
                                t.Span("ĐẠT LOẠI RÈN LUYỆN: ").Bold();
                                void Rank(string label, bool isMatch)
                                {
                                    if (isMatch) t.Span($" [{label}] ").Bold().Underline();
                                    else t.Span($"  {label}  ").Bold();
                                }
                                Rank("XUẤT SẮC", xl == "XuatSac");
                                Rank("TỐT", xl == "Tot");
                                Rank("KHÁ", xl == "Kha");
                                Rank("TB KHÁ", false);
                                Rank("TB", xl == "TrungBinh");
                                Rank("YẾU", xl == "Yeu");
                                Rank("KÉM", xl == "Kem");
                            });
                        });

                        // 4. NGÀY THÁNG & 4 CỘT CHỮ KÝ CHUẨN TRANG 3 BẢN WORD
                        col.Item().PaddingTop(14).AlignRight().PaddingRight(20)
                            .Text($"Hải Dương, ngày {DateTime.Now:dd} tháng {DateTime.Now:MM} năm {DateTime.Now:yyyy}").Italic().FontSize(10.5f);

                        col.Item().PaddingTop(12).Row(r =>
                        {
                            r.RelativeItem().Column(c =>
                            {
                                c.Item().AlignCenter().Text("CỐ VẤN HỌC TẬP").Bold().FontSize(10);
                                c.Item().AlignCenter().Text("(Ký ghi rõ họ tên)").FontSize(9.5f);
                                c.Item().PaddingTop(42).AlignCenter().Text("");
                            });
                            r.RelativeItem().Column(c =>
                            {
                                c.Item().AlignCenter().Text("LỚP TRƯỞNG").Bold().FontSize(10);
                                c.Item().AlignCenter().Text("(Ký ghi rõ họ tên)").FontSize(9.5f);
                                c.Item().PaddingTop(42).AlignCenter().Text("");
                            });
                            r.RelativeItem().Column(c =>
                            {
                                c.Item().AlignCenter().Text("TM. BCH CHI ĐOÀN").Bold().FontSize(10);
                                c.Item().AlignCenter().Text("(Ký ghi rõ họ tên)").FontSize(9.5f);
                                c.Item().PaddingTop(42).AlignCenter().Text("");
                            });
                            r.RelativeItem().Column(c =>
                            {
                                c.Item().AlignCenter().Text("SINH VIÊN").Bold().FontSize(10);
                                c.Item().AlignCenter().Text("(Ký ghi rõ họ tên)").FontSize(9.5f);
                                c.Item().PaddingTop(42).AlignCenter().Text(sv?.HoTen ?? "").FontSize(10);
                            });
                        });
                    });
                });
            });

            return document.GeneratePdf();
        }

        // 2. XUẤT BẢNG ĐIỂM TOÀN LỚP RA FILE EXCEL (EPPLUS)
        public async Task<byte[]> XuatBaoCaoLopExcelAsync(string maLop, int maHocKy)
        {
            var lop = await _context.LopHanhChinhs
                .Include(l => l.ChuyenNganh)
                    .ThenInclude(c => c!.Khoa)
                .FirstOrDefaultAsync(l => l.MaLop == maLop);

            var hocKy = await _context.HocKys.FindAsync(maHocKy);

            var sinhViens = await _context.NguoiDungs
                .Where(u => u.MaLop == maLop && u.MaVaiTro == "Student")
                .OrderBy(u => u.MaDinhDanh)
                .ToListAsync();

            var svIds = sinhViens.Select(s => s.MaNguoiDung).ToList();

            var phieus = await _context.PhieuRenLuyens
                .Include(p => p.ChiTietPhieus)
                    .ThenInclude(c => c.MucTieuChi)
                .Where(p => p.MaHocKy == maHocKy && svIds.Contains(p.MaSinhVien))
                .ToDictionaryAsync(p => p.MaSinhVien);

            var thamGias = await _context.ThamGiaHoatDongs
                .Include(t => t.HoatDong)
                .Where(t => svIds.Contains(t.MaSinhVien) && (t.TrangThaiXacNhan == "HoanThanh" || t.TrangThaiXacNhan == "CheckIn"))
                .ToListAsync();

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("BaoCaoDRL_" + maLop);

            // Tiêu đề
            ws.Cells["A1:K1"].Merge = true;
            ws.Cells["A1"].Value = "TRƯỜNG ĐẠI HỌC THÀNH ĐÔNG - PHÒNG GDCT & CTSV";
            ws.Cells["A1"].Style.Font.Bold = true;
            ws.Cells["A1"].Style.Font.Size = 12;

            ws.Cells["A2:K2"].Merge = true;
            ws.Cells["A2"].Value = $"BẢNG TỔNG HỢP KẾT QUẢ ĐIỂM RÈN LUYỆN VÀ GIỜ PHỤC VỤ CỘNG ĐỒNG";
            ws.Cells["A2"].Style.Font.Bold = true;
            ws.Cells["A2"].Style.Font.Size = 14;
            ws.Cells["A2"].Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(30, 58, 138));
            ws.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            ws.Cells["A3:K3"].Merge = true;
            ws.Cells["A3"].Value = $"Lớp: {lop?.TenLop} ({maLop}) | Khoa: {lop?.ChuyenNganh?.Khoa?.TenKhoa} | {hocKy?.TenHocKy}";
            ws.Cells["A3"].Style.Font.Italic = true;
            ws.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            // Headers
            string[] headers = new string[] {
                "STT", "Mã SV", "Họ và tên", "Email", 
                "TC1 (20đ)", "TC2 (25đ)", "TC3 (20đ)", "TC4 (25đ)", "TC5 (10đ)", 
                "Tổng ĐRL (100đ)", "Xếp loại", "Tổng giờ PVCĐ", "Trạng thái"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[5, i + 1].Value = headers[i];
                ws.Cells[5, i + 1].Style.Font.Bold = true;
                ws.Cells[5, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[5, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(30, 58, 138));
                ws.Cells[5, i + 1].Style.Font.Color.SetColor(System.Drawing.Color.White);
                ws.Cells[5, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[5, i + 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            }

            int rowIdx = 6;
            int stt = 1;

            foreach (var sv in sinhViens)
            {
                phieus.TryGetValue(sv.MaNguoiDung, out var phieu);

                int tc1 = 0, tc2 = 0, tc3 = 0, tc4 = 0, tc5 = 0;
                int tongDiem = 0;
                string xepLoai = "Chưa nộp";
                string trangThai = "Chưa nộp";

                if (phieu != null)
                {
                    var bd = await _scoreService.LayChiTietDiemTheoNhomAsync(phieu.MaPhieu);
                    tc1 = bd.NhomDiems.FirstOrDefault(n => n.ThuTu == 1)?.DiemTruongChot ?? 0;
                    tc2 = bd.NhomDiems.FirstOrDefault(n => n.ThuTu == 2)?.DiemTruongChot ?? 0;
                    tc3 = bd.NhomDiems.FirstOrDefault(n => n.ThuTu == 3)?.DiemTruongChot ?? 0;
                    tc4 = bd.NhomDiems.FirstOrDefault(n => n.ThuTu == 4)?.DiemTruongChot ?? 0;
                    tc5 = bd.NhomDiems.FirstOrDefault(n => n.ThuTu == 5)?.DiemTruongChot ?? 0;
                    tongDiem = bd.TongDiemChinhThuc > 0 ? bd.TongDiemChinhThuc : bd.TongDiemSinhVien;
                    xepLoai = phieu.XepLoaiRenLuyen ?? bd.XepLoai;
                    trangThai = phieu.TrangThaiPhieu;
                }

                double gioPvcd = thamGias
                    .Where(t => t.MaSinhVien == sv.MaNguoiDung)
                    .Sum(t => t.SoGioDuocCong);

                ws.Cells[rowIdx, 1].Value = stt++;
                ws.Cells[rowIdx, 2].Value = sv.MaDinhDanh;
                ws.Cells[rowIdx, 3].Value = sv.HoTen;
                ws.Cells[rowIdx, 4].Value = sv.Email;
                ws.Cells[rowIdx, 5].Value = tc1;
                ws.Cells[rowIdx, 6].Value = tc2;
                ws.Cells[rowIdx, 7].Value = tc3;
                ws.Cells[rowIdx, 8].Value = tc4;
                ws.Cells[rowIdx, 9].Value = tc5;
                ws.Cells[rowIdx, 10].Value = tongDiem;
                ws.Cells[rowIdx, 11].Value = xepLoai;
                ws.Cells[rowIdx, 12].Value = gioPvcd;
                ws.Cells[rowIdx, 13].Value = trangThai;

                // Căn giữa
                ws.Cells[rowIdx, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 10].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 11].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 12].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 13].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                rowIdx++;
            }

            // Định dạng viền
            var range = ws.Cells[5, 1, rowIdx - 1, headers.Length];
            range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;

            ws.Cells.AutoFitColumns();

            return await package.GetAsByteArrayAsync();
        }

        // 3. XUẤT BÁO CÁO TOÀN TRƯỜNG CHO PHÒNG CTSV / BAN GIÁM HIỆU
        public async Task<byte[]> XuatBaoCaoToanTruongExcelAsync(int maHocKy)
        {
            var hocKy = await _context.HocKys.FindAsync(maHocKy);
            var lops = await _context.LopHanhChinhs
                .Include(l => l.ChuyenNganh)
                    .ThenInclude(c => c!.Khoa)
                .OrderBy(l => l.MaLop)
                .ToListAsync();

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("TongHopToanTruong");

            ws.Cells["A1:J1"].Merge = true;
            ws.Cells["A1"].Value = $"BÁO CÁO TỔNG HỢP ĐIỂM RÈN LUYỆN TOÀN TRƯỜNG - {hocKy?.TenHocKy?.ToUpper()}";
            ws.Cells["A1"].Style.Font.Bold = true;
            ws.Cells["A1"].Style.Font.Size = 14;
            ws.Cells["A1"].Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(30, 58, 138));
            ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            string[] headers = new string[] {
                "STT", "Mã Lớp", "Tên Lớp", "Khoa", "Sĩ số SV", "Đã nộp", "Xuất sắc", "Tốt", "Khá", "TB/Yếu/Kém"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[3, i + 1].Value = headers[i];
                ws.Cells[3, i + 1].Style.Font.Bold = true;
                ws.Cells[3, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[3, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(30, 58, 138));
                ws.Cells[3, i + 1].Style.Font.Color.SetColor(System.Drawing.Color.White);
                ws.Cells[3, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            int rowIdx = 4;
            int stt = 1;

            foreach (var l in lops)
            {
                int siSo = await _context.NguoiDungs.CountAsync(u => u.MaLop == l.MaLop && u.MaVaiTro == "Student");
                var phieus = await _context.PhieuRenLuyens
                    .Include(p => p.SinhVien)
                    .Where(p => p.MaHocKy == maHocKy && p.SinhVien!.MaLop == l.MaLop)
                    .ToListAsync();

                int daNop = phieus.Count(p => p.TrangThaiPhieu != "Nhap");
                int xuatSac = phieus.Count(p => p.XepLoaiRenLuyen == "XuatSac");
                int tot = phieus.Count(p => p.XepLoaiRenLuyen == "Tot");
                int kha = phieus.Count(p => p.XepLoaiRenLuyen == "Kha");
                int conLai = phieus.Count(p => p.XepLoaiRenLuyen == "TrungBinh" || p.XepLoaiRenLuyen == "Yeu" || p.XepLoaiRenLuyen == "Kem");

                ws.Cells[rowIdx, 1].Value = stt++;
                ws.Cells[rowIdx, 2].Value = l.MaLop;
                ws.Cells[rowIdx, 3].Value = l.TenLop;
                ws.Cells[rowIdx, 4].Value = l.ChuyenNganh?.Khoa?.TenKhoa;
                ws.Cells[rowIdx, 5].Value = siSo;
                ws.Cells[rowIdx, 6].Value = daNop;
                ws.Cells[rowIdx, 7].Value = xuatSac;
                ws.Cells[rowIdx, 8].Value = tot;
                ws.Cells[rowIdx, 9].Value = kha;
                ws.Cells[rowIdx, 10].Value = conLai;

                ws.Cells[rowIdx, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[rowIdx, 10].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                rowIdx++;
            }

            var range = ws.Cells[3, 1, rowIdx - 1, headers.Length];
            range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;

            ws.Cells.AutoFitColumns();
            return await package.GetAsByteArrayAsync();
        }
    }
}
