using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Common;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Data.Model.Order;
using QuiltTracker.Data.Model.Shipment;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Order;

namespace QuitTracker.Service.IServices
{
    public interface IGenericService
    {
        Task<IEnumerable<City>> GetCitiesAsync();
        Task<City> GetCityByIdAsync(int id);
        Task<City> GetCityByNameAsync(string name);
        Task<bool> CityExists(string name);
        Task<IEnumerable<Country>> GetCountriesAsync();
        Task<IEnumerable<State>> GetStateByCountryId(int countryId);
        Task<IEnumerable<State>> GetStatesAsync();
        Task<State> GetStateByIdAsync(int id);
        Task<IEnumerable<LocationType>> GetLocationTypesAsync();
        Task<IEnumerable<Continent>> GetContinentsAsync();
        Task<IEnumerable<OrderType>> GetOrderTypesAsync();
        Task<IEnumerable<OrderStatus>> GetOrderStatusesAsync();
        Task<List<MasterQuiltTypeViewModel>> GetQuiltTypesAsync();
        Task<List<MasterQuiltTypeViewModel>> GetQuiltTypesAndCustFacingDescAsync(string role, int userId, int orderTypeId);
        Task<IEnumerable<QuiltStatus>> GetQuiltStatusesAsync();
        Task<IEnumerable<QuiltStatus>> GetInActiveQuiltStatusesAsync();
        Task<IEnumerable<PalletStatus>> GetPalletStatusesAsync();
        Task<IEnumerable<QuiltStatus>> GetQuiltStatusesForReconcileAsync();
        Task<IEnumerable<ShipmentETA>> GetShipmentETAsAsync();
        Task<IEnumerable<ShipmentType>> GetShipmentTypesAsync();
        Task<IEnumerable<ReportType>> GetReportTypesAsync(string role);
       
        Task<IEnumerable<InventoryMappings>> GetPartNumbersAsync();

        Task<IEnumerable<InventoryMappings>> GetPartNumbersForAutomatedPalletAsync();
        Task<IEnumerable<CustGroup>> GetCustGroupsAsync(bool? customGroupRequired);
        Task<IEnumerable<CustGroup>> GetCustGroupsForGlobalAdminAsync(int custGroupId);
        Task<IEnumerable<CountryViewModel>> GetCompaniesAsync();
        Task<IEnumerable<InventoryMappings>> GetCustomerFacingAsync(int customerId);
        Task<IEnumerable<GenericViewModel>> GetOrderNickName(int customerId);
        Task<IEnumerable<GenericViewModel>> GetOrderNickNameFilter(int custGroupId);
        Task<BaseViewModel> AddOrderNickName(OrderNickNameModel orderNickNameModel, int customerId);

    }
}
