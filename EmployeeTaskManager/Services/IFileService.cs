namespace EmployeeTaskManager.Services;

public interface IFileService
{
    Task<string?> UploadFileAsync(IFormFile? file, string folderName);
    void DeleteFile(string? fileName, string folderName);
}
