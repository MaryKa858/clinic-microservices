using ServiceCatalog.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Явно указываем порты
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5004); // HTTP
    // options.ListenLocalhost(7004, listenOptions =>
    // {
    //     listenOptions.UseHttps();
    // });
});

// Добавляем сервисы в контейнер
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Service Catalog API",
        Version = "v1",
        Description = "Микросервис для управления каталогом услуг"
    });
});

// Регистрируем репозиторий
builder.Services.AddScoped<IServiceRepository, ServiceRepository>();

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
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Service Catalog API v1");
    });
}

app.UseCors("AllowAll");
// app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Добавляем эндпоинт для проверки здоровья
app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    service = "ServiceCatalog",
    timestamp = DateTime.UtcNow
}));

// Добавляем эндпоинт для информации о сервисе
app.MapGet("/info", () => Results.Ok(new
{
    name = "Service Catalog",
    version = "1.0.0",
    description = "Микросервис для управления каталогом услуг",
    endpoints = new[]
    {
        "GET /api/services",
        "GET /api/services/active",
        "GET /api/services/{id}",
        "GET /api/services/search",
        "GET /api/services/by-price",
        "POST /api/services",
        "PUT /api/services/{id}",
        "DELETE /api/services/{id}",
        "GET /api/services/statistics",
        "GET /health",
        "GET /info"
    }
}));

app.Run();