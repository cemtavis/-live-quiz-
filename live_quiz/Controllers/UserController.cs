using live_quiz.Dtos.Kullanici;
using live_quiz.Service;
using Microsoft.AspNetCore.Mvc;

namespace live_quiz.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly KullaniciServis _kullaniciServis;

    public UserController(KullaniciServis kullaniciServis)
    {
        _kullaniciServis = kullaniciServis;
    }

    [HttpPost("/kayit")]
    public async Task<IActionResult> Kayit([FromBody] KayitDto kayitDto)
    {
        var cevap = _kullaniciServis.KullaniciKaydet(kayitDto);
        if (cevap)
            return Ok("Kullanici kaydi basarili");
        return BadRequest("Kullanici kaydedilmedi");
    }
    
    
}