using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuitTracker.Service.IServices
{
    public interface ICustGroupService
    {
        Task<PagedResponseModel<List<CustGroupViewModel>>> GetCustGroupsAsync(PagingParameters parameters, int? custGroupId = 0, bool isConsigned = false);
        Task<CustGroupViewModel> GetCustGroup(int custGroupId);
        Task<List<CustomerListViewModel>> GetAllCustGroups(bool onlyOpenOrdersRequired = false, bool includeArchievedCustomers = false, bool fetchAvailableCustomersForGroup = false, int? custGroupId = 0);
        Task<List<int>> GetConsignedCustGroups();
        Task<IEnumerable<CustGroup>> ListOfCustGroupsWithOrder(bool isConsigned = false, int? custGroupId = 0);
        Task<IEnumerable<CustGroup>> ListOfCustGroupHaveUsers(int? custGroupId = 0);
        Task<bool> ArchiveCustomerGroupAsync(int customerGroupId);
        //Task<CustGroup> AddCustGroupAsync(AddCustGroupViewModel model);
        Task<bool> CustGroupExists(int id);
        Task<CustGroup> EditCustomCustGroupAsync(AddCustomerViewModel model);
    }
}
