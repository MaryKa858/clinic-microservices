using PatientService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// явно указываем использовать IPv4 localhost
builder.WebHost.ConfigureKestrel(options =>
{
    options.Listen(System.Net.IPAddress.Loopback, 5001);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Patient Service API",
        Version = "v1"
    });
});

builder.Services.AddScoped<IPatientRepository, PatientRepository>();

// ƒобавл€ем CORS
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

app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "PatientService" }));
app.MapGet("/api/patients/{id}", async (Guid id, IPatientRepository repo) =>
{
    var patient = await repo.GetByIdAsync(id);
    if (patient == null) return Results.NotFound();
    return Results.Ok(new
    {
        patient.Id,
        patient.FullName,
        patient.Phone,
        patient.FirstName,
        patient.LastName,
        patient.Email
    });
});

app.Run();