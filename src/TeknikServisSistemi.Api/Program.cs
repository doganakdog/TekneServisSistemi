using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TeknikServisSistemi.Application.Auth;
using TeknikServisSistemi.Application.Services; // ServiceMediaStorageService namespace'i ile eÅŸleÅŸtir
using TeknikServisSistemi.Infrastructure.Auth;
using TeknikServisSistemi.Infrastructure.Messaging;
using TeknikServisSistemi.Persistence;
using TeknikServisSistemi.Services;
using Microsoft.AspNetCore.HttpOverrides;
using TeknikServisSistemi.Api.Services;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration.GetConnectionString("TeknikServisSistemiDb")
    ?? throw new InvalidOperationException("VeritabanÄ± baÄŸlantÄ± dizesi bulunamadÄ±.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString));
builder.Services.AddScoped<ServiceTicketReportingService>();

builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
builder.Services.AddScoped<ServiceMediaStorageService>(sp =>
{
    var env = sp.GetRequiredService<IWebHostEnvironment>();
    return new ServiceMediaStorageService(env.WebRootPath, env.ContentRootPath);
});


builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt ayarlarÄ± bulunamadÄ±.");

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
builder.Services.Configure<DispatchOptions>(
    builder.Configuration.GetSection(DispatchOptions.SectionName));

builder.Services.AddScoped<IEmailDispatchSender, SmtpEmailDispatchSender>();
builder.Services.AddHttpClient<IWhatsAppDispatchSender, WhatsAppDispatchSender>();
builder.Services.AddScoped<DispatchServiceForm>();
builder.Services.AddScoped<ServiceTicketReportingService>();


builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    // Tek sunucu Nginx reverse proxy için loopback/yerel ağ güveni gerekiyorsa
    // KnownNetworks/KnownProxies ayarını ortamınıza göre daraltın.
});

builder.Services.AddControllers();

var app = builder.Build();

app.UseForwardedHeaders();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();

    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
    await SeedData.EnsureSeededAsync(context, password => hasher.HashPassword(password));
}

app.Run();
