using Auth.Domain.Entities.ExternalLogin;
using Auth.Domain.Entities.User;
using Auth.Domain.Results;
using Microsoft.AspNetCore.Identity;


namespace Auth.Applicaton.Services;
public interface IExternalLoginService
{
    Task<Result<AppUser>> HandleExternalLoginAsync(ExternalLoginInfo loginInfo);
    Task<Result> LinkExternalLoginAsync(Guid userId, ExternalLoginInfo loginInfo);
    Task<Result> UnlinkExternalLoginAsync(Guid userId, string provider);
    Task<Result<List<ExternalLogin>>> GetUserExternalLoginsAsync(Guid userId);
}
