using MediatR;
using Microsoft.EntityFrameworkCore;
using PaymentService.DataAccess;
using PaymentServiceApi.Services;
/// <summary>
/// Настройка и запуск PaymentServiceApi.
/// Регистрируются DbContext, KafkaProducerService, MediatR, Swagger и контроллеры.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// DbContext через конфигурацию
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// KafkaProducerService
builder.Services.AddScoped<IKafkaProducerService, KafkaProducerService>();

// Проброс IDbContext
builder.Services.AddScoped<IDbContext>(provider => provider.GetRequiredService<AppDbContext>());

// MediatR
builder.Services.AddMediatR(typeof(PaymentServiceApi.UseCases.UpdatePaymentStatusCommandHandler).Assembly);

// Swagger и контроллеры
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
// Настройка Swagger UI
app.UseSwagger();
app.UseSwaggerUI();
// Включение авторизации и маппинг контроллеров
app.UseAuthorization();
app.MapControllers();
// Запуск приложения
app.Run();
