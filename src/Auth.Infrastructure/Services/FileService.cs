using Auth.Applicaton.Services;
using Auth.Domain.Entities.FileUpload;
using Auth.Domain.Options;
using Auth.Domain.Results;
using Auth.Infrastructure.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp; // Add this line
using SixLabors.ImageSharp.Processing; // You will likely need this as well for the Mutate method
using Image = SixLabors.ImageSharp.Image;

namespace Auth.Infrastructure.Services;
public sealed class FileService(AppDbContext context, IOptions<FileUploadOptions> options, ILogger<FileService> logger, IServiceScopeFactory serviceScopeFactory, IUnitOfWork unitOfWork) : IFileService
{
    public async Task<Result<FileUploadResult>> UploadFileAsync(IFormFile file, string mediaType, Guid? uploadedBy = null)
    {
        if (file == null || file.Length == 0)
            return Result.Failure<FileUploadResult>("Dosya gerekli!");


        var validation = ValidateFile(file, mediaType);
        if (!validation.IsSuccess)
            return Result.Failure<FileUploadResult>(validation.Message);

        try
        {

            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var storedFileName = $"{Guid.NewGuid()}{fileExtension}";
            var relativePath = Path.Combine(mediaType, DateTime.UtcNow.ToString("yyyy"), DateTime.UtcNow.ToString("MM"));
            var fullPath = Path.Combine(options.Value.StoragePath, relativePath);
            var filePath = Path.Combine(fullPath, storedFileName);


            Directory.CreateDirectory(fullPath);


            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }


            var fileUpload = new FileUpload
            {
                OriginalFileName = file.FileName,
                StoredFileName = storedFileName,
                FilePath = Path.Combine(relativePath, storedFileName),
                ContentType = file.ContentType,
                FileSize = file.Length,
                MediaType = mediaType,
                Status = "uploaded",
                UploadedBy = uploadedBy
            };

            context.FileUploads.Add(fileUpload);
            await unitOfWork.SaveChangesAsync();


            _ = Task.Run(async () => await ProcessFileInBackground(fileUpload.Id));

            var result = new FileUploadResult
            {
                FileId = fileUpload.Id,
                FileName = fileUpload.OriginalFileName,
                FilePath = fileUpload.FilePath,
                FileSize = fileUpload.FileSize,
                Status = fileUpload.Status
            };

            return Result.Success(result, "Dosya başarıyla yüklendi!");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{FileName} dosyası yüklenemedi", file.FileName);
            return Result.Failure<FileUploadResult>("Dosya yüklenirken bir hata oluştu");
        }
    }

    public async Task<Result<FileUploadResult>> UploadFileStreamAsync(Stream fileStream, string fileName, string contentType, string mediaType, Guid? uploadedBy = null)
    {
        if (fileStream == null || fileStream.Length == 0)
            return Result.Failure<FileUploadResult>("File stream gerekli!");


        var mediaTypeSettings = options.Value.MediaTypes.GetValueOrDefault(mediaType);
        if (mediaTypeSettings != null && fileStream.Length > mediaTypeSettings.MaxSize)
            return Result.Failure<FileUploadResult>($"Dosya boyutu {mediaType} için izin verilen maksimum boyutu aşıyor");

        try
        {
            var fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
            var storedFileName = $"{Guid.NewGuid()}{fileExtension}";
            var relativePath = Path.Combine(mediaType, DateTime.UtcNow.ToString("yyyy"), DateTime.UtcNow.ToString("MM"));
            var fullPath = Path.Combine(options.Value.StoragePath, relativePath);
            var filePath = Path.Combine(fullPath, storedFileName);

            Directory.CreateDirectory(fullPath);


            using (var outputStream = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(outputStream);
            }

            var fileUpload = new FileUpload
            {
                OriginalFileName = fileName,
                StoredFileName = storedFileName,
                FilePath = Path.Combine(relativePath, storedFileName),
                ContentType = contentType,
                FileSize = fileStream.Length,
                MediaType = mediaType,
                Status = "uploaded",
                UploadedBy = uploadedBy
            };

            context.FileUploads.Add(fileUpload);
            await unitOfWork.SaveChangesAsync();

            _ = Task.Run(async () => await ProcessFileInBackground(fileUpload.Id));

            var result = new FileUploadResult
            {
                FileId = fileUpload.Id,
                FileName = fileUpload.OriginalFileName,
                FilePath = fileUpload.FilePath,
                FileSize = fileUpload.FileSize,
                Status = fileUpload.Status
            };

            return Result.Success(result, "Dosya akışı ile başarıyla yüklendi");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{FileName} dosya akışı yüklenemedi", fileName);
            return Result.Failure<FileUploadResult>("Dosya yüklenirken bir hata oluştu");
        }
    }

    public async Task<Result> DeleteFileAsync(Guid fileId)
    {
        try
        {
            var file = await context.FileUploads.FindAsync(fileId);
            if (file == null)
                return Result.Failure("Silinecek dosya bulunamadı!");


            file.IsDeleted = true;
            file.UpdatedDate = DateTime.UtcNow;


            var fullPath = Path.Combine(options.Value.StoragePath, file.FilePath);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }


            if (!string.IsNullOrEmpty(file.ThumbnailPath))
            {
                var thumbnailFullPath = Path.Combine(options.Value.StoragePath, file.ThumbnailPath);
                if (File.Exists(thumbnailFullPath))
                {
                    File.Delete(thumbnailFullPath);
                }
            }

            await unitOfWork.SaveChangesAsync();
            return Result.Success("Dosya başarıyla silindi!");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{FileId} dosyası silinemedi", fileId);
            return Result.Failure("Dosya silinirken bir hata meydana geldi!");
        }
    }

    public async Task<Result<FileUpload>> GetFileAsync(Guid fileId)
    {
        try
        {
            var file = await context.FileUploads
                .Include(f => f.UploadedByUser)
                .FirstOrDefaultAsync(f => f.Id == fileId && !f.IsDeleted);

            if (file == null)
                return Result.Failure<FileUpload>("Dosya bulunamadı!");

            return Result.Success(file);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{FileId} dosyası alınamadı", fileId);
            return Result.Failure<FileUpload>("Dosya alınırken bir hata meydana geldi!");
        }
    }

    public async Task ProcessFileAsync(Guid fileId)
    {
        try
        {
            var file = await context.FileUploads.FindAsync(fileId);
            if (file == null)
                return;

            file.Status = "processing";
            await unitOfWork.SaveChangesAsync();

            var mediaTypeSettings = options.Value.MediaTypes.GetValueOrDefault(file.MediaType);
            if (mediaTypeSettings == null)
            {
                file.Status = "completed";
                file.ProcessedAt = DateTime.UtcNow;
                await unitOfWork.SaveChangesAsync();
                return;
            }

            var fullPath = Path.Combine(options.Value.StoragePath, file.FilePath);


            switch (file.MediaType)
            {
                case "image":
                    await ProcessImageAsync(file, fullPath, mediaTypeSettings);
                    break;
                case "video":
                    await ProcessVideoAsync(file, fullPath, mediaTypeSettings);
                    break;
                case "audio":
                    await ProcessAudioAsync(file, fullPath, mediaTypeSettings);
                    break;
            }

            file.Status = "completed";
            file.ProcessedAt = DateTime.UtcNow;
            await unitOfWork.SaveChangesAsync();

            logger.LogInformation("{FileId} dosya işleme işlemi tamamlandı", fileId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{FileId} dosyası işlenemedi", fileId);

            var file = await context.FileUploads.FindAsync(fileId);
            if (file != null)
            {
                file.Status = "failed";
                file.ProcessingError = ex.Message;
                file.ProcessedAt = DateTime.UtcNow;
                await unitOfWork.SaveChangesAsync();
            }
        }
    }

    private async Task ProcessFileInBackground(Guid fileId)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var fileService = scope.ServiceProvider.GetRequiredService<IFileService>();
        await fileService.ProcessFileAsync(fileId);
    }

    private async Task ProcessImageAsync(FileUpload file, string fullPath, MediaTypeSettings settings)
    {
        if (!settings.CreateThumbnail)
            return;

        try
        {
            using var image = await Image.LoadAsync(fullPath);


            var thumbnailSize = 300;
            image.Mutate(x => x.Resize(thumbnailSize, thumbnailSize, KnownResamplers.Lanczos3));

            var thumbnailFileName = $"thumb_{Path.GetFileNameWithoutExtension(file.StoredFileName)}.jpg";
            var thumbnailPath = Path.Combine(Path.GetDirectoryName(file.FilePath)!, "thumbnails");
            var thumbnailFullPath = Path.Combine(options.Value.StoragePath, thumbnailPath);

            Directory.CreateDirectory(thumbnailFullPath);
            var thumbnailFilePath = Path.Combine(thumbnailFullPath, thumbnailFileName);

            await image.SaveAsJpegAsync(thumbnailFilePath);

            file.ThumbnailPath = Path.Combine(thumbnailPath, thumbnailFileName);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "{FileId} numaralı resim için küçük resim oluşturulamadı", file.Id);
        }
    }

    private async Task ProcessVideoAsync(FileUpload file, string fullPath, MediaTypeSettings settings)
    {
        if (!settings.CreateThumbnail)
            return;

        try
        {

            logger.LogInformation("{FileId} numaralı video işleme burada uygulanacak", file.Id);
            await Task.Delay(100);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "{FileId} numaralı video işlenemedi", file.Id);
        }
    }

    private async Task ProcessAudioAsync(FileUpload file, string fullPath, MediaTypeSettings settings)
    {
        try
        {

            logger.LogInformation("{FileId} numaralı ses dosyası işleme burada uygulanacak", file.Id);
            await Task.Delay(100);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "{FileId} numaralı ses dosyası işlenemedi", file.Id);
        }
    }

    private Result ValidateFile(IFormFile file, string mediaType)
    {
        var mediaTypeSettings = options.Value.MediaTypes.GetValueOrDefault(mediaType);
        if (mediaTypeSettings == null)
            return Result.Failure($"Desteklenmeyen medya türü: {mediaType}");


        if (file.Length > mediaTypeSettings.MaxSize)
            return Result.Failure($"Dosya boyutu izin verilen maksimum boyutu aşıyor: {mediaTypeSettings.MaxSize / (1024 * 1024)} MB");


        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!mediaTypeSettings.AllowedExtensions.Contains(fileExtension))
            return Result.Failure($"Dosya uzantısı {fileExtension}, {mediaType} için izin verilmiyor");

        return Result.Success();
    }
}
