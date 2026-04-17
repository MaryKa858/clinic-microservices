@echo off
chcp 65001 > nul
title Clinic Microservices Manager
color 0A

:menu
cls
echo ========================================
echo    Clinic Microservices Manager
echo ========================================
echo.
echo   [1] Запустить все сервисы и приложения
echo   [2] Остановить все сервисы и приложения
echo   [3] Проверить статус
echo   [4] Открыть веб-сайт пациентов
echo   [5] Открыть API Gateway Swagger
echo   [6] Открыть десктоп-приложение
echo   [7] Выход
echo.
echo ========================================
set /p choice="Выберите действие (1-7): "

if "%choice%"=="1" goto start
if "%choice%"=="2" goto stop
if "%choice%"=="3" goto status
if "%choice%"=="4" goto web
if "%choice%"=="5" goto swagger
if "%choice%"=="6" goto desktop
if "%choice%"=="7" goto exit

echo Неверный выбор! Попробуйте снова.
timeout /t 2 /nobreak > nul
goto menu

:start
call start-all-services.bat
goto menu

:stop
call stop-all-services.bat
goto menu

:status
call check-status.bat
goto menu

:web
start http://localhost:5005
echo Веб-сайт пациентов открыт в браузере
timeout /t 2 /nobreak > nul
goto menu

:swagger
start http://localhost:5000/swagger
echo API Gateway Swagger открыт
timeout /t 2 /nobreak > nul
goto menu

:desktop
cd D:\ClinicMicroservices\src\Clients\ClinicDesktop
start ClinicDesktop.exe
echo Десктоп-приложение запущено
timeout /t 2 /nobreak > nul
goto menu

:exit
echo.
echo До свидания!
exit