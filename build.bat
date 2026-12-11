@echo off
chcp 65001 > nul
echo Сборка проекта GameApp...
"%LOCALAPPDATA%\Microsoft\dotnet\dotnet.exe" build "%~dp0GameApp.csproj"
if %ERRORLEVEL% EQU 0 (
    echo Сборка успешно завершена!
) else (
    echo Ошибка сборки.
)
pause
