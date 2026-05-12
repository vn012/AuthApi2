using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class TbUserPermissionConfiguration : IEntityTypeConfiguration<TbUserPermission>
{
    public void Configure(EntityTypeBuilder<TbUserPermission> builder)
    {
        builder.ToTable("TbUserPermission");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Granted).IsRequired();

        builder.HasOne(x => x.User)
            .WithMany(x => x.UserPermissions)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Permission)
            .WithMany(x => x.UserPermissions)
            .HasForeignKey(x => x.PermissionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Software)
            .WithMany()
            .HasForeignKey(x => x.SoftwareId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
