using live_quiz.Features.Oturum.Dtos;
using live_quiz.Features.Quiz;

namespace live_quiz.Features.Oturum;

public class OyunServis(IOyunRepository repository) : IOyunServis
{
    public async Task<OyunDurumDto?> BaslatAsync(Guid oturumId)
    {
        var oturum = await repository.DetayliGetirAsync(oturumId);
        if (oturum == null || oturum.Durum != OturumDurumu.Lobi)
            return null;

        var ilkSoru = oturum.Quiz.Sorular.OrderBy(x => x.Sira).FirstOrDefault();
        if (ilkSoru == null)
            return null;

        var simdi = DateTime.UtcNow;
        oturum.Durum = OturumDurumu.SoruAktif;
        oturum.BaslamaTarihi = simdi;
        oturum.AktifSoruSirasi = 1;
        await repository.OturumSorusuEkleAsync(new OturumSorusu
        {
            OturumId = oturum.Id,
            SoruId = ilkSoru.Id,
            Sira = 1,
            Puan = ilkSoru.Puan,
            SureSaniye = ilkSoru.SureSaniye,
            BaslamaZamani = simdi
        });
        await repository.KaydetAsync();
        return await DurumGetirAsync(oturumId);
    }

    public async Task<OyunDurumDto?> SonrakiSoruAsync(Guid oturumId)
    {
        var oturum = await repository.DetayliGetirAsync(oturumId);
        if (oturum == null)
            return null;
        if (oturum.Durum != OturumDurumu.SoruAktif)
            return null;

        var aktif = await repository.AktifSoruyuGetirAsync(oturumId);
        if (aktif == null)
            return null;
        aktif.BitisZamani = DateTime.UtcNow;

        var sonrakiSira = aktif.Sira + 1;
        var sonrakiSoru = oturum.Quiz.Sorular.OrderBy(x => x.Sira).FirstOrDefault(x => x.Sira == sonrakiSira);
        if (sonrakiSoru == null)
        {
            oturum.Durum = OturumDurumu.Tamamlandi;
            oturum.BitisTarihi = DateTime.UtcNow;
            oturum.AktifSoruSirasi = null;
            await repository.KaydetAsync();
            return await DurumGetirAsync(oturumId);
        }

        var simdi = DateTime.UtcNow;
        oturum.AktifSoruSirasi = sonrakiSira;
        await repository.OturumSorusuEkleAsync(new OturumSorusu
        {
            OturumId = oturum.Id,
            SoruId = sonrakiSoru.Id,
            Sira = sonrakiSira,
            Puan = sonrakiSoru.Puan,
            SureSaniye = sonrakiSoru.SureSaniye,
            BaslamaZamani = simdi
        });
        await repository.KaydetAsync();
        return await DurumGetirAsync(oturumId);
    }

    public async Task<OyunDurumDto?> DurumGetirAsync(Guid oturumId)
    {
        var oturum = await repository.DetayliGetirAsync(oturumId);
        if (oturum == null)
            return null;
        var aktif = oturum.Durum == OturumDurumu.SoruAktif
            ? await repository.AktifSoruyuGetirAsync(oturumId)
            : null;

        return new OyunDurumDto
        {
            OturumId = oturum.Id,
            Durum = oturum.Durum,
            IlerlemeTuru = oturum.IlerlemeTuru,
            AktifSoruSirasi = oturum.AktifSoruSirasi,
            ToplamSoruSayisi = oturum.Quiz.Sorular.Count,
            AktifSoru = aktif == null ? null : new AktifSoruDto
            {
                OturumSorusuId = aktif.Id,
                Metin = aktif.Soru.Metin,
                SureSaniye = aktif.SureSaniye,
                Puan = aktif.Puan,
                BaslamaZamani = aktif.BaslamaZamani,
                Secenekler = aktif.Soru.Secenekler.OrderBy(x => x.Sira)
                    .Select(x => new OyunSecenekDto { Id = x.Id, Metin = x.Metin, Sira = x.Sira }).ToList()
            },
            CevapVerenSayisi = aktif?.Cevaplar.Count ?? 0,
            ToplamKatilimciSayisi = oturum.Katilimcilar.Count
        };
    }

    public async Task<CevapSonucDto> CevaplaAsync(Guid oturumId, CevapGonderDto dto)
    {
        var oturum = await repository.DetayliGetirAsync(oturumId);
        if (oturum == null)
            return Hata("Oturum bulunamadı.");
        if (oturum.Durum != OturumDurumu.SoruAktif)
            return Hata("Şu anda aktif soru bulunmuyor.");

        var katilimci = oturum.Katilimcilar.FirstOrDefault(x => x.Id == dto.OturumKatilimcisiId);
        if (katilimci == null)
            return Hata("Katılımcı bu oturuma ait değil.");

        var aktif = await repository.AktifSoruyuGetirAsync(oturumId);
        if (aktif == null)
            return Hata("Aktif soru bulunamadı.");
        if (await repository.CevapVerdiMiAsync(aktif.Id, katilimci.Id))
            return Hata("Bu soruya zaten cevap verdiniz.");

        var suresMs = Math.Max(0, (int)(DateTime.UtcNow - aktif.BaslamaZamani).TotalMilliseconds);
        var secenek = dto.SecenekId.HasValue
            ? aktif.Soru.Secenekler.FirstOrDefault(x => x.Id == dto.SecenekId.Value)
            : null;
        if (secenek == null)
            return Hata("Geçerli bir şık seçilmedi.");

        var dogru = secenek.DogruMu;
        var puan = 0;
        if (dogru)
        {
            if (oturum.PuanlamaTuru == PuanlamaTuru.Statik)
                puan = aktif.Puan;
            else
            {
                var oran = Math.Clamp(1.0 - (double)suresMs / (aktif.SureSaniye * 1000), 0, 1);
                puan = (int)Math.Round(aktif.Puan * (0.5 + 0.5 * oran));
            }
        }

        await repository.CevapEkleAsync(new OturumCevabi
        {
            OturumSorusuId = aktif.Id,
            OturumKatilimcisiId = katilimci.Id,
            SecenekId = secenek.Id,
            CevapSuresiMs = suresMs,
            DogruMu = dogru,
            DegerlendirmeDurumu = DegerlendirmeDurumu.Gerekmiyor,
            KazanilanPuan = puan
        });
        katilimci.ToplamPuan += puan;
        await repository.KaydetAsync();

        return new CevapSonucDto
        {
            Basarili = true,
            Mesaj = dogru ? "Doğru cevap!" : "Yanlış cevap.",
            DogruMu = dogru,
            KazanilanPuan = puan,
            ToplamPuan = katilimci.ToplamPuan
        };
    }

    public async Task<OturumSonucDto?> SonuclariGetirAsync(Guid oturumId, int? ilkKac = 3)
    {
        var oturum = await repository.DetayliGetirAsync(oturumId);
        if (oturum == null)
            return null;
        var oturumSorulari = await repository.OturumSorulariniCevaplarlaGetirAsync(oturumId);

        var siralama = oturum.Katilimcilar
            .OrderByDescending(x => x.ToplamPuan)
            .ThenBy(x => x.OlusturulmaTarihi)
            .Take(ilkKac ?? 3)
            .Select((katilimci, index) => new SiralamaItemDto
            {
                Sira = index + 1,
                TakmaAd = katilimci.TakmaAd,
                ToplamPuan = katilimci.ToplamPuan,
                DogruSayisi = oturumSorulari.Sum(s => s.Cevaplar.Count(c => c.OturumKatilimcisiId == katilimci.Id && c.DogruMu == true)),
                OrtalamaCevapSuresiSaniye = OrtalamaCevapSuresiniHesapla(oturumSorulari, katilimci.Id)
            }).ToList();

        var istatistikler = oturumSorulari.Select(soru => {
            var cevaplar = soru.Cevaplar;
            var dogruSayisi = cevaplar.Count(x => x.DogruMu == true);
            return new SoruIstatistikDto
            {
                SoruSirasi = soru.Sira,
                Metin = soru.Soru.Metin,
                ToplamCevap = cevaplar.Count,
                DogruSayisi = dogruSayisi,
                DogruOraniYuzde = cevaplar.Count == 0 ? 0 : Math.Round(dogruSayisi * 100.0 / cevaplar.Count, 2),
                SecenekDagilimi = soru.Soru.Secenekler.OrderBy(x => x.Sira).Select(secenek =>
                    new SecenekIstatistikDto
                    {
                        SecenekId = secenek.Id,
                        Metin = secenek.Metin,
                        SecilmeSayisi = cevaplar.Count(x => x.SecenekId == secenek.Id)
                    }).ToList()
            };
        }).ToList();

        return new OturumSonucDto
        {
            QuizBasligi = oturum.Quiz.Baslik,
            Siralama = siralama,
            SoruIstatistikleri = istatistikler
        };
    }

    private static CevapSonucDto Hata(string mesaj) => new()
    {
        Basarili = false,
        Mesaj = mesaj
    };

    private static double OrtalamaCevapSuresiniHesapla(List<OturumSorusu> oturumSorulari, Guid katilimciId)
    {
        var cevapSuresiMs = oturumSorulari
            .SelectMany(x => x.Cevaplar)
            .Where(x => x.OturumKatilimcisiId == katilimciId)
            .Select(x => x.CevapSuresiMs)
            .ToList();

        return cevapSuresiMs.Count == 0
            ? 0
            : Math.Round(cevapSuresiMs.Average() / 1000.0, 2);
    }
}
