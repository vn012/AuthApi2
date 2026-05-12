using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class TbRefreshTokenConfiguration : IEntityTypeConfiguration<TbRefreshToken>
{
    public void Configure(EntityTypeBuilder<TbRefreshToken> builder)
    {
        builder.ToTable("TbRefreshToken");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Token).IsRequired().HasMaxLength(256);
        builder.Property(x => x.DeviceInfo).IsRequired().HasMaxLength(256);
        builder.Property(x => x.IpAddress).IsRequired().HasMaxLength(64);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.ExpiresAt).IsRequired();
        builder.Property(x => x.RevokedAt);

        builder.HasOne(x => x.User)
            .WithMany(x => x.RefreshTokens)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.Token);
        builder.HasIndex(x => x.UserId);
    }
}
