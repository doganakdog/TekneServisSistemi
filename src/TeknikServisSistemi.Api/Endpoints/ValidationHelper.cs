namespace TeknikServisSistemi.Api.Endpoints;

public static class ValidationHelper
{
    private static readonly HashSet<string> AllowedStatuses =
    [
        "Yeni",
        "Islemde",
        "Tamamlandi",
        "Iptal"
    ];

    public static IResult? ValidateTekneAd(string? ad)
    {
        if (string.IsNullOrWhiteSpace(ad))
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(ad)] = ["Tekne adı zorunludur."]
            });

        if (ad.Trim().Length > 150)
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(ad)] = ["Tekne adı en fazla 150 karakter olabilir."]
            });

        return null;
    }

    public static IResult? ValidateServisTalebi(Guid tekneId, string? baslik)
    {
        var errors = new Dictionary<string, List<string>>();

        if (tekneId == Guid.Empty)
            errors["tekneId"] = ["Geçerli bir TekneId girilmelidir."];

        if (string.IsNullOrWhiteSpace(baslik))
            errors["baslik"] = ["Başlık zorunludur."];
        else if (baslik.Trim().Length > 200)
            errors["baslik"] = ["Başlık en fazla 200 karakter olabilir."];

        return errors.Count == 0
            ? null
            : Results.ValidationProblem(errors.ToDictionary(k => k.Key, v => v.Value.ToArray()));
    }

    public static IResult? ValidateBakimKalemi(string? aciklama, decimal tutar)
    {
        var errors = new Dictionary<string, List<string>>();

        if (string.IsNullOrWhiteSpace(aciklama))
            errors["aciklama"] = ["Açıklama zorunludur."];
        else if (aciklama.Trim().Length > 250)
            errors["aciklama"] = ["Açıklama en fazla 250 karakter olabilir."];

        if (tutar < 0)
            errors["tutar"] = ["Tutar negatif olamaz."];

        return errors.Count == 0
            ? null
            : Results.ValidationProblem(errors.ToDictionary(k => k.Key, v => v.Value.ToArray()));
    }

    public static IResult? ValidateDurum(string? durum)
    {
        if (string.IsNullOrWhiteSpace(durum) || !AllowedStatuses.Contains(durum.Trim()))
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["durum"] = ["Geçerli durumlar: Yeni, Islemde, Tamamlandi, Iptal."]
            });

        return null;
    }
}
