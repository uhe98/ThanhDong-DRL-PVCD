using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ThanhDong_DRL_MVC.Data;
using ThanhDong_DRL_MVC.Models;

namespace ThanhDong_DRL_MVC.Services
{
    public interface IAiService
    {
        string TinhMaBamSha256(Stream stream);
        Task<bool> KiemTraTrungLapSha256Async(string sha256, int? boQuaChiTietId = null);
        Task<AiOcrResult> KiemTraMinhChungAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            string hoTenSv,
            string maSv,
            string tenMucTieuChi,
            int diemToiDaMuc);
        Task<string> HoiTroLyQuyCheAsync(string cauHoi, int maSinhVien);
    }

    public class AiOcrResult
    {
        public string? HoTenDocDuoc { get; set; }
        public string? MaSvDocDuoc { get; set; }
        public string? GiaTriChinh { get; set; }
        public bool KhopThongTin { get; set; }
        public int DiemGoiY { get; set; }
        public double DoTinCay { get; set; }
        public bool PhatHienTrungLap { get; set; }
        public string? CanhBao { get; set; }
        public string? JsonRaw { get; set; }
    }

    public class AiService : IAiService
    {
        private readonly AppDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly ILogger<AiService> _logger;

        public AiService(
            AppDbContext context,
            IHttpClientFactory httpClientFactory,
            IConfiguration config,
            ILogger<AiService> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _config = config;
            _logger = logger;
        }

        // 1. TÍNH MÃ BĂM SHA-256
        public string TinhMaBamSha256(Stream stream)
        {
            using var sha256 = SHA256.Create();
            stream.Position = 0;
            var hashBytes = sha256.ComputeHash(stream);
            stream.Position = 0;
            return Convert.ToHexString(hashBytes).ToLowerInvariant();
        }

        // 2. KIỂM TRA TRÙNG LẶP TRÊN CẢ 2 BẢNG CHI_TIET_PHIEU_RL VÀ THAM_GIA_HOAT_DONG
        public async Task<bool> KiemTraTrungLapSha256Async(string sha256, int? boQuaChiTietId = null)
        {
            if (string.IsNullOrWhiteSpace(sha256)) return false;

            var qChiTiet = _context.ChiTietPhieuRls.AsQueryable();
            if (boQuaChiTietId.HasValue)
            {
                qChiTiet = qChiTiet.Where(c => c.MaChiTiet != boQuaChiTietId.Value);
            }

            bool trungChiTiet = await qChiTiet.AnyAsync(c => c.MaBamTepMinhChung == sha256);
            if (trungChiTiet) return true;

            bool trungHoatDong = await _context.ThamGiaHoatDongs.AnyAsync(t => t.MaBamTepMinhChung == sha256);
            return trungHoatDong;
        }

        // 3. GEMINI VISION API - TIỀN KIỂM & BÓC TÁCH JSON MINH CHỨNG
        public async Task<AiOcrResult> KiemTraMinhChungAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            string hoTenSv,
            string maSv,
            string tenMucTieuChi,
            int diemToiDaMuc)
        {
            var result = new AiOcrResult
            {
                KhopThongTin = false,
                DiemGoiY = 0,
                DoTinCay = 0.0,
                CanhBao = null
            };

            var apiKey = _config["GeminiAISettings:ApiKey"];
            var model = _config["GeminiAISettings:Model"] ?? "gemini-2.5-flash";

            // Chế độ mô phỏng fallback nếu chưa cấu hình Key để kiểm thử chức năng không bị dừng
            if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Contains("YOUR_GEMINI_API_KEY"))
            {
                result.HoTenDocDuoc = hoTenSv;
                result.MaSvDocDuoc = maSv;
                result.GiaTriChinh = "Minh chứng hợp lệ: " + fileName;
                result.KhopThongTin = true;
                result.DiemGoiY = diemToiDaMuc;
                result.DoTinCay = 0.95;
                result.CanhBao = "Hệ thống đang chạy chế độ mô phỏng AI (Vui lòng điền Gemini API Key trong appsettings.json để kích hoạt AI thật)";
                result.JsonRaw = JsonSerializer.Serialize(result);
                return result;
            }

            try
            {
                fileStream.Position = 0;
                using var ms = new MemoryStream();
                await fileStream.CopyToAsync(ms);
                var base64Data = Convert.ToBase64String(ms.ToArray());

                var mimeType = contentType;
                if (fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    mimeType = "application/pdf";
                }
                else if (fileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                {
                    mimeType = "image/png";
                }
                else
                {
                    mimeType = "image/jpeg";
                }

                var promptText = $@"Bạn là chuyên gia thẩm định minh chứng rèn luyện và phục vụ cộng đồng của Trường Đại học Thành Đông.
Nhiệm vụ:
1. Đọc kỹ văn bản trong hình ảnh/PDF minh chứng này.
2. Trích xuất thông tin người được cấp (Họ tên, Mã sinh viên nếu có, thành tích/GPA/loại giấy khen/số ml hiến máu).
3. Đối chiếu với thông tin sinh viên đang nộp:
   - Họ và tên sinh viên: ""{hoTenSv}""
   - Mã sinh viên: ""{maSv}""
   - Mục tiêu chí đang tự chấm: ""{tenMucTieuChi}"" (Điểm trần: {diemToiDaMuc})
4. Đánh giá tính hợp lệ, phát hiện chỉnh sửa/sai lệch họ tên và đề xuất số điểm gợi ý (từ 0 đến {diemToiDaMuc}).

BẮT BUỘC TRẢ VỀ DUY NHẤT 1 ĐỐI TƯỢNG JSON (Không bao gồm markdown ```json hay giải thích nào khác):
{{
  ""ho_ten_tren_anh"": ""Họ và tên đọc được trên tài liệu"",
  ""ma_sv_tren_anh"": ""Mã sinh viên đọc được trên tài liệu hoặc null"",
  ""gia_tri_chinh"": ""Tóm tắt nội dung chính (ví dụ: GPA 3.72, Hiến máu 350ml, Giấy khen Bí thư Đoàn...)"",
  ""khop_thong_tin_sv"": true hoặc false,
  ""diem_goi_y"": {diemToiDaMuc},
  ""do_tin_cay"": 0.95,
  ""canh_bao"": ""Ghi chú cảnh báo nếu có dấu hiệu mờ, sai họ tên, hoặc ghi 'Hợp lệ'""
}}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new object[]
                            {
                                new { text = promptText },
                                new
                                {
                                    inline_data = new
                                    {
                                        mime_type = mimeType,
                                        data = base64Data
                                    }
                                }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = 0.1,
                        topK = 20,
                        topP = 0.8
                    }
                };

                var client = _httpClientFactory.CreateClient("GeminiApiClient");
                var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

                var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
                var response = await client.PostAsync(endpoint, content);

                if (response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    result.JsonRaw = responseString;

                    using var doc = JsonDocument.Parse(responseString);
                    var candidates = doc.RootElement.GetProperty("candidates");
                    if (candidates.GetArrayLength() > 0)
                    {
                        var textResponse = candidates[0]
                            .GetProperty("content")
                            .GetProperty("parts")[0]
                            .GetProperty("text")
                            .GetString() ?? "";

                        // Làm sạch markdown nếu có
                        textResponse = textResponse.Trim();
                        if (textResponse.StartsWith("```json")) textResponse = textResponse.Substring(7);
                        if (textResponse.StartsWith("```")) textResponse = textResponse.Substring(3);
                        if (textResponse.EndsWith("```")) textResponse = textResponse.Substring(0, textResponse.Length - 3);
                        textResponse = textResponse.Trim();

                        using var parsedJson = JsonDocument.Parse(textResponse);
                        var root = parsedJson.RootElement;

                        if (root.TryGetProperty("ho_ten_tren_anh", out var pName))
                            result.HoTenDocDuoc = pName.GetString();

                        if (root.TryGetProperty("ma_sv_tren_anh", out var pCode))
                            result.MaSvDocDuoc = pCode.GetString();

                        if (root.TryGetProperty("gia_tri_chinh", out var pVal))
                            result.GiaTriChinh = pVal.GetString();

                        if (root.TryGetProperty("khop_thong_tin_sv", out var pMatch))
                            result.KhopThongTin = pMatch.GetBoolean();

                        if (root.TryGetProperty("diem_goi_y", out var pScore))
                            result.DiemGoiY = pScore.GetInt32();

                        if (root.TryGetProperty("do_tin_cay", out var pConf))
                            result.DoTinCay = pConf.GetDouble();

                        if (root.TryGetProperty("canh_bao", out var pWarn))
                            result.CanhBao = pWarn.GetString();
                    }
                }
                else
                {
                    _logger.LogError("Lỗi gọi Gemini Vision API: {StatusCode}", response.StatusCode);
                    result.CanhBao = "Không thể kết nối đến máy chủ AI OCR. Vui lòng kiểm tra lại cấu hình.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi phân tích AI OCR minh chứng.");
                result.CanhBao = "Lỗi xử lý AI: " + ex.Message;
            }

            return result;
        }

        // 4. TRỢ LÝ RAG AI TƯ VẤN QUY CHẾ ĐẠI HỌC THÀNH ĐÔNG
        public async Task<string> HoiTroLyQuyCheAsync(string cauHoi, int maSinhVien)
        {
            if (string.IsNullOrWhiteSpace(cauHoi))
            {
                return "Vui lòng nhập câu hỏi của bạn về quy chế rèn luyện hoặc giờ phục vụ cộng đồng.";
            }

            // Lấy toàn bộ tài liệu quy chế đang kích hoạt từ bảng TAI_LIEU_QUY_CHE_AI
            var danhSachQuyChe = await _context.TaiLieuQuyCheAis
                .Where(t => t.KichHoat)
                .ToListAsync();

            var contextBuilder = new StringBuilder();
            contextBuilder.AppendLine("=== TÀI LIỆU QUY CHẾ VÀ HƯỚNG DẪN ĐẠI HỌC THÀNH ĐÔNG ===");

            var refIds = new List<int>();
            foreach (var doc in danhSachQuyChe)
            {
                contextBuilder.AppendLine($"[Văn bản #{doc.MaTaiLieu}]: {doc.TieuDeVanBan} ({doc.SoHieuVanBan})");
                contextBuilder.AppendLine($"Chủ đề: {doc.ChuDe}");
                contextBuilder.AppendLine($"Nội dung: {doc.NoiDungTrichDoan}");
                contextBuilder.AppendLine("--------------------------------------------------");
                refIds.Add(doc.MaTaiLieu);
            }

            var apiKey = _config["GeminiAISettings:ApiKey"];
            var model = _config["GeminiAISettings:Model"] ?? "gemini-2.5-flash";

            string cauTraLoi;

            if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Contains("YOUR_GEMINI_API_KEY"))
            {
                cauTraLoi = "Theo quy định của Trường Đại học Thành Đông: Điểm rèn luyện được đánh giá theo 5 tiêu chí với tổng điểm tối đa là 100 điểm. Sinh viên bắt buộc phải tích lũy tối thiểu 60 giờ Phục vụ cộng đồng (PVCĐ) để đủ điều kiện xét tốt nghiệp (Ví dụ: hiến máu được cộng 8 giờ PVCĐ và 10đ ĐRL). Nếu có thắc mắc cụ thể về kết quả, bạn có thể tạo khiếu nại gửi tới Cố vấn học tập.";
            }
            else
            {
                try
                {
                    var systemPrompt = $@"Bạn là Trợ lý AI Tư vấn Quy chế Sinh viên của Trường Đại học Thành Đông.
Dưới đây là các tài liệu quy chế chính thức của nhà trường:
{contextBuilder}

Hãy trả lời câu hỏi của sinh viên một cách ân cần, chính xác, ngắn gọn, dựa trên các tài liệu quy chế được cung cấp ở trên.
Nếu câu hỏi không nằm trong quy chế, hãy hướng dẫn sinh viên liên hệ Phòng GDCT&CTSV hoặc Cố vấn học tập để được hướng dẫn trực tiếp.

Câu hỏi của sinh viên: ""{cauHoi}""";

                    var requestBody = new
                    {
                        contents = new[]
                        {
                            new
                            {
                                parts = new object[]
                                {
                                    new { text = systemPrompt }
                                }
                            }
                        },
                        generationConfig = new
                        {
                            temperature = 0.3,
                            maxOutputTokens = 800
                        }
                    };

                    var client = _httpClientFactory.CreateClient("GeminiApiClient");
                    var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

                    var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(endpoint, content);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(json);
                        var candidates = doc.RootElement.GetProperty("candidates");
                        if (candidates.GetArrayLength() > 0)
                        {
                            cauTraLoi = candidates[0]
                                .GetProperty("content")
                                .GetProperty("parts")[0]
                                .GetProperty("text")
                                .GetString() ?? "Không có nội dung phản hồi từ AI.";
                        }
                        else
                        {
                            cauTraLoi = "Không tìm thấy nội dung phản hồi.";
                        }
                    }
                    else
                    {
                        cauTraLoi = "Máy chủ AI hiện đang bận, vui lòng thử lại sau ít phút!";
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi gọi Chatbot RAG AI.");
                    cauTraLoi = "Đã xảy ra lỗi khi trao đổi với AI: " + ex.Message;
                }
            }

            // Lưu vết vào bảng LICH_SU_CHAT_AI
            try
            {
                var lichSu = new LichSuChatAi
                {
                    MaSinhVien = maSinhVien,
                    CauHoi = cauHoi,
                    CauTraLoi = cauTraLoi,
                    DanhSachMaTaiLieuThamKhao = string.Join(",", refIds),
                    ThoiGian = DateTime.Now
                };

                _context.LichSuChatAis.Add(lichSu);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không thể lưu lịch sử chat AI.");
            }

            return cauTraLoi;
        }
    }
}
