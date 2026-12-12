using TeknikServisSistemi.Application.Services;

namespace TeknikServisSistemi.Tests;

public sealed class BakimHesaplayiciTests
{
    private readonly BakimHesaplayici _sut = new();

    [Fact]
    public void HesaplaToplamTutar_PozitifKalemlerde_ToplamiDondurur()
    {
        var toplam = _sut.HesaplaToplamTutar([4500m, 2500m, 1250.50m]);

        Assert.Equal(8250.50m, toplam);
    }

    [Fact]
    public void HesaplaToplamTutar_NegatifKalemde_ArgumentOutOfRangeFirlatir()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _sut.HesaplaToplamTutar([4500m, -10m]));
    }

    [Theory]
    [InlineData("Yeni", "Yeni")]
    [InlineData(" Islemde ", "Islemde")]
    [InlineData("Tamamlandi", "Tamamlandi")]
    [InlineData("Iptal", "Iptal")]
    public void GecerliDurumNormalizeEt_GecerliDegerde_BasariliDoner(string girdi, string beklenen)
    {
        var sonuc = _sut.GecerliDurumNormalizeEt(girdi);

        Assert.True(sonuc.IsSuccess);
        Assert.Equal(beklenen, sonuc.Value);
    }

    [Fact]
    public void GecerliDurumNormalizeEt_GecersizDegerde_ValidationHatasiDoner()
    {
        var sonuc = _sut.GecerliDurumNormalizeEt("Beklemede");

        Assert.False(sonuc.IsSuccess);
        Assert.Equal(ServiceErrorKind.Validation, sonuc.ErrorKind);
    }

    [Fact]
    public void DurumGecisiKontrolEt_IptaldenCikista_ConflictDoner()
    {
        var sonuc = _sut.DurumGecisiKontrolEt("Iptal", "Islemde");

        Assert.False(sonuc.IsSuccess);
        Assert.Equal(ServiceErrorKind.Conflict, sonuc.ErrorKind);
    }
}
