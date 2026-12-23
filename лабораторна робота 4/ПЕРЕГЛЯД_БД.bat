@echo off
chcp 65001 >nul
cd /d "%~dp0"
title БАЗА ДАНИХ лаби 4 (app.db)
mode con cols=170 lines=50
echo Запуск переглядача бази...
dotnet run --project "lab4_15\dbview\DbView.csproj" -- "lab4_15\server\app.db"
pause
