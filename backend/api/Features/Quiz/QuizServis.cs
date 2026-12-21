using live_quiz.Features.Quiz.Dtos;
using live_quiz.Features.Soru;

namespace live_quiz.Features.Quiz;

public class QuizServis(IQuizRepository repository) : IQuizServis
{
    public async Task<QuizSonucu> EkleAsync(QuizEkleDto dto)
    {
        if (!await repository.KullaniciVarMiAsync(dto.KullaniciId))
            return QuizSonucu.KullaniciBulunamadi();

        var quiz = new Quiz
        {
            KullaniciId = dto.KullaniciId,
            Baslik = dto.Baslik.Trim(),
            Aciklama = string.IsNullOrWhiteSpace(dto.Aciklama) ? null : dto.Aciklama.Trim(),
            VarsayilanPuanlamaTuru = dto.VarsayilanPuanlamaTuru,
            VarsayilanSureSaniye = dto.VarsayilanSureSaniye
        };

        await repository.EkleAsync(quiz);
        return QuizSonucu.Tamam(ToDto(quiz, 0));
    }

    public async Task<List<QuizDto>> ListeleAsync(Guid kullaniciId)
    {
        var liste = await repository.KullaniciyaGoreListeleAsync(kullaniciId);
        return liste.Select(x => ToDto(x, x.Sorular.Count)).ToList();
    }

    public async Task<QuizDetayDto?> DetayGetirAsync(Guid quizId)
    {
        var quiz = await repository.SorularlaGetirAsync(quizId);
        if (quiz == null)
            return null;

        var sorular = quiz.Sorular.Select(SoruServis.ToDto).ToList();
        return new QuizDetayDto(
            quiz.Id,
            quiz.Baslik,
            quiz.Aciklama,
            quiz.KapakGorselId,
            quiz.VarsayilanPuanlamaTuru,
            quiz.VarsayilanSureSaniye,
            quiz.OlusturulmaTarihi,
            sorular);
    }

    public Task<bool> SilAsync(Guid quizId, Guid kullaniciId)
        => repository.SilAsync(quizId, kullaniciId);

    public Task<bool> VarsayilanSureGuncelleAsync(Guid quizId, int sureSaniye)
        => repository.VarsayilanSureGuncelleAsync(quizId, sureSaniye);

    private static QuizDto ToDto(Quiz quiz, int soruSayisi) => new(
        quiz.Id,
        quiz.Baslik,
        quiz.Aciklama,
        soruSayisi,
        quiz.OlusturulmaTarihi,
        quiz.VarsayilanPuanlamaTuru,
        quiz.VarsayilanSureSaniye);
}
