using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Oturum.Dtos;

public class OturumaKatilDto
{
    [Required, StringLength(10, MinimumLength = 1)]
    public string KatilimKodu { get; set; } = string.Empty;

    [Required, StringLength(50, MinimumLength = 1), RegularExpression(@".*\S.*")]
    public string TakmaAd { get; set; } = string.Empty;

    public Guid? KullaniciId { get; set; }
}
