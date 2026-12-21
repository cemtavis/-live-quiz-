using live_quiz.Common;
using live_quiz.Features.Soru;

namespace live_quiz.Features.Oturum;

public class OturumCevabi : TemelEntity
{
    public Guid OturumSorusuId { get; set; }
    public Guid OturumKatilimcisiId { get; set; }
    public Guid? SecenekId { get; set; }
    public string? KlasikCevapMetni { get; set; }
    public int CevapSuresiMs { get; set; }
    public bool? DogruMu { get; set; }
    public DegerlendirmeDurumu DegerlendirmeDurumu { get; set; } = DegerlendirmeDurumu.Gerekmiyor;
    public int? YapayZekaPuani { get; set; }
    public string? YapayZekaGeriBildirimi { get; set; }
    public int KazanilanPuan { get; set; }
    public OturumSorusu OturumSorusu { get; set; } = null!;
    public OturumKatilimcisi OturumKatilimcisi { get; set; } = null!;
    public Secenek? Secenek { get; set; }
}
