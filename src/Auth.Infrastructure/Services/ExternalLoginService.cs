using Auth.Applicaton.Services;
using Auth.Domain.Entities.ExternalLogin;
using Auth.Domain.Entities.User;
using Auth.Domain.Results;
using Auth.Infrastructure.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;


namespace Auth.Infrastructure.Services;
public sealed class ExternalLoginService(AppDbContext context, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, ILogger<ExternalLoginService> logger, IUnitOfWork unitOfWork) : IExternalLoginService
{
    public Task<Result<List<ExternalLogin>>> GetUserExternalLoginsAsync(Guid userId)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<AppUser>> HandleExternalLoginAsync(ExternalLoginInfo loginInfo)
    {
        try
        {
            var user = await userManager.FindByLoginAsync(loginInfo.LoginProvider, loginInfo.ProviderKey);
            if (user is not null)
                return Result.Success(user);

            var email = loginInfo.Principal.FindFirstValue(ClaimTypes.Email);
            if (!string.IsNullOrEmpty(email))
            {
                user = await userManager.FindByEmailAsync(email);

                if (user is not null)
                {
                    var addLoginResult = await userManager.AddLoginAsync(user, loginInfo);
                    if (addLoginResult.Succeeded)
                    {
                        await CreateExternalLoginRecord(user.Id, loginInfo);
                        return Result.Success(user);
                    }

                    var errors = addLoginResult.Errors.Select(x => x.Description).ToList();
                    return Result.Failure<AppUser>("Failed to link external login", errors);
                }
            }

            user = await CreateUserFromExternalLogin(loginInfo);
            if (user is null)
                return Result.Failure<AppUser>("Failed to create user from external login");

            return Result.Success(user);
        }

        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to handle external login for provider {Provider}", loginInfo.LoginProvider);
            return Result.Failure<AppUser>("Failed to process external login");
        }
    }

    public async Task<Result> LinkExternalLoginAsync(Guid userId, ExternalLoginInfo loginInfo)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return Result.Failure("User not found");

            var result = await userManager.AddLoginAsync(user, loginInfo);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return Result.Failure("Failed to link external login", errors);
            }

            await CreateExternalLoginRecord(userId, loginInfo);
            return Result.Success("External login linked successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to link external login for user {UserId}", userId);
            return Result.Failure("Failed to link external login");
        }
    }

    public async Task<Result> UnlinkExternalLoginAsync(Guid userId, string provider)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return Result.Failure("User not found");

            var logins = await userManager.GetLoginsAsync(user);
            var loginToRemove = logins.FirstOrDefault(l => l.LoginProvider == provider);

            if (loginToRemove == null)
                return Result.Failure("External login not found");


            var hasPassword = await userManager.HasPasswordAsync(user);
            var otherLogins = logins.Where(l => l.LoginProvider != provider).ToList();

            if (!hasPassword && !otherLogins.Any())
                return Result.Failure("Cannot remove the only login method. Please set a password first.");

            var result = await userManager.RemoveLoginAsync(user, loginToRemove.LoginProvider, loginToRemove.ProviderKey);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return Result.Failure("Failed to unlink external login", errors);
            }


            var externalLogin = await context.ExternalLogins
                .FirstOrDefaultAsync(el => el.UserId == userId && el.Provider == provider);

            if (externalLogin != null)
            {
                externalLogin.IsDeleted = true;
                await unitOfWork.SaveChangesAsync();
            }

            return Result.Success("External login unlinked successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to unlink external login for user {UserId}", userId);
            return Result.Failure("Failed to unlink external login");
        }
    }


    private async Task<AppUser?> CreateUserFromExternalLogin(ExternalLoginInfo loginInfo)
    {
        try
        {
            var email = loginInfo.Principal.FindFirstValue(ClaimTypes.Email);
            var firstName = loginInfo.Principal.FindFirstValue(ClaimTypes.GivenName) ?? "";
            var lastName = loginInfo.Principal.FindFirstValue(ClaimTypes.Surname) ?? "";
            var name = loginInfo.Principal.FindFirstValue(ClaimTypes.Name) ?? email ?? "";

            if (string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(name))
            {
                var nameParts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                firstName = nameParts.FirstOrDefault() ?? "";
                lastName = string.Join(" ", nameParts.Skip(1));
            }

            var user = new AppUser
            {
                UserName = email ?? $"{loginInfo.LoginProvider}_{loginInfo.ProviderKey}",
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                EmailConfirmed = !string.IsNullOrEmpty(email)
            };

            var result = await userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                logger.LogError("Failed to create user from external login: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
                return null;
            }

            var addLoginResult = await userManager.AddLoginAsync(user, loginInfo);
            if (!addLoginResult.Succeeded)
            {
                logger.LogError("Failed to add external login: {Errors}",
                    string.Join(", ", addLoginResult.Errors.Select(e => e.Description)));
                return null;
            }

            await CreateExternalLoginRecord(user.Id, loginInfo);

            logger.LogInformation("Created new user {UserId} from external login {Provider}", user.Id, loginInfo.LoginProvider);
            return user;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create user from external login");
            return null;
        }
    }

    private async Task CreateExternalLoginRecord(Guid userId, ExternalLoginInfo loginInfo)
    {
        var externalLogin = new ExternalLogin
        {
            UserId = userId,
            Provider = loginInfo.LoginProvider,
            ProviderKey = loginInfo.ProviderKey,
            ProviderDisplayName = loginInfo.ProviderDisplayName,
            ProviderEmail = loginInfo.Principal.FindFirstValue(ClaimTypes.Email)
        };

        context.ExternalLogins.Add(externalLogin);
        await unitOfWork.SaveChangesAsync();
    }
}

