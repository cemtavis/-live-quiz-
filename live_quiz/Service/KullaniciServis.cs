using live_quiz.Dtos.Kullanici;
using live_quiz.Entity;
using live_quiz.Repository;

namespace live_quiz.Service;

public class KullaniciServis(KullaniciRepository kullaniciRepository)
{
    KullaniciRepository _kullaniciRepository = kullaniciRepository;

    public bool KullaniciKaydet(KayitDto kayitDto)
    {
        KullaniciGirisi kullanici = new KullaniciGirisi();
        kullanici.Id = Guid.NewGuid();
        kullanici.Ad = kayitDto.Ad;
        kullanici.Soyad = kayitDto.Soyad;
        kullanici.Sifre = kayitDto.Sifre;
        kullanici.Email = kayitDto.Email;
        var repositoryCevap = _kullaniciRepository.KullaniciKaydet(kullanici);
        if (repositoryCevap)
        {
             return true;
        }
        
        return false;
        
    }
}