using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Oturum;

public class OturumConfiguration : IEntityTypeConfiguration<Oturum>
{
    public void Configure(EntityTypeBuilder<Oturum> builder)
    {
        builder.ToTable("Oturumlar");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.KatilimKodu).IsRequired().HasMaxLength(10);
        builder.Property(x => x.Durum).IsRequired();
        builder.Property(x => x.PuanlamaTuru).IsRequired();
        builder.Property(x => x.IlerlemeTuru).IsRequired();
        builder.HasIndex(x => x.KatilimKodu).IsUnique();

        builder.HasOne(x => x.Quiz)
            .WithMany()
            .HasForeignKey(x => x.QuizId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.HostKullanici)
            .WithMany()
            .HasForeignKey(x => x.HostKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Katilimcilar)
            .WithOne(x => x.Oturum)
            .HasForeignKey(x => x.OturumId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.SilinmeTarihi == null);
    }
}
