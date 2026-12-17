using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TeknikServisSistemi.Application.Auth;
using TeknikServisSistemi.Infrastructure.Auth;
using TeknikServisSistemi.Persistence;
using TekneServisSistemi.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration.GetConnectionString("TeknikServisSistemiDb")
    ?? throw new InvalidOperationException("Veritaban� ba�lant� dizesi bulunamad�.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString));


builder.Services.AddScoped<JwtTokenService>();

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt ayarlar� bulunamad�.");

var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key));

builder.Services
    .AddAuthentication(options =>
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
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();

builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


// GEÇİCİ: Hash üretmek için bir kez çalıştırıp sil
//var tempHasher = new PasswordHasherService();
//Console.WriteLine("HASH_CIKTI: " + tempHasher.HashPassword("Dcmarinservis242526"));
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();

    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
    await SeedData.EnsureSeededAsync(context, password => hasher.HashPassword(password));
}

app.Run();
