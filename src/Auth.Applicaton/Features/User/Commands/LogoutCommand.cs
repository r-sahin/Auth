using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Entities.RefreshToken;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace Auth.Applicaton.Features.User.Commands;

[Authorize]
public class LogoutCommand : BaseRequest

{
    public string RefreshToken { get; set; } = string.Empty;
}

public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required for logout.");
    }
}

public class LogoutCommandHandler(IRefreshTokenRepository refreshTokenRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var storedToken = await refreshTokenRepository.FirstOrDefaultAsync(
            x => x.Token == request.RefreshToken && !x.IsRevoked,
            cancellationToken);

        if (storedToken is null)
            return Result.Failure("Geçersiz veya zaten iptal edilmiş refresh token!");

        storedToken.IsRevoked = true;
        refreshTokenRepository.Update(storedToken);

        await unitOfWork.SaveChangesAsync();

        return Result.Success("Logout işlemi başarılı, refresh token iptal edildi.");
    }
}
