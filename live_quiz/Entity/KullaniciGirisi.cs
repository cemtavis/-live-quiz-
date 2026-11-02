using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace live_quiz.Entity;

public class KullaniciGirisi
{
    public Guid Id { get; set; } =  Guid.NewGuid();
    public string Ad { get; set; } 
    public string Soyad { get; set; }
    public string Email { get; set; }
    public string Sifre { get; set; }
}


