using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuiltTracker.Data;
using QuiltTracker.Data.Model;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class UserGuideService : IUserGuideService
    {
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;
        private readonly IAzureBlobStorageService _azureBlobStorageService;
        private readonly AzureBlobSettings _azureBlobSettings;
        private readonly string _containerName;

        public UserGuideService(QTDBContext dbContext, BaseViewModel baseViewModel, IAzureBlobStorageService azureBlobStorageService, IOptions<AzureBlobSettings> azureBlobSettings)
        {
            _dbContext = dbContext;
            _baseViewModel = baseViewModel;
            _azureBlobStorageService = azureBlobStorageService;
            _azureBlobSettings = azureBlobSettings.Value;
            _containerName = _azureBlobSettings.ContainerName;
        }

        public async Task<IEnumerable<Document>> GetUserGuidelst()
        {
            try
            {
                var guideLst = await (from s in _dbContext.Document
                                      join sa in _dbContext.HelpDocumentMapping on s.Id equals sa.DocumentId
                                      select s).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return guideLst;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null!;
            }
        }

        public async Task<BaseViewModel> UploadUserGuide(IFormFile file)
        {
            try
            {
                var fileType = file.FileName.Split(".").ElementAt(1);
                if (fileType == "pdf" || fileType == "doc" || fileType == "mp4" || fileType == "docx")
                {
                    var fileName = GetFileName(file);
                    var filePath = await SaveFileOnAzure(file, fileName, _containerName);
                    var document = CreateDocument(file, fileName, filePath);
                    _baseViewModel.ChangeState("File Uploaded Successfully!", System.Net.HttpStatusCode.OK, document.Id, document);
                    return _baseViewModel;
                }
                else
                {
                    _baseViewModel.ChangeState("File Type Not Allowed", HttpStatusCode.BadRequest);
                    return _baseViewModel;                    
                }

            }
            catch
            {
                _baseViewModel.ChangeState("Something went wrong. Please try again later.", HttpStatusCode.InternalServerError);
                return _baseViewModel;
                
            }
        }

        public string GetFileName(IFormFile file)
        {
            return Guid.NewGuid() + "_" + file.FileName.Trim().Replace(" ", "_");
        }

        private async Task<string> SaveFileOnAzure(IFormFile file, string fileName, string containerName)
        {
            string path = await _azureBlobStorageService.StoreFileInBlob(fileName, file, containerName);
            return path;
        }

        private Document CreateDocument(IFormFile file, string fileName, string filePath)
        {
            var arr = file.FileName.Split(".");
            var doc = new Document()
            {
                DocumentName = fileName,
                DocumentPath = filePath,
                DocumentExtension = arr.Length > 1 ? arr[arr.Length - 1] : "",
                DocumentSize = file.Length.ToString(),
                DocumentType = file.ContentType,
                OriginalFileName = file.FileName
            };

            _dbContext.Document.Add(doc);
            _dbContext.SaveChanges();
            if (doc.Id > 0)
            {
                var mapping = new HelpDocumentMapping()
                {
                    DocumentId = doc.Id
                };
                _dbContext.HelpDocumentMapping.Add(mapping);
                _dbContext.SaveChanges();
                if (mapping.Id > 0)
                {
                    _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, "have to add");
                }
                else
                {
                    _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                }
            }
            else
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
            }
            return doc;
        }

        public async Task<BaseViewModel> DownloadUserGuide(int documentId)
        {
            var series = _dbContext.HelpDocumentMapping.FirstOrDefault(m => m.DocumentId == documentId);
            if (series == null) { _baseViewModel.ChangeState("Bad Request", HttpStatusCode.BadRequest); }
            else
            {
                var doc = _dbContext.Document.FirstOrDefault(m => m.Id == documentId);
                if (doc != null && doc.DocumentName != null)
                {
                    var blobDto = await _azureBlobStorageService.GetFileFromBlob(doc, _containerName);
                    if (blobDto != null && blobDto.Content != null)
                    {
                        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, blobDto.Content);
                    }
                    else
                    {
                        _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                    }
                }
            }
            return _baseViewModel;
        }

        public async Task<BaseViewModel> RemoveUserGuide(int documentId)
        {
            try
            {
                var series = _dbContext.HelpDocumentMapping.FirstOrDefault(m => m.DocumentId == documentId);
                if (series == null) { _baseViewModel.ChangeState("Bad Request", HttpStatusCode.BadRequest); }
                else
                {
                    var qrDoc = _dbContext.Document.FirstOrDefault(m => m.Id == documentId);
                    if (qrDoc != null && qrDoc.DocumentName != null)
                    {
                        await _azureBlobStorageService.RemoveFileFromBlob(qrDoc.DocumentName, _containerName);
                        _dbContext.HelpDocumentMapping.Remove(series);
                        _dbContext.SaveChanges();
                        _dbContext.Document.Remove(qrDoc);
                        _dbContext.SaveChanges();
                        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                    }
                    else
                    {
                        _baseViewModel.ChangeState("User Guide not available.", HttpStatusCode.BadRequest);
                    }
                }
            }
            catch (Exception)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
            }
            return _baseViewModel;
        }


    }
}