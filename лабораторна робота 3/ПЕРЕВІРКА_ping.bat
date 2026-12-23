@echo off
chcp 65001 >nul
cd /d "%~dp0"
title Лаба 3 - ping
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0ping.ps1"
echo.
pause
