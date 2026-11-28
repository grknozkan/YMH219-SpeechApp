@echo off
echo ===================================================
echo  YMH219-SpeechApp Derleniyor...
echo ===================================================
cd /d "%~dp0\.."
dotnet build YMH219-SpeechApp.sln -c Release
if %ERRORLEVEL% EQU 0 (
    echo.
    echo Derleme basariyla tamamlandi.
) else (
    echo.
    echo Hata: Proje derlenemedi!
)
pause
