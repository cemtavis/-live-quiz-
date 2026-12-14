namespace live_quiz.Features.Oturum.Dtos;

public record KatilimciDto(
    Guid Id,
    string TakmaAd,
    bool GeciciMi,
    int ToplamPuan,
    DateTime OlusturulmaTarihi);
