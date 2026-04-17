using System.Text;
using System.Text.Json;
using ClinicWebSite.Models;

namespace ClinicWebSite.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiService> _logger;
        private readonly string _apiGatewayUrl;

        public ApiService(HttpClient httpClient, IConfiguration configuration, ILogger<ApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiGatewayUrl = configuration["ApiGatewayUrl"] ?? "http://localhost:5000";
            _httpClient.BaseAddress = new Uri(_apiGatewayUrl);
        }

        // ==================== АВТОРИЗАЦИЯ ====================

        public async Task<Patient?> GetPatientByPhoneAsync(string phone)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/patients/by-phone/{Uri.EscapeDataString(phone)}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Patient>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка получения пациента по телефону {phone}");
                return null;
            }
        }

        public async Task<Patient?> CreatePatientAsync(CreatePatientRequest request)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(request),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/patients", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Patient>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании пациента");
                return null;
            }
        }

        // ==================== ЗАПИСИ ====================

        public async Task<List<Appointment>> GetPatientAppointmentsAsync(Guid patientId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/appointments/patient/{patientId}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Appointment>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<Appointment>();
                }

                return new List<Appointment>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении записей");
                return new List<Appointment>();
            }
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(Guid appointmentId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/appointments/{appointmentId}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Appointment>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении записи");
                return null;
            }
        }

        public async Task<bool> CreateAppointmentAsync(CreateAppointmentRequest request)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(request),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/appointments", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании записи");
                return false;
            }
        }

        public async Task<bool> CancelAppointmentAsync(Guid appointmentId)
        {
            try
            {
                var response = await _httpClient.PatchAsync($"/api/appointments/{appointmentId}/cancel", null);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при отмене записи");
                return false;
            }
        }

        // ==================== ВРАЧИ ====================

        public async Task<List<Doctor>> GetDoctorsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/doctors/active");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Doctor>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<Doctor>();
                }

                return new List<Doctor>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении врачей");
                return new List<Doctor>();
            }
        }

        // ==================== УСЛУГИ ====================

        public async Task<List<Service>> GetServicesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/services/active");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Service>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<Service>();
                }

                return new List<Service>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении услуг");
                return new List<Service>();
            }
        }

        // ==================== ДОСТУПНЫЕ СЛОТЫ ====================

        public async Task<List<TimeSlotResponse>> GetAvailableSlotsAsync(Guid doctorId, DateTime date, Guid? serviceId = null)
        {
            try
            {
                var url = $"/api/appointments/available-slots?doctorId={doctorId}&date={date:yyyy-MM-dd}";
                if (serviceId.HasValue)
                {
                    url += $"&serviceId={serviceId.Value}";
                }

                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<TimeSlotResponse>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<TimeSlotResponse>();
                }

                return new List<TimeSlotResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении доступных слотов");
                return new List<TimeSlotResponse>();
            }
        }

        // ==================== ОТЗЫВЫ ====================

        public async Task<bool> SubmitReviewAsync(ReviewRequest request)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(request),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync($"/api/appointments/{request.AppointmentId}/review", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при отправке отзыва");
                return false;
            }
        }

        public async Task<bool> HasReviewAsync(Guid appointmentId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/appointments/{appointmentId}/has-review");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<bool>(json);
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}