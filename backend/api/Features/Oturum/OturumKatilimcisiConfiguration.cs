using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using live_quiz.Features.Kullanici;

namespace live_quiz.Features.Oturum;

public class OturumKatilimcisiConfiguration : IEntityTypeConfiguration<OturumKatilimcisi>
{
    public void Configure(EntityTypeBuilder<OturumKatilimcisi> builder)
    {
        builder.ToTable("OturumKatilimcilari");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TakmaAd).IsRequired().HasMaxLength(50);
        builder.Property(x => x.GeciciMi).IsRequired();
        builder.Property(x => x.ToplamPuan).IsRequired();
        builder.HasIndex(x => new { x.OturumId, x.TakmaAd }).IsUnique();
        builder.HasOne<KullaniciGirisi>()
            .WithMany()
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
