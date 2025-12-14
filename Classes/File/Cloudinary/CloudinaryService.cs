using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

using Microsoft.Extensions.Options;

namespace CoracoesPeludos.Classes.File.Cloudinary;

public class CloudinaryService : ICloudinaryService
{
    private readonly CloudinaryDotNet.Cloudinary _cloudinary;
    private readonly CloudinarySettings _cloudinarySettings;

    public CloudinaryService(IOptions<CloudinarySettings> cloudinarySettings)
    {
        _cloudinarySettings = cloudinarySettings.Value;

        var account = new Account(
            _cloudinarySettings.CloudName,
            _cloudinarySettings.ApiKey,
            _cloudinarySettings.ApiSecret
        );

        _cloudinary = new CloudinaryDotNet.Cloudinary(account);
    }

    // =========================================
    //               UPLOAD
    // =========================================
    public async Task<ImageUploadResult?> UploadImageAsync(IFormFile file, string folderName)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            await using var stream = file.OpenReadStream();

            var uploadParams = new ImageUploadParams()
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folderName,
                Transformation = new Transformation()
                    .Quality("auto")
                    .FetchFormat("auto")
            };

            var result = await _cloudinary.UploadAsync(uploadParams);

            return result;
        }
        catch (Exception ex)
        {
            // Aqui você pode logar se tiver logger
            Console.WriteLine($"Erro ao enviar imagem ao Cloudinary: {ex.Message}");
            return new ImageUploadResult
            {
                Error = new Error
                {
                    Message = $"Erro ao enviar imagem: {ex.Message}"
                }
            };
        }
    }

    // =========================================
    //               DELETE
    // =========================================
    public async Task<DeletionResult?> DeleteFileAsync(string publicId)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(publicId))
            {
                return null;
            }

            var deleteParams = new DeletionParams(publicId);

            var result = await _cloudinary.DestroyAsync(deleteParams);

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao excluir imagem do Cloudinary: {ex.Message}");
            return new DeletionResult
            {
                Error = new Error
                {
                    Message = $"Erro ao excluir imagem: {ex.Message}"
                }
            };
        }
    }
}
