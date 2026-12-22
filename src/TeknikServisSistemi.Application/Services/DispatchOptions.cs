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

    public string[] DefaultBccEmails { get; set; } =
    [
        "dogan.akdog@dcmarine.com.tr",
        "cem@zerosalt.com.tr",
        "info@dcmarine.com.tr",
        "muhasebe@dcmarine.com.tr"
    ];

    public IReadOnlyList<string> GetEffectiveBccEmails(string? overrideBccEmail = null)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void AddRange(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return;

            foreach (var part in raw.Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (seen.Add(part))
                    result.Add(part);
            }
        }

        if (!string.IsNullOrWhiteSpace(overrideBccEmail))
        {
            AddRange(overrideBccEmail);
            return result;
        }

        foreach (var addr in DefaultBccEmails)
        {
            if (!string.IsNullOrWhiteSpace(addr) && seen.Add(addr.Trim()))
                result.Add(addr.Trim());
        }

        AddRange(AccountingBccEmail);
        return result;
    }
}

public sealed class WhatsAppOptions
{
    public bool UseCloudApi { get; set; }
    public string ApiUrl { get; set; } = "https://graph.facebook.com/v21.0";
    public string PhoneNumberId { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
}
