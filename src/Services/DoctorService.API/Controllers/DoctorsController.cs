using Microsoft.AspNetCore.Mvc;
using DoctorService.Core.Models;
using DoctorService.Infrastructure.Repositories;

namespace DoctorService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorRepository _repository;
        private readonly ILogger<DoctorsController> _logger;

        public DoctorsController(IDoctorRepository repository, ILogger<DoctorsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        // ==================== DOCTOR ENDPOINTS ====================

        /// <summary>
        /// Получить всех врачей
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<DoctorDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DoctorDto>>> GetAll()
        {
            var doctors = await _repository.GetAllAsync();
            return Ok(doctors.Select(DoctorDto.FromDoctor).ToList());
        }

        /// <summary>
        /// Получить активных врачей
        /// </summary>
        [HttpGet("active")]
        [ProducesResponseType(typeof(List<DoctorDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DoctorDto>>> GetActive()
        {
            var doctors = await _repository.GetActiveDoctorsAsync();
            return Ok(doctors.Select(DoctorDto.FromDoctor).ToList());
        }

        /// <summary>
        /// Получить врача по ID
        /// </summary>
        [HttpGet("{id:guid}")]  // Указываем, что id должен быть GUID
        [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetById(Guid id)
        {
            _logger.LogInformation("Получение врача по ID: {DoctorId}", id);

            var doctor = await _repository.GetByIdAsync(id);
            if (doctor == null)
            {
                _logger.LogWarning("Врач с ID {DoctorId} не найден", id);
                return NotFound($"Врач с ID {id} не найден");
            }

            return Ok(DoctorDto.FromDoctor(doctor));
        }

        /// <summary>
        /// Поиск врачей по специализации
        /// </summary>
        [HttpGet("by-specialization/{specialization}")]
        [ProducesResponseType(typeof(List<DoctorDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<DoctorDto>>> GetBySpecialization(string specialization)
        {
            var doctors = await _repository.GetBySpecializationAsync(specialization);
            return Ok(doctors.Select(DoctorDto.FromDoctor).ToList());
        }

        /// <summary>
        /// Создать нового врача
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(DoctorDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DoctorDto>> Create([FromBody] CreateDoctorRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.LastName))
                return BadRequest("Фамилия обязательна");
            if (string.IsNullOrWhiteSpace(request.FirstName))
                return BadRequest("Имя обязательно");
            if (string.IsNullOrWhiteSpace(request.Specialization))
                return BadRequest("Специализация обязательна");
            if (string.IsNullOrWhiteSpace(request.LicenseNumber))
                return BadRequest("Номер лицензии обязателен");
            if (string.IsNullOrWhiteSpace(request.Phone))
                return BadRequest("Телефон обязателен");

            if (await _repository.ExistsByLicenseAsync(request.LicenseNumber))
                return BadRequest($"Врач с лицензией {request.LicenseNumber} уже существует");

            var doctor = new Doctor
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                MiddleName = request.MiddleName?.Trim() ?? string.Empty,
                Specialization = request.Specialization.Trim(),
                LicenseNumber = request.LicenseNumber.Trim(),
                Phone = request.Phone.Trim(),
                Email = request.Email?.Trim() ?? string.Empty,
                IsActive = request.IsActive
            };

            var created = await _repository.CreateAsync(doctor);
            _logger.LogInformation("Создан новый врач с ID: {DoctorId}", created.Id);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, DoctorDto.FromDoctor(created));
        }

        /// <summary>
        /// Обновить данные врача
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDoctorRequest request)
        {
            var existingDoctor = await _repository.GetByIdAsync(id);
            if (existingDoctor == null)
                return NotFound($"Врач с ID {id} не найден");

            existingDoctor.FirstName = request.FirstName.Trim();
            existingDoctor.LastName = request.LastName.Trim();
            existingDoctor.MiddleName = request.MiddleName?.Trim() ?? string.Empty;
            existingDoctor.Specialization = request.Specialization.Trim();
            existingDoctor.LicenseNumber = request.LicenseNumber.Trim();
            existingDoctor.Phone = request.Phone.Trim();
            existingDoctor.Email = request.Email?.Trim() ?? string.Empty;
            existingDoctor.IsActive = request.IsActive;

            var success = await _repository.UpdateAsync(existingDoctor);

            if (!success)
                return StatusCode(500, "Ошибка при обновлении врача");

            _logger.LogInformation("Обновлен врач с ID: {DoctorId}", id);
            return NoContent();
        }

        /// <summary>
        /// Удалить врача
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var exists = await _repository.ExistsAsync(id);
            if (!exists)
                return NotFound($"Врач с ID {id} не найден");

            var success = await _repository.DeleteAsync(id);

            if (!success)
                return StatusCode(500, "Ошибка при удалении врача");

            _logger.LogInformation("Удален врач с ID: {DoctorId}", id);
            return NoContent();
        }

        // ==================== SCHEDULE ENDPOINTS ====================
        // ВАЖНО: маршруты для расписания НЕ должны конфликтовать с {id}

        /// <summary>
        /// Получить расписание врача
        /// </summary>
        [HttpGet("{doctorId:guid}/schedules")]
        [ProducesResponseType(typeof(List<DoctorScheduleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<DoctorScheduleDto>>> GetSchedules(Guid doctorId)
        {
            var doctorExists = await _repository.ExistsAsync(doctorId);
            if (!doctorExists)
                return NotFound($"Врач с ID {doctorId} не найден");

            var schedules = await _repository.GetSchedulesByDoctorIdAsync(doctorId);
            return Ok(schedules.Select(DoctorScheduleDto.FromSchedule).ToList());
        }

        /// <summary>
        /// Получить расписание по ID
        /// </summary>
        [HttpGet("schedules/{scheduleId:guid}")]
        [ProducesResponseType(typeof(DoctorScheduleDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorScheduleDto>> GetScheduleById(Guid scheduleId)
        {
            var schedule = await _repository.GetScheduleByIdAsync(scheduleId);
            if (schedule == null)
                return NotFound($"Расписание с ID {scheduleId} не найдено");

            return Ok(DoctorScheduleDto.FromSchedule(schedule));
        }

        /// <summary>
        /// Создать расписание для врача
        /// </summary>
        [HttpPost("schedules")]
        [ProducesResponseType(typeof(DoctorScheduleDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DoctorScheduleDto>> CreateSchedule([FromBody] CreateScheduleRequest request)
        {
            if (request.DayOfWeek < 1 || request.DayOfWeek > 7)
                return BadRequest("День недели должен быть от 1 (понедельник) до 7 (воскресенье)");

            if (request.StartTime >= request.EndTime)
                return BadRequest("Время начала должно быть меньше времени окончания");

            var doctorExists = await _repository.ExistsAsync(request.DoctorId);
            if (!doctorExists)
                return BadRequest($"Врач с ID {request.DoctorId} не найден");

            if (await _repository.ScheduleExistsAsync(request.DoctorId, request.DayOfWeek))
                return BadRequest("Расписание на этот день уже существует");

            var schedule = new DoctorSchedule
            {
                DoctorId = request.DoctorId,
                DayOfWeek = request.DayOfWeek,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                IsActive = request.IsActive
            };

            var created = await _repository.CreateScheduleAsync(schedule);
            _logger.LogInformation("Создано расписание с ID: {ScheduleId} для врача {DoctorId}",
                created.Id, created.DoctorId);

            return CreatedAtAction(nameof(GetScheduleById), new { scheduleId = created.Id },
                DoctorScheduleDto.FromSchedule(created));
        }

        /// <summary>
        /// Обновить расписание
        /// </summary>
        [HttpPut("schedules/{scheduleId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateSchedule(Guid scheduleId, [FromBody] UpdateScheduleRequest request)
        {
            var existingSchedule = await _repository.GetScheduleByIdAsync(scheduleId);
            if (existingSchedule == null)
                return NotFound($"Расписание с ID {scheduleId} не найдено");

            if (request.DayOfWeek < 1 || request.DayOfWeek > 7)
                return BadRequest("День недели должен быть от 1 (понедельник) до 7 (воскресенье)");

            if (request.StartTime >= request.EndTime)
                return BadRequest("Время начала должно быть меньше времени окончания");

            existingSchedule.DayOfWeek = request.DayOfWeek;
            existingSchedule.StartTime = request.StartTime;
            existingSchedule.EndTime = request.EndTime;
            existingSchedule.IsActive = request.IsActive;

            var success = await _repository.UpdateScheduleAsync(existingSchedule);

            if (!success)
                return StatusCode(500, "Ошибка при обновлении расписания");

            _logger.LogInformation("Обновлено расписание с ID: {ScheduleId}", scheduleId);
            return NoContent();
        }

        /// <summary>
        /// Удалить расписание
        /// </summary>
        [HttpDelete("schedules/{scheduleId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSchedule(Guid scheduleId)
        {
            var schedule = await _repository.GetScheduleByIdAsync(scheduleId);
            if (schedule == null)
                return NotFound($"Расписание с ID {scheduleId} не найдено");

            var success = await _repository.DeleteScheduleAsync(scheduleId);

            if (!success)
                return StatusCode(500, "Ошибка при удалении расписания");

            _logger.LogInformation("Удалено расписание с ID: {ScheduleId}", scheduleId);
            return NoContent();
        }
    }
}