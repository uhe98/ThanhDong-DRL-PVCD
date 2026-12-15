@echo off
chcp 65001 >nul
echo ===============================================================================
echo   HỆ THỐNG QUẢN LÝ ĐRL & PVCĐ - TRƯỜNG ĐẠI HỌC THÀNH ĐÔNG (KLTN)
echo   ĐANG KHỞI CHẠY ỨNG DỤNG C# ASP.NET CORE MVC (.NET 8)...
echo ===============================================================================

set "PATH=%LOCALAPPDATA%\Microsoft\dotnet;%PATH%"
set "DOTNET_ROOT=%LOCALAPPDATA%\Microsoft\dotnet"

cd /d "%~dp0ThanhDong_DRL_Api"

echo.
echo [1/2] Đang khởi động Web Server...
echo Đường dẫn website: http://localhost:5000
echo.

start "" "http://localhost:5000"

"%LOCALAPPDATA%\Microsoft\dotnet\dotnet.exe" run
if %ERRORLEVEL% neq 0 (
    echo.
    echo Đang thử lệnh dotnet run mặc định...
    dotnet run
)

pause
