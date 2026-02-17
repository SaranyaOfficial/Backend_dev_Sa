namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class InventoryFilterParameters : PagingParameters
    {
        public int QuiltTypeId { get; set; }
        public int InventoryStatusId { get; set; }
        public int RetiredStatusId { get; set; }
        public string? QuiltSerialNumber { get; set; }
    }

    public class InventoryFilter : PagingParameters
    {
        public string? PartNumber { get; set; }
    }

    public class LocationFilter : PagingParameters
    {
        public int LocationId { get; set; }
    }

    public class InventoryFilterParametersForCompany
    {
        protected const int maxPageSize = 1000;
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
        //private string _searchBy { get; set; } = "";
        public string? SearchBy
        {
            get;

            set;
        }
        public string? PalletNumber { get; set; }
        public string? QuiltSerialNumber { get; set; }
        public string? Description { get; set; }
        // public bool IsConsignmentAdmin {  get; set; } 
        public int LocationId { get; set; }
        public string? SortByColumn { get; set; }
        public bool SortDescendingOrder { get; set; } = false;
        public bool IsAscending { get; set; } = true;
        public int InventoryStatusId { get; set; }
        public int QuiltTypeId { get; set; }
    }
}
