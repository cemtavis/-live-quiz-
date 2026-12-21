using live_quiz.Features.Oturum;
using live_quiz.Features.Oturum.Dtos;
using live_quiz.Features.Quiz;
using live_quiz.Features.Soru;
using Moq;
using OturumEntity = live_quiz.Features.Oturum.Oturum;
using QuizEntity = live_quiz.Features.Quiz.Quiz;
using SoruEntity = live_quiz.Features.Soru.Soru;

namespace live_quiz.Tests.Features.Oturum;

public class OyunServisTests
{
    [Fact]
    public async Task BaslatAsync_LobiOturumuIlkSoruyuAktifEder()
    {
        var repo = new Mock<IOyunRepository>();
        var ilkSoru = new SoruEntity { Id = Guid.NewGuid(), Sira = 1, Metin = "İlk?", Puan = 100, SureSaniye = 30 };
        ilkSoru.Secenekler = [new Secenek { Sira = 1, Metin = "A", DogruMu = true }];
        var oturum = new OturumEntity
        {
            Durum = OturumDurumu.Lobi,
            IlerlemeTuru = IlerlemeTuru.Manuel,
            Quiz = new QuizEntity { Baslik = "Test", Sorular = [ilkSoru] }
        };
        OturumSorusu? eklenen = null;
        repo.Setup(x => x.DetayliGetirAsync(oturum.Id)).ReturnsAsync(oturum);
        repo.Setup(x => x.OturumSorusuEkleAsync(It.IsAny<OturumSorusu>()))
            .Callback<OturumSorusu>(x => eklenen = x)
            .Returns(Task.CompletedTask);
        repo.Setup(x => x.AktifSoruyuGetirAsync(oturum.Id)).ReturnsAsync(() =>
            eklenen == null ? null : new OturumSorusu { Id = eklenen.Id, OturumId = oturum.Id, Sira = 1, Puan = 100, SureSaniye = 30, BaslamaZamani = eklenen.BaslamaZamani, Soru = ilkSoru, Cevaplar = [] });

        var sonuc = await new OyunServis(repo.Object).BaslatAsync(oturum.Id);

        Assert.NotNull(sonuc);
        Assert.Equal(OturumDurumu.SoruAktif, oturum.Durum);
        Assert.Equal(1, oturum.AktifSoruSirasi);
        Assert.NotNull(eklenen);
        Assert.Equal(ilkSoru.Id, eklenen!.SoruId);
    }

    [Fact]
    public async Task CevaplaAsync_Statik_DogruTamPuanYanlisSifirAlir()
    {
        var repo = new Mock<IOyunRepository>();
        var katilimci = new OturumKatilimcisi { Id = Guid.NewGuid(), TakmaAd = "Ada" };
        var dogru = new Secenek { Id = Guid.NewGuid(), Sira = 1, DogruMu = true };
        var yanlis = new Secenek { Id = Guid.NewGuid(), Sira = 2, DogruMu = false };
        var soru = new SoruEntity { Id = Guid.NewGuid(), Metin = "Soru?", Puan = 100, SureSaniye = 30, Secenekler = [dogru, yanlis] };
        var aktif = new OturumSorusu { Id = Guid.NewGuid(), Soru = soru, Puan = 100, SureSaniye = 30, Sira = 1, BaslamaZamani = DateTime.UtcNow };
        var oturum = new OturumEntity { Durum = OturumDurumu.SoruAktif, PuanlamaTuru = PuanlamaTuru.Statik, Katilimcilar = [katilimci], Quiz = new QuizEntity { Baslik = "Test" } };

        repo.Setup(x => x.DetayliGetirAsync(oturum.Id)).ReturnsAsync(oturum);
        repo.Setup(x => x.AktifSoruyuGetirAsync(oturum.Id)).ReturnsAsync(aktif);
        repo.Setup(x => x.CevapVerdiMiAsync(It.IsAny<Guid>(), It.IsAny<Guid>())).ReturnsAsync(false);

        var servis = new OyunServis(repo.Object);
        var dogruSonuc = await servis.CevaplaAsync(oturum.Id, new CevapGonderDto { OturumKatilimcisiId = katilimci.Id, SecenekId = dogru.Id });
        Assert.True(dogruSonuc.Basarili);
        Assert.True(dogruSonuc.DogruMu);
        Assert.Equal(100, dogruSonuc.KazanilanPuan);
        

        var digerKatilimci = new OturumKatilimcisi { Id = Guid.NewGuid(), TakmaAd = "Bora" };
        oturum.Katilimcilar.Add(digerKatilimci);
        repo.Setup(x => x.CevapVerdiMiAsync(aktif.Id, digerKatilimci.Id)).ReturnsAsync(false);
        var yanlisSonuc = await servis.CevaplaAsync(oturum.Id, new CevapGonderDto { OturumKatilimcisiId = digerKatilimci.Id, SecenekId = yanlis.Id });
        Assert.True(yanlisSonuc.Basarili);
        Assert.False(yanlisSonuc.DogruMu);
        Assert.Equal(0, yanlisSonuc.KazanilanPuan);
    }

    [Fact]
    public async Task CevaplaAsync_HizaBagli_HizliCevapDahaCokPuanAlir()
    {
        var repo = new Mock<IOyunRepository>();
        var hizli = new OturumKatilimcisi { Id = Guid.NewGuid(), TakmaAd = "Hızlı" };
        var yavas = new OturumKatilimcisi { Id = Guid.NewGuid(), TakmaAd = "Yavaş" };
        var dogru = new Secenek { Id = Guid.NewGuid(), Sira = 1, DogruMu = true };
        var soru = new SoruEntity { Id = Guid.NewGuid(), Puan = 100, SureSaniye = 30, Secenekler = [dogru] };
        var aktif = new OturumSorusu { Id = Guid.NewGuid(), Soru = soru, Puan = 100, SureSaniye = 30, BaslamaZamani = DateTime.UtcNow };
        var oturum = new OturumEntity { Durum = OturumDurumu.SoruAktif, PuanlamaTuru = PuanlamaTuru.HizaBagli, Katilimcilar = [hizli, yavas], Quiz = new QuizEntity { Baslik = "Test" } };
        repo.Setup(x => x.DetayliGetirAsync(oturum.Id)).ReturnsAsync(oturum);
        repo.Setup(x => x.AktifSoruyuGetirAsync(oturum.Id)).ReturnsAsync(aktif);
        repo.Setup(x => x.CevapVerdiMiAsync(It.IsAny<Guid>(), It.IsAny<Guid>())).ReturnsAsync(false);

        var hizliSonuc = await new OyunServis(repo.Object).CevaplaAsync(oturum.Id, new CevapGonderDto { OturumKatilimcisiId = hizli.Id, SecenekId = dogru.Id });

        aktif.BaslamaZamani = DateTime.UtcNow.AddSeconds(-20);
        var yavasSonuc = await new OyunServis(repo.Object).CevaplaAsync(oturum.Id, new CevapGonderDto { OturumKatilimcisiId = yavas.Id, SecenekId = dogru.Id });

        Assert.True(hizliSonuc.KazanilanPuan > yavasSonuc.KazanilanPuan);
    }

    [Fact]
    public async Task CevaplaAsync_AyniKatilimciIkinciCevabi_Reddeder()
    {
        var repo = new Mock<IOyunRepository>();
        var katilimci = new OturumKatilimcisi { Id = Guid.NewGuid(), TakmaAd = "Ada" };
        var oturum = new OturumEntity { Durum = OturumDurumu.SoruAktif, Katilimcilar = [katilimci], Quiz = new QuizEntity { Baslik = "Test" } };
        var aktif = new OturumSorusu { Id = Guid.NewGuid(), BaslamaZamani = DateTime.UtcNow, Soru = new SoruEntity { Secenekler = [] } };
        repo.Setup(x => x.DetayliGetirAsync(oturum.Id)).ReturnsAsync(oturum);
        repo.Setup(x => x.AktifSoruyuGetirAsync(oturum.Id)).ReturnsAsync(aktif);
        repo.Setup(x => x.CevapVerdiMiAsync(aktif.Id, katilimci.Id)).ReturnsAsync(true);

        var sonuc = await new OyunServis(repo.Object).CevaplaAsync(oturum.Id, new CevapGonderDto { OturumKatilimcisiId = katilimci.Id });

        Assert.False(sonuc.Basarili);
        Assert.Equal("Bu soruya zaten cevap verdiniz.", sonuc.Mesaj);
        repo.Verify(x => x.CevapEkleAsync(It.IsAny<OturumCevabi>()), Times.Never);
    }

    [Fact]
    public async Task SonuclariGetirAsync_KatilimciBasinOrtalamCevapSuresiniGosterir()
    {
        var repo = new Mock<IOyunRepository>();
        var katilimci = new OturumKatilimcisi
        {
            Id = Guid.NewGuid(),
            TakmaAd = "Ada",
            ToplamPuan = 180
        };
        var oturum = new OturumEntity
        {
            Quiz = new QuizEntity { Baslik = "Test" },
            Katilimcilar = [katilimci]
        };
        var soru = new SoruEntity { Id = Guid.NewGuid(), Metin = "Soru?" };
        var oturumSorulari = new List<OturumSorusu>
        {
            new()
            {
                Sira = 1,
                Soru = soru,
                Cevaplar =
                [
                    new OturumCevabi
                    {
                        OturumKatilimcisiId = katilimci.Id,
                        CevapSuresiMs = 1000,
                        DogruMu = true
                    },
                    new OturumCevabi
                    {
                        OturumKatilimcisiId = katilimci.Id,
                        CevapSuresiMs = 3000,
                        DogruMu = true
                    }
                ]
            }
        };
        repo.Setup(x => x.DetayliGetirAsync(oturum.Id)).ReturnsAsync(oturum);
        repo.Setup(x => x.OturumSorulariniCevaplarlaGetirAsync(oturum.Id)).ReturnsAsync(oturumSorulari);

        var sonuc = await new OyunServis(repo.Object).SonuclariGetirAsync(oturum.Id);

        Assert.NotNull(sonuc);
        var sira = Assert.Single(sonuc.Siralama);
        Assert.Equal(2, sira.DogruSayisi);
        Assert.Equal(2.0, sira.OrtalamaCevapSuresiSaniye);
    }

    [Fact]
    public async Task SonuclariGetirAsync_IlkKacSiralamaKaydiniGetirir()
    {
        var repo = new Mock<IOyunRepository>();
        var oturum = new OturumEntity
        {
            Quiz = new QuizEntity { Baslik = "Test" },
            Katilimcilar =
            [
                new OturumKatilimcisi { TakmaAd = "Üçüncü", ToplamPuan = 50 },
                new OturumKatilimcisi { TakmaAd = "Birinci", ToplamPuan = 300 },
                new OturumKatilimcisi { TakmaAd = "İkinci", ToplamPuan = 200 },
                new OturumKatilimcisi { TakmaAd = "Dördüncü", ToplamPuan = 25 }
            ]
        };
        repo.Setup(x => x.DetayliGetirAsync(oturum.Id)).ReturnsAsync(oturum);
        repo.Setup(x => x.OturumSorulariniCevaplarlaGetirAsync(oturum.Id)).ReturnsAsync([]);

        var servis = new OyunServis(repo.Object);
        var sonuc = await servis.SonuclariGetirAsync(oturum.Id);

        Assert.NotNull(sonuc);
        Assert.Collection(sonuc.Siralama,
            item =>
            {
                Assert.Equal("Birinci", item.TakmaAd);
                Assert.Equal(1, item.Sira);
            },
            item =>
            {
                Assert.Equal("İkinci", item.TakmaAd);
                Assert.Equal(2, item.Sira);
            },
            item =>
            {
                Assert.Equal("Üçüncü", item.TakmaAd);
                Assert.Equal(3, item.Sira);
            });

        var ozellestirilmisSonuc = await servis.SonuclariGetirAsync(oturum.Id, 2);
        Assert.NotNull(ozellestirilmisSonuc);
        Assert.Equal(2, ozellestirilmisSonuc.Siralama.Count);
    }

    [Fact]
    public async Task SonrakiSoruAsync_SonSorudanSonra_TamamlandiYapar()
    {
        var repo = new Mock<IOyunRepository>();
        var oturum = new OturumEntity
        {
            Durum = OturumDurumu.SoruAktif,
            AktifSoruSirasi = 1,
            Quiz = new QuizEntity { Baslik = "Test", Sorular = [new SoruEntity { Sira = 1 }] },
            Katilimcilar = []
        };
        var aktif = new OturumSorusu { Id = Guid.NewGuid(), Sira = 1, Soru = oturum.Quiz.Sorular[0], BaslamaZamani = DateTime.UtcNow };
        repo.Setup(x => x.DetayliGetirAsync(oturum.Id)).ReturnsAsync(oturum);
        repo.Setup(x => x.AktifSoruyuGetirAsync(oturum.Id)).ReturnsAsync(aktif);

        var sonuc = await new OyunServis(repo.Object).SonrakiSoruAsync(oturum.Id);

        Assert.NotNull(sonuc);
        Assert.Equal(OturumDurumu.Tamamlandi, oturum.Durum);
        Assert.NotNull(oturum.BitisTarihi);
        Assert.Null(oturum.AktifSoruSirasi);
    }
}
