@echo off
setlocal EnableExtensions
chcp 65001 >nul

set "ROOT_DIR=%~dp0"
set "TAI_KHOAN_CSPROJ=%ROOT_DIR%CauPhanTaiKhoan\CauPhanTaiKhoan.csproj"
set "TIM_KIEM_CSPROJ=%ROOT_DIR%CauPhanTimKiemSach\CauPhanTimKiemSach.csproj"
set "UNG_DUNG_CSPROJ=%ROOT_DIR%UngDungQuanLyThuVien\UngDungQuanLyThuVien.csproj"

set "TAI_KHOAN_DLL_OUT=%ROOT_DIR%CauPhanTaiKhoan\bin\Release\net10.0\CauPhanTaiKhoan.dll"
set "TIM_KIEM_DLL_OUT=%ROOT_DIR%CauPhanTimKiemSach\bin\Release\net10.0\CauPhanTimKiemSach.dll"
set "UNG_DUNG_BUILD_OUT=%ROOT_DIR%UngDungQuanLyThuVien\bin\Release\net10.0-windows"

set "GOI_DLL_DIR=%ROOT_DIR%CauPhanDaDongGoi"
set "THU_VIEN_DIR=%ROOT_DIR%UngDungQuanLyThuVien\ThuVien"
set "CHAY_THU_DIR=%ROOT_DIR%UngDungQuanLyThuVien\ChayThu"

echo ============================================================
echo   DONG GOI UNG DUNG QUAN LY THU VIEN (.NET 10 - Release)
echo ============================================================

if /I not "%OS%"=="Windows_NT" (
    echo [LOI] Script nay chi ho tro chay tren he dieu hanh Windows.
    exit /b 1
)

where dotnet >nul 2>&1
if errorlevel 1 (
    echo [LOI] Khong tim thay cong cu "dotnet" tren he thong.
    echo       Vui long cai dat .NET 10 SDK tu https://dotnet.microsoft.com/download/dotnet/10.0
    exit /b 1
)

dotnet --list-sdks 2>nul | findstr /R /B "10\." >nul
if errorlevel 1 (
    echo [LOI] Khong tim thay .NET 10 SDK.
    echo       Vui long cai dat .NET 10 SDK de build du an.
    dotnet --list-sdks
    exit /b 1
)

if not exist "%TAI_KHOAN_CSPROJ%" (
    echo [LOI] Khong tim thay file du an: "%TAI_KHOAN_CSPROJ%"
    exit /b 1
)
if not exist "%TIM_KIEM_CSPROJ%" (
    echo [LOI] Khong tim thay file du an: "%TIM_KIEM_CSPROJ%"
    exit /b 1
)
if not exist "%UNG_DUNG_CSPROJ%" (
    echo [LOI] Khong tim thay file du an: "%UNG_DUNG_CSPROJ%"
    exit /b 1
)

echo.
echo [1/6] Build CauPhanTaiKhoan (Release)...
dotnet build "%TAI_KHOAN_CSPROJ%" -c Release
if errorlevel 1 (
    echo [LOI] Build CauPhanTaiKhoan that bai.
    exit /b 1
)
if not exist "%TAI_KHOAN_DLL_OUT%" (
    echo [LOI] Khong tim thay ket qua build: "%TAI_KHOAN_DLL_OUT%"
    exit /b 1
)

echo.
echo [2/6] Build CauPhanTimKiemSach (Release)...
dotnet build "%TIM_KIEM_CSPROJ%" -c Release
if errorlevel 1 (
    echo [LOI] Build CauPhanTimKiemSach that bai.
    exit /b 1
)
if not exist "%TIM_KIEM_DLL_OUT%" (
    echo [LOI] Khong tim thay ket qua build: "%TIM_KIEM_DLL_OUT%"
    exit /b 1
)

echo.
echo [3/6] Dong goi hai DLL vao CauPhanDaDongGoi...
if exist "%GOI_DLL_DIR%" (
    rmdir /s /q "%GOI_DLL_DIR%"
    if errorlevel 1 (
        echo [LOI] Khong the don thu muc "%GOI_DLL_DIR%".
        exit /b 1
    )
)
mkdir "%GOI_DLL_DIR%"
copy /y "%TAI_KHOAN_DLL_OUT%" "%GOI_DLL_DIR%\CauPhanTaiKhoan.dll" >nul
if errorlevel 1 (
    echo [LOI] Sao chep CauPhanTaiKhoan.dll vao CauPhanDaDongGoi that bai.
    exit /b 1
)
copy /y "%TIM_KIEM_DLL_OUT%" "%GOI_DLL_DIR%\CauPhanTimKiemSach.dll" >nul
if errorlevel 1 (
    echo [LOI] Sao chep CauPhanTimKiemSach.dll vao CauPhanDaDongGoi that bai.
    exit /b 1
)

echo.
echo [4/6] Cap nhat hai DLL vao UngDungQuanLyThuVien\ThuVien...
if exist "%THU_VIEN_DIR%" (
    rmdir /s /q "%THU_VIEN_DIR%"
    if errorlevel 1 (
        echo [LOI] Khong the don thu muc "%THU_VIEN_DIR%".
        exit /b 1
    )
)
mkdir "%THU_VIEN_DIR%"
copy /y "%GOI_DLL_DIR%\CauPhanTaiKhoan.dll" "%THU_VIEN_DIR%\CauPhanTaiKhoan.dll" >nul
if errorlevel 1 (
    echo [LOI] Sao chep CauPhanTaiKhoan.dll vao ThuVien that bai.
    exit /b 1
)
copy /y "%GOI_DLL_DIR%\CauPhanTimKiemSach.dll" "%THU_VIEN_DIR%\CauPhanTimKiemSach.dll" >nul
if errorlevel 1 (
    echo [LOI] Sao chep CauPhanTimKiemSach.dll vao ThuVien that bai.
    exit /b 1
)

echo.
echo [5/6] Build UngDungQuanLyThuVien (Release)...
dotnet build "%UNG_DUNG_CSPROJ%" -c Release
if errorlevel 1 (
    echo [LOI] Build UngDungQuanLyThuVien that bai.
    exit /b 1
)

echo.
echo [6/6] Dong goi ung dung vao UngDungQuanLyThuVien\ChayThu...
if exist "%CHAY_THU_DIR%" (
    rmdir /s /q "%CHAY_THU_DIR%"
    if errorlevel 1 (
        echo [LOI] Khong the don thu muc "%CHAY_THU_DIR%". Kiem tra xem ung dung co dang chay hay khong.
        exit /b 1
    )
)
mkdir "%CHAY_THU_DIR%"
xcopy "%UNG_DUNG_BUILD_OUT%\*" "%CHAY_THU_DIR%\" /E /I /Y /Q >nul
if errorlevel 1 (
    echo [LOI] Sao chep tep build vao "%CHAY_THU_DIR%" that bai.
    exit /b 1
)

if exist "%CHAY_THU_DIR%\TaiKhoan.json" del /f /q "%CHAY_THU_DIR%\TaiKhoan.json" >nul 2>&1
if exist "%CHAY_THU_DIR%\Sach.json" del /f /q "%CHAY_THU_DIR%\Sach.json" >nul 2>&1

echo.
echo Kiem tra tinh day du cua goi chay thu...
set "THIEU_TEP=0"
for %%F in (
    "UngDungQuanLyThuVien.exe"
    "UngDungQuanLyThuVien.dll"
    "UngDungQuanLyThuVien.runtimeconfig.json"
    "UngDungQuanLyThuVien.deps.json"
    "CauPhanTaiKhoan.dll"
    "CauPhanTimKiemSach.dll"
) do (
    if not exist "%CHAY_THU_DIR%\%%~F" (
        echo [LOI] Thieu tep bat buoc trong ChayThu: %%~F
        set "THIEU_TEP=1"
    )
)

if "%THIEU_TEP%"=="1" (
    exit /b 1
)

echo.
echo ============================================================
echo   DONG GOI THANH CONG!
echo   Thu muc DLL  : %GOI_DLL_DIR%
echo   Thu muc chay : %CHAY_THU_DIR%
echo ============================================================
exit /b 0
