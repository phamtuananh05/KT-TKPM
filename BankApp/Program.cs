using BankApp;
using BankApp.Data;
using BankApp.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<BankDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddSingleton<EventBus>();
builder.Services.AddSingleton<AnalyticService>();
builder.Services.AddSingleton<FraudDetectionService>();

builder.Services.AddScoped<AccountService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.Services.GetRequiredService<AnalyticService>();
app.Services.GetRequiredService<FraudDetectionService>();

app.UseSwagger();
app.UseSwaggerUI();

// Tạm thời bỏ dòng này khi test Vue local
// app.UseHttpsRedirection();

app.UseCors("AllowVueApp");

app.MapControllers();

app.Run();