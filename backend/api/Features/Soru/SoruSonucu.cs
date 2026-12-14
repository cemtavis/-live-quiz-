using live_quiz.Features.Soru.Dtos;

namespace live_quiz.Features.Soru;

public record SoruSonucu(bool Basarili, bool QuizBulunamadi, string Mesaj, SoruDto? Soru)
{
    public static SoruSonucu Tamam(SoruDto soru) => new(true, false, "Soru eklendi.", soru);
    public static SoruSonucu Gecersiz(string mesaj) => new(false, false, mesaj, null);
    public static SoruSonucu QuizYok() => new(false, true, "Quiz bulunamadı.", null);
}
