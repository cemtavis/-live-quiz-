using live_quiz.Features.Quiz.Dtos;

namespace live_quiz.Features.Quiz;

public record QuizSonucu(bool Basarili, string Mesaj, QuizDto? Quiz)
{
    public static QuizSonucu Tamam(QuizDto quiz) => new(true, "Quiz oluşturuldu.", quiz);
    public static QuizSonucu KullaniciBulunamadi() => new(false, "Kullanıcı bulunamadı.", null);
}
