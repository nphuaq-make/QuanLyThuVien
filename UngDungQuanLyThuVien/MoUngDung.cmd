@echo off
setlocal EnableExtensions
chcp 65001 >nul

set "APP_DIR=%~dp0"
for %%I in ("%APP_DIR%..") do set "SOLUTION_DIR=%%~fI\"
set "BUILD_SCRIPT=%SOLUTION_DIR%TaoUngDung.cmd"
set "CHAY_THU_DIR=%APP_DIR%ChayThu"
set "EXE_PATH=%CHAY_THU_DIR%\UngDungQuanLyThuVien.exe"

if /I not "%OS%"=="Windows_NT" (
    echo [LOI] Ung dung chi ho tro chay tren Windows.
    exit /b 1
)

if not exist "%EXE_PATH%" goto :CHUA_DONG_GOI
if not exist "%CHAY_THU_DIR%\CauPhanTaiKhoan.dll" goto :CHUA_DONG_GOI
if not exist "%CHAY_THU_DIR%\CauPhanTimKiemSach.dll" goto :CHUA_DONG_GOI
goto :KIEM_TRA_RUNTIME

:CHUA_DONG_GOI
echo [THONG BAO] Chua tim thay ban dong goi hop le trong "%CHAY_THU_DIR%".
if not exist "%BUILD_SCRIPT%" (
    echo [LOI] Khong tim thay script build "%BUILD_SCRIPT%".
    exit /b 1
)
echo Dang goi TaoUngDung.cmd de build va dong goi ung dung...
call "%BUILD_SCRIPT%"
if errorlevel 1 (
    echo [LOI] Khong the build va dong goi ung dung. Vui long kiem tra lai loi o tren.
    exit /b 1
)
if not exist "%EXE_PATH%" (
    echo [LOI] Khong tim thay "%EXE_PATH%" sau khi dong goi.
    exit /b 1
)

:KIEM_TRA_RUNTIME
where dotnet >nul 2>&1
if errorlevel 1 (
    echo [LOI] May chua cai dat .NET 10 Desktop Runtime.
    echo       Vui long tai va cai dat .NET 10 Windows Desktop Runtime x64 tai:
    echo       https://dotnet.microsoft.com/download/dotnet/10.0
    exit /b 1
)

dotnet --list-runtimes 2>nul | findstr /R /C:"Microsoft\.WindowsDesktop\.App 10\." >nul
if errorlevel 1 (
    echo [LOI] Khong tim thay .NET 10 Windows Desktop Runtime ^(Microsoft.WindowsDesktop.App 10.x^).
    echo       Vui long cai dat .NET 10 Windows Desktop Runtime tai:
    echo       https://dotnet.microsoft.com/download/dotnet/10.0
    echo       Cac runtime hien co tren may:
    dotnet --list-runtimes
    exit /b 1
)

tasklist /FI "IMAGENAME eq UngDungQuanLyThuVien.exe" 2>nul | find /I "UngDungQuanLyThuVien.exe" >nul
if not errorlevel 1 (
    echo [THONG BAO] UngDungQuanLyThuVien.exe dang chay. Khong mo them tien trinh trung lap.
    exit /b 0
)

echo Dang khoi chay UngDungQuanLyThuVien.exe...
ver >nul
start "" /D "%CHAY_THU_DIR%" "%EXE_PATH%"
if errorlevel 1 (
    echo [LOI] Khong the khoi chay "%EXE_PATH%".
    exit /b 1
)

exit /b 0
