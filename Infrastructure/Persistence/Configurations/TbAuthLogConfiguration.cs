using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class TbAuthLogConfiguration : IEntityTypeConfiguration<TbAuthLog>
{
    public void Configure(EntityTypeBuilder<TbAuthLog> builder)
    {
        builder.ToTable("TbAuthLog");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Action).IsRequired();
        builder.Property(x => x.IpAddress).IsRequired().HasMaxLength(64);
        builder.Property(x => x.UserAgent).IsRequired().HasMaxLength(256);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.Metadata).HasColumnType("nvarchar(max)");

        builder.HasOne(x => x.User)
            .WithMany(x => x.AuthLogs)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
