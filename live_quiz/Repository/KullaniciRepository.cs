using live_quiz.Entity;

namespace live_quiz.Repository;

public class KullaniciRepository(AppDbContext dbContext)
{
    AppDbContext _dbContext = dbContext;


    public bool KullaniciKaydet(KullaniciGirisi kullaniciGirisi)
    {
        _dbContext.KullaniciGirisi.Add(kullaniciGirisi);
        _dbContext.SaveChanges();
        return true;
    }
}