using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Quiz.Dtos;

public class QuizEkleDto
{
    [Required]
    public Guid KullaniciId { get; set; }

    [Required, StringLength(200, MinimumLength = 1)]
    public string Baslik { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Aciklama { get; set; }

    [EnumDataType(typeof(PuanlamaTuru))]
    public PuanlamaTuru VarsayilanPuanlamaTuru { get; set; } = PuanlamaTuru.Statik;

    [Range(1, 3600)]
    public int VarsayilanSureSaniye { get; set; } = 30;
}
