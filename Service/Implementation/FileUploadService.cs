using Service.Interface;

namespace Service.Implementation;

public class FileUploadService : IFileUploadService
{
    public async Task<string> UploadFileAsync(byte[] fileBytes, string originalFileName, string folder)
    {
        var uploadsFolder = Path.Combine("wwwroot", "uploads", folder);
        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(originalFileName)}";
        await File.WriteAllBytesAsync(Path.Combine(uploadsFolder, fileName), fileBytes);

        return $"/uploads/{folder}/{fileName}";
    }

    public void DeleteFile(string? url)
    {
        if (string.IsNullOrEmpty(url) || !url.StartsWith("/uploads/")) return;

        var path = Path.Combine("wwwroot", url.TrimStart('/'));
        if (File.Exists(path)) File.Delete(path);
    }
}
