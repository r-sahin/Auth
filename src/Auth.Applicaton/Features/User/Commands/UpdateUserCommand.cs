using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Constants;
using Auth.Domain.Entities.User;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;

namespace Auth.Applicaton.Features.User.Commands;
[RequirePermission(Permissions.UserUpdate)]
public class UpdateUserCommand : BaseRequest
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100).WithMessage("First name cannot exceed 100 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");
    }
}

public class UpdateUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork) : IRequestHandler<UpdateUserCommand, Result>
{
    public async Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (user is null)
            return Result.Failure("Kullanıcı bulunamadı!");

        var emailExist = await userRepository.AnyAsync(x => x.Email == request.Email && x.Id != request.Id, cancellationToken);
        if (emailExist)
            return Result.Failure("Email başka bir kullanıcı tarafından alınmıştır!");

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Email = request.Email;
        user.UpdatedDate = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync();
        return Result.Success("Güncelleme işlemi başarılı!");

    }
}
