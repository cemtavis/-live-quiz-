using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Soru;

public class SecenekConfiguration : IEntityTypeConfiguration<Secenek>
{
    public void Configure(EntityTypeBuilder<Secenek> builder)
    {
        builder.ToTable("Secenek");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Metin).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.Sira).IsRequired();
        builder.Property(x => x.DogruMu).IsRequired();
        builder.HasIndex(x => new { x.SoruId, x.Sira }).IsUnique();
    }
}
