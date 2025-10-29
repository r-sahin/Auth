using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Features.User.Queries;
using Auth.Domain.Constants;
using Auth.Domain.Entities.Permission;
using Auth.Domain.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Auth.Applicaton.Features.Permission.Queries;
[RequirePermission(Permissions.PermissionView)]
public class GetPermissionsQuery : BaseRequest<List<PermissionDto>>
{
    public string? Category { get; set; }
}
public class GetPermissionsQueryHandler(IPermissionRepository permissionRepository) : IRequestHandler<GetPermissionsQuery, Result<List<PermissionDto>>>
{
    public async Task<Result<List<PermissionDto>>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
    {
        var query = permissionRepository.AsQueryable();

        if (!string.IsNullOrEmpty(request.Category))
        {
            query = query.Where(x => x.Category == request.Category);
        }
        var permissions = await query.Select(x => new PermissionDto
        {
            Id = x.Id,
            Name = x.Name,
            Category = x.Category,
            Code = x.Code,
            Description = x.Description
        }).OrderBy(x => x.Category)
          .ThenBy(x => x.Name)
          .ToListAsync(cancellationToken);

        return Result.Success(permissions, "Permissions başarıyla dönüldü!");
    }
}