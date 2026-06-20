using ABCPharmacy.Application.Services;
using ABCPharmacy.Infrastructure.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// CORS policy for localhost:3000
builder.Services.AddCors(options =>
{
    options.AddPolicy("ABCPharmacy-React-App", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddScoped<
    IMedicineRepository,
    MedicineRepository>();

builder.Services.AddScoped<
    IMedicineService,
    MedicineService>();

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapOpenApi();

app.MapScalarApiReference(options =>
{
    options.WithTheme(ScalarTheme.DeepSpace);
    options.WithDefaultHttpClient(
        ScalarTarget.CSharp,
        ScalarClient.HttpClient);
});

app.UseHttpsRedirection();

app.UseCors("ABCPharmacy-React-App");

app.UseAuthorization();

app.MapControllers();

app.Run();
