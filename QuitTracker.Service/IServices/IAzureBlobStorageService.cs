using Microsoft.AspNetCore.Http;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuitTracker.Service.IServices
{
    public interface IAzureBlobStorageService
    {
        Task<string> StoreFileInBlob(string fileName, IFormFile file, string container);
        Task<List<BlobDTO>> StoreFilesInBlob(List<BlobDTO> blobDTOs, string containerName);
        Task<bool> RemoveFileFromBlob(string fileName, string container);
        Task<BlobDTO> GetFileFromBlob(Document document, string containerName);
        Task<BlobDTO> UploadByteToContainer(BlobDTO blobDto, string containerName);
    }
}
