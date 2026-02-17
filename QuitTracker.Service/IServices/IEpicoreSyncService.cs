using QuiltTracker.Shared.ViewModel.EpicoreModels;

namespace QuitTracker.Service.IServices
{
    public interface IEpicoreSyncService
    {
        Task<bool> SyncCustomerData();
        Task<bool> SyncCustomerGroupData();
        Task<bool> SyncShipToData();
        Task<bool> SyncOrderData();
        Task<bool> CreateSaleOrder(string url, AddSaleOrder saleOrder, int transferOrderId);
        Task<bool> AutomateTransferOrderReceipt(AutomateTransferReceiptModel receiptModel);
    }
}
