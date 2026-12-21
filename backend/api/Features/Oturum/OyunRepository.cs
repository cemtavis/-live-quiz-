using live_quiz.Data;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Oturum;

public class OyunRepository(AppDbContext db) : IOyunRepository
{
    public Task<Oturum?> DetayliGetirAsync(Guid oturumId)
        => db.Set<Oturum>()
            .Include(x => x.Quiz).ThenInclude(x => x.Sorular.OrderBy(s => s.Sira)).ThenInclude(x => x.Secenekler.OrderBy(s => s.Sira))
            .Include(x => x.Katilimcilar)
            .Include(x => x.Sorular).ThenInclude(x => x.Cevaplar)
            .FirstOrDefaultAsync(x => x.Id == oturumId);

    public async Task OturumSorusuEkleAsync(OturumSorusu oturumSorusu)
    {
        db.Set<OturumSorusu>().Add(oturumSorusu);
        await db.SaveChangesAsync();
    }

    public Task<OturumSorusu?> AktifSoruyuGetirAsync(Guid oturumId)
        => db.Set<OturumSorusu>()
            .Include(x => x.Soru).ThenInclude(x => x.Secenekler.OrderBy(s => s.Sira))
            .Include(x => x.Cevaplar)
            .Where(x => x.OturumId == oturumId)
            .OrderByDescending(x => x.Sira)
            .FirstOrDefaultAsync();

    public Task<bool> CevapVerdiMiAsync(Guid oturumSorusuId, Guid katilimciId)
        => db.Set<OturumCevabi>().AnyAsync(x => x.OturumSorusuId == oturumSorusuId && x.OturumKatilimcisiId == katilimciId);

    public async Task CevapEkleAsync(OturumCevabi cevap)
    {
        db.Set<OturumCevabi>().Add(cevap);
        await db.SaveChangesAsync();
    }

    public Task<List<OturumSorusu>> OturumSorulariniCevaplarlaGetirAsync(Guid oturumId)
        => db.Set<OturumSorusu>()
            .Include(x => x.Soru).ThenInclude(x => x.Secenekler.OrderBy(s => s.Sira))
            .Include(x => x.Cevaplar)
            .Where(x => x.OturumId == oturumId)
            .OrderBy(x => x.Sira)
            .ToListAsync();

    public Task KaydetAsync() => db.SaveChangesAsync();
}
