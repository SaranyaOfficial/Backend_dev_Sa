using Microsoft.AspNetCore.Http;
using QuiltTracker.Shared.ViewModel;

namespace QuitTracker.Service.IServices
{
    public interface IUserGuideService
    {
        Task<IEnumerable<Document>> GetUserGuidelst();
        Task<BaseViewModel> UploadUserGuide(IFormFile file);
        Task<BaseViewModel> DownloadUserGuide(int seriesId);
        Task<BaseViewModel> RemoveUserGuide(int seriesId);
    }
}
