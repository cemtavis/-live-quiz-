using live_quiz.Common;

namespace live_quiz.Features.Soru;

public class Secenek : TemelEntity
{
    public Guid SoruId { get; set; }
    public string? Metin { get; set; }
    public Guid? GorselId { get; set; }
    public int Sira { get; set; }
    public bool DogruMu { get; set; }
    public Soru Soru { get; set; } = null!;
}
