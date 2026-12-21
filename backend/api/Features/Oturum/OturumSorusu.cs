using live_quiz.Common;
using live_quiz.Features.Soru;

namespace live_quiz.Features.Oturum;

public class OturumSorusu : TemelEntity
{
    public Guid OturumId { get; set; }
    public Guid SoruId { get; set; }
    public int Sira { get; set; }
    public int Puan { get; set; }
    public int SureSaniye { get; set; }
    public DateTime BaslamaZamani { get; set; }
    public DateTime? BitisZamani { get; set; }
    public Oturum Oturum { get; set; } = null!;
    public global::live_quiz.Features.Soru.Soru Soru { get; set; } = null!;
    public List<OturumCevabi> Cevaplar { get; set; } = [];
}
