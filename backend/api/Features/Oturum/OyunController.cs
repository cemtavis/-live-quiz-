using System.ComponentModel.DataAnnotations;
using live_quiz.Features.Oturum.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Features.Oturum;

[ApiController]
[Route("api/oturumlar")]
public class OyunController(IOyunServis servis) : ControllerBase
{
    [HttpPost("{oturumId:guid}/baslat")]
    public async Task<IActionResult> Baslat(Guid oturumId)
    {
        var sonuc = await servis.BaslatAsync(oturumId);
        return sonuc == null ? BadRequest(new { mesaj = "Oturum başlatılamadı." }) : Ok(sonuc);
    }

    [HttpPost("{oturumId:guid}/sonraki-soru")]
    public async Task<IActionResult> SonrakiSoru(Guid oturumId)
    {
        var sonuc = await servis.SonrakiSoruAsync(oturumId);
        return sonuc == null ? BadRequest(new { mesaj = "Sonraki soruya geçilemedi." }) : Ok(sonuc);
    }

    [HttpGet("{oturumId:guid}/durum")]
    public async Task<IActionResult> Durum(Guid oturumId)
    {
        var sonuc = await servis.DurumGetirAsync(oturumId);
        return sonuc == null ? NotFound(new { mesaj = "Oturum bulunamadı." }) : Ok(sonuc);
    }

    [HttpPost("{oturumId:guid}/cevapla")]
    public async Task<IActionResult> Cevapla(Guid oturumId, [FromBody] CevapGonderDto dto)
    {
        var sonuc = await servis.CevaplaAsync(oturumId, dto);
        if (!sonuc.Basarili)
            return sonuc.Mesaj == "Bu soruya zaten cevap verdiniz."
                ? Conflict(new { mesaj = sonuc.Mesaj })
                : BadRequest(new { mesaj = sonuc.Mesaj });
        return Ok(sonuc);
    }

    [HttpGet("{oturumId:guid}/sonuclar")]
    public async Task<IActionResult> Sonuclar(Guid oturumId, [FromQuery, Range(1, int.MaxValue)]
     int? ilkKac = 3)
    {
        var sonuc = await servis.SonuclariGetirAsync(oturumId, ilkKac);
        return sonuc == null ? NotFound(new { mesaj = "Oturum bulunamadı." }) : Ok(sonuc);
    }
}
