using live_quiz.Features.Soru.Dtos;

namespace live_quiz.Features.Soru;

public interface ISoruServis
{
    Task<SoruSonucu> EkleAsync(Guid quizId, SoruEkleDto dto);
    Task<SoruSonucu> GuncelleAsync(Guid quizId, Guid soruId, SoruEkleDto dto);
    Task<List<SoruDto>?> ListeleAsync(Guid quizId);
}
