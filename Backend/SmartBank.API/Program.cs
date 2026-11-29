using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using SmartBank.API.Configurations;
using SmartBank.API.Constants;
using SmartBank.API.Data;
using SmartBank.API.Interfaces;
using SmartBank.API.Middleware;
using SmartBank.API.Models;
using SmartBank.API.Repositories;
using SmartBank.API.Services;
using SmartBank.API.Validators;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. SERILOG CONFIGURATION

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

// 2. DATABASE CONFIGURATION
var connectionString = builder.Configuration.GetConnectionString("SmartBankConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Database connection string is missing.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        connectionString,
        sql => sql.UseCompatibilityLevel(110)
    ));

// 3. CONTROLLERS AND VALIDATION
builder.Services.AddControllers();

builder.Services.AddValidatorsFromAssemblyContaining<CreateCustomerValidator>();

builder.Services.AddValidatorsFromAssemblyContaining<UpdateCustomerValidator>();

// 4. REPOSITORY AND UNIT OF WORK REGISTRATION

// Customer Service
builder.Services.AddScoped<ICustomerService, CustomerService>();

// Generic Repository
builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

// Customer Repository
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

// Application User Repository
builder.Services.AddScoped<IApplicationUserRepository, ApplicationUserRepository>();

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.Configure<RefreshTokenSettings>(builder.Configuration.GetSection("RefreshToken"));

builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

// 5. AUTHENTICATION SERVICE REGISTRATION

// Authentication Service
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

// Password Hasher
builder.Services.AddScoped<IPasswordHasher<ApplicationUser>, PasswordHasher<ApplicationUser>>();

// 6. JWT SETTINGS CONFIGURATION

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));

// JWT Token Service - Register only once
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

// 7. JWT CONFIGURATION VALIDATION

var jwtSettings = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException("JWT configuration is missing.");

if (string.IsNullOrWhiteSpace(jwtSettings.Key) || Encoding.UTF8.GetByteCount(jwtSettings.Key) < 32)
{
    throw new InvalidOperationException("JWT secret key must contain at least 32 bytes.");
}

if (string.IsNullOrWhiteSpace(jwtSettings.Issuer))
{
    throw new InvalidOperationException("JWT Issuer is missing.");
}

if (string.IsNullOrWhiteSpace(jwtSettings.Audience))
{
    throw new InvalidOperationException("JWT Audience is missing.");
}

if (jwtSettings.AccessTokenMinutes <= 0)
{
    throw new InvalidOperationException("JWT AccessTokenMinutes must be greater than zero.");
}

// 8. JWT AUTHENTICATION CONFIGURATION

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                // Validate signing key
                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.Key)
                    ),

                // Validate token issuer
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,

                // Validate token audience
                ValidateAudience = true,

                ValidAudience = jwtSettings.Audience,

                // Validate token expiry
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30),

                // Claims configuration
                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role
            };
    });


// 9. AUTHORIZATION CONFIGURATION

builder.Services.AddAuthorization(options =>
{
    // Only Admin users
    options.AddPolicy("AdminOnly", policy =>
    {
        policy.RequireRole(RoleConstants.Admin);
    });

    // Only Customer users
    options.AddPolicy("CustomerOnly", policy =>
    {
        policy.RequireRole(RoleConstants.Customer);
    });

    // Customer role with a linked Customer profile
    options.AddPolicy("ActiveCustomer", policy =>
    {
        policy.RequireRole(RoleConstants.Customer);

        policy.RequireAssertion(context =>
        {
            var customerId = context.User.FindFirst("customerId")?.Value;

            return !string.IsNullOrWhiteSpace(customerId);
        });
    });
});


// 10. SWAGGER CONFIGURATION
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // Bearer Authentication Definition
    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",

            Type = SecuritySchemeType.Http,

            Scheme = "bearer",

            BearerFormat = "JWT",

            In = ParameterLocation.Header,

            Description = "Enter your JWT token here."
        });

    // Swagger Security Requirement
    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// 11. BUILD APPLICATION
var app = builder.Build();

// 12. CUSTOM MIDDLEWARE
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseMiddleware<GlobalExceptionMiddleware>();

// 13. SWAGGER MIDDLEWARE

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

// 14. HTTP REQUEST PIPELINE
app.UseHttpsRedirection();

// Authentication must execute before Authorization
app.UseAuthentication();

app.UseAuthorization();

// 15. MAP CONTROLLERS
app.MapControllers();

app.Run();
