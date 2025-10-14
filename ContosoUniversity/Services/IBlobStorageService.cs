using Microsoft.AspNetCore.Http;

namespace ContosoUniversity.Services
{
    public interface IBlobStorageService
    {
        Task<string> UploadFileAsync(IFormFile file, string fileName);
        Task<bool> DeleteFileAsync(string fileName);
        Task<string> GetFileUrlAsync(string fileName);
        Task<bool> FileExistsAsync(string fileName);
    }
}