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

    [HttpPut("{quizId:guid}/varsayilan-sure")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> VarsayilanSureGuncelle(
        Guid quizId,
        [FromBody] QuizVarsayilanSureGuncelleDto dto)
    {
        var guncellendi = await quizServis.VarsayilanSureGuncelleAsync(
            quizId,
            dto.VarsayilanSureSaniye);
        if (!guncellendi)
            return NotFound(new { mesaj = "Quiz bulunamadı." });

        return NoContent();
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

    [HttpPut("{quizId:guid}/sorular/{soruId:guid}")]
    [ProducesResponseType(typeof(SoruDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SoruGuncelle(
        Guid quizId,
        Guid soruId,
        [FromBody] SoruEkleDto dto)
    {
        var sonuc = await soruServis.GuncelleAsync(quizId, soruId, dto);
        if (sonuc.QuizBulunamadi)
            return NotFound(new { mesaj = sonuc.Mesaj });
        if (sonuc.SoruBulunamadi)
            return NotFound(new { mesaj = sonuc.Mesaj });
        if (!sonuc.Basarili)
            return BadRequest(new { mesaj = sonuc.Mesaj });

        return Ok(sonuc.Soru);
    }

    [HttpDelete("{quizId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Sil(Guid quizId, [FromQuery] Guid kullaniciId)
    {
        var basarili = await quizServis.SilAsync(quizId, kullaniciId);
        if (!basarili)
            return NotFound(new { mesaj = "Quiz bulunamadı." });

        return NoContent();
    }
}
