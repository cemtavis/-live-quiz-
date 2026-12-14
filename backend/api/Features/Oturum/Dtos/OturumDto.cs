using live_quiz.Features.Quiz;

namespace live_quiz.Features.Oturum.Dtos;

public record OturumDto(
    Guid Id,
    Guid QuizId,
    string QuizBasligi,
    string KatilimKodu,
    OturumDurumu Durum,
    PuanlamaTuru PuanlamaTuru,
    IlerlemeTuru IlerlemeTuru,
    List<KatilimciDto> Katilimcilar);
