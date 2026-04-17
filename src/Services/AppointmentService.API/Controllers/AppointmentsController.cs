using Microsoft.AspNetCore.Mvc;
using AppointmentService.Core.Models;
using AppointmentService.Infrastructure.Repositories;
using AppointmentService.API.Models;

namespace AppointmentService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentRepository _repository;
        private readonly ILogger<AppointmentsController> _logger;
        private readonly HttpClient _httpClient;

        public AppointmentsController(
            IAppointmentRepository repository,
            ILogger<AppointmentsController> logger,
            IHttpClientFactory httpClientFactory)
        {
            _repository = repository;
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient("UnsafeClient");
        }

        // ==================== БАЗОВЫЕ ОПЕРАЦИИ ====================

        /// <summary>
        /// Получить все записи
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<AppointmentDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AppointmentDto>>> GetAll()
        {
            var appointments = await _repository.GetAllAsync();
            var dtos = await EnrichAppointmentsWithDetails(appointments);
            return Ok(dtos);
        }

        /// <summary>
        /// Получить запись по ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AppointmentDto>> GetById(Guid id)
        {
            var appointment = await _repository.GetByIdAsync(id);
            if (appointment == null)
                return NotFound($"Запись с ID {id} не найдена");

            var dto = await EnrichAppointmentWithDetails(appointment);
            return Ok(dto);
        }

        /// <summary>
        /// Создать новую запись
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<AppointmentDto>> Create([FromBody] CreateAppointmentRequest request)
        {
            // Валидация
            if (request.AppointmentDate.Date < DateTime.Today)
                return BadRequest("Нельзя создать запись на прошедшую дату");

            // Проверка доступности времени
            var isAvailable = await _repository.IsTimeSlotAvailableAsync(
                request.DoctorId,
                request.AppointmentDate,
                request.AppointmentTime);

            if (!isAvailable)
                return Conflict("Выбранное время уже занято");

            var appointment = new Appointment
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                ServiceId = request.ServiceId,
                AppointmentDate = request.AppointmentDate.Date,
                AppointmentTime = request.AppointmentTime,
                Notes = request.Notes,
                Status = "scheduled"
            };

            try
            {
                var created = await _repository.CreateAsync(appointment);
                _logger.LogInformation("Создана новая запись с ID: {AppointmentId}", created.Id);

                var dto = await EnrichAppointmentWithDetails(created);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, dto);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        /// <summary>
        /// Обновить запись
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAppointmentRequest request)
        {
            var existingAppointment = await _repository.GetByIdAsync(id);
            if (existingAppointment == null)
                return NotFound($"Запись с ID {id} не найдена");

            // Нельзя изменять завершенные или отмененные записи
            if (existingAppointment.Status != "scheduled")
                return BadRequest($"Нельзя изменить запись со статусом '{existingAppointment.DisplayStatus}'");

            // Проверка доступности нового времени (если время изменилось)
            if (existingAppointment.AppointmentDate != request.AppointmentDate.Date ||
                existingAppointment.AppointmentTime != request.AppointmentTime)
            {
                var isAvailable = await _repository.IsTimeSlotAvailableAsync(
                    existingAppointment.DoctorId,
                    request.AppointmentDate,
                    request.AppointmentTime);

                if (!isAvailable)
                    return Conflict("Выбранное время уже занято");
            }

            existingAppointment.AppointmentDate = request.AppointmentDate.Date;
            existingAppointment.AppointmentTime = request.AppointmentTime;
            existingAppointment.Notes = request.Notes;

            var success = await _repository.UpdateAsync(existingAppointment);

            if (!success)
                return StatusCode(500, "Ошибка при обновлении записи");

            _logger.LogInformation("Обновлена запись с ID: {AppointmentId}", id);
            return NoContent();
        }

        /// <summary>
        /// Обновить статус записи
        /// </summary>
        [HttpPatch("{id}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateAppointmentStatusRequest request)
        {
            var validStatuses = new[] { "scheduled", "completed", "cancelled", "no_show" };
            if (!validStatuses.Contains(request.Status))
                return BadRequest($"Недопустимый статус. Допустимые значения: {string.Join(", ", validStatuses)}");

            var exists = await _repository.ExistsAsync(id);
            if (!exists)
                return NotFound($"Запись с ID {id} не найдена");

            var success = await _repository.UpdateStatusAsync(id, request.Status);

            if (!success)
                return StatusCode(500, "Ошибка при обновлении статуса");

            _logger.LogInformation("Обновлен статус записи {AppointmentId} на {Status}", id, request.Status);
            return NoContent();
        }

        /// <summary>
        /// Отменить запись
        /// </summary>
        [HttpPatch("{id}/cancel")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Cancel(Guid id)
        {
            return await UpdateStatus(id, new UpdateAppointmentStatusRequest { Status = "cancelled" });
        }

        /// <summary>
        /// Удалить запись
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var exists = await _repository.ExistsAsync(id);
            if (!exists)
                return NotFound($"Запись с ID {id} не найдена");

            var success = await _repository.DeleteAsync(id);

            if (!success)
                return StatusCode(500, "Ошибка при удалении записи");

            _logger.LogInformation("Удалена запись с ID: {AppointmentId}", id);
            return NoContent();
        }

        // ==================== ПОИСК И ФИЛЬТРАЦИЯ ====================

        /// <summary>
        /// Поиск записей по параметрам
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(List<AppointmentDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AppointmentDto>>> Search([FromQuery] AppointmentSearchRequest request)
        {
            List<Appointment> appointments;

            if (request.StartDate.HasValue && request.EndDate.HasValue)
            {
                appointments = await _repository.GetByDateRangeAsync(request.StartDate.Value, request.EndDate.Value);
            }
            else if (request.PatientId.HasValue)
            {
                appointments = await _repository.GetByPatientIdAsync(request.PatientId.Value);
            }
            else if (request.DoctorId.HasValue)
            {
                appointments = await _repository.GetByDoctorIdAsync(request.DoctorId.Value);
            }
            else if (!string.IsNullOrEmpty(request.Status))
            {
                appointments = await _repository.GetByStatusAsync(request.Status);
            }
            else
            {
                appointments = await _repository.GetAllAsync();
            }

            // Дополнительная фильтрация по статусу
            if (!string.IsNullOrEmpty(request.Status))
            {
                appointments = appointments.Where(a => a.Status == request.Status).ToList();
            }

            var dtos = await EnrichAppointmentsWithDetails(appointments);
            return Ok(dtos);
        }

        /// <summary>
        /// Получить записи на определенную дату
        /// </summary>
        [HttpGet("by-date/{date}")]
        [ProducesResponseType(typeof(List<AppointmentDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AppointmentDto>>> GetByDate(DateTime date)
        {
            var appointments = await _repository.GetByDateAsync(date);
            var dtos = await EnrichAppointmentsWithDetails(appointments);
            return Ok(dtos);
        }

        /// <summary>
        /// Получить записи пациента
        /// </summary>
        [HttpGet("patient/{patientId}")]
        [ProducesResponseType(typeof(List<AppointmentDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AppointmentDto>>> GetByPatient(Guid patientId)
        {
            var appointments = await _repository.GetByPatientIdAsync(patientId);
            var dtos = await EnrichAppointmentsWithDetails(appointments);
            return Ok(dtos);
        }

        /// <summary>
        /// Получить записи врача
        /// </summary>
        [HttpGet("doctor/{doctorId}")]
        [ProducesResponseType(typeof(List<AppointmentDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AppointmentDto>>> GetByDoctor(Guid doctorId)
        {
            var appointments = await _repository.GetByDoctorIdAsync(doctorId);
            var dtos = await EnrichAppointmentsWithDetails(appointments);
            return Ok(dtos);
        }

        /// <summary>
        /// Получить записи врача на конкретную дату
        /// </summary>
        [HttpGet("doctor/{doctorId}/date/{date}")]
        [ProducesResponseType(typeof(List<AppointmentDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AppointmentDto>>> GetByDoctorAndDate(Guid doctorId, DateTime date)
        {
            var appointments = await _repository.GetByDoctorAndDateAsync(doctorId, date);
            var dtos = await EnrichAppointmentsWithDetails(appointments);
            return Ok(dtos);
        }

        // ==================== ПРОВЕРКА ДОСТУПНОСТИ ====================

        /// <summary>
        /// Проверить доступность временного слота
        /// </summary>
        [HttpGet("check-availability")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> CheckAvailability([FromQuery] CheckAvailabilityRequest request)
        {
            var isAvailable = await _repository.IsTimeSlotAvailableAsync(
                request.DoctorId,
                request.Date,
                request.Time);

            return Ok(isAvailable);
        }

        /// <summary>
        /// Получить доступные временные слоты
        /// </summary>
        [HttpGet("available-slots")]
        [ProducesResponseType(typeof(List<TimeSlotResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TimeSlotResponse>>> GetAvailableSlots(
            [FromQuery] Guid doctorId,
            [FromQuery] DateTime date,
            [FromQuery] Guid? serviceId = null)
        {
            int serviceDuration = 30;

            if (serviceId.HasValue)
            {
                try
                {
                    var serviceUrl = $"http://localhost:5004/api/Services/{serviceId.Value}";
                    var serviceResponse = await _httpClient.GetAsync(serviceUrl);
                    if (serviceResponse.IsSuccessStatusCode)
                    {
                        var service = await serviceResponse.Content.ReadFromJsonAsync<ServiceDto>();
                        if (service != null)
                        {
                            serviceDuration = service.DurationMinutes;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Не удалось получить длительность услуги {ServiceId}", serviceId);
                }
            }

            var slots = await _repository.GetAvailableTimeSlotsAsync(doctorId, date, serviceDuration);

            var response = slots.Select(time => new TimeSlotResponse
            {
                Time = time,
                FormattedTime = time.ToString(@"hh\:mm"),
                IsAvailable = true
            }).ToList();

            return Ok(response);
        }

        // ==================== ОТЗЫВЫ ====================

        /// <summary>
        /// Добавить отзыв на прием
        /// </summary>
        [HttpPost("{id}/review")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddReview(Guid id, [FromBody] CreateReviewRequest request)
        {
            var appointment = await _repository.GetByIdAsync(id);
            if (appointment == null)
            {
                return NotFound($"Запись с ID {id} не найдена");
            }

            if (appointment.Status != "completed")
            {
                return BadRequest("Отзыв можно оставить только на завершенный прием");
            }

            var hasReview = await _repository.HasReviewAsync(id);
            if (hasReview)
            {
                return Conflict("Отзыв на этот прием уже существует");
            }

            var review = new Review
            {
                AppointmentId = id,
                Rating = request.Rating,
                Comment = request.Comment
            };

            try
            {
                var success = await _repository.AddReviewAsync(review);
                if (!success)
                {
                    return StatusCode(500, "Ошибка при сохранении отзыва");
                }

                _logger.LogInformation("Добавлен отзыв для записи {AppointmentId} с оценкой {Rating}", id, request.Rating);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        /// <summary>
        /// Проверить, есть ли отзыв на прием
        /// </summary>
        [HttpGet("{id}/has-review")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> HasReview(Guid id)
        {
            var hasReview = await _repository.HasReviewAsync(id);
            return Ok(hasReview);
        }

        // ==================== СТАТИСТИКА ====================

        /// <summary>
        /// Получить статистику по записям
        /// </summary>
        [HttpGet("statistics")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public async Task<ActionResult<object>> GetStatistics(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            var totalCount = (await _repository.GetByDateRangeAsync(startDate, endDate)).Count;
            var statusStats = await _repository.GetStatusStatisticsAsync(startDate, endDate);

            var appointments = await _repository.GetByDateRangeAsync(startDate, endDate);
            var uniquePatients = appointments.Select(a => a.PatientId).Distinct().Count();
            var uniqueDoctors = appointments.Select(a => a.DoctorId).Distinct().Count();

            return Ok(new
            {
                Period = $"{startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}",
                TotalAppointments = totalCount,
                UniquePatients = uniquePatients,
                UniqueDoctors = uniqueDoctors,
                ByStatus = statusStats
            });
        }

        // ==================== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ====================

        private async Task<AppointmentDto> EnrichAppointmentWithDetails(Appointment appointment)
        {
            var dto = AppointmentDto.FromAppointment(appointment);

            try
            {
                var patientUrl = $"http://localhost:5001/api/Patients/{appointment.PatientId}";
                var patientResponse = await _httpClient.GetAsync(patientUrl);
                if (patientResponse.IsSuccessStatusCode)
                {
                    var patient = await patientResponse.Content.ReadFromJsonAsync<PatientDto>();
                    if (patient != null)
                    {
                        dto.PatientFullName = patient.FullName;
                        dto.PatientPhone = patient.Phone;
                    }
                }

                var doctorUrl = $"http://localhost:5002/api/Doctors/{appointment.DoctorId}";
                var doctorResponse = await _httpClient.GetAsync(doctorUrl);
                if (doctorResponse.IsSuccessStatusCode)
                {
                    var doctor = await doctorResponse.Content.ReadFromJsonAsync<DoctorDto>();
                    if (doctor != null)
                    {
                        dto.DoctorFullName = doctor.FullName;
                        dto.DoctorSpecialization = doctor.Specialization;
                    }
                }

                var serviceUrl = $"http://localhost:5004/api/Services/{appointment.ServiceId}";
                var serviceResponse = await _httpClient.GetAsync(serviceUrl);
                if (serviceResponse.IsSuccessStatusCode)
                {
                    var service = await serviceResponse.Content.ReadFromJsonAsync<ServiceDto>();
                    if (service != null)
                    {
                        dto.ServiceName = service.Name;
                        dto.ServiceDescription = service.Description;
                        dto.ServiceDuration = service.DurationMinutes;
                        dto.ServicePrice = service.Price;
                        dto.ServiceDurationFormatted = service.DurationFormatted;
                        dto.ServicePriceFormatted = service.DisplayPrice;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении дополнительных данных для записи {AppointmentId}", appointment.Id);
            }

            return dto;
        }

        private async Task<List<AppointmentDto>> EnrichAppointmentsWithDetails(List<Appointment> appointments)
        {
            var dtos = new List<AppointmentDto>();
            foreach (var appointment in appointments)
            {
                dtos.Add(await EnrichAppointmentWithDetails(appointment));
            }
            return dtos;
        }
    }

    // Вспомогательные DTO
    public class PatientDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }

    public class DoctorDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
    }

    public class ServiceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public string DisplayPrice => $"{Price:C}";
        public string DurationFormatted => $"{DurationMinutes} мин.";
    }
}