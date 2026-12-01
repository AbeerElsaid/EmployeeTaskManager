namespace EmployeeTaskManager.Services;

public class FileService : IFileService
{
    private readonly IWebHostEnvironment _environment;
    public FileService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }
    public async Task<string?> UploadFileAsync(IFormFile? file, string folderName)
    {
        if (file == null || file.Length == 0)
            return null;

        // Path: wwwroot/uploads/{folderName}
        string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", folderName);

        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        string uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return uniqueFileName;
    }

    public void DeleteFile(string? fileName, string folderName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return;

        string filePath = Path.Combine(_environment.WebRootPath, "uploads", folderName, fileName);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
