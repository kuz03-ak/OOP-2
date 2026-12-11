@echo off
cd /d "%~dp0"
if exist "%LOCALAPPDATA%\Microsoft\dotnet\dotnet.exe" (
    start "" "%LOCALAPPDATA%\Microsoft\dotnet\dotnet.exe" "%~dp0bin\Debug\net8.0-windows\GameApp.dll"
) else (
    start "" "%~dp0bin\Debug\net8.0-windows\GameApp.exe"
)
