
namespace Business.Services;

public class FileService
{
    private static string uploadDirectory = "/home/abdullah/Downloads/";
    
    public static async Task<string> SaveImageAsync(Stream fileStream, string originalFileName, long fileSize)
    {
        if (fileStream == null || fileSize <= 0)
            throw new ArgumentException("File is empty.");

        string extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        Directory.CreateDirectory(uploadDirectory);

        string uniqueFileName = $"{Guid.NewGuid()}{extension}";
        string fullPath = Path.Combine(uploadDirectory, uniqueFileName);

        await using FileStream destination = new FileStream(fullPath, FileMode.Create);
        await fileStream.CopyToAsync(destination);

        return uniqueFileName;
    }
    
    public static (FileStream ImageStream, string MimeType) LoadImage(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is empty.");

        string fullPath = Path.Combine(uploadDirectory, fileName);

        if (!File.Exists(fullPath))
            throw new FileNotFoundException("File does not exist.", fileName);

        FileStream imageStream = File.OpenRead(fullPath);
        string mimeType = GetMimeType(Path.GetExtension(fullPath));

        return (imageStream, mimeType);
    }

    private static string GetMimeType(string extension)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };
    }
}