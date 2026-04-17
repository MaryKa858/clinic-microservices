using System;
using System.Linq;
using System.Threading.Tasks;
using ApiGateway.Models;
using Microsoft.Extensions.Logging;

namespace ApiGateway.Services
{
    public class AuthService
    {
        private readonly ILogger<AuthService> _logger;
        private readonly HttpClient _httpClient;

        public AuthService(ILogger<AuthService> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            try
            {
                // Проверяем администратора
                if (username.ToLower() == "admin" && password == "admin")
                {
                    return new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "admin",
                        FullName = "Администратор",
                        Role = "admin",
                        IsActive = true
                    };
                }

                // Проверяем врача через Doctor Service
                try
                {
                    var doctorsResponse = await _httpClient.GetAsync("http://localhost:5002/api/doctors");
                    if (doctorsResponse.IsSuccessStatusCode)
                    {
                        var doctorsJson = await doctorsResponse.Content.ReadAsStringAsync();
                        var doctors = System.Text.Json.JsonSerializer.Deserialize<dynamic[]>(doctorsJson);

                        foreach (var doctor in doctors)
                        {
                            string lastName = doctor.GetProperty("lastName").GetString();
                            if (lastName?.Equals(username, StringComparison.OrdinalIgnoreCase) == true && password == "doctor")
                            {
                                return new User
                                {
                                    Id = Guid.NewGuid(),
                                    Username = lastName,
                                    FullName = doctor.GetProperty("fullName").GetString() ?? lastName,
                                    Role = "doctor",
                                    DoctorId = doctor.GetProperty("id").GetGuid(),
                                    Email = doctor.GetProperty("email").GetString(),
                                    IsActive = doctor.GetProperty("isActive").GetBoolean()
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Ошибка при проверке врача");
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка аутентификации");
                return null;
            }
        }
    }
}