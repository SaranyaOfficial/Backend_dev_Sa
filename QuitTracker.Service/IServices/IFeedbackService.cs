using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Feedback;

namespace QuitTracker.Service.IServices
{
    public interface IFeedbackService
    {
        Task<bool?> AddFeedback(UserFeedbackViewModel model, int userId, string role);
        Task<PagedList<UserFeedbackModel>> GetUserFeedbackAsync(FeedbackParameters parameters);
    }
}
