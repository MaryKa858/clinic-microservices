@echo off
chcp 65001 > nul
title Clinic Desktop Launcher
echo ========================================
echo   Запуск Clinic Desktop
echo ========================================
echo.

:: Проверяем доступность API Gateway
echo Проверка доступности API Gateway...
curl -s -o nul -w "%%{http_code}" http://localhost:5000/gateway/health > temp.txt 2>nul
set /p status=<temp.txt
del temp.txt 2>nul

if "%status%"=="200" (
    echo API Gateway доступен. Запускаем приложение...
    echo.
    
    :: Проверяем существование папки и файла проекта
    if exist "D:\ClinicMicroservices\src\Clients\ClinicDesktop\ClinicDesktop.csproj" (
        echo Запуск из D:\ClinicMicroservices\src\Clients\ClinicDesktop
        cd /d D:\ClinicMicroservices\src\Clients\ClinicDesktop
        dotnet run
    ) else if exist "D:\ClinicMicroservices\src\Clients\ClinicDesktop\ClinicDesktop\ClinicDesktop.csproj" (
        echo Запуск из D:\ClinicMicroservices\src\Clients\ClinicDesktop\ClinicDesktop
        cd /d D:\ClinicMicroservices\src\Clients\ClinicDesktop\ClinicDesktop
        dotnet run
    ) else (
        echo Не найден файл проекта ClinicDesktop.csproj
        echo.
        echo Поиск всех csproj файлов в папке ClinicDesktop...
        dir /s D:\ClinicMicroservices\src\Clients\ClinicDesktop\*.csproj 2>nul
        echo.
        echo Пожалуйста, проверьте правильность пути в файлах проекта.
        pause
        exit /b 1
    )
) else (
    echo ВНИМАНИЕ: API Gateway не доступен!
    echo Пожалуйста, сначала запустите все сервисы через clinic-manager.bat
    echo.
    pause
)