using live_quiz.Features.Quiz.Dtos;

namespace live_quiz.Features.Quiz;

public interface IQuizServis
{
    Task<QuizSonucu> EkleAsync(QuizEkleDto dto);
    Task<List<QuizDto>> ListeleAsync(Guid kullaniciId);
    Task<QuizDetayDto?> DetayGetirAsync(Guid quizId);
    Task<bool> SilAsync(Guid quizId, Guid kullaniciId);
    Task<bool> VarsayilanSureGuncelleAsync(Guid quizId, int sureSaniye);
}
