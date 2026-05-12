using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class TbPermissionConfiguration : IEntityTypeConfiguration<TbPermission>
{
    public void Configure(EntityTypeBuilder<TbPermission> builder)
    {
        builder.ToTable("TbPermission");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(256);
        builder.Property(x => x.IsActive).HasDefaultValue(true);

        builder.HasOne(x => x.Software)
            .WithMany(x => x.Permissions)
            .HasForeignKey(x => x.SoftwareId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.Code).IsUnique();
    }
}
