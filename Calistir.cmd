@echo off
setlocal
cd /d "%~dp0"
dotnet build "src\NotepadApp\NotepadApp.csproj" --nologo -v quiet
if errorlevel 1 (
    pause
    exit /b 1
)
start "" "%~dp0src\NotepadApp\bin\Debug\net10.0-windows\NotepadApp.exe"
exit /b 0
