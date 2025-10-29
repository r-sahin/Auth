using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Entities.RefreshToken;
using Auth.Domain.Entities.User;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Auth.Applicaton.Features.User.Commands;

public class LoginCommand : BaseRequest<LoginResult>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResult
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserDto User { get; set; } = null!;
}

public class UserDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
}

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email gereklidir!")
            .EmailAddress().WithMessage("Lütfen geçerli bir email formatı girin!");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Şifre gereklidir!");
    }
}

public class LoginCommandHandler(
    UserManager<AppUser> _userManager,
    IJwtService _jwtService,
    IUnitOfWork _unitOfWork,
    IRefreshTokenRepository _refreshTokenRepository,
    IPermissionService _permissionService
) : IRequestHandler<LoginCommand, Result<LoginResult>>
{
    public async Task<Result<LoginResult>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return Result.Failure<LoginResult>("Kullanıcı adı veya şifre hatalı!");

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!isPasswordValid)
            return Result.Failure<LoginResult>("Kullanıcı adı veya şifre hatalı!");


        var roles = await _userManager.GetRolesAsync(user);
        var permissions = await _permissionService.GetUserPermissionsAsync(user.Id);


        var token = await _jwtService.GenerateTokenAsync(user, roles, permissions);


        var newRefreshToken = _jwtService.GenerateRefreshToken();
        var refreshEntity = new RefreshToken
        {
            UserId = user.Id,
            Token = newRefreshToken,
            Expires = DateTime.UtcNow.AddDays(7)
        };

        await _refreshTokenRepository.AddAsync(refreshEntity, cancellationToken);
        await _unitOfWork.SaveChangesAsync();

        // Response oluştur
        var response = new LoginResult
        {
            Token = token,
            RefreshToken = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            User = new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                UserName = user.UserName!,
                Roles = roles.ToList(),
                Permissions = permissions.ToList()
            }
        };

        return Result.Success(response, "Giriş başarılı!");
    }
}
