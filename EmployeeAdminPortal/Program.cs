using employee.businesslogic;
using Employee.API.Healthcheck;
using Employee.API.Middleware;
using Employee.API.Validators;
using Employee.BusinessLogic;
using Employee.Data.Data;
using Employee.Data.Models;
using FluentValidation;
using Hangfire;
using Hangfire.MySql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);


//Healthcheck for MYSQL 
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "DefaultConnection is not configured.");

//builder.Services
//    .AddHealthChecks()
//    .AddCheck(
//        "mysql",
//        new MySqlHealthCheck(connectionString));

builder.Services
    .AddHealthChecks()
    .AddCheck(
        "mysql",
        new MySqlHealthCheck(connectionString),
        failureStatus: HealthStatus.Unhealthy,
        tags: new[] { "ready" });



Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog(
    (context, services, configuration) =>
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext());


builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,

                ValidateAudience = true,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                ValidIssuer =
                    builder.Configuration["Jwt:Issuer"],

                ValidAudience =
                    builder.Configuration["Jwt:Audience"],

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            builder.Configuration["Jwt:Key"]!)),


                RoleClaimType = ClaimTypes.Role,

                NameClaimType = ClaimTypes.NameIdentifier
            };
    });



builder.Services.AddAuthorization();



//builder.Services.AddControllers();

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });



//// sqlite

//string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
//builder.Services.AddDbContext<EmployeeDbContext>(options =>
//    options.UseSqlite(connectionString));
//builder.Services.AddHealthChecks()
//    .AddCheck("sqlite_db_check", new SqliteHealthCheck(connectionString),
//              failureStatus: HealthStatus.Unhealthy,
//              tags: new[] { "ready" });


//MYSQL 

builder.Services.AddDbContext<EmployeeDbContext>(
    options =>
        options.UseMySql(
            builder.Configuration
                .GetConnectionString("DefaultConnection"),

            ServerVersion.AutoDetect(
                builder.Configuration
                    .GetConnectionString("DefaultConnection")
            )
        ));



// HANGFIRE MYSQL CONFIGURATION

builder.Services.AddHangfire(configuration =>
{
    configuration
        .SetDataCompatibilityLevel(
            CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseStorage(
            new MySqlStorage(
                connectionString,
                new MySqlStorageOptions
                {
                    TablesPrefix = "Hangfire",
                    QueuePollInterval = TimeSpan.FromSeconds(15),
                    JobExpirationCheckInterval =
                        TimeSpan.FromHours(1)
                }));
});


builder.Services.AddHangfireServer();


builder.Services.AddScoped<
    IEmployeeRepository,
    EmployeeRepository>();

builder.Services.AddScoped<
    IEmployeeService,
    EmployeeService>();

// Gmail SMTP Email Service
builder.Services.AddScoped<
    IEmailService,
    EmailService>();

builder.Services.AddScoped<
    IPasswordResetService,
    PasswordResetService>();


builder.Services.AddScoped<
    IPasswordHasher<User>,
    PasswordHasher<User>>();



builder.Services.AddValidatorsFromAssemblyContaining<
    EmployeeValidator>();



builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,

            Scheme = "bearer",

            BearerFormat = "JWT",

            Name = "Authorization",

            In = ParameterLocation.Header,

            Description =
                "Enter JWT token"
        });

    options.AddSecurityRequirement(
        document =>
            new OpenApiSecurityRequirement
            {
                [
                    new OpenApiSecuritySchemeReference(
                        "Bearer",
                        document)
                ] = []
            });
});

 
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddScoped<ILeaveRepository, LeaveRepository>();
builder.Services.AddScoped<ILeaveService, LeaveService>();

builder.Services.AddScoped<LeaveAccrualService>();



builder.Services.AddScoped<
    ISalesTargetRepository,
    SalesTargetRepository>();

builder.Services.AddScoped<
    ISalesRecordRepository,
    SalesRecordRepository>();

builder.Services.AddScoped<
    ISalesTargetService,
    SalesTargetService>();

builder.Services.AddScoped<
    IIncentiveService,
    IncentiveService>();

var app = builder.Build();



// Hangfire Dashboard
app.UseHangfireDashboard("/hangfire");

// Register monthly recurring job cron
var recurringJobManager =
    app.Services.GetRequiredService<IRecurringJobManager>();

recurringJobManager.AddOrUpdate<LeaveAccrualService>(
    "monthly-leave-credit",
    service => service.CreditMonthlyLeavesAsync(),
    "0 0 1 * *",
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.FindSystemTimeZoneById(
            "India Standard Time")
    });





static async Task WriteHealthResponse(
    HttpContext context,
    HealthReport report)
{
    context.Response.ContentType = "application/json";

    var response = new
    {
        status = report.Status.ToString(),

        checks = report.Entries.Select(entry => new
        {
            name = entry.Key,
            status = entry.Value.Status.ToString(),
            description = entry.Value.Description
        })
    };

    await context.Response.WriteAsync(
        JsonSerializer.Serialize(response));
}


app.UseSerilogRequestLogging();



// API Liveness Check
app.MapGet("/health/live", async (
    HealthCheckService healthService) =>
{
    var report = await healthService.CheckHealthAsync(
        _ => false);

    var response = new
    {
        status = report.Status.ToString(),
        checks = report.Entries.Select(entry => new
        {
            name = entry.Key,
            status = entry.Value.Status.ToString(),
            description = entry.Value.Description
        })
    };

    return Results.Json(
        response,
        statusCode: report.Status == HealthStatus.Unhealthy
            ? 503 : 200);
})
.WithTags("Health Checks")
.WithName("ApiLiveness")
.WithSummary("Check whether the API is running")
.Produces(200)
.Produces(503);


// MySQL Readiness Check
app.MapGet("/health/ready", async (
    HealthCheckService healthService) =>
{
    var report = await healthService.CheckHealthAsync(
        check => check.Tags.Contains("ready"));

    var response = new
    {
        status = report.Status.ToString(),
        checks = report.Entries.Select(entry => new
        {
            name = entry.Key,
            status = entry.Value.Status.ToString(),
            description = entry.Value.Description
        })
    };

    return Results.Json(
        response,
        statusCode: report.Status == HealthStatus.Unhealthy
            ? 503 : 200);
})
.WithTags("Health Checks")
.WithName("DatabaseReadiness")
.WithSummary("Check whether the API and MySQL database are ready")
.Produces(200)
.Produces(503);



////sqlite

//using (var scope = app.Services.CreateScope())
//{
//    var dbContext = scope.ServiceProvider.GetRequiredService<EmployeeDbContext>();
//    dbContext.Database.EnsureCreated();
//}

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();

//    app.UseSwaggerUI();
//}

// Swagger Configuration
app.UseSwagger();

app.UseSwaggerUI();



app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();


app.Run();
