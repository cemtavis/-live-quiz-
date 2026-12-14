using live_quiz.Common;
using live_quiz.Features.Soru;

namespace live_quiz.Features.Quiz;

public class Quiz : TemelEntity
{
    public Guid KullaniciId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public Guid? KapakGorselId { get; set; }
    public PuanlamaTuru VarsayilanPuanlamaTuru { get; set; } = PuanlamaTuru.Statik;
    public int VarsayilanSureSaniye { get; set; } = 30;
    public DateTime? SilinmeTarihi { get; set; }
    public List<global::live_quiz.Features.Soru.Soru> Sorular { get; set; } = [];
}
