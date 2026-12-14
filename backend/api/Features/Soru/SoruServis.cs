using live_quiz.Features.Soru.Dtos;

namespace live_quiz.Features.Soru;

public class SoruServis(ISoruRepository repository) : ISoruServis
{
    public async Task<SoruSonucu> EkleAsync(Guid quizId, SoruEkleDto dto)
    {
        if (!await repository.QuizVarMiAsync(quizId))
            return SoruSonucu.QuizYok();
        if (dto.Secenekler is null || dto.Secenekler.Count is < 2 or > 5)
            return SoruSonucu.Gecersiz("Soru 2 ile 5 arasında seçenek içermelidir.");
        if (dto.Secenekler.Any(x => string.IsNullOrWhiteSpace(x.Metin)))
            return SoruSonucu.Gecersiz("Her seçeneğin metni zorunludur.");
        if (dto.Secenekler.Count(x => x.DogruMu) != 1)
            return SoruSonucu.Gecersiz("Tam olarak bir seçenek doğru olmalıdır.");

        var soru = new Soru
        {
            QuizId = quizId,
            SoruTuru = SoruTuru.CoktanSecmeli,
            Metin = dto.Metin.Trim(),
            Sira = await repository.EnBuyukSiraAsync(quizId) + 1,
            SureSaniye = dto.SureSaniye,
            Puan = dto.Puan,
            YapayZekaIleMi = false,
            Secenekler = dto.Secenekler.Select((secenek, index) => new Secenek
            {
                Metin = secenek.Metin.Trim(),
                Sira = index + 1,
                DogruMu = secenek.DogruMu
            }).ToList()
        };

        await repository.EkleAsync(soru);
        return SoruSonucu.Tamam(ToDto(soru));
    }

    public async Task<List<SoruDto>?> ListeleAsync(Guid quizId)
    {
        if (!await repository.QuizVarMiAsync(quizId))
            return null;

        var sorular = await repository.QuizeGoreListeleAsync(quizId);
        return sorular.Select(ToDto).ToList();
    }

    internal static SoruDto ToDto(Soru soru) => new(
        soru.Id,
        soru.SoruTuru,
        soru.Metin,
        soru.Sira,
        soru.SureSaniye,
        soru.Puan,
        soru.Secenekler.OrderBy(x => x.Sira)
            .Select(x => new SecenekDto(x.Id, x.Metin, x.Sira, x.DogruMu))
            .ToList());
}
