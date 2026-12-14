using live_quiz.Features.Soru.Dtos;

namespace live_quiz.Features.Quiz.Dtos;

public record QuizDetayDto(
    Guid Id,
    string Baslik,
    string? Aciklama,
    Guid? KapakGorselId,
    PuanlamaTuru VarsayilanPuanlamaTuru,
    int VarsayilanSureSaniye,
    DateTime OlusturulmaTarihi,
    List<SoruDto> Sorular);
