using live_quiz.Features.Oturum.Dtos;

namespace live_quiz.Features.Oturum;

public interface IOturumServis
{
    Task<OturumOlusturmaSonucu> OlusturAsync(OturumOlusturDto dto);
    Task<KatilimSonucu> KatilAsync(OturumaKatilDto dto);
    Task<OturumDto?> DetayGetirAsync(Guid oturumId);
}
