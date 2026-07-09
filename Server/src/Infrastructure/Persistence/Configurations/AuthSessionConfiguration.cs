using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Server.Domain.Models;

namespace Server.Infrastructure.Persistence.Configurations;

public class AuthSessionConfiguration : IEntityTypeConfiguration<AuthSession>
{
    public void Configure(EntityTypeBuilder<AuthSession> builder)
    {
        builder.ToTable("AuthSessions");

        builder.HasKey(session => session.Id);

        builder.Property(session => session.DeviceId)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(session => session.DeviceName)
            .HasMaxLength(200);

        builder.Property(session => session.UserAgent)
            .HasMaxLength(512);

        builder.Property(session => session.IpAddress)
            .HasMaxLength(45);

        builder.Property(session => session.RefreshTokenHash)
            .IsRequired()
            .HasMaxLength(128);

        builder.HasIndex(session => session.RefreshTokenHash)
            .IsUnique();

        builder.HasIndex(session => new { session.UserId, session.DeviceId });

        builder.Property(session => session.CreatedAt)
            .IsRequired();

        builder.Property(session => session.ExpiresAt)
            .IsRequired();

        builder.HasIndex(session => session.UserId);

        builder.HasOne(session => session.User)
            .WithMany()
            .HasForeignKey(session => session.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}