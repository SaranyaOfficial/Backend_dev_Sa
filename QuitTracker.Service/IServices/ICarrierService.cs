using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Shared.ViewModel.Customer;

namespace QuitTracker.Service.IServices
{
    public interface ICarrierService
    {
        //Task<IQueryable<Carrier>> GetCarriersAsync(int customerId, string searchBy = "");
        Task<IQueryable<Carrier>> GetCarriersAsync(int customerGroupId, string? sortByColumn, bool SortDescendingOrder = false, string searchBy = "");
        Task<Carrier> GetCarrierByIdAsync(int id);
        Task<Carrier> AddCarrier(AddCarrierViewModel model, bool allowDefaultUpdate);
        Task<Carrier> DeleteCarrierAsync(int id);
        Task<bool> CarrierExists(int id);
        Task<IEnumerable<Carrier>> GetPreferredCarriersByCustomerId(int? customerGroupId);
        Task<IEnumerable<Carrier>> GetPreferredCarriersByCustomerGroupId(int? customerGroupId);
        Task<IEnumerable<Carrier>> GetPreferredCarriersByOrderNumber(string orderNumber);

    }
}
