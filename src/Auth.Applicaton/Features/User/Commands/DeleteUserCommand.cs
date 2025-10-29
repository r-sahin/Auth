using Auth.Applicaton.Attributes;
using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Constants;
using Auth.Domain.Entities.User;
using Auth.Domain.Results;
using MediatR;

namespace Auth.Applicaton.Features.User.Commands;

[RequirePermission(Permissions.UserDelete)]
public class DeleteUserCommand : BaseRequest
{
    public Guid Id { get; set; }
}

public class DeleteUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork) : IRequestHandler<DeleteUserCommand, Result>
{
    public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (user is null)
            return Result.Failure("Kullanıcı bulunamadı!");

        user.IsDeleted = true;
        user.UpdatedDate = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync();
        return Result.Success("Kullanıcı silme işlemi başarılı!");

    }
}
