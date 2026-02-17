using QuiltTracker.Data.Model;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.DistributionList;

namespace QuitTracker.Service.IServices
{
    public interface IDistributionService
    {

        Task<IQueryable<DistributionList>> GetDistributionListsAsync(string? role, int custGroupId, PagingParameters parameters);
        Task<DistributionList> GetDistributionListByIdAsync(int id,int userId);
        Task<DistributionList> AddDistributionListAsync(AddDistributionListViewModel model, int userId);
        Task<DistributionList> DeleteDistributionListAsync(int id, int userId);
        Task<bool> DistributionListExists(int id);
        Task<IEnumerable<EmailScenario>> GetEmailScenariosAsync();
        Task<EmailScenario> GetEmailScenarioByIdAsync(int id);
        Task<bool> AddMailReplenishedOrder(ReplenishedOrderModel model);
    }
}
