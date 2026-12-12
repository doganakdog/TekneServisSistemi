using TeknikServisSistemi.Application.Services;

namespace TeknikServisSistemi.Tests;

public sealed class TekneKurallariTests
{
    private readonly TekneKurallari _sut = new();

    [Theory]
    [InlineData("Mavi Rota", "Mavi Rota")]
    [InlineData("  Ege Yildizi  ", "Ege Yildizi")]
    public void AdNormalizeEtVeDogrula_GecerliAd_KirpilmisDegeriDondurur(string girdi, string beklenen)
    {
        var sonuc = _sut.AdNormalizeEtVeDogrula(girdi);

        Assert.True(sonuc.IsSuccess);
        Assert.Equal(beklenen, sonuc.Value);
        Assert.Equal(ServiceErrorKind.None, sonuc.ErrorKind);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AdNormalizeEtVeDogrula_BosVeyaGecersizAd_ValidationHatasiDondurur(string? girdi)
    {
        var sonuc = _sut.AdNormalizeEtVeDogrula(girdi);

        Assert.False(sonuc.IsSuccess);
        Assert.Equal(ServiceErrorKind.Validation, sonuc.ErrorKind);
        Assert.NotNull(sonuc.Errors);
        Assert.True(sonuc.Errors.ContainsKey("ad"));
    }

    [Fact]
    public void AdNormalizeEtVeDogrula_TamSinirUzunlugunda_BasariliDoner()
    {
        var tamSinirAd = new string('A', TekneKurallari.MaxAdUzunlugu);

        var sonuc = _sut.AdNormalizeEtVeDogrula(tamSinirAd);

        Assert.True(sonuc.IsSuccess);
        Assert.Equal(tamSinirAd, sonuc.Value);
    }

    [Fact]
    public void AdNormalizeEtVeDogrula_SiniriAsanAd_ValidationHatasiDondurur()
    {
        var uzunAd = new string('B', TekneKurallari.MaxAdUzunlugu + 1);

        var sonuc = _sut.AdNormalizeEtVeDogrula(uzunAd);

        Assert.False(sonuc.IsSuccess);
        Assert.Equal(ServiceErrorKind.Validation, sonuc.ErrorKind);
        Assert.NotNull(sonuc.Errors);
        Assert.True(sonuc.Errors.ContainsKey("ad"));
    }

    [Fact]
    public void SilinebilirMi_BagliServisTalebiYoksa_BasariliDoner()
    {
        var sonuc = _sut.SilinebilirMi(bagliServisTalebiVarMi: false);

        Assert.True(sonuc.IsSuccess);
        Assert.True(sonuc.Value);
        Assert.Equal(ServiceErrorKind.None, sonuc.ErrorKind);
    }

    [Fact]
    public void SilinebilirMi_BagliServisTalebiVarsa_ConflictDondurur()
    {
        var sonuc = _sut.SilinebilirMi(bagliServisTalebiVarMi: true);

        Assert.False(sonuc.IsSuccess);
        Assert.Equal(ServiceErrorKind.Conflict, sonuc.ErrorKind);
        Assert.NotNull(sonuc.Errors);
        Assert.True(sonuc.Errors.ContainsKey("tekneId"));
    }
}
