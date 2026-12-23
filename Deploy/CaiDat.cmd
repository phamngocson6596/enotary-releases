@echo off
rem ======================================================================
rem  Cai dat E-Notary (add-in cong chung cho Word), chay offline.
rem  1. Kiem tra .NET Framework 4 va VSTO Runtime, thieu thi cai tu prereq\
rem  2. Chep add-in vao %LOCALAPPDATA%\E-Notary va dang ky voi Word
rem     (giong cach Visual Studio nap add-in khi chay thu), khong dung
rem     VSTOInstaller.exe vi tren nhieu may no bi loi cau hinh.
rem  Chi buoc cai .NET / VSTO Runtime moi can quyen Administrator.
rem ======================================================================
setlocal EnableExtensions
title Cai dat E-Notary - add-in cong chung cho Word
set "HERE=%~dp0"
cd /d "%HERE%"
set "SRC=%HERE%addin"
set "DEST=%LOCALAPPDATA%\E-Notary"
rem Thu muc cai cua ban truoc khi doi ten (TamaNotary), xoa sau khi cai xong.
set "DEST_CU=%LOCALAPPDATA%\TamaNotary"
set "ADDINKEY=HKCU\Software\Microsoft\Office\Word\Addins\TamaCOMAddin"
set "INCKEY=HKCU\Software\Microsoft\VSTO\Security\Inclusion\{3F6A2C1E-8B4D-4E7A-9C05-7D1B2E4F6A83}"

echo.
echo  =====================================================
echo      CAI DAT E-NOTARY - ADD-IN CONG CHUNG CHO WORD
echo  =====================================================
echo.

if exist "%SRC%\TamaCOMAddin.vsto" goto :CoFileAddin
echo  [LOI] Khong thay thu muc addin nam canh file nay.
echo        Hay giai nen toan bo file zip ra mot thu muc roi chay lai.
goto :KetThucLoi
:CoFileAddin

call :CoBanCu
if errorlevel 1 goto :KhongCoBanCu
echo  [!] May dang co ban cai theo kieu cu, ten TamaNotary trong Control Panel.
echo      Hay go ban cu truoc: Control Panel, muc Programs and Features,
echo      chon TamaNotary, bam Uninstall. Sau do chay lai CaiDat.cmd.
goto :KetThucLoi
:KhongCoBanCu

rem ---------------- 1. .NET Framework 4 ----------------
call :CoDotNet4
if not errorlevel 1 goto :DotNetOK
echo  [..] May chua co .NET Framework 4, can cai them.
call :CaiDotNet
if errorlevel 1 goto :KetThucLoi
call :CoDotNet4
if not errorlevel 1 goto :DotNetOK
echo  [LOI] Da chay bo cai .NET nhung van chua thay .NET Framework 4.
echo        Hay khoi dong lai may roi chay lai CaiDat.cmd.
goto :KetThucLoi
:DotNetOK
echo  [OK] May da co .NET Framework 4.

rem ---------------- 2. VSTO Runtime ----------------
call :CoVstoRuntime
if not errorlevel 1 goto :VstoOK
echo  [..] May chua co VSTO Runtime (Visual Studio Tools for Office), can cai them.
call :CaiVsto
if errorlevel 1 goto :KetThucLoi
call :CoVstoRuntime
if not errorlevel 1 goto :VstoOK
echo  [LOI] Da cai VSTO Runtime nhung van chua thay.
echo        Hay khoi dong lai may roi chay lai CaiDat.cmd.
goto :KetThucLoi
:VstoOK
echo  [OK] May da co VSTO Runtime.

rem ---------------- 3. Add-in ----------------
call :ChoTatWord
echo  [..] Dang chep add-in vao %DEST%
if not exist "%DEST%" mkdir "%DEST%"
xcopy "%SRC%\*" "%DEST%\" /Y /Q /R >nul
if errorlevel 1 (
    echo  [LOI] Khong chep duoc file add-in. Hay tat Word roi chay lai.
    goto :KetThucLoi
)
rem Bo dau "tai tu Internet" (Zone.Identifier) tren file add-in, de Word khong chan nap DLL.
rem Can PowerShell 3 tro len; may khong co thi bo qua, khong bao loi.
powershell -NoProfile -ExecutionPolicy Bypass -Command "Get-ChildItem -LiteralPath '%DEST%' | Unblock-File" >nul 2>&1

echo  [..] Dang dang ky add-in voi Word
set "VSTOFILE=%DEST%\TamaCOMAddin.vsto"
reg add "%ADDINKEY%" /v Manifest /t REG_SZ /d "file:///%VSTOFILE%|vstolocal" /f >nul
if errorlevel 1 goto :LoiRegistry
reg add "%ADDINKEY%" /v FriendlyName /t REG_SZ /d "E-Notary" /f >nul
reg add "%ADDINKEY%" /v Description /t REG_SZ /d "E-Notary - ho tro soan thao cong chung" /f >nul
reg add "%ADDINKEY%" /v LoadBehavior /t REG_DWORD /d 3 /f >nul
if errorlevel 1 goto :LoiRegistry

rem Danh sach tin cay cua VSTO: Word nap add-in ma khong hoi lai.
set "PUBKEY="
if exist "%SRC%\publickey.txt" set /p PUBKEY=<"%SRC%\publickey.txt"
if not defined PUBKEY goto :KhongCoKhoa
reg add "%INCKEY%" /v Url /t REG_SZ /d "file:///%VSTOFILE%" /f >nul
reg add "%INCKEY%" /v PublicKey /t REG_SZ /d "%PUBKEY%" /f >nul
goto :DaDangKy
:KhongCoKhoa
echo  [!] Khong co publickey.txt: lan dau mo Word se hoi co tin add-in khong, bam Install.
:DaDangKy

echo.
if exist "%DEST_CU%\TamaCOMAddin.vsto" rmdir /s /q "%DEST_CU%"

echo  [XONG] Da cai xong E-Notary.
echo         Mo Word, tab E-Notary se hien tren ribbon.
if defined CAN_KHOI_DONG_LAI echo  [!] Vua cai .NET Framework: nen khoi dong lai may truoc khi mo Word.
echo.
pause
exit /b 0

:LoiRegistry
echo  [LOI] Khong ghi duoc registry de dang ky add-in.
goto :KetThucLoi

:KetThucLoi
echo.
echo  Cai dat CHUA xong. Chup man hinh nay gui cho nguoi ho tro neu can.
echo.
pause
exit /b 1


rem ======================================================================
rem  Cac ham phu
rem ======================================================================

:CoDotNet4
reg query "HKLM\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" /v Install 2>nul | find "0x1" >nul
exit /b %errorlevel%

:CoVstoRuntime
rem Giong cach kiem cua bo cai Microsoft: v4R = VSTO Runtime cai rieng, v4 = di kem Office.
for %%K in ("HKLM\SOFTWARE\Microsoft\VSTO Runtime Setup\v4R" "HKLM\SOFTWARE\Wow6432Node\Microsoft\VSTO Runtime Setup\v4R" "HKLM\SOFTWARE\Microsoft\VSTO Runtime Setup\v4" "HKLM\SOFTWARE\Wow6432Node\Microsoft\VSTO Runtime Setup\v4") do (
    reg query %%K /v Version >nul 2>&1 && exit /b 0
)
exit /b 1

:CoBanCu
rem Ban cu cai bang ClickOnce: Manifest khong co "vstolocal".
reg query "%ADDINKEY%" /v Manifest >nul 2>&1
if errorlevel 1 exit /b 1
reg query "%ADDINKEY%" /v Manifest 2>nul | find /I "vstolocal" >nul
if not errorlevel 1 exit /b 1
exit /b 0

:ChoTatWord
tasklist /FI "IMAGENAME eq WINWORD.EXE" 2>nul | find /I "WINWORD.EXE" >nul
if errorlevel 1 exit /b 0
echo  [!] Word dang mo. Hay luu va tat het cua so Word, roi bam phim bat ky de tiep tuc.
pause >nul
goto :ChoTatWord

:CanQuyenAdmin
fltmc >nul 2>&1
if not errorlevel 1 exit /b 0
echo.
echo  [!] Buoc nay can quyen Administrator.
echo      Dong cua so nay, bam chuot phai vao CaiDat.cmd, chon "Run as administrator".
exit /b 1

:CaiVsto
if exist "%HERE%prereq\vstor_redist.exe" goto :CaiVsto_CoFile
echo  [LOI] Khong thay file prereq\vstor_redist.exe trong bo cai.
echo        Tai "Visual Studio 2010 Tools for Office Runtime" tai trang Microsoft:
echo        https://www.microsoft.com/en-us/download/details.aspx?id=105522
echo        roi chep vstor_redist.exe vao thu muc prereq.
echo        Hoac dung bo cai day du: file zip co chu "kem-NET-VSTO".
exit /b 1
:CaiVsto_CoFile
call :CanQuyenAdmin
if errorlevel 1 exit /b 1
echo  [..] Dang cai VSTO Runtime, vui long doi...
"%HERE%prereq\vstor_redist.exe" /q /norestart
set "RC=%errorlevel%"
if "%RC%"=="0" exit /b 0
if "%RC%"=="3010" exit /b 0
echo  [LOI] Cai VSTO Runtime that bai, ma loi %RC%.
exit /b 1

:CaiDotNet
call :CanQuyenAdmin
if errorlevel 1 exit /b 1
set "DOTNET_OK="
set "DOTNET_DA_THU="
rem Thu lan luot: ban moi truoc, khong duoc thi lui ve .NET 4.0 (cai duoc ca Win7 chua SP1).
for %%F in (ndp48-x86-x64-allos-enu.exe NDP462-KB3151800-x86-x64-AllOS-ENU.exe dotNetFx40_Full_x86_x64.exe) do (
    if not defined DOTNET_OK if exist "%HERE%prereq\%%F" call :ChayCaiDotNet "%HERE%prereq\%%F"
)
if defined DOTNET_OK exit /b 0
if defined DOTNET_DA_THU goto :CaiDotNet_Hong
echo  [LOI] Khong thay bo cai .NET Framework trong thu muc prereq.
echo        Tai ".NET Framework 4 Offline Installer" dotNetFx40_Full_x86_x64.exe tai:
echo        https://dotnet.microsoft.com/en-us/download/dotnet-framework/net40
echo        roi chep vao thu muc prereq.
echo        Hoac dung bo cai day du: file zip co chu "kem-NET-VSTO".
exit /b 1
:CaiDotNet_Hong
echo  [LOI] Khong cai duoc .NET Framework tren may nay.
echo        Thu khoi dong lai may roi chay lai CaiDat.cmd bang quyen Administrator.
exit /b 1

:ChayCaiDotNet
set "DOTNET_DA_THU=1"
echo  [..] Dang cai %~nx1, co the mat 5-15 phut, vui long doi...
call :MoDichVu wuauserv
call :MoDichVu TrustedInstaller
"%~1" /q /norestart
set "RC=%errorlevel%"
call :TraDichVu
if "%RC%"=="0" set "DOTNET_OK=1"
if "%RC%"=="3010" set "DOTNET_OK=1"
if "%RC%"=="3010" set "CAN_KHOI_DONG_LAI=1"
if "%RC%"=="1641" set "DOTNET_OK=1"
if defined DOTNET_OK echo  [OK] Da cai xong %~nx1
if not defined DOTNET_OK echo  [!] %~nx1 cai khong duoc, ma loi %RC%.
exit /b 0

:MoDichVu
rem Ban Windows ghost hay tat Windows Update / Windows Modules Installer,
rem lam bo cai .NET bao loi 0x80070422. Tam bat lai trong luc cai.
sc qc %1 2>nul | find "DISABLED" >nul
if errorlevel 1 exit /b 0
sc config %1 start= demand >nul
set "DV_DA_MO=%DV_DA_MO% %1"
echo       Tam bat dich vu %1 trong luc cai.
exit /b 0

:TraDichVu
if not defined DV_DA_MO exit /b 0
for %%S in (%DV_DA_MO%) do (
    sc stop %%S >nul 2>&1
    sc config %%S start= disabled >nul
)
set "DV_DA_MO="
exit /b 0
