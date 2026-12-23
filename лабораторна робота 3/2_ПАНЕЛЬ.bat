@echo off
chcp 65001 >nul
cd /d "%~dp0"
set "EXE=lab3_15\lab3_15.Panel\bin\Debug\net8.0-windows\lab3_15.Panel.exe"
if not exist "%EXE%" (
  echo Перша збірка панелі...
  dotnet build "lab3_15\lab3_15.Panel\lab3_15.Panel.csproj" -v q -nologo > build_panel.log 2>&1
  if errorlevel 1 (type build_panel.log & echo. & echo Помилка збірки панелі. & pause & exit /b 1)
)
start "" "%EXE%"
