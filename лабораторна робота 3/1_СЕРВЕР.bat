@echo off
chcp 65001 >nul
cd /d "%~dp0"
title СЕРВЕР лаби 3 (порт 5055)
echo Збірка сервера...
dotnet build "lab3_15\lab3_15\lab3_15.csproj" -v q -nologo > build_server.log 2>&1
if errorlevel 1 (type build_server.log & echo. & echo Помилка збірки сервера. & pause & exit /b 1)
echo Сервер запущено. Тут видно, хто і в якій панелі що натискає. Зупинка: Ctrl+C
dotnet run --no-build --project "lab3_15\lab3_15\lab3_15.csproj"
pause
