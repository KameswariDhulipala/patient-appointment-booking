
using Microsoft.EntityFrameworkCore;
using PatientAppointmentBooking.Data;
using PatientAppointmentBooking.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add controller support
builder.Services.AddControllers();

// Add OpenAPI and Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

// JWT configuration
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key is missing.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("JWT Issuer is missing.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("JWT Audience is missing.");

// Configure JWT authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            ),

            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

// Add authorization
builder.Services.AddAuthorization();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins(
            "http://localhost:4200",
            "http://localhost:4201",
            "http://localhost:4301",
            "http://localhost:13578",
            "http://localhost:7009",
            "http://localhost:3858",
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

// Register application services
builder.Services.AddScoped<WorkingHoursService>();
builder.Services.AddScoped<AppointmentSlotService>();
builder.Services.AddScoped<CalendarService>();

// Register ReminderService
builder.Services.AddScoped<ReminderService>();

// Build application
var app = builder.Build();

// Enable Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Enable OpenAPI in Development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Middleware
app.UseCors("AllowAngular");

app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Start the reminder checking task
var scopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
var stoppingToken = app.Lifetime.ApplicationStopping;

_ = Task.Run(async () =>
{
    while (!stoppingToken.IsCancellationRequested)
    {
        try
        {
            using (var scope = scopeFactory.CreateScope())
            {
                var reminderService = scope.ServiceProvider
                    .GetRequiredService<ReminderService>();

                await reminderService.CheckAndSendReminders();
            }

            // Check reminders every hour
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // Application is shutting down
            break;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Reminder job error: {ex.Message}");

            try
            {
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
});

// Start application
app.Run();
