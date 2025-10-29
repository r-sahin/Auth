using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Constants;
using Auth.Domain.Entities.Role;
using Auth.Domain.Entities.RolePermission;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Auth.Applicaton.Features.Roles.Commands;

[RequirePermission(Permissions.RoleCreate)]
public class CreateRoleCommand : BaseRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<Guid> PermissionIds { get; set; } = new();
}
public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Role name is required")
            .MaximumLength(256).WithMessage("Role name cannot exceed 256 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters");
    }
}
public class CreateCommandHandler(RoleManager<AppRole> roleManager, IRoleRepository roleRepository, IRolePermissionRepository rolePermissionRepository, IUnitOfWork unitOfWork) : IRequestHandler<CreateRoleCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var existingRole = await roleManager.FindByNameAsync(request.Name);
        if (existingRole is not null)
            return Result.Failure<Guid>("Rol önceden oluşturulmuş!");
        var role = new AppRole()
        {
            Name = request.Name,
            Description = request.Description,
            NormalizedName = request.Name.ToUpper()
        };

        var result = await roleManager.CreateAsync(role);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(x => x.Description).ToList();
            return Result.Failure<Guid>("Rol oluşturulurken hata meydana geldi!", errors);
        }

        if (request.PermissionIds.Any())
        {
            foreach (var item in request.PermissionIds)
            {
                var rolePermission = new RolePermission()
                {
                    RoleId = role.Id,
                    PermissionId = item
                };

                await rolePermissionRepository.AddAsync(rolePermission);

            }
            await unitOfWork.SaveChangesAsync();
        }
        return Result.Success(role.Id, "Role başarıyla oluşturuldu");
    }
}
