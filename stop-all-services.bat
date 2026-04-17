@echo off
chcp 65001 > nul
title Clinic Microservices Stopper
echo ========================================
echo   Clinic Microservices Stopper
echo ========================================
echo.
echo Остановка всех микросервисов...
echo.

:: Находим и завершаем все процессы dotnet
tasklist /FI "IMAGENAME eq dotnet.exe" 2>NUL | find /I /N "dotnet.exe">NUL
if "%ERRORLEVEL%"=="0" (
    echo Найдены запущенные процессы dotnet. Завершаем...
    taskkill /F /IM dotnet.exe > nul 2>&1
    echo.
    echo Все процессы успешно остановлены.
) else (
    echo Нет запущенных процессов dotnet.
)

echo.
echo ========================================
echo   Все сервисы остановлены
echo ========================================
echo.
pause