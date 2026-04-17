using Microsoft.AspNetCore.Mvc;
using PatientService.Core.Models;
using PatientService.Infrastructure.Repositories;

namespace PatientService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientRepository _repository;
        private readonly ILogger<PatientsController> _logger;

        public PatientsController(IPatientRepository repository, ILogger<PatientsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        // ==================== БАЗОВЫЕ ОПЕРАЦИИ ====================

        /// <summary>
        /// Получить всех пациентов
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<PatientDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PatientDto>>> GetAll()
        {
            var patients = await _repository.GetAllAsync();
            var dtos = patients.Select(PatientDto.FromPatient).ToList();
            return Ok(dtos);
        }

        /// <summary>
        /// Получить пациента по ID
        /// </summary>
        [HttpGet("{id:guid}")]  // Указываем, что id должен быть GUID
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> GetById(Guid id)
        {
            _logger.LogInformation("Получение пациента по ID: {PatientId}", id);

            var patient = await _repository.GetByIdAsync(id);
            if (patient == null)
            {
                _logger.LogWarning("Пациент с ID {PatientId} не найден", id);
                return NotFound($"Пациент с ID {id} не найден");
            }

            return Ok(PatientDto.FromPatient(patient));
        }

        /// <summary>
        /// Получить пациента по Telegram ID
        /// </summary>
        [HttpGet("by-telegram/{telegramId:long}")]
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> GetByTelegramId(long telegramId)
        {
            _logger.LogInformation("Получение пациента по Telegram ID: {TelegramId}", telegramId);

            var patient = await _repository.GetByTelegramIdAsync(telegramId);
            if (patient == null)
            {
                _logger.LogWarning("Пациент с Telegram ID {TelegramId} не найден", telegramId);
                return NotFound($"Пациент с Telegram ID {telegramId} не найден");
            }

            return Ok(PatientDto.FromPatient(patient));
        }

        /// <summary>
        /// Получить пациента по телефону
        /// </summary>
        [HttpGet("by-phone/{phone}")]
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> GetByPhone(string phone)
        {
            _logger.LogInformation("Получение пациента по телефону: {Phone}", phone);

            var patient = await _repository.GetByPhoneAsync(phone);
            if (patient == null)
            {
                _logger.LogWarning("Пациент с телефоном {Phone} не найден", phone);
                return NotFound($"Пациент с телефоном {phone} не найден");
            }

            return Ok(PatientDto.FromPatient(patient));
        }

        /// <summary>
        /// Поиск пациентов
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(List<PatientDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<PatientDto>>> Search([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BadRequest("Поисковый запрос не может быть пустым");
            }

            _logger.LogInformation("Поиск пациентов по запросу: {SearchTerm}", term);

            var patients = await _repository.SearchAsync(term);
            var dtos = patients.Select(PatientDto.FromPatient).ToList();

            _logger.LogInformation("Найдено пациентов: {Count}", dtos.Count);
            return Ok(dtos);
        }

        /// <summary>
        /// Создать нового пациента
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PatientDto>> Create([FromBody] CreatePatientRequest request)
        {
            _logger.LogInformation("Создание нового пациента");

            // Валидация
            if (string.IsNullOrWhiteSpace(request.LastName))
                return BadRequest("Фамилия обязательна для заполнения");

            if (string.IsNullOrWhiteSpace(request.FirstName))
                return BadRequest("Имя обязательно для заполнения");

            if (string.IsNullOrWhiteSpace(request.Phone))
                return BadRequest("Телефон обязателен для заполнения");

            // Проверка уникальности телефона
            var existingByPhone = await _repository.GetByPhoneAsync(request.Phone);
            if (existingByPhone != null)
            {
                _logger.LogWarning("Попытка создания пациента с существующим телефоном: {Phone}", request.Phone);
                return BadRequest($"Пациент с телефоном {request.Phone} уже существует");
            }

            // Проверка уникальности Telegram ID
            if (request.TelegramId.HasValue)
            {
                var existingByTelegram = await _repository.GetByTelegramIdAsync(request.TelegramId.Value);
                if (existingByTelegram != null)
                {
                    _logger.LogWarning("Попытка создания пациента с существующим Telegram ID: {TelegramId}", request.TelegramId);
                    return BadRequest($"Пациент с Telegram ID {request.TelegramId} уже существует");
                }
            }

            var patient = new Patient
            {
                TelegramId = request.TelegramId,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                MiddleName = request.MiddleName?.Trim() ?? string.Empty,
                Phone = request.Phone.Trim(),
                Email = request.Email?.Trim() ?? string.Empty,
                BirthDate = request.BirthDate,
                Passport = request.Passport?.Trim() ?? string.Empty
            };

            try
            {
                var created = await _repository.CreateAsync(patient);
                _logger.LogInformation("Создан новый пациент с ID: {PatientId}", created.Id);

                return CreatedAtAction(nameof(GetById), new { id = created.Id }, PatientDto.FromPatient(created));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Ошибка при создании пациента");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Неожиданная ошибка при создании пациента");
                return StatusCode(500, "Внутренняя ошибка сервера при создании пациента");
            }
        }

        /// <summary>
        /// Обновить данные пациента
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePatientRequest request)
        {
            _logger.LogInformation("Обновление пациента с ID: {PatientId}", id);

            var existingPatient = await _repository.GetByIdAsync(id);
            if (existingPatient == null)
            {
                _logger.LogWarning("Пациент с ID {PatientId} не найден для обновления", id);
                return NotFound($"Пациент с ID {id} не найден");
            }

            // Проверка уникальности телефона (если он изменился)
            if (existingPatient.Phone != request.Phone)
            {
                var patientWithSamePhone = await _repository.GetByPhoneAsync(request.Phone);
                if (patientWithSamePhone != null && patientWithSamePhone.Id != id)
                {
                    _logger.LogWarning("Попытка обновления на существующий телефон: {Phone}", request.Phone);
                    return BadRequest($"Пациент с телефоном {request.Phone} уже существует");
                }
            }

            // Обновляем данные
            existingPatient.FirstName = request.FirstName.Trim();
            existingPatient.LastName = request.LastName.Trim();
            existingPatient.MiddleName = request.MiddleName?.Trim() ?? string.Empty;
            existingPatient.Phone = request.Phone.Trim();
            existingPatient.Email = request.Email?.Trim() ?? string.Empty;
            existingPatient.BirthDate = request.BirthDate;
            existingPatient.Passport = request.Passport?.Trim() ?? string.Empty;
            existingPatient.TelegramId = request.TelegramId;

            var success = await _repository.UpdateAsync(existingPatient);

            if (!success)
            {
                _logger.LogError("Не удалось обновить пациента с ID: {PatientId}", id);
                return StatusCode(500, "Ошибка при обновлении пациента");
            }

            _logger.LogInformation("Пациент с ID {PatientId} успешно обновлен", id);
            return NoContent();
        }

        /// <summary>
        /// Обновить Telegram ID пациента
        /// </summary>
        [HttpPatch("{id:guid}/telegram")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateTelegramId(Guid id, [FromBody] UpdateTelegramIdRequest request)
        {
            _logger.LogInformation("Обновление Telegram ID для пациента {PatientId}", id);

            var exists = await _repository.ExistsAsync(id);
            if (!exists)
            {
                _logger.LogWarning("Пациент с ID {PatientId} не найден для обновления Telegram ID", id);
                return NotFound($"Пациент с ID {id} не найден");
            }

            // Проверяем, не занят ли Telegram ID другим пациентом
            var existingByTelegram = await _repository.GetByTelegramIdAsync(request.TelegramId);
            if (existingByTelegram != null && existingByTelegram.Id != id)
            {
                _logger.LogWarning("Telegram ID {TelegramId} уже используется другим пациентом", request.TelegramId);
                return BadRequest($"Telegram ID {request.TelegramId} уже используется другим пациентом");
            }

            var success = await _repository.UpdateTelegramIdAsync(id, request.TelegramId);

            if (!success)
            {
                _logger.LogError("Не удалось обновить Telegram ID для пациента {PatientId}", id);
                return StatusCode(500, "Ошибка при обновлении Telegram ID");
            }

            _logger.LogInformation("Telegram ID для пациента {PatientId} успешно обновлен на {TelegramId}", id, request.TelegramId);
            return NoContent();
        }

        /// <summary>
        /// Удалить пациента
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            _logger.LogInformation("Удаление пациента с ID: {PatientId}", id);

            var exists = await _repository.ExistsAsync(id);
            if (!exists)
            {
                _logger.LogWarning("Пациент с ID {PatientId} не найден для удаления", id);
                return NotFound($"Пациент с ID {id} не найден");
            }

            var success = await _repository.DeleteAsync(id);

            if (!success)
            {
                _logger.LogError("Не удалось удалить пациента с ID: {PatientId}", id);
                return StatusCode(500, "Ошибка при удалении пациента");
            }

            _logger.LogInformation("Пациент с ID {PatientId} успешно удален", id);
            return NoContent();
        }

        // ==================== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ====================

        /// <summary>
        /// Проверить существование пациента
        /// </summary>
        [HttpGet("exists/{id:guid}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> Exists(Guid id)
        {
            var exists = await _repository.ExistsAsync(id);
            return Ok(exists);
        }

        /// <summary>
        /// Проверить существование пациента по телефону
        /// </summary>
        [HttpGet("exists-by-phone/{phone}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> ExistsByPhone(string phone)
        {
            var exists = await _repository.ExistsByPhoneAsync(phone);
            return Ok(exists);
        }

        /// <summary>
        /// Проверить существование пациента по Telegram ID
        /// </summary>
        [HttpGet("exists-by-telegram/{telegramId:long}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> ExistsByTelegramId(long telegramId)
        {
            var exists = await _repository.ExistsByTelegramIdAsync(telegramId);
            return Ok(exists);
        }
    }
}