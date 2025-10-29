using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Features.User.Queries;
using Auth.Domain.Constants;
using Auth.Domain.Entities.Permission;
using Auth.Domain.Results;
using MediatR;

namespace Auth.Applicaton.Features.Permission.Queries;
[RequirePermission(Permissions.PermissionView)]
public class GetPermissionByIdQuery : BaseRequest<PermissionDto>
{
    public Guid Id { get; set; }
}
public class GetPermissionByIdQueryHandler(IPermissionRepository permissionRepository) : IRequestHandler<GetPermissionByIdQuery, Result<PermissionDto>>
{
    public async Task<Result<PermissionDto>> Handle(GetPermissionByIdQuery request, CancellationToken cancellationToken)
    {
        var permission = await permissionRepository.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (permission is null)
            return Result.Failure<PermissionDto>("Permission bulunamadı!");
        var permissionDto = new PermissionDto
        {
            Id = permission.Id,
            Category = permission.Category,
            Code = permission.Code,
            Description = permission.Description,
            Name = permission.Name
        };

        return Result.Success<PermissionDto>(permissionDto, "Permission dönüldü!");
    }
}
