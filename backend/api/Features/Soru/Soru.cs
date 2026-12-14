using live_quiz.Common;
using live_quiz.Features.Quiz;

namespace live_quiz.Features.Soru;

public class Soru : TemelEntity
{
    public Guid QuizId { get; set; }
    public SoruTuru SoruTuru { get; set; } = SoruTuru.CoktanSecmeli;
    public string Metin { get; set; } = string.Empty;
    public int Sira { get; set; }
    public int SureSaniye { get; set; }
    public int Puan { get; set; }
    public string? KlasikCevap { get; set; }
    public bool YapayZekaIleMi { get; set; }
    public Guid? KaynakBelgeId { get; set; }
    public DateTime? SilinmeTarihi { get; set; }
    public global::live_quiz.Features.Quiz.Quiz Quiz { get; set; } = null!;
    public List<Secenek> Secenekler { get; set; } = [];
}
