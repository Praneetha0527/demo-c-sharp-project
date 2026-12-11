using LibraryHub.API.Middleware;
using LibraryHub.API.Security;
using LibraryHub.Application.Interfaces;
using LibraryHub.Application.Services;
using LibraryHub.Application.Settings;
using LibraryHub.Infrastructure.Data;
using LibraryHub.Infrastructure.Repositories;
using LibraryHub.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using LibraryHub.API.Authorization;

var builder = WebApplication.CreateBuilder(args);

// ==================================================
// 1. Register Controllers
// ==================================================

builder.Services.AddControllers();

// ==================================================
// 2. Configure Swagger with JWT Authentication
// ==================================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.CustomSchemaIds(type =>
        type.FullName!.Replace("+", "."));

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "LibraryHub API",
        Version = "v1",
        Description = "Library Management System API"
    });

    // JWT Bearer security definition
    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your JWT access token."
        });

    // JWT Bearer security requirement
    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(
                "Bearer", document)] = []
        });
});

// ==================================================
// 3. Configure PostgreSQL Database Connection
// ==================================================

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing.");

builder.Services.AddSingleton<IDbConnectionFactory>(
    new DbConnectionFactory(connectionString));

// ==================================================
// 4. Configure JWT Settings
// ==================================================

var jwtSettings = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException(
        "JWT configuration is missing.");

if (string.IsNullOrWhiteSpace(jwtSettings.Key) ||
    string.IsNullOrWhiteSpace(jwtSettings.Issuer) ||
    string.IsNullOrWhiteSpace(jwtSettings.Audience) ||
    jwtSettings.ExpiryMinutes <= 0)
{
    throw new InvalidOperationException(
        "JWT configuration is invalid.");
}

var jwtKeyBytes =
    Convert.FromBase64String(jwtSettings.Key);

if (jwtKeyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "JWT key must contain at least 32 bytes.");
}

builder.Services.AddSingleton(jwtSettings);

// ==================================================
// 5. Register Repositories
// ==================================================

builder.Services.AddScoped<
    IAuthRepository, AuthRepository>();
builder.Services.AddScoped<ILibraryRepository, LibraryRepository>();

builder.Services.AddScoped<
    IPermissionRepository, PermissionRepository>();

// ==================================================
// 6. Register Security Services
// ==================================================

builder.Services.AddSingleton<
    IPasswordService, PasswordService>();

builder.Services.AddSingleton<
    IJwtTokenService, JwtTokenService>();

builder.Services.AddScoped<JwtAuthenticationEvents>();

// ==================================================
// 7. Register Application Services
// ==================================================

builder.Services.AddScoped<
    IAuthService, AuthService>();

builder.Services.AddScoped<
    IPermissionService, PermissionService>();

// ==================================================
// 8. Configure JWT Authentication
// ==================================================

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.IncludeErrorDetails = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,

                ValidIssuer = jwtSettings.Issuer,

                ValidateAudience = true,

                ValidAudience = jwtSettings.Audience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                RequireSignedTokens = true,

                RequireExpirationTime = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(jwtKeyBytes),

                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.HmacSha256
                },

                ClockSkew = TimeSpan.Zero,

                NameClaimType = "unique_name",

                RoleClaimType = "role"
            };

        options.EventsType =
            typeof(JwtAuthenticationEvents);
    });

// ==================================================
// 9. Configure Authorization Policies
// ==================================================

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        "AuthenticatedUser",
        policy => policy.RequireAuthenticatedUser());

    var businessPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireClaim("must_change_password", "false")
        .Build();

    options.DefaultPolicy = businessPolicy;
    options.FallbackPolicy = businessPolicy;
});

// ==================================================
// Register Dynamic Permission Authorization
// ==================================================

builder.Services.AddSingleton<
    IAuthorizationPolicyProvider,
    PermissionPolicyProvider>();

builder.Services.AddScoped<
    IAuthorizationHandler,
    PermissionAuthorizationHandler>();

// ==================================================
// 10. Build Application
// ==================================================

var app = builder.Build();

// ==================================================
// 11. Global Exception Handling Middleware
// ==================================================

app.UseMiddleware<ExceptionMiddleware>();

// ==================================================
// 12. Configure Swagger Middleware
// ==================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "LibraryHub API v1");

        options.DocumentTitle = "LibraryHub API";
    });
}

// ==================================================
// 13. Authentication Middleware
// ==================================================

app.UseAuthentication();

// ==================================================
// 14. Authorization Middleware
// ==================================================

app.UseAuthorization();

// ==================================================
// 15. Map Controller Endpoints
// ==================================================

app.MapControllers();

// ==================================================
// 16. Run Application
// ==================================================

app.Run();