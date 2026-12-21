using live_quiz.Features.Quiz;
using live_quiz.Features.Quiz.Dtos;
using Moq;
using QuizEntity = live_quiz.Features.Quiz.Quiz;

namespace live_quiz.Tests.Features.Quiz;

public class QuizServisTests
{
    private readonly Mock<IQuizRepository> _repo = new();
    private readonly QuizServis _servis;

    public QuizServisTests()
    {
        _servis = new QuizServis(_repo.Object);
    }

    [Fact]
    public async Task Ekle_GecerliQuiz_KullaniciyiKaydeder()
    {
        var kullaniciId = Guid.NewGuid();
        QuizEntity? kaydedilen = null;
        _repo.Setup(x => x.KullaniciVarMiAsync(kullaniciId)).ReturnsAsync(true);
        _repo.Setup(x => x.EkleAsync(It.IsAny<QuizEntity>()))
            .Callback<QuizEntity>(x => kaydedilen = x)
            .Returns(Task.CompletedTask);

        var sonuc = await _servis.EkleAsync(new QuizEkleDto
        {
            KullaniciId = kullaniciId,
            Baslik = "  Tarih Quiz'i  ",
            Aciklama = "  Kısa açıklama  ",
            VarsayilanPuanlamaTuru = PuanlamaTuru.HizaBagli,
            VarsayilanSureSaniye = 45
        });

        Assert.True(sonuc.Basarili);
        Assert.NotNull(kaydedilen);
        Assert.Equal(kullaniciId, kaydedilen!.KullaniciId);
        Assert.Equal("Tarih Quiz'i", kaydedilen.Baslik);
        Assert.Equal("Kısa açıklama", kaydedilen.Aciklama);
        Assert.Equal(PuanlamaTuru.HizaBagli, kaydedilen.VarsayilanPuanlamaTuru);
        _repo.Verify(x => x.EkleAsync(It.IsAny<QuizEntity>()), Times.Once);
    }

    [Fact]
    public async Task Ekle_OlmayanKullanici_HataVerirVeKaydetmez()
    {
        var kullaniciId = Guid.NewGuid();
        _repo.Setup(x => x.KullaniciVarMiAsync(kullaniciId)).ReturnsAsync(false);

        var sonuc = await _servis.EkleAsync(new QuizEkleDto
        {
            KullaniciId = kullaniciId,
            Baslik = "Quiz"
        });

        Assert.False(sonuc.Basarili);
        _repo.Verify(x => x.EkleAsync(It.IsAny<QuizEntity>()), Times.Never);
    }

    [Fact]
    public async Task Listele_SadeceIstenenKullaniciIcinRepositoryyiCagirir()
    {
        var kullaniciId = Guid.NewGuid();
        _repo.Setup(x => x.KullaniciyaGoreListeleAsync(kullaniciId))
            .ReturnsAsync([new QuizEntity { KullaniciId = kullaniciId, Baslik = "Benim quizim" }]);

        var liste = await _servis.ListeleAsync(kullaniciId);

        Assert.Single(liste);
        Assert.Equal("Benim quizim", liste[0].Baslik);
        _repo.Verify(x => x.KullaniciyaGoreListeleAsync(kullaniciId), Times.Once);
    }

    [Fact]
    public async Task Sil_KullaniciyaAitQuizIcinRepositoryyiCagirir()
    {
        var quizId = Guid.NewGuid();
        var kullaniciId = Guid.NewGuid();
        _repo.Setup(x => x.SilAsync(quizId, kullaniciId)).ReturnsAsync(true);

        var basarili = await _servis.SilAsync(quizId, kullaniciId);

        Assert.True(basarili);
        _repo.Verify(x => x.SilAsync(quizId, kullaniciId), Times.Once);
    }

    [Fact]
    public async Task VarsayilanSureGuncelle_QuizIcinRepositoryyiCagirir()
    {
        var quizId = Guid.NewGuid();
        _repo.Setup(x => x.VarsayilanSureGuncelleAsync(quizId, 45)).ReturnsAsync(true);

        var guncellendi = await _servis.VarsayilanSureGuncelleAsync(quizId, 45);

        Assert.True(guncellendi);
        _repo.Verify(x => x.VarsayilanSureGuncelleAsync(quizId, 45), Times.Once);
    }
}
