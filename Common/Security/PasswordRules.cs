using System.Text;
using FluentValidation;

namespace exam_system.Common.Security;

public static class PasswordRules
{
    public const int MinLength = 12;
    public const int MaxBytes = 72;


    public static bool HasMinLength(string? password)
        => password is not null && password.EnumerateRunes().Count() >= MinLength;

    public static bool HasMaxBytes(string? password)
        => password is null || Encoding.UTF8.GetByteCount(password) <= MaxBytes;


    public static IRuleBuilderOptions<T, string> MustBeValidPassword<T>(
        this IRuleBuilder<T, string> rule)
        => rule
            .NotNull().WithMessage("Password is required.")
            .Must(HasMinLength)
            .WithMessage($"Password must be at least {MinLength} characters.")
            .Must(HasMaxBytes)
            .WithMessage($"Password must not exceed {MaxBytes} bytes (UTF-8).");
}