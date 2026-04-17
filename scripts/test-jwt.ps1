# Тестирование JWT аутентификации

Write-Host "=== Тестирование JWT аутентификации ===" -ForegroundColor Green
Write-Host ""

# 1. Получение токена для администратора
Write-Host "1. Получение токена для администратора (admin/admin)" -ForegroundColor Yellow
$loginBody = @{
    username = "admin"
    password = "admin"
} | ConvertTo-Json

$loginResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/login" -Method Post -Body $loginBody -ContentType "application/json"

if ($loginResponse.success) {
    Write-Host "✓ Токен получен!" -ForegroundColor Green
    $token = $loginResponse.token
    Write-Host "Токен: $token" -ForegroundColor Gray
    Write-Host ""
    
    # 2. Запрос к защищенному ресурсу
    Write-Host "2. Запрос к защищенному ресурсу (список пациентов)" -ForegroundColor Yellow
    $headers = @{
        "Authorization" = "Bearer $token"
    }
    
    try {
        $patients = Invoke-RestMethod -Uri "http://localhost:5000/api/patients" -Method Get -Headers $headers
        Write-Host "✓ Успешно получено пациентов: $($patients.Count)" -ForegroundColor Green
    }
    catch {
        Write-Host "✗ Ошибка: $($_.Exception.Message)" -ForegroundColor Red
    }
    Write-Host ""
    
    # 3. Проверка токена
    Write-Host "3. Проверка токена" -ForegroundColor Yellow
    $headers = @{
        "Authorization" = "Bearer $token"
    }
    
    try {
        $isValid = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/validate" -Method Get -Headers $headers
        if ($isValid) {
            Write-Host "✓ Токен валиден" -ForegroundColor Green
        } else {
            Write-Host "✗ Токен невалиден" -ForegroundColor Red
        }
    }
    catch {
        Write-Host "✗ Ошибка: $($_.Exception.Message)" -ForegroundColor Red
    }
}
else {
    Write-Host "✗ Ошибка авторизации: $($loginResponse.message)" -ForegroundColor Red
}