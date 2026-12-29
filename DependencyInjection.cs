using exam_system.Common.Behaviors;
using exam_system.Common.Security;
using exam_system.Domain.Constants;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Email;
using exam_system.Features.Shared.OTP;
using exam_system.Features.Shared.RefreshTokenService;
using exam_system.Features.Shared.TokenService;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess.Abstraction;
using exam_system.Persistence.DataAccess.Implementation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;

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

            // lockout: 5 consecutive failures -> locked for 15 minutes
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.Configure<DataProtectionTokenProviderOptions>(options =>
            options.TokenLifespan = TimeSpan.FromMinutes(15));

        // register otp service
        services.Configure<OtpSettings>(configuration.GetSection(OtpSettings.SectionName));
        services.AddScoped<IOtpService, OtpService>();

        // register email service
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        services.AddScoped<IEmailService, EmailService>();

        // register uow
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddHttpContextAccessor();
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        return services;
    }

    public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IValidateOptions<JwtSettings>, JwtSettingsValidator>();
        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.SectionName))
            .ValidateOnStart();

        //  A request with a valid token but the wrong role returns 403 Forbidden with a consistent error shape
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async ctx =>
                    {
                        ctx.HandleResponse();
                        await WriteErrorAsync(
                            ctx.HttpContext,
                            StatusCodes.Status401Unauthorized,
                            "Authentication",
                            "Missing or invalid authentication token.");
                    },
                    OnForbidden = async ctx =>
                    {
                        await WriteErrorAsync(
                            ctx.HttpContext,
                            StatusCodes.Status403Forbidden,
                            "Authorization",
                            "You do not have permission to access this resource.");
                    }
                };
            });

        // Configure bearer validation from the VALIDATED options instead of reading raw config here.
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>>((options, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    RoleClaimType = ClaimTypes.Role
                };
            });

        //  Every protected operation has explicit permissions
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build())
            .AddPolicy("OnlyAdmin", r => r.RequireRole(AppRoles.Admin))
            .AddPolicy("OnlyStudent", r => r.RequireRole(AppRoles.Student));

        // Real client IP and scheme behind a reverse proxy
        // Set ForwardedHeaders:KnownProxy at deployment
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

            var proxy = configuration["ForwardedHeaders:KnownProxy"];
            if (!string.IsNullOrWhiteSpace(proxy))
                options.KnownProxies.Add(IPAddress.Parse(proxy));
        });

        // Register / Login / Verify OTP: 10 requests per minute per IP, then 429
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("auth", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));
        });

        return services;
    }

    private static Task WriteErrorAsync(
        HttpContext httpContext,
        int statusCode,
        string key,
        string message)
    {
        httpContext.Response.StatusCode = statusCode;

        var response = EndpointResponse.Fail(
            statusCode,
            message,
            new Dictionary<string, string[]>
            {
                [key] = [message]
            });

        return httpContext.Response.WriteAsJsonAsync(
            response,
            httpContext.RequestAborted);
    }
}