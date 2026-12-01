using exam_system.Common.Behaviors;
<<<<<<< HEAD
using exam_system.Common.Security;
=======
>>>>>>> origin/master
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Shared.Email;
using exam_system.Features.Shared.OTP;
using exam_system.Persistence.Context;
<<<<<<< HEAD
using exam_system.Persistence.DataAccess.Abstraction;
using exam_system.Persistence.DataAccess.Implementation;
=======
>>>>>>> origin/master
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = PasswordRules.MinLength;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>();
<<<<<<< HEAD

        // register otp service
        services.Configure<OtpSettings>(configuration.GetSection(OtpSettings.SectionName));
        services.AddScoped<IOtpService, OtpService>();

        // register email service
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        services.AddScoped<IEmailService, EmailService>();

        // register uow
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
=======
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

>>>>>>> origin/master
        return services;
    }
}