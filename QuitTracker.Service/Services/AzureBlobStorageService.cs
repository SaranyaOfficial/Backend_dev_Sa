using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;

namespace QuitTracker.Service.Services
{
    public class AzureBlobStorageService : IAzureBlobStorageService
    {
        private readonly AzureBlobSettings _azureBlobSettings;
        public AzureBlobStorageService(IOptions<AzureBlobSettings> azureBlobSettings)
        {
            _azureBlobSettings = azureBlobSettings.Value;
        }

        public async Task<bool> RemoveFileFromBlob(string fileName, string containerName)
        {
            try
            {
                BlobContainerClient container = new BlobContainerClient(_azureBlobSettings.ConnectionString, containerName);
                var blob = container.GetBlobClient(fileName);
                var success = blob.DeleteIfExists();
                return success.Value;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<string> StoreFileInBlob(string fileName, IFormFile file, string containerName)
        {
            try
            {
                BlobContainerClient container = new BlobContainerClient(_azureBlobSettings.ConnectionString, containerName);

                var blob = container.GetBlobClient(fileName);
                using (var fileStream = file.OpenReadStream())
                {
                    await blob.UploadAsync(fileStream, new BlobHttpHeaders { ContentType = file.ContentType });
                    return blob.Uri.ToString();
                }
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public async Task<List<BlobDTO>> StoreFilesInBlob(List<BlobDTO> blobDTOs, string containerName)
        {
            BlobContainerClient container = new BlobContainerClient(_azureBlobSettings.ConnectionString, containerName);
            List<Task> downloadTasks = new List<Task>();
            List<BlobDTO> uploadedDtos = new List<BlobDTO>();
            foreach (var blobDto in blobDTOs)
            {
                downloadTasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        await UploadFileToContainer(container, blobDto);
                        uploadedDtos.Add(blobDto);
                    }
                    catch (Exception e)
                    {

                    }
                }));
            }
            await Task.WhenAll(downloadTasks);
            return uploadedDtos;
        }

        private static async Task UploadFileToContainer(BlobContainerClient container, BlobDTO blobDto)
        {
            byte[] data;
            await using (var target = new MemoryStream())
            {
                blobDto.File.CopyTo(target);
                data = target.ToArray();
                BlobClient cloudBlockBlob = container.GetBlobClient(blobDto.Name);
                target.Position = 0;
                await cloudBlockBlob.UploadAsync(target);
                blobDto.Url = cloudBlockBlob.Uri.ToString();
            }
        }

        public async Task<BlobDTO> UploadByteToContainer(BlobDTO blobDto, string containerName)
        {
            BlobContainerClient container = new BlobContainerClient(_azureBlobSettings.ConnectionString, containerName);
            await using (var target = new MemoryStream(blobDto.Content))
            {
                try
                {
                    BlobClient cloudBlockBlob = container.GetBlobClient(blobDto.Name);
                    target.Position = 0;
                    await cloudBlockBlob.UploadAsync(target);
                    blobDto.Url = cloudBlockBlob.Uri.ToString();
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
            return blobDto;
        }

        public async Task<BlobDTO> GetFileFromBlob(Document document, string containerName)
        {
            BlobContainerClient container = new BlobContainerClient(_azureBlobSettings.ConnectionString, containerName);
            var blob = container.GetBlobClient(document.DocumentName);
            if (await blob.ExistsAsync())
            {
                var a = await blob.DownloadContentAsync();
                return new BlobDTO()
                {
                    Content = a.Value.Content.ToArray(),
                    Name = document.OriginalFileName, //TODO Update: Need to use original file name here 
                    ContentType = a.Value.Details.ContentType
                };
            }
            else
                return null;
        }

    }
}
