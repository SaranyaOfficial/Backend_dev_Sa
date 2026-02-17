using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;

namespace QuitTracker.Service.IServices
{
    public interface ICustomerService
    {
        Task<IQueryable<Customer>> GetCustomersAsync(string searchBy = "", int companyId = 0, int? custGroupId = 0, bool isConsigned = false);
        Task<Customer> GetCustomerByIdAsync(int id);
        Task<Customer> AddCustomerAsync(AddCustomerViewModel model);
        Task<CustGroup> AddCustGroupAsync(AddCustGroupViewModel model);
        Task<Customer> DeleteCustomerAsync(int id);
        Task<bool> CustomerExists(int id);
        Task<IEnumerable<Customer>> GetAllCustomers(bool onlyOpenOrdersRequired = false, bool includeArchievedCustomers = false, bool fetchAvailableCustomersForGroup = false, int? custGroupId = 0);
        Task<IEnumerable<Customer>> GetCustomersByCustGroupId(int custGroupId);
        Task<List<int>> GetConsignedCustomer();
        Task<Customer> ArchiveCustomerAsync(int customerGroupId);
        Task<IEnumerable<Customer>> ListOfCustomerWithOrder(bool isConsigned = false, int? custGroupId = 0);
        Task<IEnumerable<GenericViewModel>> GetCustomersByCompanyId(int companyId, bool? isConsignedOnly, int? custGroupId = 0);
        Task<IEnumerable<Customer>> ListOfCustomerHaveUsers(int? custGroupId = 0);
        Task<List<GenericViewModel>> GetCustomerTypes();
        Task<List<CustGroupViewModel>> GetCustGroups(PagingParameters parameters);
        Task<CustGroupViewModel> GetCustGroup(int custGroupId);
        Task<bool> GetCustomerForOrder(string[] serialNumbers);

    }
}
