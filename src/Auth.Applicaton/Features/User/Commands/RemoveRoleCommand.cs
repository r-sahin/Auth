using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Constants;
using Auth.Domain.Entities.UserRole;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;

namespace Auth.Applicaton.Features.User.Commands;
[RequirePermission(Permissions.UserUpdate)]
public class RemoveRoleCommand : BaseRequest
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
}

public class RemoveRoleCommandValidator : AbstractValidator<RemoveRoleCommand>
{
    public RemoveRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role ID is required");
    }
}

public class RemoveRoleCommandHandler(IUserRoleRepository userRoleRepository, IUnitOfWork unitOfWork) : IRequestHandler<RemoveRoleCommand, Result>
{
    public async Task<Result> Handle(RemoveRoleCommand request, CancellationToken cancellationToken)
    {
        var userRole = await userRoleRepository.FirstOrDefaultAsync(x => x.UserId == request.UserId && x.RoleId == request.RoleId, cancellationToken);
        if (userRole is null)
            return Result.Failure("Atanan rol bulunamadı!");

        userRoleRepository.Delete(userRole);
        await unitOfWork.SaveChangesAsync();

        return Result.Success("Role başarıyla kaldırıldı!");
    }
}
