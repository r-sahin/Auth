using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Domain.Constants;
using Auth.Domain.Entities.Permission;
using Auth.Domain.Results;
using MediatR;

namespace Auth.Applicaton.Features.Permission.Queries;
[RequirePermission(Permissions.PermissionView)]
public class GetPermissionCategoriesQuery : BaseRequest<List<string>>
{
}
public class GetPermissionCategoriesQueryHandler(IPermissionRepository permissionRepository) : IRequestHandler<GetPermissionCategoriesQuery, Result<List<string>>>
{
    public async Task<Result<List<string>>> Handle(GetPermissionCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await permissionRepository.GetDistinctCategoriesAsync(cancellationToken);
        return Result.Success(categories, "Kategorilere göre permissionlar dönüldü!");
    }
}
