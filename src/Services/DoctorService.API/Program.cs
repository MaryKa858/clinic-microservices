using DoctorService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.Listen(System.Net.IPAddress.Loopback, 5002);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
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

app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "DoctorService" }));
app.MapGet("/api/doctors/{id}", async (Guid id, IDoctorRepository repo) =>
{
    var doctor = await repo.GetByIdAsync(id);
    if (doctor == null) return Results.NotFound();
    return Results.Ok(new
    {
        doctor.Id,
        doctor.FullName,
        doctor.Specialization,
        doctor.FirstName,
        doctor.LastName,
        doctor.Phone
    });
});

app.Run();