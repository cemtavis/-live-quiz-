using live_quiz.Features.Quiz.Dtos;
using live_quiz.Features.Soru;
using live_quiz.Features.Soru.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Quiz;

[ApiController]
[Route("api/quizler")]
public class QuizController(IQuizServis quizServis, ISoruServis soruServis) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<QuizDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listele([FromQuery] Guid kullaniciId)
        => Ok(await quizServis.ListeleAsync(kullaniciId));

    [HttpPost]
    [ProducesResponseType(typeof(QuizDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Ekle([FromBody] QuizEkleDto dto)
    {
        var sonuc = await quizServis.EkleAsync(dto);
        if (!sonuc.Basarili)
            return BadRequest(new { mesaj = sonuc.Mesaj });

        return CreatedAtAction(nameof(DetayGetir), new { quizId = sonuc.Quiz!.Id }, sonuc.Quiz);
    }

    [HttpGet("{quizId:guid}")]
    [ProducesResponseType(typeof(QuizDetayDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DetayGetir(Guid quizId)
    {
        var sonuc = await quizServis.DetayGetirAsync(quizId);
        return sonuc == null
            ? NotFound(new { mesaj = "Quiz bulunamadı." })
            : Ok(sonuc);
    }

    [HttpGet("{quizId:guid}/sorular")]
    [ProducesResponseType(typeof(List<SoruDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SorulariListele(Guid quizId)
    {
        var sorular = await soruServis.ListeleAsync(quizId);
        return sorular == null
            ? NotFound(new { mesaj = "Quiz bulunamadı." })
            : Ok(sorular);
    }

    [HttpPost("{quizId:guid}/sorular")]
    [ProducesResponseType(typeof(SoruDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SoruEkle(Guid quizId, [FromBody] SoruEkleDto dto)
    {
        var sonuc = await soruServis.EkleAsync(quizId, dto);
        if (sonuc.QuizBulunamadi)
            return NotFound(new { mesaj = sonuc.Mesaj });
        if (!sonuc.Basarili)
            return BadRequest(new { mesaj = sonuc.Mesaj });

        return StatusCode(StatusCodes.Status201Created, sonuc.Soru);
    }
}
