using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Quiz;

public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.ToTable("Quiz");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Baslik).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Aciklama).HasMaxLength(1000);
        builder.Property(x => x.VarsayilanPuanlamaTuru).IsRequired();
        builder.Property(x => x.VarsayilanSureSaniye).IsRequired();

        builder.HasOne<Features.Kullanici.KullaniciGirisi>()
            .WithMany()
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Sorular)
            .WithOne(x => x.Quiz)
            .HasForeignKey(x => x.QuizId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.SilinmeTarihi == null);
    }
}
