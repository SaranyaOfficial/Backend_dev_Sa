namespace QuiltTracker.Shared.ViewModel
{
    public class PagingParameters
    {
        protected const int maxPageSize = 10000;
        public string? SortByColumn { get; set; }
        public bool SortDescendingOrder { get; set; } = false;
        private string _searchBy { get; set; } = "";
        public string SearchBy
        {
            get
            {
                return _searchBy;
            }
            set
            {
                _searchBy = string.IsNullOrWhiteSpace(value) ? "" : value;
            }
        }
        public int PageNumber { get; set; } = 1;

        private int _pageSize = 10;
        public int PageSize
        {
            get
            {
                return _pageSize;
            }
            set
            {
                _pageSize = (value > maxPageSize) ? maxPageSize : value;
            }
        }
    }

    public class UserFilterParameters : PagingParameters
    {
        public int RoleId { get; set; }
        public int LocationId { get; set; }
    }

    public class OrdersPagingParameters : PagingParameters
    {
        private int _pageSize = 3;
        public int PageSize
        {
            get
            {
                return _pageSize;
            }
            set
            {
                _pageSize = (value > maxPageSize) ? maxPageSize : value;
            }
        }
    }

    public class LocationParameters : PagingParameters
    {
        public int LocationTypeId { get; set; }
    }
    public class InventoryListFilterParameters : PagingParameters
    {
        public string? CustomerNumber { get; set; }
        public string? CustomerName { get; set; }
        public string? OrderNumber { get; set; }
        public string? QuiltSerialNumber { get; set; }
        public string? PalletSerialNumber { get; set; }
        public int QuiltStatusId { get; set; }
        public int LocationId { get; set; }
        public DateTime? ShipDate { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public string? PartNumber { get; set; }

    }

    public class InventoryDetailsFilterParameters : PagingParameters
    {
        public string? QuiltSerialNumber { get; set; }
        public int QuiltStatusId { get; set; }
        public int LocationId { get; set; }
        public DateTime? ShipDate { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public string? PalletSerialNumber { get; set; }
        public int? PartNumberId { get; set; }
        public string? OrderNumber { get; set; }
        public string? OrderNickName { get; set; }

    }

    public class ReportDetailsFilterParameters : PagingParameters
    {
        public List<int> CustomerGroupIds { get; set; }
        public DateTime? StartDate { get; set; } = DateTime.MinValue;
        public DateTime? EndDate { get; set; } = DateTime.Now.Date;

    }

    public class ShipmentFilterParameters : PagingParameters
    {
        public string? OrderNumber { get; set; }
        public string? QuiltSerialNumber { get; set; }
        public string? ShipmentNumber { get; set; }
        public string? BillOfLadingNumber { get; set; }
        public int SourceId { get; set; }
        public int DestinationId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsInternalTransfer { get; set; }

    }

    public class QuiltParameters : PagingParameters
    {
        public int CustomerGroupId { get; set; }
        public int[] LocationIds { get; set; }
        public int ReportType { get; set; }
        public int OrderType { get; set; }
        public int InputReportType { get; set; }
        public int OutputReportType { get; set; }
        public DateTime StartDate { get; set; } = DateTime.MinValue;
    }

    public class QuiltUsageParameters : PagingParameters
    {
        public string QuiltSerialNumber { get; set; } = string.Empty;
        public int QuiltStatusId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CustomerId { get; set; }
        public int OrderId { get; set; }
        public int PartNumberId { get; set; }
        public string PartNumber { get; set; }
        public int? CustGroupId { get; set; }

    }

    public class FeedbackParameters : PagingParameters
    {
        public int CustGroupId { get; set; }
        public int[] LocationIds { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class OrdersParameters : PagingParameters
    {
        public int QuiltId { get; set; }
        public int CustomerGroupId { get; set; }
        public string? OrderNumber { get; set; }
        public string? ShipmentNumber { get; set; }
    }

    public class LogInHistoryParameters : PagingParameters
    {
        public string? SearchBy { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? CustGroupId { get; set; }
    }

    public class OrdersByCompanyCustomerParameters
    {
        public int CompanyId { get; set; }
        public int CustomerId { get; set; }
    }

    public class InStockFilterParameters : PagingParameters
    {
        public int LocationId { get; set; }
    }

    public class LocationThresholdParameters
    {
        public int ThresholdId { get; set; }
    }

    public class LocationThresholdModel
    {
        public int Id { get; set; }
        public int InventoryId { get; set; }
        public int? LocationId { get; set; }
        public int ThresholdValue { get; set; }
        public int Quantity { get; set; }
    }

    public class CustomerLocationThresholdParameters
    {
        public int CustomerGroupId { get; set; }
    }

    public class ThresholdValueModel
    {
        public int ThresholdId { get; set; }
        public int? InventoryId { get; set; }
        public string? PartNumber { get; set; }
        public string? CustomerFacingDescription { get; set; }
        public int? LocationId { get; set; }
        public string? LocationName { get; set; }
        public int ThresholdValue { get; set; }
        public int ThresholdQuantity { get; set; }
        public int QuiltQuantity { get; set; }
        public bool IsAccepted { get; set; }
        public bool IsProcessed { get; set; }
    }
    public class LocationThresholdValueModel
    {
        public int Id { get; set; }
        public int? InventoryId { get; set; }
        public string? PartNumber { get; set; }
        public string? CustomerFacingDescription { get; set; }
        public int? LocationId { get; set; }
        public string? LocationName { get; set; }
        public int ThresholdValue { get; set; }
        public int Quantity { get; set; }
    }


}
