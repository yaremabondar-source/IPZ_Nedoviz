@echo off
chcp 65001 >nul
cd /d "%~dp0"
title Лаба 3 - сервер (порт 5055)
echo Запуск сервера лаби 3. Зупинка: Ctrl+C
dotnet run --project "lab3_15\lab3_15\lab3_15.csproj"
pause
