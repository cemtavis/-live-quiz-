using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Soru.Dtos;

public class SecenekEkleDto
{
    [Required, StringLength(1000, MinimumLength = 1)]
    public string Metin { get; set; } = string.Empty;

    public bool DogruMu { get; set; }
}
