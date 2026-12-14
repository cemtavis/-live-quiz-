namespace live_quiz.Features.Soru;

public interface ISoruRepository
{
    Task EkleAsync(Soru soru);
    Task<int> EnBuyukSiraAsync(Guid quizId);
    Task<List<Soru>> QuizeGoreListeleAsync(Guid quizId);
    Task<bool> QuizVarMiAsync(Guid quizId);
}
