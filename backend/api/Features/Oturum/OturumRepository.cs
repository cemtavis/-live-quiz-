using live_quiz.Data;
using live_quiz.Features.Quiz;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Oturum;

public class OturumRepository(AppDbContext db) : IOturumRepository
{
    public Task<global::live_quiz.Features.Quiz.Quiz?> QuiziHostIleGetirAsync(Guid quizId, Guid hostKullaniciId)
        => db.Set<Quiz.Quiz>()
            .Include(x => x.Sorular)
            .FirstOrDefaultAsync(x => x.Id == quizId && x.KullaniciId == hostKullaniciId);

    public Task<bool> KatilimKoduVarMiAsync(string kod)
        => db.Set<Oturum>().IgnoreQueryFilters().AnyAsync(x => x.KatilimKodu == kod);

    public async Task EkleAsync(Oturum oturum)
    {
        db.Set<Oturum>().Add(oturum);
        await db.SaveChangesAsync();
    }

    public Task<Oturum?> IdIleGetirAsync(Guid oturumId)
        => db.Set<Oturum>()
            .Include(x => x.Quiz)
            .Include(x => x.Katilimcilar.OrderBy(k => k.OlusturulmaTarihi))
            .FirstOrDefaultAsync(x => x.Id == oturumId);

    public Task<Oturum?> KodIleGetirAsync(string katilimKodu)
        => db.Set<Oturum>()
            .Include(x => x.Katilimcilar)
            .FirstOrDefaultAsync(x => x.KatilimKodu == katilimKodu);

    public Task<bool> TakmaAdVarMiAsync(Guid oturumId, string takmaAd)
    {
        var normalizeTakmaAd = takmaAd.ToLower();
        return db.Set<OturumKatilimcisi>()
            .AnyAsync(x => x.OturumId == oturumId && x.TakmaAd.ToLower() == normalizeTakmaAd);
    }

    public async Task KatilimciEkleAsync(OturumKatilimcisi katilimci)
    {
        db.Set<OturumKatilimcisi>().Add(katilimci);
        await db.SaveChangesAsync();
    }
}
