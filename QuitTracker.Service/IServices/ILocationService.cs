using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;

namespace QuitTracker.Service.IServices
{
    public interface ILocationService
    {
        Task<IEnumerable<Location>> GetLocationsAsync(int customerId, string searchBy = "", int locationypeId = 0);
        Task<IEnumerable<Location>> GetLocationsByCustGroupIdAsync(int custGroupId, string? sortByColumn, bool SortDescendingOrder = false, string searchBy ="", int locationTypeId = 0);
        Task<Location> AddLocationAsync(AddLocationViewModel model);
        Task<Location> GetLocationByIdAsync(int id);
        Task<Location> DeleteLocationAsync(int id);
        Task<bool> LocationExists(int id);
        Task<IEnumerable<Location>> GetAllLocations();
        Task<IEnumerable<Location>> GetLocationsByCustomerId(int customerGroupId, int? locationTypeId = 0, bool allFFLocationsRequired = false);
        Task<IEnumerable<Location>> GetLocationsByOrderId(int orderId);
        Task<IEnumerable<Location>> GetConsignedLocations();
        Task<IEnumerable<Location>> GetLocationsByCustomerIdForCompanyUser(int userId, bool isReturnToCustomer, int custGroupId = 0, bool selfLocationRequired = false);
        Task<IEnumerable<Location>> GetLocationsByLocationType(int[] locationIds);
        Task<IEnumerable<Location>> GetLocationsByRegion(int regionId);
        Task<IEnumerable<Location>> GetServiceCenterLocations();
        Task<IEnumerable<Location>> GetLocationsByCustGroup(int custGroupId);
        Task<IEnumerable<Location>> GetLocationsByCustomerGroupId(int customerGroupId, int? locationTypeId = 0);
        Task<IEnumerable<Location>> GetLocationsForCustomerGroupAsync(int custGroupId, string searchBy = "");
        Task<BaseViewModel> GetUserLocations(int userId, string userRole, bool onlyConsignedRequired = false, bool onlyCustomerRequired = false, bool addMoreInfo = false);
    }
}
