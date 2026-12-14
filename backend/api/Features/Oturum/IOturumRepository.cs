using live_quiz.Features.Quiz;

namespace live_quiz.Features.Oturum;

public interface IOturumRepository
{
    Task<global::live_quiz.Features.Quiz.Quiz?> QuiziHostIleGetirAsync(Guid quizId, Guid hostKullaniciId);
    Task<bool> KatilimKoduVarMiAsync(string kod);
    Task EkleAsync(Oturum oturum);
    Task<Oturum?> IdIleGetirAsync(Guid oturumId);
    Task<Oturum?> KodIleGetirAsync(string katilimKodu);
    Task<bool> TakmaAdVarMiAsync(Guid oturumId, string takmaAd);
    Task KatilimciEkleAsync(OturumKatilimcisi katilimci);
}
