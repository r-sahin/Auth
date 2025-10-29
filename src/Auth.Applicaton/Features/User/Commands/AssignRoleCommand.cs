using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Constants;
using Auth.Domain.Entities.Role;
using Auth.Domain.Entities.User;
using Auth.Domain.Entities.UserRole;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;

namespace Auth.Applicaton.Features.User.Commands;
[RequirePermission(Permissions.UserUpdate)]
public class AssignRoleCommand : BaseRequest
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
}
public class AssignRoleCommandValidator : AbstractValidator<AssignRoleCommand>
{
    public AssignRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role ID is required");
    }
}


public class AssignRoleCommandHandler(IUserRepository userRepository, IRoleRepository roleRepository, IUserRoleRepository userRoleRepository, IUnitOfWork unitOfWork) : IRequestHandler<AssignRoleCommand, Result>
{
    public async Task<Result> Handle(AssignRoleCommand request, CancellationToken cancellationToken)
    {
        var userExist = await userRepository.AnyAsync(x => x.Id == request.UserId, cancellationToken);
        if (!userExist)
            return Result.Failure("Kullanıcı bulunamadı!");


        var roleExist = await roleRepository.AnyAsync(x => x.Id == request.RoleId, cancellationToken);
        if (!roleExist)
            return Result.Failure("Rol bulunamadı!");

        var assigned = await userRoleRepository.AnyAsync(x => x.UserId == request.UserId && x.RoleId == request.RoleId, cancellationToken);
        if (assigned)
            return Result.Failure("Rol zaten atanmış!");

        var userRole = new UserRole
        {
            UserId = request.UserId,
            RoleId = request.RoleId,
            AssignedDate = DateTime.UtcNow
        };

        await userRoleRepository.AddAsync(userRole);
        await unitOfWork.SaveChangesAsync();

        return Result.Success("Role başarıyla atandı!");
    }
}
