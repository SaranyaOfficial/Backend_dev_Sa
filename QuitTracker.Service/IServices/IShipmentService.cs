using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Shipment;

namespace QuitTracker.Service.IServices
{
    public interface IShipmentService
    {
        Task<ShipmentAllDetailViewModel> GetAllShipmentsAsync(ShipmentFilterParameters parameters, int userType, int userId = 0, int? custGroupId = 0);
        Task<ShipmentDetailByCustomerViewModel> GetShipmentsAsync(int pageNumber, int pageSize, ShipmentFilterParameters filterParameters, int userType, bool allDetailsRequired = true, int userId = 0, bool isInternalShipment = false, int custGroupId = 0);
        Task<bool> AddShipmentAsync(AddShipmentViewModel model, string userRole, int userId = 0, int custGroupId = 0);
        Task<bool> ReceiveShipmentAsync(ReceiveShipmentViewModel model, int userType, int userId = 0, int custGroupId = 0);
        Task<IList<int>> VerifyInventoryNumbers(string[] inventoryNumbers, int customerId, string orderNumber, bool isPallet, int userType, int userId = 0);
        Task<IEnumerable<QuiltMappings>> GetQuiltListByOrderNumberAsync(string orderNumber);
        //Task<IEnumerable<QuiltMappings>> GetAssignedQuiltByOrderNumberAsync(string orderNumber);
        Task<ShipmentDetailsViewModel> GetShipmentDetailsByOrderNumberAsync(int shipmentId);
        Task<bool> DeleteShipmentAsync(int shipmentId, int locationId, int companyId, int userType);
        Task SendShipmentETABreachMail();

        Task<OrderCustCompDetailViewModel> GetOrdersByCompanyCustomer(OrdersByCompanyCustomerParameters parameters);
        Task<List<CustomerModel>> GetConsignedCustomer();

        //Task<bool> AddShipmentWithOptionalCarrierAsync(AddShipmentViewModel model, string userRole, int userId = 0,int custGroupId = 0);

        Task<bool> AddShipmentWithOptionalCarrierAsync(AddShipmentViewModel model,string userRole,int userId = 0,int custGroupId = 0);

    }
}

