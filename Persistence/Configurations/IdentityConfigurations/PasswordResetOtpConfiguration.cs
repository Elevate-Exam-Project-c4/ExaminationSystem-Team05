using exam_system.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations.IdentityConfigurations;

public class PasswordResetOtpConfiguration : IEntityTypeConfiguration<PasswordResetOtp>
{
    public void Configure(EntityTypeBuilder<PasswordResetOtp> builder)
    {
        builder.ToTable("PasswordResetOtps");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.CodeHash).IsRequired().HasMaxLength(256);
        builder.Property(o => o.ExpiresAt).IsRequired();
        builder.Property(o => o.AttemptCount).HasDefaultValue(0);
        builder.Property(o => o.IsUsed).HasDefaultValue(false);
        builder.Property(o => o.IsDeleted).HasDefaultValue(false);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        
        builder.HasIndex(o => new { o.UserId, o.CreatedAt });

        // one active unused code per user
        builder.HasIndex(o => o.UserId)
            .IsUnique()
            .HasDatabaseName("UX_PasswordResetOtPs_UserId_Active")
            .HasFilter("[IsUsed] = 0 AND [IsDeleted] = 0");
    }
}