using Microsoft.AspNetCore.Mvc;
using ServiceCatalog.Core.Models;
using ServiceCatalog.Infrastructure.Repositories;

namespace ServiceCatalog.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceRepository _repository;
        private readonly ILogger<ServicesController> _logger;

        public ServicesController(IServiceRepository repository, ILogger<ServicesController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Получить все услуги
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<ServiceDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ServiceDto>>> GetAll()
        {
            var services = await _repository.GetAllAsync();
            return Ok(services.Select(ServiceDto.FromService).ToList());
        }

        /// <summary>
        /// Получить активные услуги
        /// </summary>
        [HttpGet("active")]
        [ProducesResponseType(typeof(List<ServiceDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ServiceDto>>> GetActive()
        {
            var services = await _repository.GetActiveServicesAsync();
            return Ok(services.Select(ServiceDto.FromService).ToList());
        }

        /// <summary>
        /// Получить услугу по ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ServiceDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ServiceDto>> GetById(Guid id)
        {
            var service = await _repository.GetByIdAsync(id);
            if (service == null)
                return NotFound($"Услуга с ID {id} не найдена");

            return Ok(ServiceDto.FromService(service));
        }

        /// <summary>
        /// Поиск услуг
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(List<ServiceDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ServiceDto>>> Search([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return BadRequest("Поисковый запрос не может быть пустым");

            var services = await _repository.SearchAsync(term);
            return Ok(services.Select(ServiceDto.FromService).ToList());
        }

        /// <summary>
        /// Получить услуги по диапазону цен
        /// </summary>
        [HttpGet("by-price")]
        [ProducesResponseType(typeof(List<ServiceDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ServiceDto>>> GetByPriceRange(
            [FromQuery] decimal minPrice,
            [FromQuery] decimal maxPrice)
        {
            if (minPrice < 0 || maxPrice < minPrice)
                return BadRequest("Некорректный диапазон цен");

            var services = await _repository.GetByPriceRangeAsync(minPrice, maxPrice);
            return Ok(services.Select(ServiceDto.FromService).ToList());
        }

        /// <summary>
        /// Создать новую услугу
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ServiceDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ServiceDto>> Create([FromBody] CreateServiceRequest request)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Название услуги обязательно");

            if (request.DurationMinutes <= 0)
                return BadRequest("Длительность услуги должна быть положительной");

            if (request.Price <= 0)
                return BadRequest("Цена услуги должна быть положительной");

            var service = new Service
            {
                Name = request.Name.Trim(),
                Description = request.Description?.Trim() ?? string.Empty,
                DurationMinutes = request.DurationMinutes,
                Price = request.Price,
                IsActive = request.IsActive
            };

            var created = await _repository.CreateAsync(service);
            _logger.LogInformation("Создана новая услуга с ID: {ServiceId}", created.Id);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, ServiceDto.FromService(created));
        }

        /// <summary>
        /// Обновить услугу
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateServiceRequest request)
        {
            var existingService = await _repository.GetByIdAsync(id);
            if (existingService == null)
                return NotFound($"Услуга с ID {id} не найдена");

            existingService.Name = request.Name.Trim();
            existingService.Description = request.Description?.Trim() ?? string.Empty;
            existingService.DurationMinutes = request.DurationMinutes;
            existingService.Price = request.Price;
            existingService.IsActive = request.IsActive;

            var success = await _repository.UpdateAsync(existingService);

            if (!success)
                return StatusCode(500, "Ошибка при обновлении услуги");

            _logger.LogInformation("Обновлена услуга с ID: {ServiceId}", id);
            return NoContent();
        }

        /// <summary>
        /// Удалить услугу
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var exists = await _repository.ExistsAsync(id);
            if (!exists)
                return NotFound($"Услуга с ID {id} не найдена");

            var success = await _repository.DeleteAsync(id);

            if (!success)
                return StatusCode(500, "Ошибка при удалении услуги");

            _logger.LogInformation("Удалена услуга с ID: {ServiceId}", id);
            return NoContent();
        }

        /// <summary>
        /// Получить статистику по услугам
        /// </summary>
        [HttpGet("statistics")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public async Task<ActionResult<object>> GetStatistics()
        {
            var totalCount = await _repository.GetCountAsync();
            var averagePrice = await _repository.GetAveragePriceAsync();
            var durationStats = await _repository.GetDurationStatisticsAsync();

            return Ok(new
            {
                TotalServices = totalCount,
                AveragePrice = averagePrice,
                DurationStatistics = durationStats
            });
        }
    }
}