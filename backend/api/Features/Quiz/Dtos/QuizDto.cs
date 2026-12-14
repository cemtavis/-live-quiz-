namespace live_quiz.Features.Quiz.Dtos;

public record QuizDto(
    Guid Id,
    string Baslik,
    string? Aciklama,
    int SoruSayisi,
    DateTime OlusturulmaTarihi,
    PuanlamaTuru VarsayilanPuanlamaTuru,
    int VarsayilanSureSaniye);
