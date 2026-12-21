using live_quiz.Features.Oturum.Dtos;

namespace live_quiz.Features.Oturum;

public interface IOyunServis
{
    Task<OyunDurumDto?> BaslatAsync(Guid oturumId);
    Task<OyunDurumDto?> SonrakiSoruAsync(Guid oturumId);
    Task<OyunDurumDto?> DurumGetirAsync(Guid oturumId);
    Task<CevapSonucDto> CevaplaAsync(Guid oturumId, CevapGonderDto dto);
    Task<OturumSonucDto?> SonuclariGetirAsync(Guid oturumId, int? ilkKac = 3);
}
