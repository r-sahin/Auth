using Auth.Applicaton.Common;
using Auth.Applicaton.Features.User.Commands;
using FluentValidation;

namespace Auth.Applicaton.Features.LoginWithTwoFactor.Commands;
public class LoginWithTwoFactorCommand : BaseRequest<LoginResponse>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? TwoFactorCode { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
}
public class LoginWithTwoFactorCommandValidator : AbstractValidator<LoginWithTwoFactorCommand>
{
    public LoginWithTwoFactorCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");

        RuleFor(x => x.IpAddress)
            .NotEmpty().WithMessage("IP address is required");

        RuleFor(x => x.UserAgent)
            .NotEmpty().WithMessage("User agent is required");
    }
}

