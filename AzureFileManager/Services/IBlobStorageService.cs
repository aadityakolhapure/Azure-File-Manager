using AzureFileManager.Models;

namespace AzureFileManager.Services
{
    public interface IBlobStorageService
    {
        Task<List<ContainerModel>> GetContainersAsync();

        Task CreateContainerAsync(string containerName);

        Task DeleteContainerAsync(string containerName);

        Task UploadFileAsync(string containerName,
                     IFormFile file);
        Task<List<BlobFileModel>> GetBlobFile(string containerName);

        Task DeleteFileAsync(string containerName, string fileName);
    }
}
