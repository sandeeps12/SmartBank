
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Serilog;
using SmartBank.API.Data;
using SmartBank.API.Interfaces;
using SmartBank.API.Middleware;
using SmartBank.API.Repositories;
using SmartBank.API.Services;
using SmartBank.API.Validators;

var builder = WebApplication.CreateBuilder(args);
var logDirectory = Path.Combine(builder.Environment.ContentRootPath, "Logs");

Directory.CreateDirectory(logDirectory);

builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .MinimumLevel.Information()
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File(
            path: "Logs/smartbank-.log",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 30,
            shared: true
        );
});
// 1. Database Connection
var connectionString = builder.Configuration.GetConnectionString("SmartBankConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, sql =>
        sql.UseCompatibilityLevel(110)));

// 2. Controllers
builder.Services.AddControllers();

builder.Services.AddValidatorsFromAssemblyContaining<CreateCustomerValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UpdateCustomerValidator>();
// 3. Dependency Injection
builder.Services.AddScoped<ICustomerService, CustomerService>();

// Generic Repository Registration
builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

// Customer Repository Registration
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// 4. Swagger Configuration
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SmartBank API",
        Version = "v1",
        Description = "SmartBank Digital Banking API"
    });
});

var app = builder.Build();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();
// 5. Swagger Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "SmartBank API V1");

        options.RoutePrefix = "swagger";
    });
}

// 6. HTTP Pipeline
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// 7. Run Application
app.Run();
