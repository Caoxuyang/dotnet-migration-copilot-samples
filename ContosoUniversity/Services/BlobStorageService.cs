using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Identity;
using Microsoft.AspNetCore.Http;

namespace ContosoUniversity.Services
{
    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;

        public BlobStorageService(IConfiguration configuration)
        {
            var endpoint = configuration["AzureStorageBlob:Endpoint"];
            _containerName = configuration["AzureStorageBlob:ContainerName"] ?? "teaching-materials";
            
            if (string.IsNullOrEmpty(endpoint))
            {
                throw new InvalidOperationException("AzureStorageBlob:Endpoint configuration is required");
            }

            // Create BlobServiceClient using DefaultAzureCredential (Managed Identity)
            _blobServiceClient = new BlobServiceClient(new Uri(endpoint), new DefaultAzureCredential());
        }

        public async Task<string> UploadFileAsync(IFormFile file, string fileName)
        {
            try
            {
                // Get container client and ensure container exists
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                await containerClient.CreateIfNotExistsAsync(PublicAccessType.None);

                // Get blob client
                var blobClient = containerClient.GetBlobClient(fileName);

                // Upload file with options
                var uploadOptions = new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders
                    {
                        ContentType = file.ContentType
                    }
                };

                using var stream = file.OpenReadStream();
                await blobClient.UploadAsync(stream, uploadOptions, overwrite: true);

                // Return the blob URL
                return blobClient.Uri.ToString();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to upload file to blob storage: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteFileAsync(string fileName)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                var blobClient = containerClient.GetBlobClient(fileName);
                
                var response = await blobClient.DeleteIfExistsAsync(DeleteSnapshotsOption.IncludeSnapshots);
                return response.Value;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to delete file from blob storage: {ex.Message}", ex);
            }
        }

        public async Task<string> GetFileUrlAsync(string fileName)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                var blobClient = containerClient.GetBlobClient(fileName);
                
                // Check if blob exists
                var exists = await blobClient.ExistsAsync();
                if (!exists.Value)
                {
                    return null;
                }

                // Return the blob URL
                return blobClient.Uri.ToString();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get file URL from blob storage: {ex.Message}", ex);
            }
        }

        public async Task<bool> FileExistsAsync(string fileName)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
                var blobClient = containerClient.GetBlobClient(fileName);
                
                var response = await blobClient.ExistsAsync();
                return response.Value;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to check if file exists in blob storage: {ex.Message}", ex);
            }
        }
    }
}