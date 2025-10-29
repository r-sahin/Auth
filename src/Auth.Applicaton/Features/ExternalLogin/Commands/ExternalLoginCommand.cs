using Auth.Applicaton.Common;
using Auth.Applicaton.Features.User.Commands;
using Auth.Applicaton.Services;
using Auth.Domain.Entities.User;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Auth.Applicaton.Features.ExternalLogin.Commands;
public class ExternalLoginCommand : BaseRequest<LoginResponse>
{
    public string Provider { get; set; } = string.Empty;
    public string ReturnUrl { get; set; } = string.Empty;
}

public class ExternalLoginCommandValidator : AbstractValidator<ExternalLoginCommand>
{
    public ExternalLoginCommandValidator()
    {
        RuleFor(x => x.Provider)
            .NotEmpty().WithMessage("Provider is required")
            .Must(x => new[] { "Google", "Microsoft", "Facebook" }.Contains(x))
            .WithMessage("Invalid provider");
    }
}
public class ExternalLoginCommandHandler(SignInManager<AppUser> signInManager, IExternalLoginService externalLoginService, IJwtService jwtService, IPermissionService permissionService, ISessionService sessionService) : IRequestHandler<ExternalLoginCommand, Result<LoginResponse>>
{
    public async Task<Result<LoginResponse>> Handle(ExternalLoginCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var info = await signInManager.GetExternalLoginInfoAsync();
            if (info is null)
                return Result.Failure<LoginResponse>("External Login information not found!");

            var userResult = await externalLoginService.HandleExternalLoginAsync(info);
            if (!userResult.IsSuccess)
                return Result.Failure<LoginResponse>(userResult.Message);

            var user = userResult.Data;

            var sessionResult = await sessionService.CreateSessionAsync(user, "0.0.0.0", "External Auth");
            if (!sessionResult.IsSuccess)
                return Result.Failure<LoginResponse>("Failed t ocreate session");

            var userManager = signInManager.UserManager;
            var roles = await userManager.GetRolesAsync(user);
            var permissions = await permissionService.GetUserPermissionsAsync(user.Id);

            var token = await jwtService.GenerateTokenAsync(user, roles, permissions, sessionResult.Data.Id);

            var response = new LoginResponse
            {
                AccessToken = token,
                RefreshToken = Guid.NewGuid().ToString(),
                ExpiresIn = 900,
                User = new UserDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email!,
                    Permissions = permissions.ToList(),
                    Roles = roles.ToList(),
                    UserName = user.UserName!
                }
            };

            return Result.Success(response, "External login successful");

        }
        catch (Exception ex)
        {

            return Result.Failure<LoginResponse>("External login failed");
        }
    }
}
