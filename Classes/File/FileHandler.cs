using CoracoesPeludos.Classes.File.Cloudinary;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Commands;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.File;

public class FileHandler(ICloudinaryService cloudinaryService, IFileRepository fileRepository)
    : Notifiable
{
    public async Task<ICommandResult?> UploadAndSaveAsync(IFormFile file, Guid entityId, EntityTypeEnum entityType)
    {
        var uploadResult = await cloudinaryService.UploadImageAsync(file, entityType.ToString());

        if (uploadResult is not { Error: null })
        {
            return new CommandResult(false, "Falha ao enviar o arquivo para o Cloudinary.", null);
        }

        var newFile = new FileClass
        {
            FileName = file.FileName,
            FileExtension = Path.GetExtension(file.FileName).ToLowerInvariant(),
            Url = uploadResult.SecureUri.AbsoluteUri,
            PublicId = uploadResult.PublicId,
            OngId = entityType == EntityTypeEnum.ONG ? entityId : (Guid?)null,
            AnimalId = entityType == EntityTypeEnum.ANIMAL ? entityId : (Guid?)null,
            LostFoundAnimalId = entityType == EntityTypeEnum.LOST_FOUND ? entityId : (Guid?)null,
        };

        try
        {
            var savedFile = await fileRepository.CreateAsync(newFile);
            return new CommandResult(true, "Arquivo enviado e salvo com sucesso.", savedFile);
        }
        catch (Exception ex)
        {
            AddNotification("Database", $"Falha ao salvar metadados do arquivo: {ex.Message}");
            return null;
        }
    }

    public async Task<FileClass?> CreateFileAsync(IFormFile file, Guid entityId, EntityTypeEnum entityType)
    {
        if (file == null || file.Length == 0)
        {
            return null;
        }

        try
        {
            var uploadResult = await cloudinaryService.UploadImageAsync(file, entityType.ToString());
            if (uploadResult is not { Error: null })
            {
                return null;
            }

            var newFile = new FileClass
            {
                FileName = file.FileName,
                FileExtension = Path.GetExtension(file.FileName)?.ToLowerInvariant(),
                Url = uploadResult.SecureUri?.AbsoluteUri,
                PublicId = uploadResult.PublicId,
                OngId = entityType == EntityTypeEnum.ONG ? entityId : null,
                AnimalId = entityType == EntityTypeEnum.ANIMAL ? entityId : null,
            };

            var savedFile = await fileRepository.CreateAsync(newFile);
            return savedFile;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task DeleteAsync(Guid fileId)
    {
        var file = await fileRepository.GetByIdAsync(fileId);
        if (file == null)
        {
            return;
        }

        await fileRepository.DeleteAsync(fileId);
    }
}
