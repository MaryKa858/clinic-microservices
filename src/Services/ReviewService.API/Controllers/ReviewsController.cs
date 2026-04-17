using Microsoft.AspNetCore.Mvc;
using ReviewService.Core.Models;
using ReviewService.Infrastructure.Repositories;

namespace ReviewService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewRepository _repository;
        private readonly ILogger<ReviewsController> _logger;
        private readonly HttpClient _httpClient;

        public ReviewsController(
            IReviewRepository repository,
            ILogger<ReviewsController> logger,
            IHttpClientFactory httpClientFactory)
        {
            _repository = repository;
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient();
        }

        /// <summary>
        /// Получить все отзывы
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<ReviewDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ReviewDto>>> GetAll()
        {
            var reviews = await _repository.GetByDateRangeAsync(DateTime.Now.AddYears(-1), DateTime.Now);
            return Ok(reviews.Select(ReviewDto.FromReview).ToList());
        }

        /// <summary>
        /// Получить отзыв по ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ReviewDto>> GetById(Guid id)
        {
            var review = await _repository.GetByIdAsync(id);
            if (review == null)
                return NotFound($"Отзыв с ID {id} не найден");

            var dto = await EnrichReviewWithDetails(review);
            return Ok(dto);
        }

        /// <summary>
        /// Получить отзыв по ID записи
        /// </summary>
        [HttpGet("by-appointment/{appointmentId}")]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ReviewDto>> GetByAppointmentId(Guid appointmentId)
        {
            var reviews = await _repository.GetByAppointmentIdAsync(appointmentId);
            var review = reviews.FirstOrDefault();
            if (review == null)
                return NotFound($"Отзыв на запись {appointmentId} не найден");

            var dto = await EnrichReviewWithDetails(review);
            return Ok(dto);
        }

        /// <summary>
        /// Получить отзывы врача
        /// </summary>
        [HttpGet("doctor/{doctorId}")]
        [ProducesResponseType(typeof(List<ReviewDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ReviewDto>>> GetByDoctorId(Guid doctorId)
        {
            var reviews = await _repository.GetByDoctorIdAsync(doctorId);
            var dtos = new List<ReviewDto>();

            foreach (var review in reviews)
            {
                dtos.Add(await EnrichReviewWithDetails(review));
            }

            return Ok(dtos);
        }

        /// <summary>
        /// Получить отзывы пациента
        /// </summary>
        [HttpGet("patient/{patientId}")]
        [ProducesResponseType(typeof(List<ReviewDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ReviewDto>>> GetByPatientId(Guid patientId)
        {
            var reviews = await _repository.GetByPatientIdAsync(patientId);
            var dtos = new List<ReviewDto>();

            foreach (var review in reviews)
            {
                dtos.Add(await EnrichReviewWithDetails(review));
            }

            return Ok(dtos);
        }

        /// <summary>
        /// Создать новый отзыв
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ReviewDto>> Create([FromBody] CreateReviewRequest request)
        {
            // Валидация
            if (request.Rating < 1 || request.Rating > 5)
                return BadRequest("Оценка должна быть от 1 до 5");

            // Проверяем, не существует ли уже отзыв на эту запись
            var exists = await _repository.ExistsByAppointmentIdAsync(request.AppointmentId);
            if (exists)
                return Conflict("Отзыв на эту запись уже существует");

            // Проверяем, что запись существует и завершена
            var appointmentUrl = $"http://localhost:5003/api/appointments/{request.AppointmentId}";
            var appointmentResponse = await _httpClient.GetAsync(appointmentUrl);

            if (!appointmentResponse.IsSuccessStatusCode)
                return BadRequest("Запись не найдена");

            var appointmentJson = await appointmentResponse.Content.ReadAsStringAsync();
            var appointment = System.Text.Json.JsonSerializer.Deserialize<AppointmentInfo>(appointmentJson,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (appointment == null || appointment.Status != "completed")
                return BadRequest("Оставить отзыв можно только на завершенные записи");

            var review = new Review
            {
                AppointmentId = request.AppointmentId,
                Rating = request.Rating,
                Comment = request.Comment ?? string.Empty
            };

            var created = await _repository.CreateAsync(review);
            _logger.LogInformation("Создан новый отзыв с ID: {ReviewId} на запись {AppointmentId}",
                created.Id, created.AppointmentId);

            var dto = await EnrichReviewWithDetails(created);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, dto);
        }

        /// <summary>
        /// Обновить отзыв
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReviewRequest request)
        {
            var existingReview = await _repository.GetByIdAsync(id);
            if (existingReview == null)
                return NotFound($"Отзыв с ID {id} не найден");

            if (request.Rating < 1 || request.Rating > 5)
                return BadRequest("Оценка должна быть от 1 до 5");

            existingReview.Rating = request.Rating;
            existingReview.Comment = request.Comment ?? string.Empty;

            var success = await _repository.UpdateAsync(existingReview);

            if (!success)
                return StatusCode(500, "Ошибка при обновлении отзыва");

            _logger.LogInformation("Обновлен отзыв с ID: {ReviewId}", id);
            return NoContent();
        }

        /// <summary>
        /// Удалить отзыв
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var review = await _repository.GetByIdAsync(id);
            if (review == null)
                return NotFound($"Отзыв с ID {id} не найден");

            var success = await _repository.DeleteAsync(id);

            if (!success)
                return StatusCode(500, "Ошибка при удалении отзыва");

            _logger.LogInformation("Удален отзыв с ID: {ReviewId}", id);
            return NoContent();
        }

        /// <summary>
        /// Получить статистику по отзывам
        /// </summary>
        [HttpGet("statistics")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public async Task<ActionResult<object>> GetStatistics()
        {
            var ratingStats = await _repository.GetRatingStatisticsAsync();
            var totalReviews = ratingStats.Values.Sum();
            var averageRating = ratingStats.Sum(x => x.Key * x.Value) / (double)totalReviews;

            return Ok(new
            {
                TotalReviews = totalReviews,
                AverageRating = Math.Round(averageRating, 1),
                RatingDistribution = ratingStats
            });
        }

        /// <summary>
        /// Получить средний рейтинг врача
        /// </summary>
        [HttpGet("doctor/{doctorId}/average-rating")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public async Task<ActionResult<object>> GetDoctorAverageRating(Guid doctorId)
        {
            var averageRating = await _repository.GetAverageRatingForDoctorAsync(doctorId);
            return Ok(new
            {
                DoctorId = doctorId,
                AverageRating = Math.Round(averageRating, 1),
                TotalReviews = (await _repository.GetByDoctorIdAsync(doctorId)).Count
            });
        }

        // ==================== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ====================

        private async Task<ReviewDto> EnrichReviewWithDetails(Review review)
        {
            var dto = ReviewDto.FromReview(review);

            try
            {
                // Получаем данные о записи из Appointment Service
                var appointmentUrl = $"http://localhost:5003/api/appointments/{review.AppointmentId}";
                var appointmentResponse = await _httpClient.GetAsync(appointmentUrl);

                if (appointmentResponse.IsSuccessStatusCode)
                {
                    var appointmentJson = await appointmentResponse.Content.ReadAsStringAsync();
                    var appointment = System.Text.Json.JsonSerializer.Deserialize<AppointmentInfo>(appointmentJson,
                        new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (appointment != null)
                    {
                        dto.AppointmentDate = appointment.AppointmentDate;
                        dto.DoctorName = appointment.DoctorFullName;
                        dto.PatientName = appointment.PatientFullName;
                        dto.ServiceName = appointment.ServiceName;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Не удалось получить данные о записи {AppointmentId}", review.AppointmentId);
            }

            return dto;
        }
    }

    // Вспомогательный класс для данных о записи
    public class AppointmentInfo
    {
        public Guid Id { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string PatientFullName { get; set; } = string.Empty;
        public string DoctorFullName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
    }
}