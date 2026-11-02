using live_quiz.Entity;
using Microsoft.EntityFrameworkCore;

namespace live_quiz;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<KullaniciGirisi> KullaniciGirisi { get; set; }
    public DbSet<Dersler> Dersler { get; set; }
}