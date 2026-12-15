@echo off
chcp 65001 >nul
echo ===============================================================================
echo   KHỞI TẠO CƠ SỞ DỮ LIỆU SQL SERVER: ThanhDong_QuanLyRenLuyen_PVCD
echo ===============================================================================
echo.
set SQL_FILE=%~dp0ThanhDong_QuanLyRenLuyen_PVCD.sql

echo Đang thử nạp dữ liệu bằng sqlcmd vào localhost\SQLEXPRESS...
sqlcmd -S localhost\SQLEXPRESS -E -i "%SQL_FILE%"
if %ERRORLEVEL% equ 0 (
    echo.
    echo [V] NẠP CƠ SỞ DỮ LIỆU THÀNH CÔNG!
    echo Đã tạo đủ 18 bảng tiếng Việt và nạp tài khoản mẫu cho 4 vai trò.
    pause
    exit /b 0
)

echo.
echo Đang thử nạp dữ liệu vào SQL Server mặc định (localhost)...
sqlcmd -S localhost -E -i "%SQL_FILE%"
if %ERRORLEVEL% equ 0 (
    echo.
    echo [V] NẠP CƠ SỞ DỮ LIỆU THÀNH CÔNG!
    pause
    exit /b 0
)

echo.
echo [!] Không kết nối được tự động qua sqlcmd.
echo Bạn có thể mở SSMS (SQL Server Management Studio), mở file ThanhDong_QuanLyRenLuyen_PVCD.sql và bấm Execute (F5).
echo.
pause
