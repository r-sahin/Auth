using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Domain.Constants;
using Auth.Domain.Entities.User;
using Auth.Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace Auth.Applicaton.Features.User.Queries;
[Authorize]
[RequirePermission(Permissions.UserView)]
public class GetUsersQuery : BaseRequest<List<UserListDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
}


public class GetUsersQueryHandler(IUserRepository userRepository) : IRequestHandler<GetUsersQuery, Result<List<UserListDto>>>
{

    public async Task<Result<List<UserListDto>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetPagedUsersAsync(request.Page, request.PageSize, request.SearchTerm);
        return Result.Success(users, "Kullanıcılar başarıyla getirildi!");
    }
}
