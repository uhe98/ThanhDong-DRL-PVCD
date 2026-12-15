using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using QuestPDF.Infrastructure;
using ThanhDong_DRL_MVC.Data;
using ThanhDong_DRL_MVC.Services;

// Cấu hình QuestPDF Community License (hợp lệ cho KLTN / đồ án phi thương mại)
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// 1. CẤU HÌNH DATABASE (SQL SERVER)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. CẤU HÌNH CONTROLLERS VÀ RAZOR VIEWS
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// 3. CẤU HÌNH XÁC THỰC COOKIE (RBAC PHÂN QUYỀN 4 VAI TRÒ)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireStudent", policy => policy.RequireRole("Student", "Admin"));
    options.AddPolicy("RequireActivityManager", policy => policy.RequireRole("ActivityManager", "Admin"));
    options.AddPolicy("RequireApprover", policy => policy.RequireRole("Approver", "Admin"));
    options.AddPolicy("RequireAdmin", policy => policy.RequireRole("Admin"));
});

// 4. ĐĂNG KÝ DEPENDENCY INJECTION CHO SERVICES (AI, SCORE, REPORT)
builder.Services.AddHttpClient("GeminiApiClient", client =>
{
    client.Timeout = TimeSpan.FromSeconds(60);
});

builder.Services.AddScoped<IAiService, AiService>();
builder.Services.AddScoped<IScoreCalculatorService, ScoreCalculatorService>();
builder.Services.AddScoped<IReportService, ReportService>();

var app = builder.Build();

// 5. CẤU HÌNH HTTP REQUEST PIPELINE
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

// Thư mục lưu trữ tệp tĩnh Uploads (minh chứng và khiếu nại)
var uploadPath = Path.Combine(builder.Environment.ContentRootPath, "Uploads");
if (!Directory.Exists(uploadPath))
{
    Directory.CreateDirectory(uploadPath);
    Directory.CreateDirectory(Path.Combine(uploadPath, "MinhChung"));
    Directory.CreateDirectory(Path.Combine(uploadPath, "KhieuNai"));
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadPath),
    RequestPath = "/uploads"
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Route mặc định mở ngay trang Portal điều hướng Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
