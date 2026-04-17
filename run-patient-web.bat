@echo off
chcp 65001 > nul
title Patient Web Launcher
echo ========================================
echo   Запуск Patient Web
echo ========================================
echo.

:: Получаем текущую директорию
set "ROOT_DIR=%~dp0"
set "ROOT_DIR=%ROOT_DIR:~0,-1%"

echo Проверка доступности API Gateway...
curl -s -o nul -w "%%{http_code}" http://localhost:5000/gateway/health > temp.txt 2>nul
set /p status=<temp.txt
del temp.txt 2>nul

if "%status%"=="200" (
    echo API Gateway доступен. Запускаем Patient Web...
    echo.
    start "Patient Web" cmd /k "cd /d "%ROOT_DIR%\src\Clients\ClinicWebSite\ClinicWebSite" && echo Patient Web запускается на http://localhost:5200 && dotnet run --urls=http://localhost:5200"
    echo.
    echo Открываем Patient Web в Yandex Browser...
    timeout /t 5 /nobreak > nul
    start yandex http://localhost:5200
) else (
    echo ВНИМАНИЕ: API Gateway не доступен!
    echo Пожалуйста, сначала запустите все сервисы через clinic-manager.bat
    echo.
    pause
)