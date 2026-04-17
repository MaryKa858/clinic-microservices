@echo off
chcp 65001 > nul
echo ========================================
echo   Открытие Swagger UI всех сервисов
echo ========================================
echo.
echo Открываем Swagger UI в браузере...

:: Проверяем, какой браузер доступен
set BROWSER=start
if exist "C:\Program Files\Yandex\YandexBrowser\Application\browser.exe" (
    set BROWSER="C:\Program Files\Yandex\YandexBrowser\Application\browser.exe"
)

:: Открываем Swagger каждого сервиса
echo Открываем API Gateway...
%BROWSER% http://localhost:5000/swagger 2> nul
timeout /t 2 /nobreak > nul

echo Открываем Patient Service...
%start% http://localhost:5001/swagger 2> nul
timeout /t 1 /nobreak > nul

echo Открываем Doctor Service...
%start% http://localhost:5002/swagger 2> nul
timeout /t 1 /nobreak > nul

echo Открываем Appointment Service...
%start% http://localhost:5003/swagger 2> nul
timeout /t 1 /nobreak > nul

echo Открываем Service Catalog...
%start% http://localhost:5004/swagger 2> nul

echo.
echo ========================================
echo   Swagger UI открыты в браузере
echo ========================================
echo.
echo   API Gateway:       http://localhost:5000/swagger
echo   Patient Service:   http://localhost:5001/swagger
echo   Doctor Service:    http://localhost:5002/swagger
echo   Appointment Service: http://localhost:5003/swagger
echo   Service Catalog:   http://localhost:5004/swagger
echo.
pause