@echo off
echo ===================================================
echo  YMH219-SpeechApp Calistiriliyor...
echo ===================================================
cd /d "%~dp0\..\src\SpeechApp"
dotnet run -c Release
pause
