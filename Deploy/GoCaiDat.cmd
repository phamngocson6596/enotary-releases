@echo off
rem Go cai dat E-Notary (add-in cong chung cho Word).
setlocal EnableExtensions
title Go cai dat E-Notary
set "DEST=%LOCALAPPDATA%\E-Notary"
set "DEST_CU=%LOCALAPPDATA%\TamaNotary"
set "ADDINKEY=HKCU\Software\Microsoft\Office\Word\Addins\TamaCOMAddin"
set "INCKEY=HKCU\Software\Microsoft\VSTO\Security\Inclusion\{3F6A2C1E-8B4D-4E7A-9C05-7D1B2E4F6A83}"

echo.
echo  Go cai dat E-Notary...
echo.

:ChoTatWord
tasklist /FI "IMAGENAME eq WINWORD.EXE" 2>nul | find /I "WINWORD.EXE" >nul
if errorlevel 1 goto :WordDaTat
echo  [!] Word dang mo. Hay luu va tat het cua so Word, roi bam phim bat ky de tiep tuc.
pause >nul
goto :ChoTatWord
:WordDaTat

reg query "%ADDINKEY%" /v Manifest 2>nul | find /I "vstolocal" >nul
if errorlevel 1 goto :KhongPhaiBanMoi

reg delete "%ADDINKEY%" /f >nul 2>&1
reg delete "%INCKEY%" /f >nul 2>&1
if exist "%DEST%" rmdir /s /q "%DEST%"
if exist "%DEST_CU%\TamaCOMAddin.vsto" rmdir /s /q "%DEST_CU%"
echo  [XONG] Da go E-Notary.
echo.
pause
exit /b 0

:KhongPhaiBanMoi
echo  Khong thay E-Notary cai bang CaiDat.cmd tren may nay.
echo  Neu la ban cai theo kieu cu, ten TamaNotary, hay go trong Control Panel,
echo  muc Programs and Features, chon TamaNotary, bam Uninstall.
echo.
pause
exit /b 1
