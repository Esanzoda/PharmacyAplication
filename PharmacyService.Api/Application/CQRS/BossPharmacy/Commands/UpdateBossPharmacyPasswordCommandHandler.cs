using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Services.Password;

namespace PharmacyService.Api.Application.CQRS.BossPharmacy.Commands;

public record UpdateBossPharmacyPasswordCommand(
    long Id,
    UpdatePasswordRequest UpdatePasswordRequest) : IRequest<string>;

public class UpdateBossPharmacyPasswordCommandHandler(
    IApplicationDbContext dbContext,
    IPasswordService passwordService) : IRequestHandler<UpdateBossPharmacyPasswordCommand, string>
{
    public async Task<string> Handle(UpdateBossPharmacyPasswordCommand request, CancellationToken cancellationToken)
    {
        var boss = await dbContext.BossPharmacies
            .FirstOrDefaultAsync(x => x.Id == request.Id,
                cancellationToken);
        if (boss is null)
        {
            throw new ResourceNotFoundException("Not found");
        }

        if (!await passwordService.PasswordVerify(request.UpdatePasswordRequest.OldPassword, boss.PasswordHash))
        {
            throw new BusinessException("Invalid password");
        }

        boss.PasswordHash = await passwordService.PasswordHash(request.UpdatePasswordRequest.NewPassword);

        await dbContext.SaveChangesAsync(cancellationToken);

        var response = $"Your password update successfully {request.UpdatePasswordRequest.NewPassword}";

        return response;
    }
}