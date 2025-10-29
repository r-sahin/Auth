using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Constants;
using Auth.Domain.Entities.Role;
using Auth.Domain.Entities.RolePermission;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;

namespace Auth.Applicaton.Features.User.Commands;

[RequirePermission(Permissions.RoleUpdate)]
public class UpdateRoleCommand : BaseRequest
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<Guid> PermissionIds { get; set; } = new();
}

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Role ID is required");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Role name is required")
            .MaximumLength(256).WithMessage("Role name cannot exceed 256 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters");
    }
}
public class UpdateRoleCommandHandler(IRoleRepository roleRepository, IRolePermissionRepository rolePermissionRepository, IUnitOfWork unitOfWork) : IRequestHandler<UpdateRoleCommand, Result>
{
    public async Task<Result> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await roleRepository.GetRoleWithPermissionsAsync(request.Id, cancellationToken);

        if (role is null)
            return Result.Failure("Role bulunamadı!");

        var nameExist = await roleRepository.NameExistsAsync(request.Name, request.Id, cancellationToken);
        if (nameExist)
            return Result.Failure("Role adı zaten mevcut!");

        role.Name = request.Name;
        role.Description = request.Description;
        role.UpdatedDate = DateTime.UtcNow;

        rolePermissionRepository.DeleteRange(role.RolePermissions);

        foreach (var item in request.PermissionIds)
        {
            var rolePermission = new RolePermission
            {
                RoleId = role.Id,
                PermissionId = item
            };
            await rolePermissionRepository.AddAsync(rolePermission);
        }
        await unitOfWork.SaveChangesAsync();

        return Result.Success("Rol güncelleme işlemi başarılı!");
    }
}


