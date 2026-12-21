using System.ComponentModel.DataAnnotations;

namespace live_quiz.Features.Quiz.Dtos;

public class QuizVarsayilanSureGuncelleDto
{
    [Range(1, 3600)]
    public int VarsayilanSureSaniye { get; set; }
}
