using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Services.Password;
using Role = PharmacyService.Api.Domain.Enums.Role;

namespace PharmacyService.Api.Application.CQRS.Auth.Commands;

public record ResetPasswordCommand(
    int Code,
    string NewPassword,
    string Email,
    Role Role) : IRequest<string>;

public class ResetPasswordCommandHandler(
    IApplicationDbContext dbContext,
    IDistributedCache cache,
    IPasswordService passwordService) : IRequestHandler<ResetPasswordCommand, string>
{
    public async Task<string> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var key = $"User-{request.Email}-{request.Role}";
        var userCode = await cache.GetStringAsync(key, cancellationToken);

        if (userCode is null)
        {
            throw new ResourceNotFoundException($"Reset code has expired for user-{request.Email} ");
        }

        if (userCode != request.Code.ToString())
        {
            throw new BusinessException(" Invalid  code");
        }

        var user = await dbContext.Users
            .FirstOrDefaultAsync(x => x.Email == request.Email.ToLower() &&
                                      x.Role == request.Role,
                cancellationToken);

        if (user is null)
        {
            throw new ResourceNotFoundException("User not found ");
        }

        user.PasswordHash = await passwordService.PasswordHash(request.NewPassword);
        await dbContext.SaveChangesAsync(cancellationToken);
        var response = $"Your password successful updated ";

        return response;
    }
}