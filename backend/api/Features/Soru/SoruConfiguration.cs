using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Soru;

public class SoruConfiguration : IEntityTypeConfiguration<Soru>
{
    public void Configure(EntityTypeBuilder<Soru> builder)
    {
        builder.ToTable("Soru");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.SoruTuru).IsRequired();
        builder.Property(x => x.Metin).IsRequired().HasMaxLength(4000);
        builder.Property(x => x.Sira).IsRequired();
        builder.Property(x => x.SureSaniye).IsRequired();
        builder.Property(x => x.Puan).IsRequired();
        builder.Property(x => x.KlasikCevap);
        builder.Property(x => x.YapayZekaIleMi).IsRequired();

        builder.HasIndex(x => new { x.QuizId, x.Sira }).IsUnique();
        builder.HasMany(x => x.Secenekler)
            .WithOne(x => x.Soru)
            .HasForeignKey(x => x.SoruId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(x => x.SilinmeTarihi == null);
    }
}
