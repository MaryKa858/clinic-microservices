@echo off
chcp 65001 > nul
title Clinic Microservices Launcher
color 0A

echo ========================================
echo    Clinic Microservices Launcher
echo ========================================
echo.

:: Проверяем, не запущены ли уже сервисы
tasklist /FI "IMAGENAME eq dotnet.exe" 2>NUL | find /I /N "dotnet.exe">NUL
if "%ERRORLEVEL%"=="0" (
    echo [ВНИМАНИЕ] Обнаружены запущенные процессы dotnet.
    echo Возможно, сервисы уже запущены.
    echo.
    choice /C YN /M "Хотите остановить существующие процессы и запустить заново"
    if errorlevel 2 goto :skip_kill
    if errorlevel 1 (
        echo.
        echo Останавливаем существующие процессы...
        taskkill /F /IM dotnet.exe > nul 2>&1
        timeout /t 2 /nobreak > nul
        echo [OK] Процессы остановлены.
    )
)
:skip_kill

echo.
echo ========================================
echo    Запуск микросервисов...
echo ========================================
echo.

:: Создаем временную папку для логов
if not exist "logs" mkdir logs

:: Запускаем Patient Service
echo [1/6] Запуск Patient Service на порту 5001...
start "Patient Service (5001)" cmd /k "cd /d D:\ClinicMicroservices\src\Services\PatientService.API && echo [Patient Service] Запускается... && dotnet run"
timeout /t 3 /nobreak > nul

:: Запускаем Doctor Service
echo [2/6] Запуск Doctor Service на порту 5002...
start "Doctor Service (5002)" cmd /k "cd /d D:\ClinicMicroservices\src\Services\DoctorService.API && echo [Doctor Service] Запускается... && dotnet run"
timeout /t 3 /nobreak > nul

:: Запускаем Service Catalog
echo [3/6] Запуск Service Catalog на порту 5004...
start "Service Catalog (5004)" cmd /k "cd /d D:\ClinicMicroservices\src\Services\ServiceCatalog.API && echo [Service Catalog] Запускается... && dotnet run"
timeout /t 3 /nobreak > nul

:: Запускаем Appointment Service
echo [4/6] Запуск Appointment Service на порту 5003...
start "Appointment Service (5003)" cmd /k "cd /d D:\ClinicMicroservices\src\Services\AppointmentService.API && echo [Appointment Service] Запускается... && dotnet run"
timeout /t 3 /nobreak > nul

:: Запускаем API Gateway
echo [5/6] Запуск API Gateway на порту 5000...
start "API Gateway (5000)" cmd /k "cd /d D:\ClinicMicroservices\src\ApiGateway\ApiGateway && echo [API Gateway] Запускается... && dotnet run"
timeout /t 5 /nobreak > nul

echo.
echo ========================================
echo    Запуск клиентских приложений...
echo ========================================
echo.

:: Запускаем веб-сайт для пациентов
echo [6/7] Запуск веб-сайта на порту 5200...
start "Patient Web (5200)" cmd /k "cd /d D:\ClinicMicroservices\src\Clients\ClinicWebSite\ClinicWebSite && echo [Patient Web] Запускается... && dotnet run"
timeout /t 5 /nobreak > nul

:: Запускаем десктоп-приложение для администраторов и врачей
echo [7/7] Запуск десктоп-приложения...
start "Clinic Desktop" cmd /k "cd /d D:\ClinicMicroservices\src\Clients\ClinicDesktop\ClinicDesktop && echo [Clinic Desktop] Запускается... && dotnet run"
timeout /t 3 /nobreak > nul

echo.
echo ========================================
echo    Проверка статуса сервисов...
echo ========================================
echo.

:: Ждем, пока сервисы полностью запустятся
echo Ожидание запуска сервисов (10 секунд)...
timeout /t 10 /nobreak > nul

:: Проверяем каждый сервис
echo.
echo Проверка Patient Service...
curl -s -o nul -w "%%{http_code}" http://localhost:5001/health > temp.txt 2>nul
set /p patient_status=<temp.txt
if "%patient_status%"=="200" (echo   [OK] Patient Service работает) else (echo   [FAIL] Patient Service не отвечает)

echo Проверка Doctor Service...
curl -s -o nul -w "%%{http_code}" http://localhost:5002/health > temp.txt 2>nul
set /p doctor_status=<temp.txt
if "%doctor_status%"=="200" (echo   [OK] Doctor Service работает) else (echo   [FAIL] Doctor Service не отвечает)

echo Проверка Service Catalog...
curl -s -o nul -w "%%{http_code}" http://localhost:5004/health > temp.txt 2>nul
set /p catalog_status=<temp.txt
if "%catalog_status%"=="200" (echo   [OK] Service Catalog работает) else (echo   [FAIL] Service Catalog не отвечает)

echo Проверка Appointment Service...
curl -s -o nul -w "%%{http_code}" http://localhost:5003/health > temp.txt 2>nul
set /p appointment_status=<temp.txt
if "%appointment_status%"=="200" (echo   [OK] Appointment Service работает) else (echo   [FAIL] Appointment Service не отвечает)

echo Проверка API Gateway...
curl -s -o nul -w "%%{http_code}" http://localhost:5000/gateway/health > temp.txt 2>nul
set /p gateway_status=<temp.txt
if "%gateway_status%"=="200" (echo   [OK] API Gateway работает) else (echo   [FAIL] API Gateway не отвечает)

echo Проверка веб-сайта...
curl -s -o nul -w "%%{http_code}" http://localhost:5200 > temp.txt 2>nul
set /p web_status=<temp.txt
if "%web_status%"=="200" (echo   [OK] Веб-сайт работает) else (echo   [FAIL] Веб-сайт не отвечает)

del temp.txt 2>nul

echo.
echo ========================================
echo    ВСЕ СЕРВИСЫ И ПРИЛОЖЕНИЯ ЗАПУЩЕНЫ!
echo ========================================
echo.
echo Доступные точки входа:
echo.
echo   🌐 ВЕБ-САЙТ ДЛЯ ПАЦИЕНТОВ:
echo      http://localhost:5200
echo.
echo   🖥️ ДЕСКТОП-ПРИЛОЖЕНИЕ:
echo      Открывается в отдельном окне
echo      Логин: admin / admin
echo      Логин: doctor / doctor
echo.
echo   📚 ДОКУМЕНТАЦИЯ API:
echo      API Gateway: http://localhost:5000/swagger
echo      Health Check: http://localhost:5000/gateway/health
echo.
echo   🔧 МИКРОСЕРВИСЫ:
echo      Patient     : http://localhost:5001/swagger
echo      Doctor      : http://localhost:5002/swagger
echo      Appointment : http://localhost:5003/swagger
echo      Services    : http://localhost:5004/swagger
echo.
echo ========================================
echo   Команды:
echo   - Для остановки всех сервисов запустите stop-all-services.bat
echo   - Или нажмите Ctrl+C в каждом окне отдельно
echo ========================================
echo.

:: Открываем веб-сайт в браузере
start http://localhost:5200

pause