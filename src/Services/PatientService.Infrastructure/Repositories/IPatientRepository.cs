using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PatientService.Core.Models;

namespace PatientService.Infrastructure.Repositories
{
    public interface IPatientRepository
    {
        // Создание нового пациента
        Task<Patient> CreateAsync(Patient patient);

        // Получение пациента по ID (может вернуть null)
        Task<Patient?> GetByIdAsync(Guid id);

        // Получение пациента по Telegram ID (может вернуть null)
        Task<Patient?> GetByTelegramIdAsync(long telegramId);

        // Получение пациента по телефону (может вернуть null)
        Task<Patient?> GetByPhoneAsync(string phone);

        // Получение всех пациентов
        Task<List<Patient>> GetAllAsync();

        // Поиск пациентов по ФИО или телефону
        Task<List<Patient>> SearchAsync(string searchTerm);

        // Обновление данных пациента
        Task<bool> UpdateAsync(Patient patient);

        // Обновление только Telegram ID
        Task<bool> UpdateTelegramIdAsync(Guid id, long telegramId);

        // Удаление пациента
        Task<bool> DeleteAsync(Guid id);

        // Проверка существования пациента по ID
        Task<bool> ExistsAsync(Guid id);

        // Проверка существования пациента по телефону
        Task<bool> ExistsByPhoneAsync(string phone);

        // Проверка существования пациента по Telegram ID
        Task<bool> ExistsByTelegramIdAsync(long telegramId);
    }
}