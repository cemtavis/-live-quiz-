using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Oturum;

public class OturumSorusuConfiguration : IEntityTypeConfiguration<OturumSorusu>
{
    public void Configure(EntityTypeBuilder<OturumSorusu> builder)
    {
        builder.ToTable("OturumSorulari");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Puan).IsRequired();
        builder.Property(x => x.SureSaniye).IsRequired();
        builder.Property(x => x.BaslamaZamani).IsRequired();
        builder.HasIndex(x => new { x.OturumId, x.Sira }).IsUnique();
        builder.HasIndex(x => new { x.OturumId, x.SoruId }).IsUnique();
        builder.HasOne(x => x.Oturum).WithMany(x => x.Sorular).HasForeignKey(x => x.OturumId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Soru).WithMany().HasForeignKey(x => x.SoruId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Cevaplar).WithOne(x => x.OturumSorusu).HasForeignKey(x => x.OturumSorusuId).OnDelete(DeleteBehavior.Cascade);
    }
}
