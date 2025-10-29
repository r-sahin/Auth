using Auth.Applicaton.Services;
using Auth.Domain.Entities.PasswordResetToken;
using Auth.Domain.Entities.User;
using Auth.Domain.Options;
using Auth.Domain.Results;
using Auth.Infrastructure.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;


namespace Auth.Infrastructure.Services;
public sealed class PasswordService(AppDbContext context, IUnitOfWork unitOfWork, UserManager<AppUser> userManager, IEmailService emailService, IOptions<AuthSystemOptions> options, ILogger<PasswordService> logger) : IPasswordService
{
    public async Task<Result> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return Result.Failure("Kullanıcı bulunamadı!");

            var result = await userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => $"{e.Code}: {e.Description}"));
                return Result.Failure($"Şifre değiştirilemedi: {errors}");
            }

            await emailService.SendPasswordChangedConfirmationAsync(user.Email!);

            logger.LogInformation("Kullanıcı {UserId} için şifre değiştirildi", userId);
            return Result.Success("Şifre başarıyla değiştirildi!");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Kullanıcı {UserId} için şifre değiştirme işlemi başarısız", userId);
            return Result.Failure("Şifre değiştirilirken bir hata oluştu");
        }
    }

    public async Task<Result> RequestPasswordResetAsync(string email)
    {
        try
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                logger.LogWarning("Sistemde olmayan e-posta için şifre sıfırlama talebi geldi: {Email}", email);
                return Result.Success("Eğer e-posta adresi sistemimizde kayıtlıysa, şifre sıfırlama bağlantısı gönderildi.");
            }

            // Önce eski tokenları kullanılmış olarak işaretle
            var existingTokens = await context.PasswordResetTokens
                                .Where(x => x.UserId == user.Id && !x.IsUsed && x.ExpiresAt > DateTime.UtcNow)
                                .ToListAsync();
            foreach (var item in existingTokens)
            {
                item.IsUsed = true;
                item.UsedAt = DateTime.UtcNow;
            }

            // Identity token üret
            var identityToken = await userManager.GeneratePasswordResetTokenAsync(user);

            // DB token ile Identity tokenı eşleştirerek sakla
            var resetToken = new PasswordResetToken
            {
                UserId = user.Id,
                Token = identityToken,
                ExpiresAt = DateTime.UtcNow.Add(options.Value.Password.ResetTokenExpiry)
            };

            context.PasswordResetTokens.Add(resetToken);
            await unitOfWork.SaveChangesAsync();

            var resetLink = $"localhost:4200/reset-password?token={identityToken}";
            await emailService.SendPasswordResetEmailAsync(email, resetLink);

            logger.LogInformation("Kullanıcı {UserId} için şifre sıfırlama talebi oluşturuldu.", user.Id);
            return Result.Success("Şifre yenileme bağlantısı e-posta adresinize gönderildi!");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Email {Email} için şifre sıfırlama isteği başarısız.", email);
            return Result.Failure("Şifre yenileme bağlantısı gönderilemedi!");
        }
    }

    public async Task<Result> ResetPasswordAsync(string token, string newPassword)
    {
        try
        {
            var resetToken = await context.PasswordResetTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == token && !t.IsUsed && t.ExpiresAt > DateTime.UtcNow);

            if (resetToken == null)
                return Result.Failure("Geçersiz veya süresi dolmuş bağlantı!");

            var user = resetToken.User;

            // Identity tokenı kullanarak şifreyi resetle
            var result = await userManager.ResetPasswordAsync(user, resetToken.Token, newPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => $"{e.Code}: {e.Description}"));
                return Result.Failure($"Şifre sıfırlanamadı: {errors}");
            }

            // Tokenı kullanılmış olarak işaretle
            resetToken.IsUsed = true;
            resetToken.UsedAt = DateTime.UtcNow;
            await unitOfWork.SaveChangesAsync();

            await emailService.SendPasswordChangedConfirmationAsync(user.Email!);

            logger.LogInformation("Kullanıcı {UserId} için şifre sıfırlama tamamlandı.", user.Id);
            return Result.Success("Şifre başarıyla sıfırlandı.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Token {Token} ile şifre sıfırlama başarısız oldu.", token);
            return Result.Failure("Şifre sıfırlama sırasında bir hata oluştu!");
        }
    }


    public async Task<Result> ValidatePasswordResetTokenAsync(string token)
    {
        try
        {
            var resetToken = await context.PasswordResetTokens
                .FirstOrDefaultAsync(t => t.Token == token && !t.IsUsed && t.ExpiresAt > DateTime.UtcNow);

            return resetToken != null ? Result.Success("Token geçerli") : Result.Failure("Geçersiz veya süresi dolmuş token");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Şifre sıfırlama token doğrulama sırasında hata oluştu");
            return Result.Failure("Token doğrulanamadı");
        }
    }

}
