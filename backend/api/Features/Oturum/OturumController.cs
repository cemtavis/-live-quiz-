using live_quiz.Features.Oturum.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Oturum;

[ApiController]
[Route("api/oturumlar")]
public class OturumController(IOturumServis servis) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(OturumDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Olustur([FromBody] OturumOlusturDto dto)
    {
        var sonuc = await servis.OlusturAsync(dto);
        if (sonuc.QuizBulunamadi)
            return NotFound(new { mesaj = sonuc.Mesaj });
        if (!sonuc.Basarili)
            return BadRequest(new { mesaj = sonuc.Mesaj });

        return StatusCode(StatusCodes.Status201Created, sonuc.Oturum);
    }

    [HttpPost("katil")]
    [ProducesResponseType(typeof(KatilimciDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Katil([FromBody] OturumaKatilDto dto)
    {
        var sonuc = await servis.KatilAsync(dto);
        if (sonuc.OturumBulunamadi)
            return NotFound(new { mesaj = sonuc.Mesaj });
        if (sonuc.TakmaAdKullaniliyor)
            return Conflict(new { mesaj = sonuc.Mesaj });
        if (!sonuc.Basarili)
            return Conflict(new { mesaj = sonuc.Mesaj });

        return StatusCode(StatusCodes.Status201Created, sonuc.Katilimci);
    }

    [HttpGet("{oturumId:guid}")]
    [ProducesResponseType(typeof(OturumDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DetayGetir(Guid oturumId)
    {
        var sonuc = await servis.DetayGetirAsync(oturumId);
        return sonuc == null
            ? NotFound(new { mesaj = "Oturum bulunamadı." })
            : Ok(sonuc);
    }
}
