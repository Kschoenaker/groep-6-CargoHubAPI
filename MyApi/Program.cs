using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Middleware;
using MyApi.Services;
using MyApi.Services.Common.Pagination;

using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

if (args.Length == 1 && args[0].Equals("--import-json-brondata", StringComparison.OrdinalIgnoreCase))
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "De connection string 'DefaultConnection' ontbreekt.");

    await JsonBronDataImporter.ImportAsync(connectionString, AppContext.BaseDirectory);
    Console.WriteLine("Alle JSON-bronbestanden zijn geïmporteerd in de tabel json_brondata.");
    return;
}

if (args.Length == 1 && args[0].Equals("--seed-business-data", StringComparison.OrdinalIgnoreCase))
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "De connection string 'DefaultConnection' ontbreekt.");

    await BusinessDataSeeder.SeedAsync(connectionString, AppContext.BaseDirectory);
    await ApiKeyProfileSeeder.SeedAsync(connectionString, AppContext.BaseDirectory);

    return;
}
// connection string ophalen uit appsettings.json
var apiConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "De connection string 'DefaultConnection' ontbreekt.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(apiConnectionString));

//registers services and connects http to vault
builder.Services.AddHttpClient<VaultTransitService>(client =>
{
    var vaultAddress = builder.Configuration["VAULT_ADDR"]
        ?? throw new InvalidOperationException(
            "VAULT_ADDR is missing.");

    client.BaseAddress = new Uri(vaultAddress.TrimEnd('/') + "/");
});

builder.Services.AddControllers();
builder.Services.AddScoped<AuditLogFileStore>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<IPaginationService, PaginationService>();

// Achtergrondtaak: elke 15 minuten controleren op vastgelopen statussen
builder.Services.AddHostedService<StuckStatusChecker>();

// JWT-authenticatie configureren
builder.Services
    .AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                Convert.FromBase64String(
                    builder.Configuration["Jwt:Secret"]!
                )
            )
        };
    });

builder.Services.AddAuthorization(options =>
{
    //beschermt alle endpoints waar je een autorisatie voor nodig hebt
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        //vereist een geldige JWT
        .RequireAuthenticatedUser()
        .RequireRole("Root")
        .Build();
});


// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
    {
        Type = Microsoft.OpenApi.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Voer hier je JWT-token in."
    });

    options.AddSecurityRequirement(document =>
        new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
            [new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

var app = builder.Build();

if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await RootAccountSeeder.SeedAsync(dbContext);
}

app.UseStaticFiles();
app.UseSwagger();
app.UseSwaggerUI();
app.UseMiddleware<AuditLogMiddleware>();
app.UseSwaggerUI(options =>
{
    options.InjectJavascript("/swagger-ui/swagger-login.js");
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Urls.Add("http://0.0.0.0:3000");

app.Run();

// Nodig zodat de integratietests de API kunnen opstarten
public partial class Program { }
