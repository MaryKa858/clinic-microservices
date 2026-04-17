using AppointmentService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Явно указываем использовать IPv4 localhost
builder.WebHost.ConfigureKestrel(options =>
{
    options.Listen(System.Net.IPAddress.Loopback, 5003); // 127.0.0.1:5003
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Appointment Service API",
        Version = "v1",
        Description = "Микросервис для управления записями"
    });
});

builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();

// Настраиваем HttpClient для обращения к другим сервисам
builder.Services.AddHttpClient("UnsafeClient")
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });
builder.Services.AddHttpClient();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    service = "AppointmentService",
    timestamp = DateTime.UtcNow
}));

app.Run();
// Добавляем эндпоинт для проверки связи с другими сервисами
app.MapGet("/test/connection", async (HttpClient client) =>
{
    var results = new Dictionary<string, object>();

    try
    {
        var patientResponse = await client.GetAsync("http://127.0.0.1:5001/health");
        results["patient_service"] = new { status = patientResponse.StatusCode.ToString(), success = patientResponse.IsSuccessStatusCode };
    }
    catch (Exception ex)
    {
        results["patient_service"] = new { error = ex.Message };
    }

    try
    {
        var doctorResponse = await client.GetAsync("http://127.0.0.1:5002/health");
        results["doctor_service"] = new { status = doctorResponse.StatusCode.ToString(), success = doctorResponse.IsSuccessStatusCode };
    }
    catch (Exception ex)
    {
        results["doctor_service"] = new { error = ex.Message };
    }

    return Results.Ok(results);
});