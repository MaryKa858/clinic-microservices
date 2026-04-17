using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ClinicDesktop.Models;
using Microsoft.Extensions.Logging;

namespace ClinicDesktop.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiService> _logger;
        private readonly string _apiGatewayUrl;
        private string? _jwtToken;

        public ApiService(HttpClient httpClient, IConfiguration configuration, ILogger<ApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiGatewayUrl = configuration["ApiGatewayUrl"] ?? "http://localhost:5000";
            _httpClient.BaseAddress = new Uri(_apiGatewayUrl);
        }

        public void SetToken(string token)
        {
            _jwtToken = token;
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        // ==================== АВТОРИЗАЦИЯ ====================

        public async Task<LoginResponse?> LoginAsync(string username, string password)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(new { username, password }),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<LoginResponse>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (result != null && result.Success && !string.IsNullOrEmpty(result.Token))
                    {
                        SetToken(result.Token);
                        return result;
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при авторизации");
                return null;
            }
        }

        // ==================== ПАЦИЕНТЫ ====================

        public async Task<List<Patient>> GetPatientsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/patients");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Patient>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<Patient>();
                }

                return new List<Patient>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении пациентов");
                return new List<Patient>();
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

        public async Task<bool> DeletePatientAsync(Guid patientId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/patients/{patientId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении пациента");
                return false;
            }
        }

        public async Task<Patient?> GetPatientByIdAsync(Guid patientId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/patients/{patientId}");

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
                _logger.LogError(ex, "Ошибка при получении пациента");
                return null;
            }
        }

        // ==================== ВРАЧИ ====================

        public async Task<List<Doctor>> GetDoctorsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/doctors");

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

        public async Task<Doctor?> CreateDoctorAsync(CreateDoctorRequest request)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(request),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/doctors", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Doctor>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании врача");
                return null;
            }
        }

        public async Task<bool> DeleteDoctorAsync(Guid doctorId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/doctors/{doctorId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении врача");
                return false;
            }
        }

        public async Task<Doctor?> GetDoctorByIdAsync(Guid doctorId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/doctors/{doctorId}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Doctor>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении врача");
                return null;
            }
        }

        // ==================== РАСПИСАНИЕ ====================

        public async Task<List<DoctorSchedule>> GetDoctorSchedulesAsync(Guid doctorId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/doctors/{doctorId}/schedules");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<DoctorSchedule>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<DoctorSchedule>();
                }

                return new List<DoctorSchedule>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении расписания");
                return new List<DoctorSchedule>();
            }
        }

        // ==================== УСЛУГИ ====================

        public async Task<List<Service>> GetServicesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/services");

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

        public async Task<Service?> CreateServiceAsync(CreateServiceRequest request)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(request),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/services", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Service>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании услуги");
                return null;
            }
        }

        public async Task<bool> DeleteServiceAsync(Guid serviceId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/services/{serviceId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении услуги");
                return false;
            }
        }

        // ==================== ЗАПИСИ ====================

        public async Task<List<Appointment>> GetAppointmentsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/appointments");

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

        public async Task<List<Appointment>> GetDoctorAppointmentsAsync(Guid doctorId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/appointments/doctor/{doctorId}");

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
                _logger.LogError(ex, "Ошибка при получении записей врача");
                return new List<Appointment>();
            }
        }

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
                _logger.LogError(ex, "Ошибка при получении записей пациента");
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

        public async Task<bool> UpdateAppointmentStatusAsync(Guid appointmentId, string status)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(new { Status = status }),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PatchAsync($"/api/appointments/{appointmentId}/status", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении статуса");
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

        // ==================== СТАТИСТИКА ====================

        public async Task<object?> GetStatisticsAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/appointments/statistics?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<object>(json);
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении статистики");
                return null;
            }
        }
    
            // ==================== РАСПИСАНИЕ (методы для ScheduleEditForm) ====================

        public async Task<DoctorSchedule?> CreateScheduleAsync(CreateScheduleRequest request)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(request),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync("/api/doctors/schedules", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<DoctorSchedule>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании расписания");
                return null;
            }
        }

        public async Task<bool> UpdateScheduleAsync(DoctorSchedule schedule)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(schedule),
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PutAsync($"/api/doctors/schedules/{schedule.Id}", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении расписания");
                return false;
            }
        }

        public async Task<bool> DeleteScheduleAsync(Guid scheduleId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/doctors/schedules/{scheduleId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении расписания");
                return false;
            }
        }

        // ==================== ДОПОЛНИТЕЛЬНЫЕ МЕТОДЫ ДЛЯ ПОИСКА ====================

        public async Task<List<Patient>> SearchPatientsAsync(string searchTerm)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/patients/search?term={Uri.EscapeDataString(searchTerm)}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Patient>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<Patient>();
                }

                return new List<Patient>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске пациентов");
                return new List<Patient>();
            }
        }
    }
}