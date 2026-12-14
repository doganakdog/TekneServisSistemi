namespace TeknikServisSistemi.Application.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "TeknikServisSistemi";
    public string Audience { get; set; } = "TeknikServisSistemi.Client";
    public int ExpirationMinutes { get; set; } = 60;
}
