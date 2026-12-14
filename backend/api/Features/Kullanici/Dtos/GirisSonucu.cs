namespace live_quiz.Features.Kullanici.Dtos;

public record GirisSonucu(bool Basarili, string Mesaj, Guid? KullaniciId = null, string? AdSoyad = null)
{
    public static GirisSonucu Tamam(Guid id, string adSoyad)
        => new(true, "Giriş basarili", id, adSoyad);

    public static GirisSonucu Basarisiz()
        => new(false, "E-posta veya sifre hatali");
}
