using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Soru.Dtos;

public class SoruEkleDto
{
    [Required, StringLength(4000, MinimumLength = 1)]
    public string Metin { get; set; } = string.Empty;

    [Range(1, 3600)]
    public int SureSaniye { get; set; } = 30;

    [Range(1, 1000)]
    public int Puan { get; set; } = 100;

    [Required, MinLength(2), MaxLength(5)]
    public List<SecenekEkleDto> Secenekler { get; set; } = [];
}
