@echo off
chcp 65001 > nul
title Clinic Microservices Status Check
color 0E

echo ========================================
echo    Clinic Microservices Status Check
echo ========================================
echo.
echo Проверка статуса сервисов...
echo.

setlocal enabledelayedexpansion

:: Проверка микросервисов
echo [1/7] Проверка Patient Service (5001)...
curl -s -o nul -w "%%{http_code}" http://localhost:5001/health > temp.txt 2>nul
set /p status=<temp.txt
if "!status!"=="200" (echo   ✅ Patient Service: РАБОТАЕТ) else (echo   ❌ Patient Service: НЕ ДОСТУПЕН [!status!])

echo.
echo [2/7] Проверка Doctor Service (5002)...
curl -s -o nul -w "%%{http_code}" http://localhost:5002/health > temp.txt 2>nul
set /p status=<temp.txt
if "!status!"=="200" (echo   ✅ Doctor Service: РАБОТАЕТ) else (echo   ❌ Doctor Service: НЕ ДОСТУПЕН [!status!])

echo.
echo [3/7] Проверка Service Catalog (5004)...
curl -s -o nul -w "%%{http_code}" http://localhost:5004/health > temp.txt 2>nul
set /p status=<temp.txt
if "!status!"=="200" (echo   ✅ Service Catalog: РАБОТАЕТ) else (echo   ❌ Service Catalog: НЕ ДОСТУПЕН [!status!])

echo.
echo [4/7] Проверка Appointment Service (5003)...
curl -s -o nul -w "%%{http_code}" http://localhost:5003/health > temp.txt 2>nul
set /p status=<temp.txt
if "!status!"=="200" (echo   ✅ Appointment Service: РАБОТАЕТ) else (echo   ❌ Appointment Service: НЕ ДОСТУПЕН [!status!])

echo.
echo [5/7] Проверка API Gateway (5000)...
curl -s -o nul -w "%%{http_code}" http://localhost:5000/gateway/health > temp.txt 2>nul
set /p status=<temp.txt
if "!status!"=="200" (echo   ✅ API Gateway: РАБОТАЕТ) else (echo   ❌ API Gateway: НЕ ДОСТУПЕН [!status!])

echo.
echo [6/7] Проверка веб-сайта (5005)...
curl -s -o nul -w "%%{http_code}" http://localhost:5005 > temp.txt 2>nul
set /p status=<temp.txt
if "!status!"=="200" (echo   ✅ Веб-сайт: РАБОТАЕТ) else (echo   ❌ Веб-сайт: НЕ ДОСТУПЕН [!status!])

echo.
echo [7/7] Проверка десктоп-приложения...
tasklist /FI "IMAGENAME eq ClinicDesktop.exe" 2>NUL | find /I /N "ClinicDesktop.exe">NUL
if "%ERRORLEVEL%"=="0" (
    echo   ✅ Десктоп-приложение: ЗАПУЩЕНО
) else (
    echo   ❌ Десктоп-приложение: НЕ ЗАПУЩЕНО
)

del temp.txt 2>nul

echo.
echo ========================================
echo   Проверка завершена
echo ========================================
echo.
pause