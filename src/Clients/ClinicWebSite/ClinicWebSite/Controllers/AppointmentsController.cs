using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClinicWebSite.Models;
using ClinicWebSite.Services;

namespace ClinicWebSite.Controllers
{
    [Authorize]
    public class AppointmentsController : Controller
    {
        private readonly ApiService _apiService;
        private readonly ILogger<AppointmentsController> _logger;

        public AppointmentsController(ApiService apiService, ILogger<AppointmentsController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        private Guid GetCurrentPatientId()
        {
            var patientId = HttpContext.Session.GetString("PatientId");
            if (string.IsNullOrEmpty(patientId) && User.Identity?.IsAuthenticated == true)
            {
                patientId = User.FindFirst("PatientId")?.Value;
            }
            return Guid.TryParse(patientId, out var id) ? id : Guid.Empty;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var patientId = GetCurrentPatientId();
            if (patientId == Guid.Empty)
            {
                return RedirectToAction("Login", "Account");
            }

            var appointments = await _apiService.GetPatientAppointmentsAsync(patientId);

            var upcoming = appointments
                .Where(a => a.Status == "scheduled" && a.AppointmentDate >= DateTime.Today)
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .ToList();

            var past = appointments
                .Where(a => a.Status != "scheduled" || a.AppointmentDate < DateTime.Today)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenByDescending(a => a.AppointmentTime)
                .ToList();

            ViewBag.Upcoming = upcoming;
            ViewBag.Past = past;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Doctors = await _apiService.GetDoctorsAsync();
            ViewBag.Services = await _apiService.GetServicesAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAppointmentRequest request)
        {
            request.PatientId = GetCurrentPatientId();

            if (request.PatientId == Guid.Empty)
            {
                return RedirectToAction("Login", "Account");
            }

            if (request.AppointmentDate.Date < DateTime.Today)
            {
                ModelState.AddModelError("", "Нельзя записаться на прошедшую дату");
                ViewBag.Doctors = await _apiService.GetDoctorsAsync();
                ViewBag.Services = await _apiService.GetServicesAsync();
                return View(request);
            }

            var success = await _apiService.CreateAppointmentAsync(request);

            if (success)
            {
                TempData["Success"] = "Запись успешно создана!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Ошибка при создании записи. Возможно, выбранное время уже занято.");
            ViewBag.Doctors = await _apiService.GetDoctorsAsync();
            ViewBag.Services = await _apiService.GetServicesAsync();
            return View(request);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(Guid id)
        {
            var success = await _apiService.CancelAppointmentAsync(id);

            if (success)
            {
                TempData["Success"] = "Запись успешно отменена";
            }
            else
            {
                TempData["Error"] = "Ошибка при отмене записи";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableSlots(Guid doctorId, DateTime date, Guid? serviceId)
        {
            var slots = await _apiService.GetAvailableSlotsAsync(doctorId, date, serviceId);
            return Json(slots);
        }

        [HttpGet]
        public async Task<IActionResult> Review(Guid id)
        {
            var appointment = await _apiService.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            if (appointment.Status != "completed")
            {
                TempData["Error"] = "Оценить можно только завершенные приемы";
                return RedirectToAction(nameof(Index));
            }

            var hasReview = await _apiService.HasReviewAsync(id);
            if (hasReview)
            {
                TempData["Error"] = "Вы уже оставили отзыв на этот прием";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Appointment = appointment;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Review(Guid id, int rating, string comment)
        {
            if (rating < 1 || rating > 5)
            {
                TempData["Error"] = "Оценка должна быть от 1 до 5";
                return RedirectToAction(nameof(Index));
            }

            var request = new ReviewRequest
            {
                AppointmentId = id,
                Rating = rating,
                Comment = comment ?? string.Empty
            };

            var success = await _apiService.SubmitReviewAsync(request);

            if (success)
            {
                TempData["Success"] = "Спасибо за ваш отзыв!";
            }
            else
            {
                TempData["Error"] = "Ошибка при сохранении отзыва";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}