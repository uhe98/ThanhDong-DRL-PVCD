@echo off
chcp 65001 >nul
echo ===============================================================================
echo   HỆ THỐNG QUẢN LÝ ĐRL & PVCĐ - TRƯỜNG ĐẠI HỌC THÀNH ĐÔNG (KLTN)
echo   ĐANG MỞ DỰ ÁN TRÊN VISUAL STUDIO CODE (MÀU XANH)...
echo ===============================================================================

set PROJECT_DIR=%~dp0ThanhDong_DRL_Api

if exist "%LOCALAPPDATA%\Programs\Microsoft VS Code\Code.exe" (
    start "" "%LOCALAPPDATA%\Programs\Microsoft VS Code\Code.exe" "%PROJECT_DIR%"
    goto OPENED
)

if exist "C:\Program Files\Microsoft VS Code\Code.exe" (
    start "" "C:\Program Files\Microsoft VS Code\Code.exe" "%PROJECT_DIR%"
    goto OPENED
)

where code >nul 2>nul
if %ERRORLEVEL% equ 0 (
    code "%PROJECT_DIR%"
    goto OPENED
)

echo Không tìm thấy VS Code trong đường dẫn mặc định. Mở thư mục dự án trong File Explorer...
explorer "%PROJECT_DIR%"

:OPENED
echo.
echo [V] Đã mở thư mục dự án: %PROJECT_DIR%
echo.
echo ===============================================================================
echo HƯỚNG DẪN CHẠY TRONG VS CODE:
echo 1. Trong VS Code, mở menu Terminal -> New Terminal (hoặc bấm phím tắt Ctrl + `)
echo 2. Gõ lệnh: dotnet run
echo 3. Nhấn Enter và mở trình duyệt tại: http://localhost:5000
echo ===============================================================================
pause
