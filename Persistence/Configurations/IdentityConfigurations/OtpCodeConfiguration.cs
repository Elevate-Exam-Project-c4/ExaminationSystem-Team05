using exam_system.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace exam_system.Persistence.Configurations.IdentityConfigurations;

public class OtpCodeConfiguration : IEntityTypeConfiguration<OtpCode>
{
    public void Configure(EntityTypeBuilder<OtpCode> builder)
    {
        builder.ToTable("OtpCodes");

        builder.Property(o => o.Email).IsRequired().HasMaxLength(256);
        builder.Property(o => o.CodeHash).IsRequired().HasMaxLength(256);
        builder.Property(o => o.ExpiresAt).IsRequired();
        builder.Property(o => o.IsUsed).HasDefaultValue(false);
        builder.Property(o => o.AttemptCount).HasDefaultValue(0);
        builder.Property(o => o.IsResend).HasDefaultValue(false);

   
        builder.HasIndex(o => new { o.Email, o.CreatedAt });


        builder.HasIndex(o => o.Email)
            .IsUnique()
            .HasDatabaseName("UX_OtpCodes_Email_Active")
            .HasFilter("[IsUsed] = 0 AND [IsDeleted] = 0");
    }
}