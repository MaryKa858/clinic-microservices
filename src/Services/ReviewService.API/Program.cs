using ReviewService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Явно указываем порты
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5005); // HTTP
});

// Добавляем сервисы в контейнер
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Review Service API",
        Version = "v1",
        Description = "Микросервис для управления отзывами пациентов"
    });
});

// Регистрируем репозиторий
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();

// Добавляем HttpClient для обращения к другим сервисам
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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Review Service API v1");
    });
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Добавляем эндпоинт для проверки здоровья
app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    service = "ReviewService",
    timestamp = DateTime.UtcNow
}));

app.Run();