namespace TeknikServisSistemi.Application.Services;

public sealed class TekneKurallari
{
    public const int MaxAdUzunlugu = 150;

    public ServiceResult<string> AdNormalizeEtVeDogrula(string? ad)
    {
        if (string.IsNullOrWhiteSpace(ad))
        {
            return ServiceResult<string>.ValidationError(new Dictionary<string, string[]>
            {
                ["ad"] = ["Tekne adı zorunludur."]
            });
        }

        var normalized = ad.Trim();
        if (normalized.Length > MaxAdUzunlugu)
        {
            return ServiceResult<string>.ValidationError(new Dictionary<string, string[]>
            {
                ["ad"] = [$"Tekne adı en fazla {MaxAdUzunlugu} karakter olabilir."]
            });
        }

        return ServiceResult<string>.Success(normalized);
    }

    public ServiceResult<bool> SilinebilirMi(bool bagliServisTalebiVarMi)
    {
        if (bagliServisTalebiVarMi)
        {
            return ServiceResult<bool>.Conflict(
                "tekneId",
                "Bu tekneye bağlı servis talepleri bulunduğu için silinemez.");
        }

        return ServiceResult<bool>.Success(true);
    }
}
