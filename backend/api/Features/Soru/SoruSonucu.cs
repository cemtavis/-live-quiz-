using live_quiz.Features.Soru.Dtos;

namespace live_quiz.Features.Soru;

public record SoruSonucu(bool Basarili, bool QuizBulunamadi, bool SoruBulunamadi, string Mesaj, SoruDto? Soru)
{
    public static SoruSonucu Tamam(SoruDto soru) => new(true, false, false, "Soru eklendi.", soru);
    public static SoruSonucu Guncellendi(SoruDto soru) => new(true, false, false, "Soru güncellendi.", soru);
    public static SoruSonucu Gecersiz(string mesaj) => new(false, false, false, mesaj, null);
    public static SoruSonucu QuizYok() => new(false, true, false, "Quiz bulunamadı.", null);
    public static SoruSonucu SoruYok() => new(false, false, true, "Soru bulunamadı.", null);
}
