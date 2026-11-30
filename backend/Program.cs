using Microsoft.EntityFrameworkCore;
using PatientAppointmentBooking.Data;

var builder = WebApplication.CreateBuilder(args);

// Add controller support
builder.Services.AddControllers();

// Add OpenAPI
builder.Services.AddOpenApi();

// Add authorization
builder.Services.AddAuthorization();

// Configure CORS for Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins(
            "http://localhost:4200",
            "http://localhost:4201",
            "http://localhost:13578",
            "http://localhost:9799"
        )
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

// MySQL database connection
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<PatientDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    ));

// Build application
var app = builder.Build();

// Configure OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Enable CORS
app.UseCors("AllowAngular");

// Enable authorization
app.UseAuthorization();

// Map API controllers
app.MapControllers();

// Start application
app.Run();