using System.Security.Cryptography;
using live_quiz.Features.Oturum.Dtos;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Oturum;

public class OturumServis(IOturumRepository repository) : IOturumServis
{
    private const string KodAlfabesi = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    public async Task<OturumOlusturmaSonucu> OlusturAsync(OturumOlusturDto dto)
    {
        var quiz = await repository.QuiziHostIleGetirAsync(dto.QuizId, dto.HostKullaniciId);
        if (quiz == null)
            return OturumOlusturmaSonucu.QuizYok();
        if (quiz.Sorular.Count == 0)
            return OturumOlusturmaSonucu.SorusuzQuiz();

        var oturum = new Oturum
        {
            QuizId = quiz.Id,
            HostKullaniciId = dto.HostKullaniciId,
            KatilimKodu = await BenzersizKodUretAsync(),
            Durum = OturumDurumu.Lobi,
            PuanlamaTuru = dto.PuanlamaTuru,
            IlerlemeTuru = dto.IlerlemeTuru,
            AktifSoruSirasi = null
        };

        await repository.EkleAsync(oturum);
        return OturumOlusturmaSonucu.Tamam(ToDto(oturum, quiz.Baslik, []));
    }

    public async Task<KatilimSonucu> KatilAsync(OturumaKatilDto dto)
    {
        var kod = dto.KatilimKodu.Trim().ToUpperInvariant();
        var oturum = await repository.KodIleGetirAsync(kod);
        if (oturum == null)
            return KatilimSonucu.OturumYok();
        if (oturum.Durum != OturumDurumu.Lobi)
            return KatilimSonucu.Kapali();
        if(oturum.Katilimcilar.Count>=5)
            return KatilimSonucu.OturumDolu();

        var takmaAd = dto.TakmaAd.Trim();
        if (takmaAd.Length<3)
            return KatilimSonucu.GecersizTakmaAd();
        if (string.IsNullOrWhiteSpace(takmaAd))
            return KatilimSonucu.TakmaAdCakismasi();
        if (await repository.TakmaAdVarMiAsync(oturum.Id, takmaAd))
            return KatilimSonucu.TakmaAdCakismasi();

        var katilimci = new OturumKatilimcisi
        {
            OturumId = oturum.Id,
            KullaniciId = dto.KullaniciId,
            GeciciMi = dto.KullaniciId == null,
            TakmaAd = takmaAd,
            ToplamPuan = 0
        };

        try
        {
            await repository.KatilimciEkleAsync(katilimci);
        }
        catch (DbUpdateException)
        {
            if (await repository.TakmaAdVarMiAsync(oturum.Id, takmaAd))
                return KatilimSonucu.TakmaAdCakismasi();
            throw;
        }

        return KatilimSonucu.Tamam(ToDto(katilimci));
    }

    public async Task<OturumDto?> DetayGetirAsync(Guid oturumId)
    {
        var oturum = await repository.IdIleGetirAsync(oturumId);
        return oturum == null
            ? null
            : ToDto(oturum, oturum.Quiz.Baslik, oturum.Katilimcilar.Select(ToDto).ToList());
    }

    private async Task<string> BenzersizKodUretAsync()
    {
        for (var deneme = 0; deneme < 10; deneme++)
        {
            var kod = new string(Enumerable.Range(0, 6)
                .Select(_ => KodAlfabesi[RandomNumberGenerator.GetInt32(KodAlfabesi.Length)])
                .ToArray());
            if (!await repository.KatilimKoduVarMiAsync(kod))
                return kod;
        }

        throw new InvalidOperationException("Benzersiz oturum kodu üretilemedi.");
    }

    private static OturumDto ToDto(Oturum oturum, string quizBasligi, List<KatilimciDto> katilimcilar)
        => new(
            oturum.Id,
            oturum.QuizId,
            quizBasligi,
            oturum.KatilimKodu,
            oturum.Durum,
            oturum.PuanlamaTuru,
            oturum.IlerlemeTuru,
            katilimcilar);

    private static KatilimciDto ToDto(OturumKatilimcisi katilimci)
        => new(katilimci.OturumId, katilimci.Id, katilimci.TakmaAd, katilimci.GeciciMi, katilimci.ToplamPuan, katilimci.OlusturulmaTarihi);
}
