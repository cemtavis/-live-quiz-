using live_quiz.Features.Oturum;
using live_quiz.Features.Oturum.Dtos;
using Moq;
using OturumEntity = live_quiz.Features.Oturum.Oturum;
using QuizEntity = live_quiz.Features.Quiz.Quiz;

namespace live_quiz.Tests.Features.Oturum;

public class OturumServisTests
{
    private readonly Mock<IOturumRepository> _repo = new();
    private readonly OturumServis _servis;

    public OturumServisTests()
    {
        _servis = new OturumServis(_repo.Object);
    }

    [Fact]
    public async Task Olustur_SorusuOlanQuiz_LobiKoduVeSecimleriKaydeder()
    {
        var hostId = Guid.NewGuid();
        var quiz = new QuizEntity { Baslik = "Bilim", Sorular = [new() { Sira = 1 }] };
        OturumEntity? kaydedilen = null;
        _repo.Setup(x => x.QuiziHostIleGetirAsync(quiz.Id, hostId)).ReturnsAsync(quiz);
        _repo.Setup(x => x.KatilimKoduVarMiAsync(It.IsAny<string>())).ReturnsAsync(false);
        _repo.Setup(x => x.EkleAsync(It.IsAny<OturumEntity>()))
            .Callback<OturumEntity>(x => kaydedilen = x)
            .Returns(Task.CompletedTask);

        var sonuc = await _servis.OlusturAsync(new OturumOlusturDto
        {
            QuizId = quiz.Id,
            HostKullaniciId = hostId,
            PuanlamaTuru = live_quiz.Features.Quiz.PuanlamaTuru.HizaBagli,
            IlerlemeTuru = IlerlemeTuru.Zamanli
        });

        Assert.True(sonuc.Basarili);
        Assert.NotNull(kaydedilen);
        Assert.Matches("^[A-Z0-9]{6}$", kaydedilen!.KatilimKodu);
        Assert.Equal(OturumDurumu.Lobi, kaydedilen.Durum);
        Assert.Null(kaydedilen.AktifSoruSirasi);
        Assert.Equal(hostId, kaydedilen.HostKullaniciId);
        Assert.Equal(live_quiz.Features.Quiz.PuanlamaTuru.HizaBagli, kaydedilen.PuanlamaTuru);
        Assert.Equal(IlerlemeTuru.Zamanli, kaydedilen.IlerlemeTuru);
    }

    [Fact]
    public async Task Olustur_SorusuOlmayanQuiz_HataVerirVeKaydetmez()
    {
        var quiz = new QuizEntity { Baslik = "Boş quiz" };
        _repo.Setup(x => x.QuiziHostIleGetirAsync(quiz.Id, It.IsAny<Guid>())).ReturnsAsync(quiz);

        var sonuc = await _servis.OlusturAsync(new OturumOlusturDto
        {
            QuizId = quiz.Id,
            HostKullaniciId = Guid.NewGuid()
        });

        Assert.False(sonuc.Basarili);
        Assert.False(sonuc.QuizBulunamadi);
        _repo.Verify(x => x.EkleAsync(It.IsAny<OturumEntity>()), Times.Never);
    }

    [Fact]
    public async Task Olustur_OlmayanVeyaBaskaHostaAitQuiz_BulunamadiDondurur()
    {
        _repo.Setup(x => x.QuiziHostIleGetirAsync(It.IsAny<Guid>(), It.IsAny<Guid>()))
            .ReturnsAsync((QuizEntity?)null);

        var sonuc = await _servis.OlusturAsync(new OturumOlusturDto
        {
            QuizId = Guid.NewGuid(),
            HostKullaniciId = Guid.NewGuid()
        });

        Assert.True(sonuc.QuizBulunamadi);
        _repo.Verify(x => x.EkleAsync(It.IsAny<OturumEntity>()), Times.Never);
    }

    [Fact]
    public async Task Katil_GecerliKodVeMisafir_TakmaAdiTemizleyipMisafirKaydeder()
    {
        var oturum = new OturumEntity { Durum = OturumDurumu.Lobi, KatilimKodu = "A7K9P2" };
        OturumKatilimcisi? kaydedilen = null;
        _repo.Setup(x => x.KodIleGetirAsync("A7K9P2")).ReturnsAsync(oturum);
        _repo.Setup(x => x.TakmaAdVarMiAsync(oturum.Id, "Ada")).ReturnsAsync(false);
        _repo.Setup(x => x.KatilimciEkleAsync(It.IsAny<OturumKatilimcisi>()))
            .Callback<OturumKatilimcisi>(x => kaydedilen = x)
            .Returns(Task.CompletedTask);

        var sonuc = await _servis.KatilAsync(new OturumaKatilDto
        {
            KatilimKodu = " a7k9p2 ",
            TakmaAd = "  Ada  "
        });

        Assert.True(sonuc.Basarili);
        Assert.NotNull(kaydedilen);
        Assert.Null(kaydedilen!.KullaniciId);
        Assert.True(kaydedilen.GeciciMi);
        Assert.Equal("Ada", kaydedilen.TakmaAd);
        Assert.Equal(0, kaydedilen.ToplamPuan);
    }

    [Fact]
    public async Task Katil_AyniTakmaAdBuyukKucukHarftenBagimsiz_Reddedilir()
    {
        var oturum = new OturumEntity { Durum = OturumDurumu.Lobi, KatilimKodu = "A7K9P2" };
        _repo.Setup(x => x.KodIleGetirAsync("A7K9P2")).ReturnsAsync(oturum);
        _repo.Setup(x => x.TakmaAdVarMiAsync(oturum.Id, "ada")).ReturnsAsync(true);

        var sonuc = await _servis.KatilAsync(new OturumaKatilDto
        {
            KatilimKodu = "A7K9P2",
            TakmaAd = "ada"
        });

        Assert.False(sonuc.Basarili);
        Assert.True(sonuc.TakmaAdKullaniliyor);
        _repo.Verify(x => x.KatilimciEkleAsync(It.IsAny<OturumKatilimcisi>()), Times.Never);
    }

    [Fact]
    public async Task Katil_YanlisKod_BulunamadiDondurur()
    {
        _repo.Setup(x => x.KodIleGetirAsync("YANLIS1")).ReturnsAsync((OturumEntity?)null);

        var sonuc = await _servis.KatilAsync(new OturumaKatilDto
        {
            KatilimKodu = " yanlis1 ",
            TakmaAd = "Ada"
        });

        Assert.True(sonuc.OturumBulunamadi);
        _repo.Verify(x => x.KatilimciEkleAsync(It.IsAny<OturumKatilimcisi>()), Times.Never);
    }

    [Fact]
    public async Task Katil_BesKatilimciVarken_AltinciKatilimciyiReddeder()
    {
        var oturum = new OturumEntity
        {
            Durum = OturumDurumu.Lobi,
            KatilimKodu = "A7K9P2",
            Katilimcilar = Enumerable.Range(1,5)
            .Select(i => new OturumKatilimcisi{TakmaAd = $"Oyuncu{i}"})
            .ToList()
        };

        _repo.Setup(x => x.KodIleGetirAsync("A7K9P2")).ReturnsAsync(oturum);

        var sonuc = await _servis.KatilAsync(new OturumaKatilDto
        {
            KatilimKodu = "A7K9P2",
            TakmaAd = "Altinci"
        });

        Assert.False(sonuc.Basarili);
    Assert.Equal("Bu oturuma en fazla 5 kişi katılabilir.", sonuc.Mesaj);
    _repo.Verify(
        x => x.KatilimciEkleAsync(It.IsAny<OturumKatilimcisi>()),
        Times.Never);
    }
}