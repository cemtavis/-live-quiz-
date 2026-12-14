using live_quiz.Common;

namespace live_quiz.Features.Oturum;

public class OturumKatilimcisi : TemelEntity
{
    public Guid OturumId { get; set; }
    public Guid? KullaniciId { get; set; }
    public bool GeciciMi { get; set; }
    public string TakmaAd { get; set; } = string.Empty;
    public int ToplamPuan { get; set; }
    public string? BaglantiId { get; set; }
    public DateTime? AyrilmaTarihi { get; set; }
    public Oturum Oturum { get; set; } = null!;
}
