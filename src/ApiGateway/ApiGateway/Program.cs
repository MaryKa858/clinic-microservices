using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ApiGateway.Services;

var builder = WebApplication.CreateBuilder(args);

// Явно указываем порты
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5000);
});

// Добавляем сервисы
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Clinic API Gateway",
        Version = "v1",
        Description = "Единая точка входа для всех микросервисов клиники"
    });

    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Введите JWT токен в формате: Bearer {token}"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Настраиваем JWT аутентификацию
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>() ?? new JwtSettings();
builder.Services.AddSingleton(jwtSettings);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // Пропускаем аутентификацию для публичных эндпоинтов
                var path = context.Request.Path.ToString();
                if (path.StartsWith("/api/auth/") ||
                    path.StartsWith("/gateway/") ||
                    path.StartsWith("/swagger") ||
                    path == "/" ||
                    path == "/health" ||
                    path == "/info")
                {
                    return Task.CompletedTask;
                }

                var token = context.Request.Headers["Authorization"].FirstOrDefault();
                if (!string.IsNullOrEmpty(token) && token.StartsWith("Bearer "))
                {
                    context.Token = token.Substring("Bearer ".Length);
                }
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = context =>
            {
                if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                {
                    context.Response.Headers.Add("Token-Expired", "true");
                }
                return Task.CompletedTask;
            }
        };
    });

// Регистрируем политики авторизации
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Authenticated", policy =>
        policy.RequireAuthenticatedUser());

    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("admin"));

    options.AddPolicy("DoctorOnly", policy =>
        policy.RequireRole("doctor"));

    options.AddPolicy("AdminOrDoctor", policy =>
        policy.RequireRole("admin", "doctor"));
});

// Регистрируем сервисы
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddHttpClient();

// Настройка CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("*");
    });
});

// Добавляем Reverse Proxy без политик авторизации (политики будут применяться в контроллерах)
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Clinic API Gateway v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Маршруты для Reverse Proxy
app.MapReverseProxy();

// Gateway endpoints (публичные)
app.MapGet("/gateway/health", async (IHttpClientFactory httpClientFactory) =>
{
    var services = new Dictionary<string, string>
    {
        { "Patient Service", "http://localhost:5001/health" },
        { "Doctor Service", "http://localhost:5002/health" },
        { "Appointment Service", "http://localhost:5003/health" },
        { "Service Catalog", "http://localhost:5004/health" }
    };

    var results = new Dictionary<string, object>();
    var client = httpClientFactory.CreateClient();

    foreach (var service in services)
    {
        try
        {
            var response = await client.GetAsync(service.Value);
            results[service.Key] = new
            {
                Status = response.IsSuccessStatusCode ? "Healthy" : "Unhealthy",
                StatusCode = (int)response.StatusCode
            };
        }
        catch (Exception ex)
        {
            results[service.Key] = new
            {
                Status = "Error",
                Error = ex.Message
            };
        }
    }

    return Results.Ok(new
    {
        Gateway = "Running",
        Timestamp = DateTime.UtcNow,
        Services = results
    });
});

app.MapGet("/gateway/info", () => Results.Ok(new
{
    Name = "Clinic API Gateway",
    Version = "1.0.0",
    Description = "Единая точка входа для всех микросервисов клиники",
    Authentication = "JWT Bearer (требуется для API эндпоинтов)",
    PublicEndpoints = new[]
    {
        "POST /api/auth/login - получение JWT токена",
        "GET /gateway/health - проверка здоровья всех сервисов",
        "GET /gateway/info - информация о Gateway",
        "GET /swagger - Swagger UI"
    },
    ProtectedEndpoints = new[]
    {
        "/api/patients/** - требуется аутентификация",
        "/api/doctors/** - требуется аутентификация",
        "/api/appointments/** - требуется аутентификация",
        "/api/services/** - требуется аутентификация"
    }
}));

app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();

public class JwtSettings
{
    public string Secret { get; set; } = "clinic-microservices-super-secret-key-2024-for-jwt-token-generation-must-be-at-least-32-chars";
    public string Issuer { get; set; } = "ClinicGateway";
    public string Audience { get; set; } = "ClinicClients";
    public int ExpirationHours { get; set; } = 24;
}