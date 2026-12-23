@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo Запуск сервера і клієнта лаби 4 у двох вікнах...
start "Лаба 4 - сервер" cmd /k "chcp 65001 >nul & dotnet run --project lab4_15\server\lab4_15.Server.csproj"
echo Чекаємо 10 секунд, поки стартує сервер...
timeout /t 10 /nobreak >nul
start "Лаба 4 - клієнт" cmd /k "chcp 65001 >nul & dotnet run --project lab4_15\lab4_15\lab4_15.csproj"
