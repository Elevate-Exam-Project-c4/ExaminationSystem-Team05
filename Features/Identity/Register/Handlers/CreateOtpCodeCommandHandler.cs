using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Shared;
using exam_system.Persistence.DataAccess.Abstraction;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.Register.Handlers;

public class CreateOtpCodeCommandHandler(
    IUnitOfWork unitOfWork,
    IGenericRepository<OtpCode> otpRepository)
    : IRequestHandler<CreateOtpCodeCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(CreateOtpCodeCommand request, CancellationToken ct)
    {
        // Invalidate any older unused code for this email (only the latest is valid)
        var oldCodes = await otpRepository.GetAll()
            .Where(o => o.Email == request.NormalizedEmail && !o.IsUsed && !o.IsDeleted)
            .ToListAsync(ct);

        foreach (var old in oldCodes)
        {
            old.IsUsed = true;
            old.UpdatedAt = DateTime.UtcNow;
            otpRepository.Update(old);
        }

  
        if (oldCodes.Count > 0)
            await unitOfWork.SaveChangesAsync(ct);

        // Add the new code (hash only)
        await otpRepository.AddAsync(new OtpCode
        {
            Email = request.NormalizedEmail,
            CodeHash = request.CodeHash,
            ExpiresAt = request.ExpiresAt,
            IsUsed = false,
            AttemptCount = 0,
            IsResend = request.IsResend
        }, ct);

        await unitOfWork.SaveChangesAsync(ct);

        return RequestResponse.Ok(201);
    }
}