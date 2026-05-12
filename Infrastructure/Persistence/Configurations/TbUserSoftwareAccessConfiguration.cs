using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class TbUserSoftwareAccessConfiguration : IEntityTypeConfiguration<TbUserSoftwareAccess>
{
    public void Configure(EntityTypeBuilder<TbUserSoftwareAccess> builder)
    {
        builder.ToTable("TbUserSoftwareAccess");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.User)
            .WithMany(x => x.UserSoftwareAccesses)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Software)
            .WithMany(x => x.UserSoftwareAccesses)
            .HasForeignKey(x => x.SoftwareId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.SoftwareId }).IsUnique();
    }
}
