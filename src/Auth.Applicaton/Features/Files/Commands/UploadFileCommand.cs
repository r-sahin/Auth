using Auth.Applicaton.Common;
using Auth.Applicaton.Services;
using Auth.Domain.Results;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Auth.Applicaton.Features.Files.Commands;
public class UploadFileCommand : BaseRequest<FileUploadResult>
{
    public IFormFile File { get; set; } = null!;
    public string MediaType { get; set; } = string.Empty;
    public Guid? UploadedBy { get; set; }
}
public class UploadFileCommandValidator : AbstractValidator<UploadFileCommand>
{
    public UploadFileCommandValidator()
    {
        RuleFor(x => x.File)
            .NotNull().WithMessage("File is required");

        RuleFor(x => x.MediaType)
            .NotEmpty().WithMessage("Media type is required")
            .Must(x => new[] { "image", "video", "audio", "document" }.Contains(x))
            .WithMessage("Invalid media type");
    }
}

public class UploadFileCommandHandler(IFileService fileService) : IRequestHandler<UploadFileCommand, Result<FileUploadResult>>
{
    public async Task<Result<FileUploadResult>> Handle(UploadFileCommand request, CancellationToken cancellationToken)
    {
        return await fileService.UploadFileAsync(request.File, request.MediaType, request.UploadedBy);
    }
}
