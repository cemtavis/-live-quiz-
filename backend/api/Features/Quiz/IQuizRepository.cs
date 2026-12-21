namespace live_quiz.Features.Quiz;

public interface IQuizRepository
{
    Task EkleAsync(Quiz quiz);
    Task<bool> SilAsync(Guid quizId, Guid kullaniciId);
    Task<List<Quiz>> KullaniciyaGoreListeleAsync(Guid kullaniciId);
    Task<Quiz?> SorularlaGetirAsync(Guid quizId);
    Task<bool> VarMiAsync(Guid quizId);
    Task<bool> KullaniciVarMiAsync(Guid kullaniciId);
    Task<bool> VarsayilanSureGuncelleAsync(Guid quizId, int sureSaniye);
}
