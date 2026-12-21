namespace live_quiz.Features.Oturum.Dtos;

public class OyunDurumDto
{
    public Guid OturumId { get; set; }
    public OturumDurumu Durum { get; set; }
    public IlerlemeTuru IlerlemeTuru { get; set; }
    public int? AktifSoruSirasi { get; set; }
    public int ToplamSoruSayisi { get; set; }
    public AktifSoruDto? AktifSoru { get; set; }
    public int CevapVerenSayisi { get; set; }
    public int ToplamKatilimciSayisi { get; set; }
}

public class AktifSoruDto
{
    public Guid OturumSorusuId { get; set; }
    public string Metin { get; set; } = string.Empty;
    public int SureSaniye { get; set; }
    public int Puan { get; set; }
    public DateTime BaslamaZamani { get; set; }
    public List<OyunSecenekDto> Secenekler { get; set; } = [];
}

public class OyunSecenekDto
{
    public Guid Id { get; set; }
    public string? Metin { get; set; }
    public int Sira { get; set; }
}

public class CevapGonderDto
{
    public Guid OturumKatilimcisiId { get; set; }
    public Guid? SecenekId { get; set; }
}

public class CevapSonucDto
{
    public bool Basarili { get; set; }
    public string Mesaj { get; set; } = string.Empty;
    public bool? DogruMu { get; set; }
    public int KazanilanPuan { get; set; }
    public int ToplamPuan { get; set; }
}

public class OturumSonucDto
{
    public string QuizBasligi { get; set; } = string.Empty;
    public List<SiralamaItemDto> Siralama { get; set; } = [];
    public List<SoruIstatistikDto> SoruIstatistikleri { get; set; } = [];
}

public class SiralamaItemDto
{
    public int Sira { get; set; }
    public string TakmaAd { get; set; } = string.Empty;
    public int ToplamPuan { get; set; }
    public int DogruSayisi { get; set; }
    public double OrtalamaCevapSuresiSaniye { get; set; }
}

public class SoruIstatistikDto
{
    public int SoruSirasi { get; set; }
    public string Metin { get; set; } = string.Empty;
    public int ToplamCevap { get; set; }
    public int DogruSayisi { get; set; }
    public double DogruOraniYuzde { get; set; }
    public List<SecenekIstatistikDto> SecenekDagilimi { get; set; } = [];
}

public class SecenekIstatistikDto
{
    public Guid SecenekId { get; set; }
    public string? Metin { get; set; }
    public int SecilmeSayisi { get; set; }
}
