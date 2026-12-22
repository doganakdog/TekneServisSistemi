namespace TeknikServisSistemi.Application.Services;

public sealed class DispatchOptions
{
    public const string SectionName = "DispatchSettings";
    public SmtpOptions Smtp { get; set; } = new();
    public WhatsAppOptions WhatsApp { get; set; } = new();
}

public sealed class SmtpOptions
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromName { get; set; } = "DC Marin Servis";
    public string FromEmail { get; set; } = string.Empty;
    public string AccountingBccEmail { get; set; } = "dogan.akdog@dcmarine.com.tr";
}

public sealed class WhatsAppOptions
{
    public bool UseCloudApi { get; set; }
    public string ApiUrl { get; set; } = "https://graph.facebook.com/v21.0";
    public string PhoneNumberId { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
}
