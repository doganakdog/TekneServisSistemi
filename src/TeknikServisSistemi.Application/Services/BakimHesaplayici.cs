namespace TeknikServisSistemi.Application.Services;

public sealed class BakimHesaplayici
{
    private static readonly HashSet<string> AllowedStatuses =
    [
        "Yeni",
        "Islemde",
        "Tamamlandi",
        "Iptal"
    ];

    public decimal HesaplaToplamTutar(IEnumerable<decimal> tutarlar)
    {
        ArgumentNullException.ThrowIfNull(tutarlar);

        decimal toplam = 0m;
        foreach (var tutar in tutarlar)
        {
            if (tutar < 0m)
                throw new ArgumentOutOfRangeException(nameof(tutarlar), "Bakım kalemi tutarı negatif olamaz.");

            toplam += tutar;
        }

        return toplam;
    }

    public ServiceResult<string> GecerliDurumNormalizeEt(string? durum)
    {
        if (string.IsNullOrWhiteSpace(durum))
            return ServiceResult<string>.ValidationError(new Dictionary<string, string[]>
            {
                ["durum"] = ["Durum alanı zorunludur."]
            });

        var normalized = durum.Trim();
        if (!AllowedStatuses.Contains(normalized))
            return ServiceResult<string>.ValidationError(new Dictionary<string, string[]>
            {
                ["durum"] = ["Geçerli durumlar: Yeni, Islemde, Tamamlandi, Iptal."]
            });

        return ServiceResult<string>.Success(normalized);
    }

    public ServiceResult<bool> DurumGecisiKontrolEt(string mevcutDurum, string yeniDurum)
    {
        var hedef = GecerliDurumNormalizeEt(yeniDurum);
        if (!hedef.IsSuccess)
            return ServiceResult<bool>.ValidationError(hedef.Errors!);

        if (string.Equals(mevcutDurum, "Iptal", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(hedef.Value, "Iptal", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceResult<bool>.Conflict("durum", "ptal edilmiş servis talebi yeniden açılamaz.");
        }

        return ServiceResult<bool>.Success(true);
    }
}
