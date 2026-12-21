using System.ComponentModel.DataAnnotations;
using live_quiz.Features.Soru;
using live_quiz.Features.Soru.Dtos;
using Moq;
using SoruEntity = live_quiz.Features.Soru.Soru;

namespace live_quiz.Tests.Features.Soru;

public class SoruServisTests
{
    private readonly Mock<ISoruRepository> _repo = new();
    private readonly SoruServis _servis;

    public SoruServisTests()
    {
        _servis = new SoruServis(_repo.Object);
    }

    [Fact]
    public async Task Ekle_GecerliSoru_SiraVeSecenekSiralariniAtar()
    {
        var quizId = Guid.NewGuid();
        SoruEntity? kaydedilen = null;
        _repo.Setup(x => x.QuizVarMiAsync(quizId)).ReturnsAsync(true);
        _repo.Setup(x => x.EnBuyukSiraAsync(quizId)).ReturnsAsync(3);
        _repo.Setup(x => x.EkleAsync(It.IsAny<SoruEntity>()))
            .Callback<SoruEntity>(x => kaydedilen = x)
            .Returns(Task.CompletedTask);

        var sonuc = await _servis.EkleAsync(quizId, GecerliDto());

        Assert.True(sonuc.Basarili);
        Assert.NotNull(kaydedilen);
        Assert.Equal(SoruTuru.CoktanSecmeli, kaydedilen!.SoruTuru);
        Assert.Equal(4, kaydedilen.Sira);
        Assert.Equal(new[] { 1, 2 }, kaydedilen.Secenekler.Select(x => x.Sira));
        Assert.Single(kaydedilen.Secenekler, x => x.DogruMu);
    }

    [Fact]
    public async Task Ekle_BesSecenekliSoru_Kaydedilir()
    {
        var quizId = Guid.NewGuid();
        SoruEntity? kaydedilen = null;
        _repo.Setup(x => x.QuizVarMiAsync(quizId)).ReturnsAsync(true);
        _repo.Setup(x => x.EnBuyukSiraAsync(quizId)).ReturnsAsync(0);
        _repo.Setup(x => x.EkleAsync(It.IsAny<SoruEntity>()))
            .Callback<SoruEntity>(x => kaydedilen = x)
            .Returns(Task.CompletedTask);
        var dto = GecerliDto();
        dto.Secenekler.AddRange(Enumerable.Range(2, 3)
            .Select(i => new SecenekEkleDto { Metin = $"Seçenek {i + 1}" }));

        var sonuc = await _servis.EkleAsync(quizId, dto);

        Assert.True(sonuc.Basarili);
        Assert.Equal(5, kaydedilen!.Secenekler.Count);
    }

    [Fact]
    public async Task Ekle_DogruSecenekSayisiBirDegilse_HataVerirVeKaydetmez()
    {
        var quizId = Guid.NewGuid();
        _repo.Setup(x => x.QuizVarMiAsync(quizId)).ReturnsAsync(true);
        var dto = GecerliDto();
        dto.Secenekler[1].DogruMu = true;

        var sonuc = await _servis.EkleAsync(quizId, dto);

        Assert.False(sonuc.Basarili);
        _repo.Verify(x => x.EkleAsync(It.IsAny<SoruEntity>()), Times.Never);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    public async Task Ekle_SecenekSayisiSinirDisinda_HataVerirVeKaydetmez(int secenekSayisi)
    {
        var quizId = Guid.NewGuid();
        _repo.Setup(x => x.QuizVarMiAsync(quizId)).ReturnsAsync(true);
        var dto = GecerliDto();
        dto.Secenekler = Enumerable.Range(0, secenekSayisi)
            .Select(i => new SecenekEkleDto { Metin = $"Seçenek {i}", DogruMu = i == 0 })
            .ToList();

        var sonuc = await _servis.EkleAsync(quizId, dto);

        Assert.False(sonuc.Basarili);
        _repo.Verify(x => x.EkleAsync(It.IsAny<SoruEntity>()), Times.Never);
    }

    [Theory]
    [InlineData(5, true)]
    [InlineData(6, false)]
    public void SoruEkleDto_SecenekSayisiBesIleSinirli(int secenekSayisi, bool gecerliOlmali)
    {
        var dto = GecerliDto();
        dto.Secenekler = Enumerable.Range(0, secenekSayisi)
            .Select(i => new SecenekEkleDto { Metin = $"Seçenek {i + 1}" })
            .ToList();
        var results = new List<ValidationResult>();

        var gecerli = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true);

        Assert.Equal(gecerliOlmali, gecerli);
    }

    [Fact]
    public async Task Ekle_OlmayanQuiz_HataVerirVeKaydetmez()
    {
        var quizId = Guid.NewGuid();
        _repo.Setup(x => x.QuizVarMiAsync(quizId)).ReturnsAsync(false);

        var sonuc = await _servis.EkleAsync(quizId, GecerliDto());

        Assert.False(sonuc.Basarili);
        Assert.True(sonuc.QuizBulunamadi);
        _repo.Verify(x => x.EkleAsync(It.IsAny<SoruEntity>()), Times.Never);
    }

    [Fact]
    public async Task Guncelle_GecerliSoru_MetinSurePuanVeSecenekleriGunceller()
    {
        var quizId = Guid.NewGuid();
        var soruId = Guid.NewGuid();
        var soru = new SoruEntity
        {
            Id = soruId,
            QuizId = quizId,
            Metin = "Eski soru",
            SureSaniye = 30,
            Puan = 100,
            Secenekler =
            [
                new Secenek { Metin = "Eski A", Sira = 1, DogruMu = true },
                new Secenek { Metin = "Eski B", Sira = 2 }
            ]
        };
        _repo.Setup(x => x.QuizVarMiAsync(quizId)).ReturnsAsync(true);
        _repo.Setup(x => x.IdVeQuizIdIleBulAsync(quizId, soruId)).ReturnsAsync(soru);
        _repo.Setup(x => x.GuncelleAsync(soru)).Returns(Task.CompletedTask);

        var dto = GecerliDto();
        dto.Metin = "Yeni soru";
        dto.SureSaniye = 45;
        dto.Puan = 250;

        var sonuc = await _servis.GuncelleAsync(quizId, soruId, dto);

        Assert.True(sonuc.Basarili);
        Assert.Equal("Yeni soru", soru.Metin);
        Assert.Equal(45, soru.SureSaniye);
        Assert.Equal(250, soru.Puan);
        Assert.Equal(new[] { "4", "5" }, soru.Secenekler.Select(x => x.Metin));
        _repo.Verify(x => x.GuncelleAsync(soru), Times.Once);
    }

    private static SoruEkleDto GecerliDto() => new()
    {
        Metin = "2 + 2 kaçtır?",
        SureSaniye = 30,
        Puan = 100,
        Secenekler =
        [
            new SecenekEkleDto { Metin = "4", DogruMu = true },
            new SecenekEkleDto { Metin = "5" }
        ]
    };
}
