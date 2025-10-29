

using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Entities.RefreshToken;
using Auth.Domain.Entities.Role;
using Auth.Domain.Entities.User;
using Auth.Domain.Entities.UserPermission;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Auth.Applicaton.Features.User.Commands;
public class RefreshTokenCommand : BaseRequest<LoginResponse>
{
    public string RefreshToken { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public UserDto User { get; set; }
}
public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required");
    }
}

public class RefreshTokenCommandHandler(UserManager<AppUser> userManager, IJwtService jwtService, IRefreshTokenRepository refreshTokenRepository, IUnitOfWork unitOfWork, IUserPermissionRepository userPermissionRepository, IRoleRepository roleRepository) : IRequestHandler<RefreshTokenCommand, Result<LoginResponse>>
{
    public async Task<Result<LoginResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var storedToken = await refreshTokenRepository.FirstOrDefaultAsync(x => x.Token == request.RefreshToken, cancellationToken);
        if (storedToken is null || storedToken.Expires < DateTime.UtcNow || storedToken.IsRevoked)
            return Result.Failure<LoginResponse>("Geçersiz veya süresi dolmuş refresh token!");

        var user = await userManager.FindByIdAsync(storedToken.UserId.ToString());
        if (user is null)
            return Result.Failure<LoginResponse>("Kullanıcı bulunamadı!");

        var roles = await roleRepository.Where(x => x.UserRoles.Any(x => x.UserId == user.Id)).Select(x => x.Name).ToListAsync(cancellationToken);
        var permissions = await userPermissionRepository.Where(x => x.UserId == user.Id).Select(x => x.Permission.Name).ToListAsync(cancellationToken);

        var accessToken = await jwtService.GenerateTokenAsync(user, roles, permissions);
        var newRefreshToken = jwtService.GenerateRefreshToken();

        storedToken.IsRevoked = true;
        refreshTokenRepository.Update(storedToken);

        var refreshEntity = new RefreshToken()
        {
            UserId = user.Id,
            Token = newRefreshToken,
            Expires = DateTime.UtcNow.AddDays(7)
        };
        await refreshTokenRepository.AddAsync(refreshEntity, cancellationToken);
        await unitOfWork.SaveChangesAsync();

        return Result.Success(new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            ExpiresIn = 900

        }, "Token başarıyla yenilendi!");

    }
}
