using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Constants;
using Auth.Domain.Entities.Permission;
using Auth.Domain.Entities.User;
using Auth.Domain.Entities.UserPermission;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;

namespace Auth.Applicaton.Features.User.Commands;
[RequirePermission(Permissions.UserUpdate)]
public class AssignPermissionCommand : BaseRequest
{
    public Guid UserId { get; set; }
    public Guid PermissionId { get; set; }
}

public class AssignPermissionCommandValidator : AbstractValidator<AssignPermissionCommand>
{
    public AssignPermissionCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.PermissionId)
            .NotEmpty().WithMessage("Permission ID is required");
    }
}

public class AssignPermissionCommandHandler(IUserRepository userRepository, IPermissionRepository permissionRepository, IUserPermissionRepository userPermissionRepository, IUnitOfWork unitOfWork) : IRequestHandler<AssignPermissionCommand, Result>
{
    public async Task<Result> Handle(AssignPermissionCommand request, CancellationToken cancellationToken)
    {
        var userExist = await userRepository.AnyAsync(x => x.Id == request.UserId, cancellationToken);
        if (!userExist)
            return Result.Failure("Kullanıcı bulunamadı!");

        var permissionExist = await permissionRepository.AnyAsync(x => x.Id == request.PermissionId, cancellationToken);
        if (!permissionExist)
            return Result.Failure("Permission bulunamadı!");

        var exist = await userPermissionRepository.AnyAsync(x => x.UserId == request.UserId && x.PermissionId == request.PermissionId, cancellationToken);
        if (exist)
            return Result.Failure("İzin zaten kullanıcıya atanmış!");

        var userPermission = new UserPermission()
        {
            UserId = request.UserId,
            PermissionId = request.PermissionId
        };

        await userPermissionRepository.AddAsync(userPermission);
        await unitOfWork.SaveChangesAsync();

        return Result.Success("Permission başarıyla atandı!");

    }
}
