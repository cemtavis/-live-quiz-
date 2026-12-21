using live_quiz.Common;
using live_quiz.Features.Kullanici;
using live_quiz.Features.Quiz;

namespace live_quiz.Features.Oturum;

public class Oturum : TemelEntity
{
    public Guid QuizId { get; set; }
    public Guid HostKullaniciId { get; set; }
    public string KatilimKodu { get; set; } = string.Empty;
    public OturumDurumu Durum { get; set; } = OturumDurumu.Lobi;
    public PuanlamaTuru PuanlamaTuru { get; set; }
    public IlerlemeTuru IlerlemeTuru { get; set; }
    public int? AktifSoruSirasi { get; set; }
    public DateTime? BaslamaTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public DateTime? SilinmeTarihi { get; set; }
    public global::live_quiz.Features.Quiz.Quiz Quiz { get; set; } = null!;
    public KullaniciGirisi HostKullanici { get; set; } = null!;
    public List<OturumKatilimcisi> Katilimcilar { get; set; } = [];
    public List<OturumSorusu> Sorular { get; set; } = [];
}
