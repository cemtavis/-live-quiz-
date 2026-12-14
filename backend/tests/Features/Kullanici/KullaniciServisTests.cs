using live_quiz.Features.Kullanici;
using live_quiz.Features.Kullanici.Dtos;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace live_quiz.Tests.Features.Kullanici;

/// <summary>
/// ORNEK BIRIM TEST: Yeni bir servis yazdiginizda ayni deseni kullanin.
///  - Repository gercek veritabani yerine Moq ile taklit edilir (DB gerekmez).
///  - Her test tek bir davranisi dogrular.
///  - Isimlendirme: Metot_Durum_BeklenenSonuc
/// </summary>
public class KullaniciServisTests
{
    private readonly Mock<IKullaniciRepository> _repo = new();
    private readonly PasswordHasher<KullaniciGirisi> _hasher = new();
    private readonly KullaniciServis _servis;

    public KullaniciServisTests()
    {
        _servis = new KullaniciServis(_repo.Object, _hasher);
    }

    private static KayitDto GecerliDto() => new()
    {
        Ad = "Ayse",
        Soyad = "Yilmaz",
        Email = "  Ayse@Okul.com ",
        Sifre = "gizli123"
    };

    [Fact]
    public async Task Kaydet_YeniEmail_SifreyiHashleyipKaydeder()
    {
        // Arrange
        KullaniciGirisi? kaydedilen = null;
        _repo.Setup(r => r.EmailVarMiAsync(It.IsAny<string>())).ReturnsAsync(false);
        _repo.Setup(r => r.EkleAsync(It.IsAny<KullaniciGirisi>()))
             .Callback<KullaniciGirisi>(k => kaydedilen = k)
             .Returns(Task.CompletedTask);

        // Act
        var sonuc = await _servis.KaydetAsync(GecerliDto());

        // Assert
        Assert.True(sonuc.Basarili);
        Assert.NotNull(sonuc.KullaniciId);
        Assert.NotNull(kaydedilen);
        Assert.Equal("ayse@okul.com", kaydedilen!.Email);          // kucuk harf + trim
        Assert.NotEqual("gizli123", kaydedilen.SifreHash);          // duz sifre saklanmaz
        Assert.Equal(PasswordVerificationResult.Success,
            _hasher.VerifyHashedPassword(kaydedilen, kaydedilen.SifreHash, "gizli123"));
        _repo.Verify(r => r.EkleAsync(It.IsAny<KullaniciGirisi>()), Times.Once);
    }

    [Fact]
    public async Task Kaydet_KayitliEmail_HataDonerVeKaydetmez()
    {
        // Arrange
        _repo.Setup(r => r.EmailVarMiAsync("ayse@okul.com")).ReturnsAsync(true);

        // Act
        var sonuc = await _servis.KaydetAsync(GecerliDto());

        // Assert
        Assert.False(sonuc.Basarili);
        Assert.Null(sonuc.KullaniciId);
        _repo.Verify(r => r.EkleAsync(It.IsAny<KullaniciGirisi>()), Times.Never);
    }

    [Fact]
    public async Task GirisYap_BulunamayanEmail_BasarisizSonucDoner()
    {
        _repo.Setup(r => r.EmailIleGetirAsync("ayse@okul.com"))
             .ReturnsAsync((KullaniciGirisi?)null);

        var sonuc = await _servis.GirisYapAsync(new GirisDto
        {
            Email = "  Ayse@Okul.com ",
            Sifre = "gizli123"
        });

        Assert.False(sonuc.Basarili);
        Assert.Null(sonuc.KullaniciId);
        _repo.Verify(r => r.EmailIleGetirAsync("ayse@okul.com"), Times.Once);
    }

    [Fact]
    public async Task GirisYap_YanlisSifre_BasarisizSonucDoner()
    {
        var kullanici = new KullaniciGirisi
        {
            Ad = "Ayse",
            Soyad = "Yilmaz",
            Email = "ayse@okul.com"
        };
        kullanici.SifreHash = _hasher.HashPassword(kullanici, "gizli123");
        _repo.Setup(r => r.EmailIleGetirAsync("ayse@okul.com")).ReturnsAsync(kullanici);

        var sonuc = await _servis.GirisYapAsync(new GirisDto
        {
            Email = "ayse@okul.com",
            Sifre = "yanlis"
        });

        Assert.False(sonuc.Basarili);
        Assert.Null(sonuc.KullaniciId);
    }

    [Fact]
    public async Task GirisYap_DogruSifre_BasariliSonucDoner()
    {
        var kullanici = new KullaniciGirisi
        {
            Ad = "Ayse",
            Soyad = "Yilmaz",
            Email = "ayse@okul.com"
        };
        kullanici.SifreHash = _hasher.HashPassword(kullanici, "gizli123");
        _repo.Setup(r => r.EmailIleGetirAsync("ayse@okul.com")).ReturnsAsync(kullanici);

        var sonuc = await _servis.GirisYapAsync(new GirisDto
        {
            Email = "ayse@okul.com",
            Sifre = "gizli123"
        });

        Assert.True(sonuc.Basarili);
        Assert.Equal(kullanici.Id, sonuc.KullaniciId);
        Assert.Equal("Ayse Yilmaz", sonuc.AdSoyad);
    }
}
