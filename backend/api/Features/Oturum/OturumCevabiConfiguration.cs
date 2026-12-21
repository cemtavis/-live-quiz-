using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Oturum;

public class OturumCevabiConfiguration : IEntityTypeConfiguration<OturumCevabi>
{
    public void Configure(EntityTypeBuilder<OturumCevabi> builder)
    {
        builder.ToTable("OturumCevaplari");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CevapSuresiMs).IsRequired();
        builder.Property(x => x.DegerlendirmeDurumu).IsRequired();
        builder.Property(x => x.KazanilanPuan).IsRequired();
        builder.HasIndex(x => new { x.OturumSorusuId, x.OturumKatilimcisiId }).IsUnique();
        builder.HasOne(x => x.OturumKatilimcisi).WithMany().HasForeignKey(x => x.OturumKatilimcisiId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Secenek).WithMany().HasForeignKey(x => x.SecenekId).OnDelete(DeleteBehavior.Restrict);
    }
}
