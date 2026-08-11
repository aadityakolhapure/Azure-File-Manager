using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using AzureFileManager.Models;

namespace AzureFileManager.Services
{
    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;

        public BlobStorageService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("AzureStorage");
            _blobServiceClient = new BlobServiceClient(connectionString);
        }

        public async Task<List<ContainerModel>> GetContainersAsync()
        {
            List<ContainerModel> container = new();

            await foreach (var item in _blobServiceClient.GetBlobContainersAsync())
            {
                container.Add(new ContainerModel
                {
                    ContainerName = item.Name
                });
            }

            return container;
        }

        public async Task CreateContainerAsync(string containerName)
        {
            try
            {
                BlobContainerClient containerClient =
                    _blobServiceClient.GetBlobContainerClient(containerName);

                await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);
            }
            catch (Azure.RequestFailedException ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task DeleteContainerAsync(string containerName)
        {
            BlobContainerClient containerClient =
                _blobServiceClient.GetBlobContainerClient(containerName);

            await containerClient.DeleteIfExistsAsync();
        }

        //public async Task UploadFileAsync(string containerName,IFormFile formFile)
        //{
        //    //below two lines are written so that azure point to the container and create it if not exists
        //    BlobContainerClient container = _blobServiceClient.GetBlobContainerClient(containerName);
        //    await container.CreateIfNotExistsAsync();

        //    //we create blob client to point to the file we want to upload in the container
        //    BlobClient blobClient = container.GetBlobClient(formFile.FileName);

        //    //we open the file stream and upload it to the blob storage. stream converts the file into a format that can be uploaded to the blob storage[bytes]
        //    using Stream stream = formFile.OpenReadStream();

        //    //this uploads stream to the blob storage. overwrite: true means if the file already exists in the container, it will be overwritten
        //    await blobClient.UploadAsync(stream, overwrite: true);
        //}


        public async Task UploadFileAsync(string containerName, IFormFile formFile)
        {
            BlobContainerClient container =
                _blobServiceClient.GetBlobContainerClient(containerName);

            Console.WriteLine("Container: " + containerName);

            BlobClient blobClient =
                container.GetBlobClient(formFile.FileName);

            Console.WriteLine("Blob: " + formFile.FileName);

            using Stream stream = formFile.OpenReadStream();

            await blobClient.UploadAsync(stream, overwrite: true);

            Console.WriteLine("Upload Finished");
        }

        public async Task<List<BlobFileModel>> GetBlobFile(string containerName)
        {
            List<BlobFileModel> blobfile = new();

            BlobContainerClient container =
                _blobServiceClient.GetBlobContainerClient(containerName);

            await foreach (BlobItem item in container.GetBlobsAsync())
            {
                BlobClient blobClient = container.GetBlobClient(item.Name);
                blobfile.Add(new BlobFileModel
                {
                    FileName = item.Name,
                    Size = item.Properties.ContentLength ?? 0,
                    UploadedOn = item.Properties.CreatedOn?.DateTime ?? DateTime.MinValue,
                    Url = blobClient.Uri.ToString()
                });
            }

            return blobfile;
        }

        public async Task DeleteFileAsync(string containerName, string fileName)
        {
            BlobContainerClient blobContainer = _blobServiceClient.GetBlobContainerClient(containerName);

            BlobClient blobClient = blobContainer.GetBlobClient(fileName);

            await blobClient.DeleteIfExistsAsync();
        }
    }
}
