using live_quiz.Data;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Soru;

public class SoruRepository(AppDbContext db) : ISoruRepository
{
    public async Task EkleAsync(Soru soru)
    {
        db.Set<Soru>().Add(soru);
        await db.SaveChangesAsync();
    }

    public async Task GuncelleAsync(Soru soru)
        => await db.SaveChangesAsync();

    public Task<Soru?> IdVeQuizIdIleBulAsync(Guid quizId, Guid soruId)
    {
        return db.Set<Soru>()
            .Include(x => x.Secenekler.OrderBy(secenek => secenek.Sira))
            .FirstOrDefaultAsync(x => x.Id == soruId && x.QuizId == quizId);
    }

    public async Task<int> EnBuyukSiraAsync(Guid quizId)
    {
        var enBuyukSira = await db.Set<Soru>()
            .Where(x => x.QuizId == quizId)
            .Select(x => (int?)x.Sira)
            .MaxAsync();
        return enBuyukSira ?? 0;
    }

    public Task<List<Soru>> QuizeGoreListeleAsync(Guid quizId)
    {
        return db.Set<Soru>()
            .Where(x => x.QuizId == quizId)
            .Include(x => x.Secenekler.OrderBy(s => s.Sira))
            .OrderBy(x => x.Sira)
            .ToListAsync();
    }

    public Task<bool> QuizVarMiAsync(Guid quizId)
        => db.Set<global::live_quiz.Features.Quiz.Quiz>().AnyAsync(x => x.Id == quizId);
}
