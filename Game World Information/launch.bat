@echo off
title Legends of Avantris Launcher
echo ========================================================
echo        LEGENDS OF AVANTRIS: INFORMATION HUB Launcher
echo ========================================================
echo.

:: Check for PowerShell first to run launch.ps1 with execution bypass
where powershell >nul 2>nul
if %errorlevel% equ 0 (
    echo Launching via PowerShell...
    powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0launch.ps1"
    exit /b
)

:: Fallback if PowerShell is somehow missing
where python >nul 2>nul
if %errorlevel% equ 0 (
    echo Python detected. Starting local background server on port 8000...
    start /B python -m http.server 8000 >nul 2>&1
    timeout /t 1 >nul
    echo Launching web browser at http://localhost:8000/index.html...
    start http://localhost:8000/index.html
) else (
    echo Launching index.html directly as a local file...
    start index.html
)

echo.
echo Done! Enjoy exploring Avantris.
timeout /t 2 >nul
exit
