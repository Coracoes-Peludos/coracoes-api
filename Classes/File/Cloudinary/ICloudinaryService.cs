using CloudinaryDotNet.Actions;

namespace CoracoesPeludos.Classes.File.Cloudinary;

public interface ICloudinaryService
{
    Task<ImageUploadResult?> UploadImageAsync(IFormFile file, string folderName);
    Task<DeletionResult?> DeleteFileAsync(string publicId);
}
