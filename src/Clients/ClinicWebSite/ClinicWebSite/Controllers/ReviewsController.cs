using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClinicWebSite.Models;
using ClinicWebSite.Services;

namespace ClinicWebSite.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly ApiService _apiService;
        private readonly ILogger<ReviewsController> _logger;

        public ReviewsController(ApiService apiService, ILogger<ReviewsController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Create(Guid appointmentId)
        {
            var appointment = await _apiService.GetAppointmentByIdAsync(appointmentId);
            if (appointment == null)
            {
                return NotFound();
            }

            if (appointment.Status != "completed")
            {
                TempData["Error"] = "Оставить отзыв можно только на завершенный прием";
                return RedirectToAction("Index", "Appointments");
            }

            var hasReview = await _apiService.HasReviewAsync(appointmentId);
            if (hasReview)
            {
                TempData["Error"] = "Вы уже оставили отзыв на этот прием";
                return RedirectToAction("Index", "Appointments");
            }

            ViewBag.Appointment = appointment;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Guid appointmentId, int rating, string comment)
        {
            if (rating < 1 || rating > 5)
            {
                ModelState.AddModelError("", "Оценка должна быть от 1 до 5");
                return View();
            }

            var request = new ReviewRequest
            {
                AppointmentId = appointmentId,
                Rating = rating,
                Comment = comment ?? string.Empty
            };

            var success = await _apiService.SubmitReviewAsync(request);

            if (success)
            {
                TempData["Success"] = "Спасибо за ваш отзыв!";
                return RedirectToAction("Index", "Appointments");
            }

            TempData["Error"] = "Ошибка при сохранении отзыва";
            return RedirectToAction("Index", "Appointments");
        }
    }
}