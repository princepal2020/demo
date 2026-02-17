using BlazorDemoWithApi.ApiData.Middleware;
using BlazorDemoWithApi.ApiData.RepositoryI;
using BlazorDemoWithApi.ApiData.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// CORS (optional, required if Blazor WASM calls API from different port)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// JWT Authentication
var key = Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.FromMinutes(Convert.ToDouble(builder.Configuration["JwtSettings:ClockSkewMinutes"]))
    };
});

// Authorization
builder.Services.AddAuthorization();

// Dependency injection for repositories
builder.Services.AddScoped<IConnectionRepository, ConnectionRepository>();
builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<ITokenGenrateRepo, TokenGenrateRepo>();

// Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "JWT API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by your JWT token."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});

// Serilog
var logFolder = $"Logs/{DateTime.UtcNow:yyyy-MM-dd}";
Directory.CreateDirectory(logFolder);
var logPath = Path.Combine(logFolder, "Error.txt");

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Error()
    .WriteTo.File(logPath, rollingInterval: RollingInterval.Infinite)
    .CreateLogger();

builder.Host.UseSerilog();

var app = builder.Build();

// Middleware pipeline

// Enable CORS before anything else (if needed)
app.UseCors("AllowAll");

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS
app.UseHttpsRedirection();

// Middleware order is important
// ExceptionMiddleware first
app.UseMiddleware<ExceptionMiddleware>();

// Authentication & JWT
app.UseAuthentication();

// IMPORTANT: Skip Blazor WebSocket requests in JwtMiddleware
app.UseMiddleware<JwtMiddleware>();

// Authorization
app.UseAuthorization();

// Map controllers
app.MapControllers();

app.Run();
