using live_quiz.Data;
using live_quiz.Features.Kullanici;
using Microsoft.EntityFrameworkCore;

namespace live_quiz.Features.Quiz;

public class QuizRepository(AppDbContext db) : IQuizRepository
{
    public async Task EkleAsync(Quiz quiz)
    {
        db.Set<Quiz>().Add(quiz);
        await db.SaveChangesAsync();
    }

    public async Task<bool> SilAsync(Guid quizId, Guid kullaniciId)
    {
        var quiz = await db.Set<Quiz>()
            .FirstOrDefaultAsync(x => x.Id == quizId && x.KullaniciId == kullaniciId);
        if (quiz == null)
            return false;

        quiz.SilinmeTarihi = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return true;
    }

    public Task<List<Quiz>> KullaniciyaGoreListeleAsync(Guid kullaniciId)
    {
        return db.Set<Quiz>()
            .Where(x => x.KullaniciId == kullaniciId)
            .Include(x => x.Sorular)
            .OrderByDescending(x => x.OlusturulmaTarihi)
            .ToListAsync();
    }

    public Task<Quiz?> SorularlaGetirAsync(Guid quizId)
    {
        return db.Set<Quiz>()
            .Include(x => x.Sorular.OrderBy(s => s.Sira))
            .ThenInclude(x => x.Secenekler.OrderBy(s => s.Sira))
            .FirstOrDefaultAsync(x => x.Id == quizId);
    }

    public Task<bool> VarMiAsync(Guid quizId)
        => db.Set<Quiz>().AnyAsync(x => x.Id == quizId);

    public Task<bool> KullaniciVarMiAsync(Guid kullaniciId)
        => db.Set<KullaniciGirisi>().AnyAsync(x => x.Id == kullaniciId);

    public async Task<bool> VarsayilanSureGuncelleAsync(Guid quizId, int sureSaniye)
    {
        var quiz = await db.Set<Quiz>().FirstOrDefaultAsync(x => x.Id == quizId);
        if (quiz == null)
            return false;

        quiz.VarsayilanSureSaniye = sureSaniye;
        await db.SaveChangesAsync();
        return true;
    }
}
