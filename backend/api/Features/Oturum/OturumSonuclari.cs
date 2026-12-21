using live_quiz.Features.Oturum.Dtos;

namespace live_quiz.Features.Oturum;

public record OturumOlusturmaSonucu(
    bool Basarili,
    string? Mesaj,
    OturumDto? Oturum,
    bool QuizBulunamadi)
{
    public static OturumOlusturmaSonucu Tamam(OturumDto oturum) => new(true, null, oturum, false);
    public static OturumOlusturmaSonucu QuizYok() => new(false, "Quiz bulunamadı.", null, true);
    public static OturumOlusturmaSonucu SorusuzQuiz() => new(false, "Oturum başlatmak için quizde en az bir soru olmalıdır.", null, false);
}

public record KatilimSonucu(
    bool Basarili,
    string? Mesaj,
    KatilimciDto? Katilimci,
    bool OturumBulunamadi,
    bool TakmaAdKullaniliyor
    )
{
    public static KatilimSonucu OturumDolu() => new(false,"Bu oturuma en fazla 5 kişi katılabilir.",null,false,false);
    public static KatilimSonucu Tamam(KatilimciDto katilimci) => new(true, null, katilimci, false, false);
    public static KatilimSonucu OturumYok() => new(false, "Oturum bulunamadı.", null, true, false);
    public static KatilimSonucu Kapali() => new(false, "Oturum artık katılıma açık değil.", null, false, false);
    public static KatilimSonucu TakmaAdCakismasi() => new(false, "Bu takma ad bu oturumda kullanılıyor.", null, false, true);
    public static KatilimSonucu GecersizTakmaAd() => new(false,"Takma ad en az 3 karakter uzunluğunda olmalıdır.",null,false,false);
}
