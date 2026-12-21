namespace live_quiz.Features.Oturum;

public interface IOyunRepository
{
    Task<Oturum?> DetayliGetirAsync(Guid oturumId);
    Task OturumSorusuEkleAsync(OturumSorusu oturumSorusu);
    Task<OturumSorusu?> AktifSoruyuGetirAsync(Guid oturumId);
    Task<bool> CevapVerdiMiAsync(Guid oturumSorusuId, Guid katilimciId);
    Task CevapEkleAsync(OturumCevabi cevap);
    Task<List<OturumSorusu>> OturumSorulariniCevaplarlaGetirAsync(Guid oturumId);
    Task KaydetAsync();
}
