@echo off
set "CSC64=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "CSC32=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"

if exist "%CSC64%" (
    set "CSC=%CSC64%"
) else if exist "%CSC32%" (
    set "CSC=%CSC32%"
) else (
    echo [ERROR] No se encontro csc.exe en las rutas estandar de .NET Framework.
    pause
    exit /b 1
)

set "ICON_FLAG="
if exist "icono.ico" (
    set "ICON_FLAG=/win32icon:icono.ico"
)

"%CSC%" /target:winexe %ICON_FLAG% /out:RadeonProfileGui.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll QuickPerf.cs

if %errorlevel% equ 0 (
    echo [OK] Compilado correctamente: RadeonProfileGui.exe
) else (
    echo [ERROR] Revisa los mensajes del compilador.
)

pause