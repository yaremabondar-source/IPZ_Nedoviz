@echo off
chcp 65001 >nul
cd /d "%~dp0"
title Лаба 2 - клієнт
echo Запуск клієнта лаби 2 (перший раз 1-2 хв)...
dotnet run --project "lab2_15\lab2_15\lab2_15.csproj"
pause
