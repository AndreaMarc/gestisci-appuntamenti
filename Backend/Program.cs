using Backend;
using Backend.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Carica variabili d'ambiente da .env se esiste
DotNetEnv.Env.Load();

// Configura URL e porta
builder.WebHost.UseUrls("http://localhost:5003");

// Configurazione Database MySQL (OVH)
var connectionString = $"Server={Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost"};" +
                      $"Port={Environment.GetEnvironmentVariable("DB_PORT") ?? "3306"};" +
                      $"Database={Environment.GetEnvironmentVariable("DB_NAME") ?? "gestisci_appuntamenti"};" +
                      $"User={Environment.GetEnvironmentVariable("DB_USER") ?? "root"};" +
                      $"Password={Environment.GetEnvironmentVariable("DB_PASSWORD") ?? ""};" +
                      $"CharSet=utf8mb4;" +
                      $"ConnectionTimeout=60;";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString), mysqlOptions =>
    {
        mysqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null
        );
    });
});

// CORS
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:5173" };

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// JWT Authentication
var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
    ?? builder.Configuration["Jwt:SecretKey"]
    ?? throw new Exception("JWT_SECRET non configurato");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };
    });

builder.Services.AddAuthorization();

// Dependency Injection - Repositories e Services
builder.Services.AddScoped<Backend.Repositories.IAppointmentRepository, Backend.Repositories.AppointmentRepository>();
builder.Services.AddScoped<Backend.Services.IAppointmentService, Backend.Services.AppointmentService>();
builder.Services.AddScoped<Backend.Services.IPublicAppointmentService, Backend.Services.PublicAppointmentService>();
builder.Services.AddScoped<Backend.Repositories.IClientRepository, Backend.Repositories.ClientRepository>();
builder.Services.AddScoped<Backend.Services.IClientService, Backend.Services.ClientService>();
builder.Services.AddScoped<Backend.Repositories.IServiceRepository, Backend.Repositories.ServiceRepository>();
builder.Services.AddScoped<Backend.Services.IServiceService, Backend.Services.ServiceService>();
builder.Services.AddScoped<Backend.Services.IAuthService, Backend.Services.AuthService>();

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Gestione Appuntamenti API",
        Version = "v1",
        Description = "API per gestione appuntamenti libero professionista"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Test connessione database e seed
try
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.CanConnectAsync();
    Console.WriteLine("✅ Connesso a MySQL OVH");

    // Seed database se vuoto
    await SeedDatabase.SeedAsync(dbContext);
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Errore connessione database: {ex.Message}");
}

app.Run();
