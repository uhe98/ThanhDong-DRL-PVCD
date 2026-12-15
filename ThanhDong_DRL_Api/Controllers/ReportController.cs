using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThanhDong_DRL_MVC.Services;

namespace ThanhDong_DRL_MVC.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }

        // TẢI PHIẾU ĐRL CÁ NHÂN RA FILE PDF (QUESTPDF)
        [HttpGet]
        public async Task<IActionResult> XuatPhieuPdf(int maPhieu)
        {
            try
            {
                var pdfBytes = await _reportService.XuatPhieuDrlPdfAsync(maPhieu);
                var fileName = $"PhieuDRL_ThanhDong_{maPhieu}_{DateTime.Now:yyyyMMdd}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi xuất PDF: " + ex.Message);
            }
        }

        // TẢI BÁO CÁO TOÀN LỚP RA EXCEL (.XLSX)
        [HttpGet]
        [Authorize(Roles = "ActivityManager,Approver,Admin")]
        public async Task<IActionResult> XuatExcelLop(string maLop, int maHocKy)
        {
            try
            {
                var excelBytes = await _reportService.XuatBaoCaoLopExcelAsync(maLop, maHocKy);
                var fileName = $"BaoCaoDRL_{maLop}_HK{maHocKy}_{DateTime.Now:yyyyMMdd}.xlsx";
                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi xuất Excel: " + ex.Message);
            }
        }

        // TẢI BÁO CÁO TOÀN TRƯỜNG CHO BGH / PHÒNG CTSV
        [HttpGet]
        [Authorize(Roles = "Approver,Admin")]
        public async Task<IActionResult> XuatExcelToanTruong(int maHocKy)
        {
            try
            {
                var excelBytes = await _reportService.XuatBaoCaoToanTruongExcelAsync(maHocKy);
                var fileName = $"BaoCaoTongHop_ToanTruong_HK{maHocKy}_{DateTime.Now:yyyyMMdd}.xlsx";
                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi xuất Excel toàn trường: " + ex.Message);
            }
        }
    }
}
