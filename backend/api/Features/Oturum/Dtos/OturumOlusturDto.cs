using System.ComponentModel.DataAnnotations;
using live_quiz.Features.Quiz;

namespace live_quiz.Features.Oturum.Dtos;

public class OturumOlusturDto
{
    [Required]
    public Guid QuizId { get; set; }

    [Required]
    public Guid HostKullaniciId { get; set; }

    [EnumDataType(typeof(PuanlamaTuru))]
    public PuanlamaTuru PuanlamaTuru { get; set; }

    [EnumDataType(typeof(IlerlemeTuru))]
    public IlerlemeTuru IlerlemeTuru { get; set; }
}
