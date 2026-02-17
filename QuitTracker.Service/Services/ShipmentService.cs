using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Common;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.History;
using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Data.Model.Order;
using QuiltTracker.Data.Model.Shipment;
using QuiltTracker.Data.Model.User;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.EpicoreModels;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuiltTracker.Shared.ViewModel.Order;
using QuiltTracker.Shared.ViewModel.Shipment;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Data;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class ShipmentService : IShipmentService
    {
        private readonly QTDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;
        private readonly IMailService _mailService;
        private readonly IInventoryService _inventoryService;
        private readonly IEpicoreSyncService _epicoreSyncService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IParameterValidatorService _parameterValidator;

        public ShipmentService(QTDBContext dbContext, IMapper mapper, BaseViewModel baseViewModel, IMailService mailService, IInventoryService inventoryService, IEpicoreSyncService epicoreSyncService, IHttpContextAccessor httpContextAccessor, IParameterValidatorService parameterValidator)
        {
            this._dbContext = dbContext;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
            this._mailService = mailService;
            this._inventoryService = inventoryService;
            this._epicoreSyncService = epicoreSyncService;
            this._httpContextAccessor = httpContextAccessor;
            this._parameterValidator = parameterValidator;
        }

        public async Task<ShipmentAllDetailViewModel> GetAllShipmentsAsync(ShipmentFilterParameters filterParameters, int userType, int userId = 0, int? custGroupId = 0)
        {
            try
            {
                DateTime? startDate = filterParameters.StartDate;
                DateTime? endDate = filterParameters.EndDate;

                ShipmentAllDetailViewModel model = new();
                var custIds = new List<int>();
                var locationIds = new List<int>();

                if (!string.IsNullOrEmpty(filterParameters.OrderNumber))
                {
                    var order = await _dbContext.Orders
                        .Where(o => o.OrderNumber == filterParameters.OrderNumber && !o.isDeleted && o.Active)
                        .Select(o => o.CustomerId)
                        .FirstOrDefaultAsync();

                    if (order > 0) custIds.Add(order);
                }

                if (filterParameters.SourceId > 0) locationIds.Add(filterParameters.SourceId);
                if (filterParameters.DestinationId > 0) locationIds.Add(filterParameters.DestinationId);

                if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locationIds))
                    return null;

                List<int> customerIds = null;
                List<int> globalCustIds = new();

                if (userType == 5) // Consignment Users
                {
                    var locationId = await _dbContext.UserMappings
                        .Where(u => u.User.Id == userId)
                        .Select(u => u.LocationId)
                        .FirstOrDefaultAsync();

                    var consignedLocationIds = await _dbContext.Locations
                        .Where(l => l.IsConsigned && !l.isDeleted && l.Active &&
                                    (locationId == null || l.Id == locationId))
                        .Select(l => l.Id)
                        .ToListAsync();

                    customerIds = await _dbContext.Shipments
                        .Where(s => s.Active && !s.isDeleted &&
                            (consignedLocationIds.Count == 0 || consignedLocationIds.Contains(s.SourceId) || consignedLocationIds.Contains(s.DestinationId)) &&
                            (filterParameters.OrderNumber == null || (s.Order != null && s.Order.OrderNumber.Contains(filterParameters.OrderNumber))) &&
                            (filterParameters.BillOfLadingNumber == null || (s.PRONumber != null && s.PRONumber.Contains(filterParameters.BillOfLadingNumber))) &&
                            (filterParameters.ShipmentNumber == null || (s.ShipmentNumber != null && s.ShipmentNumber.Contains(filterParameters.ShipmentNumber))) &&
                            (filterParameters.SourceId == 0 || s.SourceId == filterParameters.SourceId) &&
                            (filterParameters.DestinationId == 0 || s.DestinationId == filterParameters.DestinationId) &&
                            (filterParameters.QuiltSerialNumber == null || s.ShipmentDetails.Any(sd => sd.Quilt.SerialNumber.Contains(filterParameters.QuiltSerialNumber))) &&
                            (!startDate.HasValue || s.ShippingDate >= startDate.Value) &&
                            (!endDate.HasValue || s.ShippingDate <= endDate.Value))
                        .Select(s => s.CustomerId)
                        .Distinct()
                        .ToListAsync();
                }
                else if (custGroupId > 0)
                {
                    globalCustIds = await _dbContext.CustomerGroupMappings
                        .Where(c => c.CustGroupId == custGroupId)
                        .Select(c => c.CustomerId)
                        .ToListAsync();
                }
                else
                {
                    var locationId = await _dbContext.UserMappings
                        .Where(u => u.User.Id == userId)
                        .Select(u => u.LocationId)
                        .FirstOrDefaultAsync();

                    customerIds = await _dbContext.Shipments
                        .Where(s => s.Active && !s.isDeleted &&
                            (locationId == 0 || s.SourceId == locationId || s.DestinationId == locationId) &&
                            (filterParameters.OrderNumber == null || (s.Order != null && s.Order.OrderNumber.Contains(filterParameters.OrderNumber))) &&
                            (filterParameters.BillOfLadingNumber == null || (s.PRONumber != null && s.PRONumber.Contains(filterParameters.BillOfLadingNumber))) &&
                            (filterParameters.ShipmentNumber == null || (s.ShipmentNumber != null && s.ShipmentNumber.Contains(filterParameters.ShipmentNumber))) &&
                            (filterParameters.SourceId == 0 || s.SourceId == filterParameters.SourceId) &&
                            (filterParameters.DestinationId == 0 || s.DestinationId == filterParameters.DestinationId) &&
                            (filterParameters.QuiltSerialNumber == null || s.ShipmentDetails.Any(sd => sd.Quilt.SerialNumber.Contains(filterParameters.QuiltSerialNumber))) &&
                            (!startDate.HasValue || s.ShippingDate >= startDate.Value) &&
                            (!endDate.HasValue || s.ShippingDate <= endDate.Value))
                        .Select(s => s.CustomerId)
                        .Distinct()
                        .ToListAsync();
                }

                //var custIdsForCustGroups = custGroupId > 0
                //    ? await _dbContext.Customers
                //        .Where(c => !c.isDeleted && c.Active && (globalCustIds.Count == 0 || globalCustIds.Contains(c.Id)))
                //        .Select(c => c.Id)
                //        .ToListAsync()
                //    : await _dbContext.Customers
                //        .Where(c => !c.isDeleted && c.Active && (customerIds == null || customerIds.Count == 0 || customerIds.Contains(c.Id)))
                //        .Select(c => c.Id)
                //        .ToListAsync();

                //var custGroups = await _dbContext.Customers
                //    .Where(c => custIdsForCustGroups.Contains(c.Id))
                //    .Select(c => c.CustGroup)
                //    .Distinct()
                //    .ToListAsync();

                var custGroups = custGroupId > 0
                    ? await _dbContext.Customers
                        .Where(c => !c.isDeleted && c.Active && c.CustGroup!=null && (globalCustIds.Count == 0 || globalCustIds.Contains(c.Id)))
                        .Select(c => new GenericViewModel()
                        {
                            Id=c.CustGroup.Id,
                            Name=c.CustGroup.Name
                        })
                        .ToListAsync()
                    : await _dbContext.Customers
                        .Where(c => !c.isDeleted && c.Active && c.CustGroupId.HasValue && (customerIds == null || customerIds.Count == 0 || customerIds.Contains(c.Id)))
                        .Select(c => new GenericViewModel()
                        {
                            Id = c.CustGroup.Id,
                            Name = c.CustGroup.Name
                        })
                        .ToListAsync();
                custGroups = custGroups.DistinctBy(m => m.Id).ToList();

                var shipments = new List<ShipmentsViewModel>();

                if (userType == 1 || userType == 9)
                {
                    var internalShipment = await GetShipmentsAsync(1, 3, filterParameters, userType, false, userId, isInternalShipment: true);
                    if (internalShipment?.ShipmentModels?.Any() == true)
                    {
                        shipments.Add(new ShipmentsViewModel
                        {
                            CustomerId = 0,
                            CustomerName = string.Empty,
                            ShipmentsByCustomer = internalShipment.ShipmentModels
                        });
                    }
                }

                foreach (var customer in custGroups)
                {
                    var result = await GetShipmentsAsync(1, 3, filterParameters, userType, false, userId, custGroupId: customer.Id);
                    if (result?.ShipmentModels?.Any() == true)
                    {
                        shipments.Add(new ShipmentsViewModel
                        {
                            CustomerId = customer.Id,
                            CustomerName = customer.Name,
                            ShipmentsByCustomer = result.ShipmentModels
                        });
                    }
                }

                var pagedListForShipment = PagedList<ShipmentsViewModel>.ToPagedList(shipments, filterParameters.PageNumber, filterParameters.PageSize);
                model.Shipments = pagedListForShipment;
                model.PagingParameters = new PagingParameterValues
                {
                    TotalCount = pagedListForShipment.TotalCount,
                    PageNumber = pagedListForShipment.PageNumber,
                    PageSize = pagedListForShipment.PageSize,
                    TotalPages = pagedListForShipment.TotalPages
                };

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return model;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }



        public async Task<ShipmentDetailByCustomerViewModel> GetShipmentsAsync(int pageNumber, int pageSize, ShipmentFilterParameters filterParameters, int userType, bool allDetailsRequired = true, int userId = 0, bool isInternalShipment = false, int custGroupId = 0)
        {
            try
            {
                List<int> locationIds = new();
                List<int> customerIdsForCustGroup = new();
                List<int> gcaCustomerIds = new();

                if (custGroupId > 0)
                {
                    var customerGroupMappingsQuery = _dbContext.CustomerGroupMappings
                        .Where(c => c.CustGroupId == custGroupId);

                    gcaCustomerIds = await customerGroupMappingsQuery.Select(m => m.CustomerId).ToListAsync();
                    customerIdsForCustGroup = await customerGroupMappingsQuery
                        .Where(c => c.CustGroup.IsCustom)
                        .Select(c => c.CustomerId)
                        .ToListAsync();
                }

                if (filterParameters.SourceId > 0) locationIds.Add(filterParameters.SourceId);
                if (filterParameters.DestinationId > 0) locationIds.Add(filterParameters.DestinationId);

                var userMapping = await _dbContext.UserMappings
                    .Include(um => um.Location)
                    .FirstOrDefaultAsync(u => u.User.Id == userId);

                IQueryable<Shipment> shipments = _dbContext.Shipments
                    .Include(s => s.ShipmentType)
                    .Include(s => s.Order)
                    .Include(s => s.ShipmentDetails)
                    .AsNoTracking()
                    .Where(s => s.Active && !s.isDeleted);

                var isAdmin = userType == 1;
                var isServiceCenterUser = userType == 9;
                var userRole = User.Role;

                shipments = ApplyShipmentFilters(shipments, filterParameters);

                if (isInternalShipment && (isAdmin || isServiceCenterUser))
                {
                    shipments = shipments.Where(s => s.ShipmentTypeId == (int)ShipmentTypeEnum.InternalTransfer);
                    if (isServiceCenterUser)
                    {
                        var locId = userMapping?.Location?.Id ?? 0;
                        shipments = shipments.Where(s => s.SourceId == locId || s.DestinationId == locId);
                    }
                }
                else
                {
                    if (isAdmin || userType == 5)
                    {
                        shipments = shipments.Where(s => customerIdsForCustGroup.Contains(s.CustomerId));
                    }

                    if (userType == 3 && custGroupId > 0)
                    {
                        var customerIds = await _dbContext.CustomerGroupMappings
                            .Where(m => m.CustGroupId == custGroupId)
                            .Select(m => m.CustomerId)
                            .ToListAsync();

                        var locIds = await _dbContext.Locations
                            .Where(l => customerIds.Contains(l.CustomerId ?? 0))
                            .Select(l => l.Id)
                            .ToListAsync();

                        shipments = shipments.Where(s => locIds.Contains(s.SourceId) || locIds.Contains(s.DestinationId));
                    }

                    if (userType == 5)
                    {
                        var consignmentLocIds = await _dbContext.Locations
                            .Where(l => l.IsConsigned && !l.isDeleted && l.Active)
                            .Select(l => l.Id)
                            .ToListAsync();

                        shipments = shipments.Where(s => consignmentLocIds.Contains(s.SourceId) || consignmentLocIds.Contains(s.DestinationId));
                    }

                    if (userType != 1 && userMapping?.Location != null)
                    {
                        var locId = userMapping.Location.Id;
                        shipments = shipments.Where(s => s.SourceId == locId || s.DestinationId == locId);
                    }
                }

                var pagedShipments = await shipments
                    .OrderByDescending(s => s.CreatedDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(allDetailsRequired ? pageSize : 3)
                    .ToListAsync();

                var shipmentLocationIds = pagedShipments.Select(s => s.SourceId).Union(pagedShipments.Select(s => s.DestinationId)).Distinct();
                var locs = await _dbContext.Locations
                    .Where(l => shipmentLocationIds.Contains(l.Id) && !l.isDeleted)
                    .ToListAsync();

                var shipmentViewModels = new List<ShipmentByCustomerViewModel>();
                foreach (var shipment in pagedShipments)
                {
                    var origin = locs.FirstOrDefault(l => l.Id == shipment.SourceId);
                    var destination = locs.FirstOrDefault(l => l.Id == shipment.DestinationId);

                    var shipmentViewModel = new ShipmentByCustomerViewModel
                    {
                        ShipmentId = shipment.Id,
                        ShipmentTypeId = shipment.ShipmentTypeId,
                        ShipmentTypeName = shipment.ShipmentType.Type,
                        OriginId = shipment.SourceId,
                        DestinationId = shipment.DestinationId,
                        OrderNumber = shipment.Order?.OrderNumber,
                        ShipmentNumber = shipment.ShipmentNumber,
                        QuiltsShipped = shipment.ShipmentDetails?.Count() ?? 0,
                        QuiltsReceived = shipment.ShipmentDetails?.Count(s => s.QuiltStatusId == 1) ?? 0,
                        ShippingDate = shipment.ShippingDate,
                        ReceiveDate = shipment.ShipmentDetails?.OrderByDescending(s => s.ReceiveDate).FirstOrDefault()?.ReceiveDate,
                        ShipDate = shipment.ShippingDate,
                        OriginName = FormatLocationName(origin, userRole),
                        DestinationName = FormatLocationName(destination, userRole),
                        OriginLocationTypeId = origin?.LocationTypeId ?? 0,
                        DestinationLocationTypeId = destination?.LocationTypeId ?? 0
                    };

                    shipmentViewModel.AllowDelete = shipmentViewModel.ReceiveDate == null &&
                        (
                            (userRole == UserRole.MasterAdmin || userRole == UserRole.ServiceCenterManager) &&
                            shipmentViewModel.OriginLocationTypeId == (int)LocationTypeEnum.ServiceCenterLocation
                        || (userRole == UserRole.CustomerAdmin && origin?.Customer?.CustGroupId == userMapping.CustGroupId)
                        || (userRole == UserRole.GlobalCompanyAdmin && origin?.Customer?.CustGroupId != null && gcaCustomerIds.Contains(origin.Customer.CustGroupId.Value))
                        || ((userRole == UserRole.CustomerManager || userRole == UserRole.ConsignmentManager) && shipment.SourceId == userMapping.LocationId)
                        );

                    shipmentViewModels.Add(shipmentViewModel);
                }

                var totalShipments = await shipments.CountAsync();
                var totalPages = (int)Math.Ceiling(totalShipments / (double)pageSize);

                return new ShipmentDetailByCustomerViewModel
                {
                    ShipmentModels = shipmentViewModels,
                    PagingParameters = new PagingParameterValues
                    {
                        TotalCount = totalShipments,
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        TotalPages = totalPages
                    }
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        private static IQueryable<Shipment> ApplyShipmentFilters(IQueryable<Shipment> query, ShipmentFilterParameters filter)
        {
            if (!string.IsNullOrEmpty(filter.OrderNumber))
                query = query.Where(s => s.Order != null && s.Order.OrderNumber.Contains(filter.OrderNumber));

            if (!string.IsNullOrEmpty(filter.BillOfLadingNumber))
                query = query.Where(s => s.PRONumber != null && s.PRONumber.Contains(filter.BillOfLadingNumber));

            if (!string.IsNullOrEmpty(filter.ShipmentNumber))
                query = query.Where(s => s.ShipmentNumber != null && s.ShipmentNumber.Contains(filter.ShipmentNumber));

            if (!string.IsNullOrEmpty(filter.QuiltSerialNumber))
                query = query.Where(s => s.ShipmentDetails.Any(d => d.Quilt.SerialNumber.Contains(filter.QuiltSerialNumber)));

            if (filter.SourceId > 0)
                query = query.Where(s => s.SourceId == filter.SourceId);

            if (filter.DestinationId > 0)
                query = query.Where(s => s.DestinationId == filter.DestinationId);

            if (filter.StartDate.HasValue)
                query = query.Where(s => s.ShippingDate >= filter.StartDate.Value);

            if (filter.EndDate.HasValue)
                query = query.Where(s => s.ShippingDate <= filter.EndDate.Value);

            return query;
        }

        private static string FormatLocationName(Location location, string userRole)
        {
            if (location == null) return "";

            bool useNickName = userRole != UserRole.MasterAdmin &&
                               userRole != UserRole.ServiceCenterManager &&
                               userRole != UserRole.ServiceCenterUser &&
                               !string.IsNullOrEmpty(location.NickName);

            return useNickName ? location.NickName : location.Name;
        }

        private static void HandleInvalidInventory(List<string> invalidInventory, List<string> errorDetails, string inventory, string message)
        {
            if (!string.IsNullOrEmpty(inventory))
            {
                invalidInventory.Add(inventory);
            }
            if (!string.IsNullOrEmpty(message))
            {
                errorDetails.Add(message);
            }
        }
        private bool ValidateShipmentConfiguration(string inventoryType, int statusId, string status, int roleConfigId, string inventory, List<string> invalidQuilts, List<string> errorDetails, Location destinationLocation, ShipmentType shipmentType, List<ShipmentConfiguration> shipmentConfigs, out bool adjustEOL)
        {
            adjustEOL = false;
            var shipConfigForLocationType = shipmentConfigs.FirstOrDefault(m => (destinationLocation.IsConsigned ? m.ToLocationTypeId == (int)LocationTypeEnum.ConsignedLocation : m.ToLocationTypeId == destinationLocation.LocationTypeId) && m.InventoryStatusConfiguration.RoleConfigurationId == roleConfigId
            && m.IsActive);
            if (shipConfigForLocationType == null)
            {
                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Shipment of {inventoryType} {inventory} not allowed to {destinationLocation.LocationType?.Name}.");
                return false;
            }
            var shipConfigForShipmentType = shipmentConfigs.FirstOrDefault(m => (destinationLocation.IsConsigned ? m.ToLocationTypeId == (int)LocationTypeEnum.ConsignedLocation : m.ToLocationTypeId == destinationLocation.LocationTypeId) && m.ShipmentTypeId == shipmentType.Id && m.InventoryStatusConfiguration.RoleConfigurationId == roleConfigId
                                            && m.IsActive);
            if (shipConfigForShipmentType == null)
            {
                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Shipment of {inventoryType} {inventory} not allowed to {destinationLocation.LocationType?.Name} as a {shipmentType.Type} shipment.");
                return false;
            }
            var shipConfigForStatus = shipmentConfigs.FirstOrDefault(m => (destinationLocation.IsConsigned ? m.ToLocationTypeId == (int)LocationTypeEnum.ConsignedLocation : m.ToLocationTypeId == destinationLocation.LocationTypeId) && m.ShipmentTypeId == shipmentType.Id && m.InventoryStatusConfiguration.QuiltStatusId == statusId && m.InventoryStatusConfiguration.RoleConfigurationId == roleConfigId
                                && m.IsActive);
            if (shipConfigForStatus == null)
            {
                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Shipment of {inventoryType} {inventory} not allowed to {destinationLocation.LocationType?.Name} with status {status}.");
                return false;
            }
            if (inventoryType == "Quilt" && shipConfigForStatus.IncreseEOLCount)
            {
                adjustEOL = true;
            }
            return true;
        }

        private Customer? GetInventoryCustomer(string serialNumber, List<Quilt> quilts, List<Pallet> pallets, List<PalletMappings> palletMappings, List<QuiltLocation> currentQuiltMappings)
        {
            Customer currentCustomer = null;
            var firstQuiltInventory = quilts.FirstOrDefault(q => q.SerialNumber == serialNumber);
            if (firstQuiltInventory != null)
            {
                var quiltLocation = currentQuiltMappings.FirstOrDefault(q => q.QuiltId == firstQuiltInventory.Id);
                currentCustomer = quiltLocation?.CurrentLocation?.Customer;
            }
            else
            {
                var firstPalletInventory = pallets.FirstOrDefault(p => p.SerialNumber == serialNumber);
                if (firstPalletInventory != null)
                {
                    var palletMapping = palletMappings.FirstOrDefault(p => p.Pallet.Id == firstPalletInventory.Id);
                    currentCustomer = palletMapping?.Location?.Customer;
                }
            }
            return currentCustomer;
        }


        public async Task<bool> AddShipmentWithOptionalCarrierAsync(
    AddShipmentViewModel model,
    string userRole,
    int userId = 0,
    int custGroupId = 0)
        {
            try
            {
                // 1️⃣ Normalize OPTIONAL fields
                NormalizeOptionalShipmentFields(model);

                // 2️⃣ Call existing logic
                var result = await AddShipmentAsync(model, userRole, userId, custGroupId);

                // 3️⃣ SAFETY NET – prevent silent responses
                if (!result && _baseViewModel.statusCode == 0)
                {
                    _baseViewModel.ChangeStatePopup(
                        "Shipment could not be created due to validation errors.",
                        HttpStatusCode.BadRequest);
                }

                return result;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeStatePopup(
                    "Unexpected error occurred while creating shipment.",
                    HttpStatusCode.InternalServerError);

                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }





        public async Task<bool> AddShipmentAsync(AddShipmentViewModel model, string userRole, int userId = 0, int custGroupId = 0)
        {
            try
            {
                if (model.IsReturnToCustomer && model.ShipmentTypeId == (int)ShipmentTypeEnum.Reverse)
                {
                    _baseViewModel.ChangeStatePopup("Shipment Type Reverse is not allowed for this customer. ", HttpStatusCode.InternalServerError);
                    return false;
                }
                var serials = model.Inventories.Select(m => m.Trim()).ToArray();
                var currentUserMapping = _dbContext.UserMappings.FirstOrDefault(u => u.UserId == User.UserId);
                var currentUserCustomerId = currentUserMapping?.CustomerId;
                var currentUserCustomerGroupId = currentUserMapping?.CustGroupId;
                var quilts = _dbContext.Quilts.Where(q => serials.Contains(q.SerialNumber) && !q.isDeleted).ToList();
                var pallets = _dbContext.Pallets.Include(m => m.Quilts).Where(q => serials.Contains(q.SerialNumber) && !q.isDeleted).ToList();
                var validQuiltSerialNumbers = quilts.Select(m => m.SerialNumber);
                var validPalletSerialNumbers = pallets.Select(m => m.SerialNumber);
                var palletIds = pallets.Select(m => m.Id);
                var palletMappings = _dbContext.PalletMappings.Where(p => validPalletSerialNumbers.Contains(p.Pallet.SerialNumber)).ToList();
                var currentQuiltLocations = _dbContext.QuiltLocations.Where(p => (validQuiltSerialNumbers.Contains(p.Quilt.SerialNumber) || (p.Quilt.PalletId.HasValue && palletIds.Contains(p.Quilt.PalletId.Value))) && p.Active && !p.isDeleted).ToList();
                var currentQuiltMappings = _dbContext.QuiltMappings.Where(p => (validQuiltSerialNumbers.Contains(p.Quilt.SerialNumber) || (p.Quilt.PalletId.HasValue && palletIds.Contains(p.Quilt.PalletId.Value))) && p.Active && !p.isDeleted).ToList();
                var palletStatues = _dbContext.PalletStatuses.ToList();
                var destinationLocation = _dbContext.Locations.FirstOrDefault(l => l.Id == model.LocationId && !l.isDeleted && l.Active);
                if (User.Role == UserRole.ConsignmentManager || User.Role == UserRole.ConsignmentUser)
                {
                    var customerIds = _dbContext.ConsignedCustomer.Select(c => c.CustomerId).ToList();
                    if (!customerIds.Contains(model.CustomerId))
                    {
                        _baseViewModel.ChangeStatePopup("You are not authorized to perform operations for this customer. ", HttpStatusCode.InternalServerError);
                        return false;
                    }
                    if (destinationLocation != null && destinationLocation.LocationTypeId != (int)LocationTypeEnum.ServiceCenterLocation)
                    {
                        if (!customerIds.Contains(destinationLocation.CustomerId ?? 0))
                        {
                            _baseViewModel.ChangeStatePopup("You are not authorized to perform operations for this location. ", HttpStatusCode.InternalServerError);
                            return false;
                        }
                    }
                }
                else if (User.Role == UserRole.CustomerManager || User.Role == UserRole.CustomerUser)
                {
                    //var customerForFFOrderForCustomerUsers = _dbContext.QuiltLocations.Where(q => q.Active && !q.isDeleted && q.Order.OrderStatusId != (int)OrderStatusEnum.Closed && q.QuiltStatusId == 1 && q.CurrentLocation != null && (q.CurrentLocation.Customer.CustGroupId.Value == currentUserCustomerGroupId || (q.CurrentLocation.Customer.IsFreightForwarder && q.Order.CustomerId == currentUserCustomerId))).Select(q => q.Order.CustomerId).Distinct().ToList();
                    var custGroupIds = _dbContext.CustomerGroupMappings.Where(c => destinationLocation != null && c.CustomerId == destinationLocation.CustomerId && c.CustGroup != null && c.CustGroupId != 0).Select(c => c.CustGroupId).Distinct().ToList();
                    if ((model.CustomerGroupId != currentUserCustomerGroupId) || (destinationLocation != null && destinationLocation.LocationTypeId != (int)LocationTypeEnum.ServiceCenterLocation && !custGroupIds.Contains(currentUserCustomerGroupId ?? 0) && destinationLocation.Customer != null && !destinationLocation.Customer.IsFreightForwarder && _dbContext.QuiltLocations.FirstOrDefault(c => c.Order.CustomerId == destinationLocation.CustomerId) == null))
                    {
                        _baseViewModel.ChangeStatePopup("You are not authorized to perform operations for this location. ", HttpStatusCode.InternalServerError);
                        return false;
                    }
                }
                else
                {
                    List<int> customerIds = new List<int>();
                    List<int> modelLocationIds = new List<int>();
                    List<int> customerGroupIds = new List<int>();
                    if (model.CustomerGroupId > 0) customerGroupIds.Add(model.CustomerGroupId);
                    if (model.CustomerId > 0)
                    {
                        customerIds.Add(model.CustomerId);
                    }
                    if (model.LocationId > 0 && destinationLocation != null && destinationLocation.LocationTypeId != (int)LocationTypeEnum.ServiceCenterLocation)
                    {
                        modelLocationIds.Add(model.LocationId);
                    }
                    if (!_parameterValidator.ValidateParameters(cusIds: customerIds, locatIds: modelLocationIds, custGroupIds: customerGroupIds))
                    {
                        return false;
                    }
                }
                using var transaction = _dbContext.Database.BeginTransaction();
                var shipment = new Shipment();
                Order order = null;
                Customer customer = null;
                int currentCustomerId = 0;
                var roleConfig = _dbContext.RoleConfiguration.FirstOrDefault(m => m.Role.Name.ToLower() == userRole.ToLower() && m.IsActive);
                //var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                //var destinationLocation = _dbContext.Locations.FirstOrDefault(m => m.Id == model.LocationId && m.Active && !m.isDeleted);
                var firstQuiltInventory = quilts.FirstOrDefault(q => q.SerialNumber == model.Inventories.First());
                if (firstQuiltInventory != null)
                {
                    var quiltLocation = currentQuiltLocations.FirstOrDefault(q => q.QuiltId == firstQuiltInventory.Id);
                    currentCustomerId = quiltLocation?.CurrentLocation?.CustomerId ?? 0;
                }
                else
                {
                    var firstPalletInventory = pallets.FirstOrDefault(p => p.SerialNumber == model.Inventories.First());
                    if (firstPalletInventory != null)
                    {
                        var palletMapping = palletMappings.FirstOrDefault(p => p.Pallet.Id == firstPalletInventory.Id);
                        currentCustomerId = palletMapping?.Location?.CustomerId ?? 0;
                    }
                }
                if (roleConfig == null || (currentUserMapping == null && roleConfig.ValidateUserMapping))
                {
                    _baseViewModel.ChangeStatePopup($"Invalid User", HttpStatusCode.BadRequest, 0, null, null);
                    transaction.Rollback();
                    return false;
                }
                if (model.OrderId.HasValue && model.OrderId != 0)
                {
                    order = _dbContext.Orders.Include(m => m.OrderInfo).FirstOrDefault(o => o.Id == model.OrderId.Value && !o.isDeleted);

                    if (order == null)
                    {
                        _baseViewModel.ChangeStatePopup($"Invalid Order Number.", HttpStatusCode.BadRequest, 0, null, null);
                        transaction.Rollback();
                        return false;
                    }
                    if (order.OrderTypeId != (int)OrderTypeEnum.Transfer && order.ShipTo != null && order.ShipTo.NotUsedQT)
                    {
                        //var shipToLocation = _dbContext.Locations.FirstOrDefault(l => l.Id == order.ShipTo.Id && !l.isDeleted);
                        //if (shipToLocation == null || shipToLocation.Customer == null || !shipToLocation.Customer.IsFreightForwarder)
                        if (destinationLocation != null && destinationLocation.Customer != null && !destinationLocation.Customer.IsFreightForwarder)
                        {
                            _baseViewModel.ChangeStatePopup($"Customer Should be Freight Forwarder", HttpStatusCode.BadRequest, 0, null, null);
                            transaction.Rollback();
                            return false;
                        }
                    }
                    //customer = _dbContext.Customers.FirstOrDefault(c => c.Id == order.CustomerId && !c.isDeleted);
                    customer = order.Customer;
                    shipment.Order = order;
                }
                else
                {
                    if (userRole == UserRole.CustomerManager || userRole == UserRole.CustomerUser)
                    {
                        customer = currentUserMapping.Customer;
                    }
                    if (userRole == UserRole.ConsignmentAdmin || userRole == UserRole.ConsignmentManager || userRole == UserRole.ConsignmentUser)
                    {
                        customer = _dbContext.Customers.FirstOrDefault(c => c.Id == model.CustomerId && !c.isDeleted);
                        if ((currentCustomerId != customer?.Id) || !destinationLocation.IsConsigned)
                        {
                            order = GetSalesOrderForConsignedCustomers(customer);
                            if (order == null)
                            {
                                //_baseViewModel.ChangeState($"Inventories scanned are either not valid for the shipment or does not belong to the same consigned location", HttpStatusCode.BadRequest);
                                transaction.Rollback();
                                return false;
                            }
                            shipment.Order = order;
                        }
                        else
                        {
                            shipment.Order = null;
                        }
                    }
                    else
                    {
                        shipment.Order = null;
                    }

                    if (currentUserCustomerGroupId > 0 && (userRole == UserRole.CustomerAdmin || userRole == UserRole.GlobalCompanyAdmin))
                    {
                        var groupCustomers = _dbContext.CustomerGroupMappings.Where(m => m.CustGroupId == currentUserCustomerGroupId).Select(m => m.CustomerId).ToList();
                        foreach (var item in model.Inventories)
                        {
                            var cust = GetInventoryCustomer(item, quilts, pallets, palletMappings, currentQuiltLocations);
                            if (cust != null && groupCustomers.Contains(cust.Id))
                            {
                                customer = cust;
                                break;
                            }
                        }
                    }
                }
                shipment.ShipmentType = _dbContext.ShipmentTypes.FirstOrDefault(s => s.Id == model.ShipmentTypeId);
                if (userRole != UserRole.GlobalCompanyAdmin && userRole != UserRole.CustomerAdmin && userRole != UserRole.ConsignmentAdmin && userRole != UserRole.MasterAdmin && userRole != UserRole.WarehouseUser)
                {
                    shipment.SourceId = currentUserMapping.Location.Id;
                }

                shipment.CustomerId = (customer != null) ? customer.Id : 0;
                shipment.DestinationId = model.LocationId;
                if (destinationLocation == null)
                {
                    _baseViewModel.ChangeStatePopup($"Shipment Destination is invalid.", HttpStatusCode.BadRequest, 0, null, null);
                    transaction.Rollback();
                    return false;
                }

                if (model.ShipmentETAId.HasValue && model.ShipmentETAId > 0)
                {
                    shipment.ShipmentETA = _dbContext.ShipmentETAs.FirstOrDefault(s => s.Id == model.ShipmentETAId.Value);
                }


                // Check if a value was provided at all (e.g., 123 or 0, but not null)
                if (model.CarrierId.HasValue)
                {
                    if (model.CarrierId > 0) // Case 1: A specific carrier was selected
                    {
                        // Note: Added .Value since CarrierId is now nullable
                        shipment.Carrier = _dbContext.Carriers.FirstOrDefault(c => c.Id == model.CarrierId.Value);
                    }
                    else // Case 2: model.CarrierId is 0, "Other" was selected
                    {
                        // This is your entire original 'else' block, unchanged.
                        var carrier = _dbContext.Carriers.FirstOrDefault(c => c.Name == model.CarrierName.ToLower() &&
                        ((userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser) ? true : (c.CustomerId == customer.Id || c.CustomerId == null)));
                        if (carrier == null)
                        {
                            if (userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser)
                            {
                                shipment.Carrier = new Carrier() { Name = model.CarrierName, IsPreferred = true, CustomerId = null };
                            }
                            else
                            {
                                shipment.Carrier = new Carrier() { Name = model.CarrierName, IsPreferred = false, Customer = customer, CustomerId = customer.Id };
                            }
                        }
                        else if (carrier.CustomerId != null)
                        {
                            if (userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser)
                            {
                                _dbContext.Carriers.Where(c => c.Name == model.CarrierName.ToLower()).ToList().ForEach(m =>
                                m.isDeleted = true);
                                shipment.Carrier = new Carrier() { Name = model.CarrierName, IsPreferred = true, CustomerId = null };
                            }
                            else
                            {
                                if (carrier.CustomerId == customer.Id)
                                {
                                    _baseViewModel.ChangeStatePopup($"Carrier already exists.", HttpStatusCode.BadRequest, 0, null, null);
                                    transaction.Rollback();
                                    return false;
                                }
                                else
                                {
                                    shipment.Carrier = new Carrier() { Name = model.CarrierName, IsPreferred = false, Customer = customer, CustomerId = customer.Id };
                                }
                            }
                        }
                        else
                        {
                            _baseViewModel.ChangeStatePopup($"Carrier already exists.", HttpStatusCode.BadRequest, 0, null, null);
                            transaction.Rollback();
                            return false;
                        }
                    }
                }
                // Case 3: model.CarrierId is null
                // We do nothing. shipment.Carrier remains null, fulfilling the "optional" requirement.                

                shipment.AdditionalNotes = model.AdditionalNotes;
                shipment.PRONumber = model.PRONumber;
                shipment.ShipmentNumber = model.ShipmentNumber;
                shipment.ShippingDate = model.ShippingDate;
                shipment.AirWayBillNo = model.AirWayBillNo;
                shipment.ShipmentDetails = new List<ShipmentDetail>();
                _dbContext.Shipments.Add(shipment);
                _dbContext.SaveChanges();
                List<string> invalidQuilts = new();
                List<string> maxReachedCounts = new();
                List<string> errorDetails = new();
                List<OrderViewModel> transferOrders = new();
                int shipFromLocation = 0; string inventoryType = "";
                List<QuiltMappings> quiltMappings;
                List<QuiltLocation> quiltLocations;
                bool unassignedInventory = false;
                bool assignedToOtherCustomer = false;
                bool quiltsForPalletProcessed = false;
                var shipmentConfigs = _dbContext.ShipmentConfiguration.Where(m => m.InventoryStatusConfiguration.RoleConfigurationId == roleConfig.Id).ToList();
                var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToArray();
                List<int> locationIds = _dbContext.Locations.Where(l => custIds.Contains(l.CustomerId ?? 0) && l.Active && !l.isDeleted).Select(l => l.Id).ToList();
                bool internalShipmentProcessed = false;
                foreach (var inventory in model.Inventories.Distinct())
                {
                    var quilt = quilts.FirstOrDefault(q => q.SerialNumber == inventory && !q.isDeleted);
                    if (quilt == null)
                    {
                        var palletInventory = pallets.FirstOrDefault(q => q.SerialNumber == inventory && !q.isDeleted);
                        if (palletInventory == null)
                        {
                            HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Quilt/Pallet Number {inventory} not found.");
                            continue;
                        }
                        inventoryType = "Pallet";
                        if (palletInventory.Quilts?.Count == 0 && palletInventory.TotalQuilts > 0)
                        {
                            if (roleConfig.AllowMockPalletShipment)
                            {
                                var quiltLocationsForOrder = _dbContext.QuiltLocations.Where(q => q.Order.CustomerId == customer.Id && q.QuiltStatusId == (int)InventoryStatusEnum.Received && !q.isDeleted && q.Active).Count();
                                if (palletInventory.TotalQuilts > quiltLocationsForOrder)
                                {
                                    HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"You don't have enough quilts to ship in Mock Pallet {inventory}.");
                                    continue;
                                }
                                _dbContext.PalletMappings.Add(new PalletMappings() { Order = order, Pallet = palletInventory, PalletStatusId = 2, CompanyId = customer.Id, CustomerGroupId = customer.CustGroupId, ShipmentId = shipment.Id });
                                continue;
                            }
                            else
                            {
                                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"You are not authorized to ship Mock Pallet {inventory}.");
                                continue;
                            }
                        }
                        PalletMappings palletMapping = null;
                        if (roleConfig.ShipmentLocationTypeId != null)
                        {
                            palletMapping = palletMappings.FirstOrDefault(p => p.Pallet.SerialNumber == inventory && p.Location != null && p.Location.LocationTypeId == roleConfig.ShipmentLocationTypeId && !p.isDeleted);
                            if (palletMapping != null)
                            {

                                if ((userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser) && palletMapping.Order != null && palletMapping.Order.Id != order.Id)
                                {
                                    HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"{inventoryType} {inventory} Assigned to some other Customer/Order.");
                                    continue;
                                }
                                var palletStatus = palletStatues.FirstOrDefault(p => p.Id == palletMapping.PalletStatusId);
                                if (!ValidateShipmentConfiguration(inventoryType, palletMapping.PalletStatusId, palletStatus?.Status ?? "", roleConfig.Id, inventory, invalidQuilts, errorDetails, destinationLocation, shipment.ShipmentType, shipmentConfigs, out _))
                                {
                                    continue;
                                }
                            }
                            //else
                            //{
                            //    HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"{inventoryType} {inventory} not not in your inventory");
                            //    continue;
                            //}

                        }
                        else if (roleConfig.ValidateUserMapping)
                        {
                            if (custGroupId > 0)
                            {


                                palletMapping = palletMappings.FirstOrDefault(p => p.Pallet.SerialNumber == inventory && !p.isDeleted && locationIds.Contains(p.LocationId ?? 0));
                            }

                            else
                            {
                                palletMapping = palletMappings.FirstOrDefault(p => p.Pallet.SerialNumber == inventory && !p.isDeleted && p.LocationId == currentUserMapping.LocationId);
                            }

                            if (palletMapping != null)
                            {
                                var palletStatus = palletStatues.FirstOrDefault(p => p.Id == palletMapping.PalletStatusId);
                                if (!ValidateShipmentConfiguration(inventoryType, palletMapping.PalletStatusId, palletStatus?.Status ?? "", roleConfig.Id, inventory, invalidQuilts, errorDetails, destinationLocation, shipment.ShipmentType, shipmentConfigs, out _))
                                {
                                    continue;
                                }
                            }
                            else
                            {
                                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"{inventoryType} {inventory} not not in your inventory");
                                continue;
                            }
                        }

                        var quiltsInPallet = palletInventory.Quilts?.ToList();
                        quiltMappings = new List<QuiltMappings>();
                        quiltLocations = new List<QuiltLocation>();
                        if (palletMapping != null && shipFromLocation == 0)
                        {
                            if (custGroupId > 0)
                            {
                                //var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                                if (!custIds.Contains((int)(palletMapping?.Location?.CustomerId ?? 0)))
                                {
                                    _baseViewModel.ChangeState($"{inventoryType} {inventory} is not in your inventory.", HttpStatusCode.BadRequest);
                                    transaction.Rollback();
                                    return false;
                                }
                            }
                            shipFromLocation = palletMapping.Location.Id;
                        }
                        foreach (var quiltInPallet in quiltsInPallet)
                        {
                            bool isProcessed = ProcessQuiltForShipment(roleConfig, userRole, currentUserMapping, "Quilt", inventory, quiltInPallet, customer,
                                            order, ref shipFromLocation, invalidQuilts, errorDetails, shipment, destinationLocation, quiltMappings,
                                            quiltLocations, ref unassignedInventory, ref assignedToOtherCustomer, transferOrders, maxReachedCounts, shipmentConfigs, currentQuiltLocations, currentQuiltMappings, custIds, custGroupId);
                            if (!isProcessed || (model.ShipmentTypeId == (int)ShipmentTypeEnum.InternalTransfer))
                            {
                                quiltMappings.Clear();
                                quiltLocations.Clear();
                                if (model.ShipmentTypeId == (int)ShipmentTypeEnum.InternalTransfer)
                                {
                                    internalShipmentProcessed = true;
                                }
                                //break;
                            }
                            else
                            {
                                if (model.ShipmentTypeId != (int)ShipmentTypeEnum.InternalTransfer && quiltMappings.Any())
                                {
                                    _dbContext.QuiltMappings.AddRange(quiltMappings);
                                }
                                if (model.ShipmentTypeId != (int)ShipmentTypeEnum.InternalTransfer && quiltLocations.Any())
                                {
                                    _dbContext.QuiltLocations.AddRange(quiltLocations);
                                }
                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quiltInPallet.Id, CustomerId = (customer != null) ? customer.Id : null, LocationId = (destinationLocation != null) ? destinationLocation.Id : null, Shipment = shipment, QuiltStatusId = quiltInPallet.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.ShippedToLocation, Reference = $"{((destinationLocation != null) ? destinationLocation.Id : 0)}" });
                                quiltsForPalletProcessed = true;
                            }
                        }

                        if (palletMapping == null && roleConfig.AssignAndShipAllowed)
                        {
                            if (quiltMappings == null || quiltMappings.Count == 0)
                            {
                                continue;
                            }
                            else
                            {
                                unassignedInventory = true;
                                palletMapping = new PalletMappings() { Order = order, Pallet = palletInventory, PalletStatusId = 2, LocationId = null };
                                _dbContext.PalletMappings.AddAsync(palletMapping);
                                palletInventory.AssignedToCustomer = true;
                                _dbContext.QuiltMappings.AddRange(quiltMappings);
                                _dbContext.QuiltLocations.AddRange(quiltLocations);
                            }
                        }
                        if (palletMapping != null && (quiltsForPalletProcessed || internalShipmentProcessed))
                        {
                            palletMapping.Order = order;
                            //if (palletMapping.CompanyId == null || palletMapping.CompanyId <= 0)
                            //{
                            //    palletMapping.CompanyId = (order != null) ? order.CustomerId : customer?.Id;
                            //}
                            palletMapping.Location = null;
                            palletMapping.LocationId = null;
                            palletMapping.PalletStatusId = (int)InventoryStatusEnum.Shipped;
                            palletMapping.ShipmentId = shipment.Id;
                        }
                        continue;
                    }
                    else
                    {
                        quiltMappings = new List<QuiltMappings>();
                        quiltLocations = new List<QuiltLocation>();
                        inventoryType = "Quilt";
                        bool isProcessed = ProcessQuiltForShipment(roleConfig, userRole, currentUserMapping, inventoryType, inventory, quilt, customer,
                            order, ref shipFromLocation, invalidQuilts, errorDetails, shipment, destinationLocation, quiltMappings,
                            quiltLocations, ref unassignedInventory, ref assignedToOtherCustomer, transferOrders, maxReachedCounts, shipmentConfigs, currentQuiltLocations, currentQuiltMappings, custIds, custGroupId);
                        //if (userRole == UserRole.ConsignmentAdmin || userRole == UserRole.ConsignmentManager || userRole == UserRole.ConsignmentUser)
                        //{
                        //    QuiltMappings quiltMapping = new()
                        //    {
                        //        Order = order,
                        //        Quilt = quilt,
                        //        QuiltStatusId = 2,
                        //        ShipmentId = shipment.Id
                        //    };
                        //    quiltMappings.Add(quiltMapping);
                        //}
                        if (isProcessed)
                        {
                            if (model.ShipmentTypeId != (int)ShipmentTypeEnum.InternalTransfer && quiltMappings.Any())
                            {
                                _dbContext.QuiltMappings.AddRange(quiltMappings);
                            }
                            if (model.ShipmentTypeId != (int)ShipmentTypeEnum.InternalTransfer && quiltLocations.Any())
                            {
                                _dbContext.QuiltLocations.AddRange(quiltLocations);
                            }
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, CustomerId = (customer != null) ? customer.Id : null, LocationId = (destinationLocation != null) ? destinationLocation.Id : null, Shipment = shipment, QuiltStatusId = quilt.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.ShippedToLocation, Reference = $"{((destinationLocation != null) ? destinationLocation.Id : 0)}" });
                            var pallet = quilt.Pallet;
                            if (pallet != null)
                            {
                                pallet.Quilts.Remove(quilt);
                                pallet.TotalQuilts--;
                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, PalletId = pallet.Id, QuiltActionId = (int)QuiltActionEnum.RemovedFromPallet, Reference = $"{((pallet != null) ? pallet.Id : 0)}" });
                                if (pallet.TotalQuilts == 0)
                                {
                                    pallet.isDeleted = true;
                                    pallet.Active = false;
                                    //_dbContext.Pallets.Remove(pallet);
                                }
                            }

                        }
                        else
                        {
                            continue;
                        }
                    }
                }

                if (invalidQuilts.Count > 0 && !model.IgnoreInvalidQuilts)
                {
                    string customMsg = "Some Quilts can't be shipped.";
                    if (invalidQuilts.Count == model.Inventories.Count())
                    {
                        _baseViewModel.ChangeStatePopup($"{customMsg}", HttpStatusCode.BadRequest, 0, invalidQuilts, errorDetails);
                    }
                    else
                    {
                        _baseViewModel.ChangeStateConfirm($"{customMsg} Please confirm if you want to ship remaining quilts?", HttpStatusCode.BadRequest, 3, invalidQuilts, errorDetails);
                    }
                    transaction.Rollback();
                    return false;
                }
                if (unassignedInventory && !model.ConfirmAssignShip)
                {
                    _baseViewModel.ChangeStateConfirm($"Some quilts are not assigned to customer. Please confirm if you want assign and ship? ", HttpStatusCode.BadRequest, 1, invalidQuilts, null);
                    transaction.Rollback();
                    return false;
                }
                if (assignedToOtherCustomer && !model.ConfirmCustomerAssign)
                {
                    //invalidQuilts.Add();
                    //string invalidList = "";
                    //foreach (var quilt in invalidQuilts)
                    //{
                    //    invalidList = invalidList + quilt + ",";
                    //}
                    //string invalidListResult = "";
                    //if (invalidList.Length > 1)
                    //{
                    //    invalidListResult = invalidList.Remove(invalidList.Length - 1);
                    //}
                    _baseViewModel.ChangeStateConfirm($"Some Quilts are assigned to another customer. Please confirm if you want to change the assignment to the selected customer.", HttpStatusCode.BadRequest, 2, invalidQuilts, null);
                    transaction.Rollback();
                    return false;
                }
                try
                {
                    if (order != null && order.Id == 0)
                    {
                        order.QuiltsOrdered = order.TotalQuilts = order.OrderInfo.Sum(o => o.QuiltsAdded);
                    }
                    if (userRole != UserRole.ServiceCenterManager && userRole != UserRole.ServiceCenterUser)
                    {
                        shipment.SourceId = shipFromLocation;
                    }
                    if (shipment.SourceId == shipment.DestinationId)
                    {
                        _baseViewModel.ChangeState($"Source and Destination cannot be same.", HttpStatusCode.BadRequest);
                        transaction.Rollback();
                        return false;
                    }
                    if ((userRole == UserRole.ConsignmentAdmin || userRole == UserRole.ConsignmentManager || userRole == UserRole.ConsignmentUser) && ((currentCustomerId != customer?.Id) || !destinationLocation.IsConsigned))
                    {
                        bool retValue = addSellOrderInEicor(transferOrders, model.AirWayBillNo ?? "", order.OrderNumber);
                        if (retValue)
                        {
                            await _dbContext.SaveChangesAsync();
                        }
                        else
                        {
                            _baseViewModel.ChangeStatePopup($"An error occured while creating order in Epicor.", HttpStatusCode.BadRequest);
                            transaction.Rollback();
                            return false;
                        }
                    }
                    await _dbContext.SaveChangesAsync();
                    if (shipment.ShipmentDetails.Count == 0)
                    {
                        _baseViewModel.ChangeStatePopup($"Shipment not created. Please check if scanned Serial numbers are in OnHand/Received status.", HttpStatusCode.BadRequest);
                        transaction.Rollback();
                        return false;
                    }
                    var isChanged = await _dbContext.SaveChangesAsync();
                    if (userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser)
                    {
                        if (order != null)
                        {
                            if (order.OrderTypeId == (int)OrderTypeEnum.Transfer)
                            {
                                var packNumCounts = PreparePackNumCounts(order, model.Inventories.Except(invalidQuilts), quilts, pallets);
                                if (packNumCounts == null)
                                {
                                    //_baseViewModel.ChangeStatePopup($"Order do not contains the valid packnum for the quilts scanned.", HttpStatusCode.BadRequest);
                                    transaction.Rollback();
                                    return false;
                                }
                                foreach (var packNumItem in packNumCounts)
                                {
                                    var orderInfos = order.OrderInfo.Where(o => o.PackNum == packNumItem.PackNum);
                                    foreach (var orderInfo in orderInfos)
                                    {
                                        if (!packNumItem.InventoriesByPartNumber.ContainsKey(orderInfo?.PartNumber?.PartNumber) || orderInfo.QuiltsAdded != packNumItem.InventoriesByPartNumber[orderInfo?.PartNumber?.PartNumber])
                                        {
                                            string partNumberDetails = "";
                                            foreach (var orderInfoDetail in orderInfos)
                                            {
                                                partNumberDetails = partNumberDetails + " " + orderInfoDetail.QuiltsAdded.ToString() + " quilts of " + orderInfoDetail.PartNumber.PartNumber + ",";
                                            }
                                            partNumberDetails = partNumberDetails.Remove(partNumberDetails.Length - 1);
                                            _baseViewModel.ChangeStatePopup($"Transfer Order must contain all the quilts ordered for all part numbers for a single packnumber. This shipment should have {partNumberDetails}", HttpStatusCode.BadRequest);
                                            transaction.Rollback();
                                            return false;
                                        }
                                    }
                                }

                            }
                            var totalQuilts = order.TotalQuilts;
                            var shippedQuilts = _dbContext.QuiltMappings.Where(q => q.Order.Id == order.Id && q.QuiltStatusId < 3 && !q.isDeleted && q.Active).Count();
                            if (shippedQuilts == totalQuilts)
                            {
                                order.OrderStatusId = 3;
                            }
                            else if (shippedQuilts > 0)
                            {
                                order.OrderStatusId = 2;
                            }
                            _dbContext.SaveChanges();
                        }
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _baseViewModel.ChangeStatePopup("Cannot add shipment", HttpStatusCode.InternalServerError);
                    _baseViewModel.Exception = BaseViewModel.MapException(ex);
                    return false;
                }
                string message = "";
                if (maxReachedCounts.Count > 0)
                {
                    message = customer != null && !string.IsNullOrEmpty(customer.Message) ? $"Quilt has reached its maximum uses. Please DO NOT use!! Please return/dispose of… {customer.Message} {string.Join(',', maxReachedCounts)}" : $"Quilt has reached its maximum uses. Please DO NOT use!! Please return/dispose of… Mentioned quilts has reached their max EOL counts {string.Join(',', maxReachedCounts)}";
                }
                var token = GetAuthorizationToken();
                var loginHistory = _dbContext.LogInHistory.FirstOrDefault(l => l.Token == token && !l.isDeleted && l.Active);
                if (loginHistory != null)
                {
                    loginHistory.IsShipped = true;
                    if (loginHistory.LoginActivityDetails != null)
                    {
                        var existingLoginActivityDetail = loginHistory.LoginActivityDetails.FirstOrDefault(l => l.Order?.Id == order?.Id);
                        if (existingLoginActivityDetail != null)
                        {
                            existingLoginActivityDetail.ShipmentId = shipment.Id;
                            existingLoginActivityDetail.ShippedCount += model.Inventories.Count() - invalidQuilts.Count();
                        }
                        else
                        {
                            LoginActivityDetail loginActivityDetail = new LoginActivityDetail()
                            {
                                LogInHistoryId = loginHistory.Id,
                                Order = order,
                                ShipmentId = shipment.Id,
                                ShippedCount = model.Inventories.Count() - invalidQuilts.Count(),
                                ReceivedCount = 0
                            };
                            loginHistory.LoginActivityDetails.Add(loginActivityDetail);
                        }
                    }
                    else
                    {
                        List<LoginActivityDetail> loginActivityDetails = new List<LoginActivityDetail>();
                        LoginActivityDetail loginActivityDetail = new LoginActivityDetail()
                        {
                            LogInHistoryId = loginHistory.Id,
                            Order = order,
                            ShipmentId = shipment.Id,
                            ShippedCount = model.Inventories.Count() - invalidQuilts.Count(),
                            ReceivedCount = 0
                        };
                        loginActivityDetails.Add(loginActivityDetail);
                        loginHistory.LoginActivityDetails = loginActivityDetails;
                    }
                    _dbContext.SaveChanges();
                }
                _baseViewModel.ChangeStatePopup($"Shipments Added Successfully. {message}", HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeStatePopup(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }
        /*
        public async Task<bool> AddShipmentAsync(AddShipmentViewModel model, string userRole, int userId = 0, int custGroupId = 0)
        {
            try
            {
                if (model.IsReturnToCustomer && model.ShipmentTypeId == (int)ShipmentTypeEnum.Reverse)
                {
                    _baseViewModel.ChangeStatePopup("Shipment Type Reverse is not allowed for this customer. ", HttpStatusCode.InternalServerError);
                    return false;
                }
                var serials = model.Inventories.Select(m => m.Trim()).ToArray();
                var currentUserMapping = _dbContext.UserMappings.FirstOrDefault(u => u.UserId == User.UserId);
                var currentUserCustomerId = currentUserMapping?.CustomerId;
                var currentUserCustomerGroupId = currentUserMapping?.CustGroupId;
                var quilts = _dbContext.Quilts.Where(q => serials.Contains(q.SerialNumber) && !q.isDeleted).ToList();
                var pallets = _dbContext.Pallets.Include(m => m.Quilts).Where(q => serials.Contains(q.SerialNumber) && !q.isDeleted).ToList();
                var validQuiltSerialNumbers = quilts.Select(m => m.SerialNumber);
                var validPalletSerialNumbers = pallets.Select(m => m.SerialNumber);
                var palletIds = pallets.Select(m => m.Id);
                var palletMappings = _dbContext.PalletMappings.Where(p => validPalletSerialNumbers.Contains(p.Pallet.SerialNumber)).ToList();
                var currentQuiltLocations = _dbContext.QuiltLocations.Where(p => (validQuiltSerialNumbers.Contains(p.Quilt.SerialNumber) || (p.Quilt.PalletId.HasValue && palletIds.Contains(p.Quilt.PalletId.Value))) && p.Active && !p.isDeleted).ToList();
                var currentQuiltMappings = _dbContext.QuiltMappings.Where(p => (validQuiltSerialNumbers.Contains(p.Quilt.SerialNumber) || (p.Quilt.PalletId.HasValue && palletIds.Contains(p.Quilt.PalletId.Value))) && p.Active && !p.isDeleted).ToList();
                var palletStatues = _dbContext.PalletStatuses.ToList();
                var destinationLocation = _dbContext.Locations.FirstOrDefault(l => l.Id == model.LocationId && !l.isDeleted && l.Active);
                if (User.Role == UserRole.ConsignmentManager || User.Role == UserRole.ConsignmentUser)
                {
                    var customerIds = _dbContext.ConsignedCustomer.Select(c => c.CustomerId).ToList();
                    if (!customerIds.Contains(model.CustomerId))
                    {
                        _baseViewModel.ChangeStatePopup("You are not authorized to perform operations for this customer. ", HttpStatusCode.InternalServerError);
                        return false;
                    }
                    if (destinationLocation != null && destinationLocation.LocationTypeId != (int)LocationTypeEnum.ServiceCenterLocation)
                    {
                        if (!customerIds.Contains(destinationLocation.CustomerId ?? 0))
                        {
                            _baseViewModel.ChangeStatePopup("You are not authorized to perform operations for this location. ", HttpStatusCode.InternalServerError);
                            return false;
                        }
                    }
                }
                else if (User.Role == UserRole.CustomerManager || User.Role == UserRole.CustomerUser)
                {
                    //var customerForFFOrderForCustomerUsers = _dbContext.QuiltLocations.Where(q => q.Active && !q.isDeleted && q.Order.OrderStatusId != (int)OrderStatusEnum.Closed && q.QuiltStatusId == 1 && q.CurrentLocation != null && (q.CurrentLocation.Customer.CustGroupId.Value == currentUserCustomerGroupId || (q.CurrentLocation.Customer.IsFreightForwarder && q.Order.CustomerId == currentUserCustomerId))).Select(q => q.Order.CustomerId).Distinct().ToList();
                    var custGroupIds = _dbContext.CustomerGroupMappings.Where(c => destinationLocation != null && c.CustomerId == destinationLocation.CustomerId && c.CustGroup != null && c.CustGroupId != 0).Select(c => c.CustGroupId).Distinct().ToList();
                    if ((model.CustomerGroupId != currentUserCustomerGroupId) || (destinationLocation != null && destinationLocation.LocationTypeId != (int)LocationTypeEnum.ServiceCenterLocation && !custGroupIds.Contains(currentUserCustomerGroupId ?? 0) && destinationLocation.Customer != null && !destinationLocation.Customer.IsFreightForwarder && _dbContext.QuiltLocations.FirstOrDefault(c => c.Order.CustomerId == destinationLocation.CustomerId) == null))
                    {
                        _baseViewModel.ChangeStatePopup("You are not authorized to perform operations for this location. ", HttpStatusCode.InternalServerError);
                        return false;
                    }
                }
                else
                {
                    List<int> customerIds = new List<int>();
                    List<int> modelLocationIds = new List<int>();
                    List<int> customerGroupIds = new List<int>();
                    if (model.CustomerGroupId > 0) customerGroupIds.Add(model.CustomerGroupId);
                    if (model.CustomerId > 0)
                    {
                        customerIds.Add(model.CustomerId);
                    }
                    if (model.LocationId > 0 && destinationLocation != null && destinationLocation.LocationTypeId != (int)LocationTypeEnum.ServiceCenterLocation)
                    {
                        modelLocationIds.Add(model.LocationId);
                    }
                    if (!_parameterValidator.ValidateParameters(cusIds: customerIds, locatIds: modelLocationIds, custGroupIds: customerGroupIds))
                    {
                        return false;
                    }
                }
                using var transaction = _dbContext.Database.BeginTransaction();
                var shipment = new Shipment();
                Order order = null;
                Customer customer = null;
                int currentCustomerId = 0;
                var roleConfig = _dbContext.RoleConfiguration.FirstOrDefault(m => m.Role.Name.ToLower() == userRole.ToLower() && m.IsActive);
                //var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                //var destinationLocation = _dbContext.Locations.FirstOrDefault(m => m.Id == model.LocationId && m.Active && !m.isDeleted);
                var firstQuiltInventory = quilts.FirstOrDefault(q => q.SerialNumber == model.Inventories.First());
                if (firstQuiltInventory != null)
                {
                    var quiltLocation = currentQuiltLocations.FirstOrDefault(q => q.QuiltId == firstQuiltInventory.Id);
                    currentCustomerId = quiltLocation?.CurrentLocation?.CustomerId ?? 0;
                }
                else
                {
                    var firstPalletInventory = pallets.FirstOrDefault(p => p.SerialNumber == model.Inventories.First());
                    if (firstPalletInventory != null)
                    {
                        var palletMapping = palletMappings.FirstOrDefault(p => p.Pallet.Id == firstPalletInventory.Id);
                        currentCustomerId = palletMapping?.Location?.CustomerId ?? 0;
                    }
                }
                if (roleConfig == null || (currentUserMapping == null && roleConfig.ValidateUserMapping))
                {
                    _baseViewModel.ChangeStatePopup($"Invalid User", HttpStatusCode.BadRequest, 0, null, null);
                    transaction.Rollback();
                    return false;
                }
                if (model.OrderId.HasValue && model.OrderId != 0)
                {
                    order = _dbContext.Orders.Include(m => m.OrderInfo).FirstOrDefault(o => o.Id == model.OrderId.Value && !o.isDeleted);

                    if (order == null)
                    {
                        _baseViewModel.ChangeStatePopup($"Invalid Order Number.", HttpStatusCode.BadRequest, 0, null, null);
                        transaction.Rollback();
                        return false;
                    }
                    if (order.OrderTypeId != (int)OrderTypeEnum.Transfer && order.ShipTo != null && order.ShipTo.NotUsedQT)
                    {
                        //var shipToLocation = _dbContext.Locations.FirstOrDefault(l => l.Id == order.ShipTo.Id && !l.isDeleted);
                        //if (shipToLocation == null || shipToLocation.Customer == null || !shipToLocation.Customer.IsFreightForwarder)
                        if (destinationLocation != null && destinationLocation.Customer != null && !destinationLocation.Customer.IsFreightForwarder)
                        {
                            _baseViewModel.ChangeStatePopup($"Customer Should be Freight Forwarder", HttpStatusCode.BadRequest, 0, null, null);
                            transaction.Rollback();
                            return false;
                        }
                    }
                    //customer = _dbContext.Customers.FirstOrDefault(c => c.Id == order.CustomerId && !c.isDeleted);
                    customer = order.Customer;
                    shipment.Order = order;
                }
                else
                {
                    if (userRole == UserRole.CustomerManager || userRole == UserRole.CustomerUser)
                    {
                        customer = currentUserMapping.Customer;
                    }
                    if (userRole == UserRole.ConsignmentAdmin || userRole == UserRole.ConsignmentManager || userRole == UserRole.ConsignmentUser)
                    {
                        customer = _dbContext.Customers.FirstOrDefault(c => c.Id == model.CustomerId && !c.isDeleted);
                        if ((currentCustomerId != customer?.Id) || !destinationLocation.IsConsigned)
                        {
                            order = GetSalesOrderForConsignedCustomers(customer);
                            if (order == null)
                            {
                                //_baseViewModel.ChangeState($"Inventories scanned are either not valid for the shipment or does not belong to the same consigned location", HttpStatusCode.BadRequest);
                                transaction.Rollback();
                                return false;
                            }
                            shipment.Order = order;
                        }
                        else
                        {
                            shipment.Order = null;
                        }
                    }
                    else
                    {
                        shipment.Order = null;
                    }

                    if (currentUserCustomerGroupId > 0 && (userRole == UserRole.CustomerAdmin || userRole == UserRole.GlobalCompanyAdmin))
                    {
                        var groupCustomers = _dbContext.CustomerGroupMappings.Where(m => m.CustGroupId == currentUserCustomerGroupId).Select(m => m.CustomerId).ToList();
                        foreach (var item in model.Inventories)
                        {
                            var cust = GetInventoryCustomer(item, quilts, pallets, palletMappings, currentQuiltLocations);
                            if (cust != null && groupCustomers.Contains(cust.Id))
                            {
                                customer = cust;
                                break;
                            }
                        }
                    }
                }
                shipment.ShipmentType = _dbContext.ShipmentTypes.FirstOrDefault(s => s.Id == model.ShipmentTypeId);
                if (userRole != UserRole.GlobalCompanyAdmin && userRole != UserRole.CustomerAdmin && userRole != UserRole.ConsignmentAdmin && userRole != UserRole.MasterAdmin && userRole != UserRole.WarehouseUser)
                {
                    shipment.SourceId = currentUserMapping.Location.Id;
                }

                shipment.CustomerId = (customer != null) ? customer.Id : 0;
                shipment.DestinationId = model.LocationId;
                if (destinationLocation == null)
                {
                    _baseViewModel.ChangeStatePopup($"Shipment Destination is invalid.", HttpStatusCode.BadRequest, 0, null, null);
                    transaction.Rollback();
                    return false;
                }
                shipment.ShipmentETA = _dbContext.ShipmentETAs.FirstOrDefault(s => s.Id == model.ShipmentETAId);
                if (model.CarrierId > 0)
                {
                    shipment.Carrier = _dbContext.Carriers.FirstOrDefault(c => c.Id == model.CarrierId);
                }
                else
                {
                    var carrier = _dbContext.Carriers.FirstOrDefault(c => c.Name == model.CarrierName.ToLower() &&
                    ((userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser) ? true : (c.CustomerId == customer.Id || c.CustomerId == null)));
                    if (carrier == null)
                    {
                        if (userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser)
                        {
                            shipment.Carrier = new Carrier() { Name = model.CarrierName, IsPreferred = true, CustomerId = null };
                        }
                        else
                        {
                            shipment.Carrier = new Carrier() { Name = model.CarrierName, IsPreferred = false, Customer = customer, CustomerId = customer.Id };
                        }
                    }
                    else if (carrier.CustomerId != null)
                    {
                        if (userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser)
                        {
                            _dbContext.Carriers.Where(c => c.Name == model.CarrierName.ToLower()).ToList().ForEach(m =>
                            m.isDeleted = true);
                            shipment.Carrier = new Carrier() { Name = model.CarrierName, IsPreferred = true, CustomerId = null };
                        }
                        else
                        {
                            if (carrier.CustomerId == customer.Id)
                            {
                                _baseViewModel.ChangeStatePopup($"Carrier already exists.", HttpStatusCode.BadRequest, 0, null, null);
                                transaction.Rollback();
                                return false;
                            }
                            else
                            {
                                shipment.Carrier = new Carrier() { Name = model.CarrierName, IsPreferred = false, Customer = customer, CustomerId = customer.Id };
                            }
                        }
                    }
                    else
                    {
                        _baseViewModel.ChangeStatePopup($"Carrier already exists.", HttpStatusCode.BadRequest, 0, null, null);
                        transaction.Rollback();
                        return false;
                    }
                }
                shipment.AdditionalNotes = model.AdditionalNotes;
                shipment.PRONumber = model.PRONumber;
                shipment.ShipmentNumber = model.ShipmentNumber;
                shipment.ShippingDate = model.ShippingDate;
                shipment.AirWayBillNo = model.AirWayBillNo;
                shipment.ShipmentDetails = new List<ShipmentDetail>();
                _dbContext.Shipments.Add(shipment);
                _dbContext.SaveChanges();
                List<string> invalidQuilts = new();
                List<string> maxReachedCounts = new();
                List<string> errorDetails = new();
                List<OrderViewModel> transferOrders = new();
                int shipFromLocation = 0; string inventoryType = "";
                List<QuiltMappings> quiltMappings;
                List<QuiltLocation> quiltLocations;
                bool unassignedInventory = false;
                bool assignedToOtherCustomer = false;
                bool quiltsForPalletProcessed = false;
                var shipmentConfigs = _dbContext.ShipmentConfiguration.Where(m => m.InventoryStatusConfiguration.RoleConfigurationId == roleConfig.Id).ToList();
                var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToArray();
                List<int> locationIds = _dbContext.Locations.Where(l => custIds.Contains(l.CustomerId ?? 0) && l.Active && !l.isDeleted).Select(l => l.Id).ToList();
                bool internalShipmentProcessed = false;
                foreach (var inventory in model.Inventories.Distinct())
                {
                    var quilt = quilts.FirstOrDefault(q => q.SerialNumber == inventory && !q.isDeleted);
                    if (quilt == null)
                    {
                        var palletInventory = pallets.FirstOrDefault(q => q.SerialNumber == inventory && !q.isDeleted);
                        if (palletInventory == null)
                        {
                            HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Quilt/Pallet Number {inventory} not found.");
                            continue;
                        }
                        inventoryType = "Pallet";
                        if (palletInventory.Quilts?.Count == 0 && palletInventory.TotalQuilts > 0)
                        {
                            if (roleConfig.AllowMockPalletShipment)
                            {
                                var quiltLocationsForOrder = _dbContext.QuiltLocations.Where(q => q.Order.CustomerId == customer.Id && q.QuiltStatusId == (int)InventoryStatusEnum.Received && !q.isDeleted && q.Active).Count();
                                if (palletInventory.TotalQuilts > quiltLocationsForOrder)
                                {
                                    HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"You don't have enough quilts to ship in Mock Pallet {inventory}.");
                                    continue;
                                }
                                _dbContext.PalletMappings.Add(new PalletMappings() { Order = order, Pallet = palletInventory, PalletStatusId = 2, CompanyId = customer.Id, CustomerGroupId = customer.CustGroupId, ShipmentId = shipment.Id });
                                continue;
                            }
                            else
                            {
                                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"You are not authorized to ship Mock Pallet {inventory}.");
                                continue;
                            }
                        }
                        PalletMappings palletMapping = null;
                        if (roleConfig.ShipmentLocationTypeId != null)
                        {
                            palletMapping = palletMappings.FirstOrDefault(p => p.Pallet.SerialNumber == inventory && p.Location != null && p.Location.LocationTypeId == roleConfig.ShipmentLocationTypeId && !p.isDeleted);
                            if (palletMapping != null)
                            {

                                if ((userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser) && palletMapping.Order != null && palletMapping.Order.Id != order.Id)
                                {
                                    HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"{inventoryType} {inventory} Assigned to some other Customer/Order.");
                                    continue;
                                }
                                var palletStatus = palletStatues.FirstOrDefault(p => p.Id == palletMapping.PalletStatusId);
                                if (!ValidateShipmentConfiguration(inventoryType, palletMapping.PalletStatusId, palletStatus?.Status ?? "", roleConfig.Id, inventory, invalidQuilts, errorDetails, destinationLocation, shipment.ShipmentType, shipmentConfigs, out _))
                                {
                                    continue;
                                }
                            }
                            //else
                            //{
                            //    HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"{inventoryType} {inventory} not not in your inventory");
                            //    continue;
                            //}

                        }
                        else if (roleConfig.ValidateUserMapping)
                        {
                            if (custGroupId > 0)
                            {


                                palletMapping = palletMappings.FirstOrDefault(p => p.Pallet.SerialNumber == inventory && !p.isDeleted && locationIds.Contains(p.LocationId ?? 0));
                            }

                            else
                            {
                                palletMapping = palletMappings.FirstOrDefault(p => p.Pallet.SerialNumber == inventory && !p.isDeleted && p.LocationId == currentUserMapping.LocationId);
                            }

                            if (palletMapping != null)
                            {
                                var palletStatus = palletStatues.FirstOrDefault(p => p.Id == palletMapping.PalletStatusId);
                                if (!ValidateShipmentConfiguration(inventoryType, palletMapping.PalletStatusId, palletStatus?.Status ?? "", roleConfig.Id, inventory, invalidQuilts, errorDetails, destinationLocation, shipment.ShipmentType, shipmentConfigs, out _))
                                {
                                    continue;
                                }
                            }
                            else
                            {
                                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"{inventoryType} {inventory} not not in your inventory");
                                continue;
                            }
                        }

                        var quiltsInPallet = palletInventory.Quilts?.ToList();
                        quiltMappings = new List<QuiltMappings>();
                        quiltLocations = new List<QuiltLocation>();
                        if (palletMapping != null && shipFromLocation == 0)
                        {
                            if (custGroupId > 0)
                            {
                                //var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                                if (!custIds.Contains((int)(palletMapping?.Location?.CustomerId ?? 0)))
                                {
                                    _baseViewModel.ChangeState($"{inventoryType} {inventory} is not in your inventory.", HttpStatusCode.BadRequest);
                                    transaction.Rollback();
                                    return false;
                                }
                            }
                            shipFromLocation = palletMapping.Location.Id;
                        }
                        foreach (var quiltInPallet in quiltsInPallet)
                        {
                            bool isProcessed = ProcessQuiltForShipment(roleConfig, userRole, currentUserMapping, "Quilt", inventory, quiltInPallet, customer,
                                            order, ref shipFromLocation, invalidQuilts, errorDetails, shipment, destinationLocation, quiltMappings,
                                            quiltLocations, ref unassignedInventory, ref assignedToOtherCustomer, transferOrders, maxReachedCounts, shipmentConfigs, currentQuiltLocations, currentQuiltMappings, custIds, custGroupId);
                            if (!isProcessed || (model.ShipmentTypeId == (int)ShipmentTypeEnum.InternalTransfer))
                            {
                                quiltMappings.Clear();
                                quiltLocations.Clear();
                                if (model.ShipmentTypeId == (int)ShipmentTypeEnum.InternalTransfer)
                                {
                                    internalShipmentProcessed = true;
                                }
                                //break;
                            }
                            else
                            {
                                if (model.ShipmentTypeId != (int)ShipmentTypeEnum.InternalTransfer && quiltMappings.Any())
                                {
                                    _dbContext.QuiltMappings.AddRange(quiltMappings);
                                }
                                if (model.ShipmentTypeId != (int)ShipmentTypeEnum.InternalTransfer && quiltLocations.Any())
                                {
                                    _dbContext.QuiltLocations.AddRange(quiltLocations);
                                }
                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quiltInPallet.Id, CustomerId = (customer != null) ? customer.Id : null, LocationId = (destinationLocation != null) ? destinationLocation.Id : null, Shipment = shipment, QuiltStatusId = quiltInPallet.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.ShippedToLocation, Reference = $"{((destinationLocation != null) ? destinationLocation.Id : 0)}" });
                                quiltsForPalletProcessed = true;
                            }
                        }

                        if (palletMapping == null && roleConfig.AssignAndShipAllowed)
                        {
                            if (quiltMappings == null || quiltMappings.Count == 0)
                            {
                                continue;
                            }
                            else
                            {
                                unassignedInventory = true;
                                palletMapping = new PalletMappings() { Order = order, Pallet = palletInventory, PalletStatusId = 2, LocationId = null };
                                _dbContext.PalletMappings.AddAsync(palletMapping);
                                palletInventory.AssignedToCustomer = true;
                                _dbContext.QuiltMappings.AddRange(quiltMappings);
                                _dbContext.QuiltLocations.AddRange(quiltLocations);
                            }
                        }
                        if (palletMapping != null && (quiltsForPalletProcessed || internalShipmentProcessed))
                        {
                            palletMapping.Order = order;
                            //if (palletMapping.CompanyId == null || palletMapping.CompanyId <= 0)
                            //{
                            //    palletMapping.CompanyId = (order != null) ? order.CustomerId : customer?.Id;
                            //}
                            palletMapping.Location = null;
                            palletMapping.LocationId = null;
                            palletMapping.PalletStatusId = (int)InventoryStatusEnum.Shipped;
                            palletMapping.ShipmentId = shipment.Id;
                        }
                        continue;
                    }
                    else
                    {
                        quiltMappings = new List<QuiltMappings>();
                        quiltLocations = new List<QuiltLocation>();
                        inventoryType = "Quilt";
                        bool isProcessed = ProcessQuiltForShipment(roleConfig, userRole, currentUserMapping, inventoryType, inventory, quilt, customer,
                            order, ref shipFromLocation, invalidQuilts, errorDetails, shipment, destinationLocation, quiltMappings,
                            quiltLocations, ref unassignedInventory, ref assignedToOtherCustomer, transferOrders, maxReachedCounts, shipmentConfigs, currentQuiltLocations, currentQuiltMappings, custIds, custGroupId);
                        //if (userRole == UserRole.ConsignmentAdmin || userRole == UserRole.ConsignmentManager || userRole == UserRole.ConsignmentUser)
                        //{
                        //    QuiltMappings quiltMapping = new()
                        //    {
                        //        Order = order,
                        //        Quilt = quilt,
                        //        QuiltStatusId = 2,
                        //        ShipmentId = shipment.Id
                        //    };
                        //    quiltMappings.Add(quiltMapping);
                        //}
                        if (isProcessed)
                        {
                            if (model.ShipmentTypeId != (int)ShipmentTypeEnum.InternalTransfer && quiltMappings.Any())
                            {
                                _dbContext.QuiltMappings.AddRange(quiltMappings);
                            }
                            if (model.ShipmentTypeId != (int)ShipmentTypeEnum.InternalTransfer && quiltLocations.Any())
                            {
                                _dbContext.QuiltLocations.AddRange(quiltLocations);
                            }
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, CustomerId = (customer != null) ? customer.Id : null, LocationId = (destinationLocation != null) ? destinationLocation.Id : null, Shipment = shipment, QuiltStatusId = quilt.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.ShippedToLocation, Reference = $"{((destinationLocation != null) ? destinationLocation.Id : 0)}" });
                            var pallet = quilt.Pallet;
                            if (pallet != null)
                            {
                                pallet.Quilts.Remove(quilt);
                                pallet.TotalQuilts--;
                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, PalletId = pallet.Id, QuiltActionId = (int)QuiltActionEnum.RemovedFromPallet, Reference = $"{((pallet != null) ? pallet.Id : 0)}" });
                                if (pallet.TotalQuilts == 0)
                                {
                                    pallet.isDeleted = true;
                                    pallet.Active = false;
                                    //_dbContext.Pallets.Remove(pallet);
                                }
                            }

                        }
                        else
                        {
                            continue;
                        }
                    }
                }

                if (invalidQuilts.Count > 0 && !model.IgnoreInvalidQuilts)
                {
                    string customMsg = "Some Quilts can't be shipped.";
                    if (invalidQuilts.Count == model.Inventories.Count())
                    {
                        _baseViewModel.ChangeStatePopup($"{customMsg}", HttpStatusCode.BadRequest, 0, invalidQuilts, errorDetails);
                    }
                    else
                    {
                        _baseViewModel.ChangeStateConfirm($"{customMsg} Please confirm if you want to ship remaining quilts?", HttpStatusCode.BadRequest, 3, invalidQuilts, errorDetails);
                    }
                    transaction.Rollback();
                    return false;
                }
                if (unassignedInventory && !model.ConfirmAssignShip)
                {
                    _baseViewModel.ChangeStateConfirm($"Some quilts are not assigned to customer. Please confirm if you want assign and ship? ", HttpStatusCode.BadRequest, 1, invalidQuilts, null);
                    transaction.Rollback();
                    return false;
                }
                if (assignedToOtherCustomer && !model.ConfirmCustomerAssign)
                {
                    //invalidQuilts.Add();
                    //string invalidList = "";
                    //foreach (var quilt in invalidQuilts)
                    //{
                    //    invalidList = invalidList + quilt + ",";
                    //}
                    //string invalidListResult = "";
                    //if (invalidList.Length > 1)
                    //{
                    //    invalidListResult = invalidList.Remove(invalidList.Length - 1);
                    //}
                    _baseViewModel.ChangeStateConfirm($"Some Quilts are assigned to another customer. Please confirm if you want to change the assignment to the selected customer.", HttpStatusCode.BadRequest, 2, invalidQuilts, null);
                    transaction.Rollback();
                    return false;
                }
                try
                {
                    if (order != null && order.Id == 0)
                    {
                        order.QuiltsOrdered = order.TotalQuilts = order.OrderInfo.Sum(o => o.QuiltsAdded);
                    }
                    if (userRole != UserRole.ServiceCenterManager && userRole != UserRole.ServiceCenterUser)
                    {
                        shipment.SourceId = shipFromLocation;
                    }
                    if (shipment.SourceId == shipment.DestinationId)
                    {
                        _baseViewModel.ChangeState($"Source and Destination cannot be same.", HttpStatusCode.BadRequest);
                        transaction.Rollback();
                        return false;
                    }
                    if ((userRole == UserRole.ConsignmentAdmin || userRole == UserRole.ConsignmentManager || userRole == UserRole.ConsignmentUser) && ((currentCustomerId != customer?.Id) || !destinationLocation.IsConsigned))
                    {
                        bool retValue = addSellOrderInEicor(transferOrders, model.AirWayBillNo ?? "", order.OrderNumber);
                        if (retValue)
                        {
                            await _dbContext.SaveChangesAsync();
                        }
                        else
                        {
                            _baseViewModel.ChangeStatePopup($"An error occured while creating order in Epicor.", HttpStatusCode.BadRequest);
                            transaction.Rollback();
                            return false;
                        }
                    }
                    await _dbContext.SaveChangesAsync();
                    if (shipment.ShipmentDetails.Count == 0)
                    {
                        _baseViewModel.ChangeStatePopup($"Shipment not created. Please check if scanned Serial numbers are in OnHand/Received status.", HttpStatusCode.BadRequest);
                        transaction.Rollback();
                        return false;
                    }
                    var isChanged = await _dbContext.SaveChangesAsync();
                    if (userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser)
                    {
                        if (order != null)
                        {
                            if (order.OrderTypeId == (int)OrderTypeEnum.Transfer)
                            {
                                var packNumCounts = PreparePackNumCounts(order, model.Inventories.Except(invalidQuilts), quilts, pallets);
                                if (packNumCounts == null)
                                {
                                    //_baseViewModel.ChangeStatePopup($"Order do not contains the valid packnum for the quilts scanned.", HttpStatusCode.BadRequest);
                                    transaction.Rollback();
                                    return false;
                                }
                                foreach (var packNumItem in packNumCounts)
                                {
                                    var orderInfos = order.OrderInfo.Where(o => o.PackNum == packNumItem.PackNum);
                                    foreach (var orderInfo in orderInfos)
                                    {
                                        if (!packNumItem.InventoriesByPartNumber.ContainsKey(orderInfo?.PartNumber?.PartNumber) || orderInfo.QuiltsAdded != packNumItem.InventoriesByPartNumber[orderInfo?.PartNumber?.PartNumber])
                                        {
                                            string partNumberDetails = "";
                                            foreach (var orderInfoDetail in orderInfos)
                                            {
                                                partNumberDetails = partNumberDetails + " " + orderInfoDetail.QuiltsAdded.ToString() + " quilts of " + orderInfoDetail.PartNumber.PartNumber + ",";
                                            }
                                            partNumberDetails = partNumberDetails.Remove(partNumberDetails.Length - 1);
                                            _baseViewModel.ChangeStatePopup($"Transfer Order must contain all the quilts ordered for all part numbers for a single packnumber. This shipment should have {partNumberDetails}", HttpStatusCode.BadRequest);
                                            transaction.Rollback();
                                            return false;
                                        }
                                    }
                                }

                            }
                            var totalQuilts = order.TotalQuilts;
                            var shippedQuilts = _dbContext.QuiltMappings.Where(q => q.Order.Id == order.Id && q.QuiltStatusId < 3 && !q.isDeleted && q.Active).Count();
                            if (shippedQuilts == totalQuilts)
                            {
                                order.OrderStatusId = 3;
                            }
                            else if (shippedQuilts > 0)
                            {
                                order.OrderStatusId = 2;
                            }
                            _dbContext.SaveChanges();
                        }
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _baseViewModel.ChangeStatePopup("Cannot add shipment", HttpStatusCode.InternalServerError);
                    _baseViewModel.Exception = BaseViewModel.MapException(ex);
                    return false;
                }
                string message = "";
                if (maxReachedCounts.Count > 0)
                {
                    message = customer != null && !string.IsNullOrEmpty(customer.Message) ? $"Quilt has reached its maximum uses. Please DO NOT use!! Please return/dispose of… {customer.Message} {string.Join(',', maxReachedCounts)}" : $"Quilt has reached its maximum uses. Please DO NOT use!! Please return/dispose of… Mentioned quilts has reached their max EOL counts {string.Join(',', maxReachedCounts)}";
                }
                var token = GetAuthorizationToken();
                var loginHistory = _dbContext.LogInHistory.FirstOrDefault(l => l.Token == token && !l.isDeleted && l.Active);
                if (loginHistory != null)
                {
                    loginHistory.IsShipped = true;
                    if (loginHistory.LoginActivityDetails != null)
                    {
                        var existingLoginActivityDetail = loginHistory.LoginActivityDetails.FirstOrDefault(l => l.Order?.Id == order?.Id);
                        if (existingLoginActivityDetail != null)
                        {
                            existingLoginActivityDetail.ShipmentId = shipment.Id;
                            existingLoginActivityDetail.ShippedCount += model.Inventories.Count() - invalidQuilts.Count();
                        }
                        else
                        {
                            LoginActivityDetail loginActivityDetail = new LoginActivityDetail()
                            {
                                LogInHistoryId = loginHistory.Id,
                                Order = order,
                                ShipmentId = shipment.Id,
                                ShippedCount = model.Inventories.Count() - invalidQuilts.Count(),
                                ReceivedCount = 0
                            };
                            loginHistory.LoginActivityDetails.Add(loginActivityDetail);
                        }
                    }
                    else
                    {
                        List<LoginActivityDetail> loginActivityDetails = new List<LoginActivityDetail>();
                        LoginActivityDetail loginActivityDetail = new LoginActivityDetail()
                        {
                            LogInHistoryId = loginHistory.Id,
                            Order = order,
                            ShipmentId = shipment.Id,
                            ShippedCount = model.Inventories.Count() - invalidQuilts.Count(),
                            ReceivedCount = 0
                        };
                        loginActivityDetails.Add(loginActivityDetail);
                        loginHistory.LoginActivityDetails = loginActivityDetails;
                    }
                    _dbContext.SaveChanges();
                }
                _baseViewModel.ChangeStatePopup($"Shipments Added Successfully. {message}", HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeStatePopup(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }
        */
        private bool ProcessQuiltForShipment(RoleConfiguration roleConfig, string userRole, UserMappings userMapping, string inventoryType, string inventory, Quilt quilt, Customer customer, Order order, ref int shipFromLocation, List<string> invalidQuilts, List<string> errorDetails, Shipment shipment, Location destinationLocation, List<QuiltMappings> quiltMappings, List<QuiltLocation> quiltLocations, ref bool unassignedInventory, ref bool assignedToOtherCustomer, List<OrderViewModel> transferOrders, List<string> maxReachedCounts, List<ShipmentConfiguration> shipmentConfigs, List<QuiltLocation> currentQuiltLocations, List<QuiltMappings> currentQuiltMappings, int[] custIds, int custGroupId = 0)
        {
            QuiltLocation quiltLocation = null;
            QuiltMappings quiltMapping = null;
            int currentLocation = 0;
            bool adjustEOL = false;

            if (userRole == UserRole.ConsignmentAdmin)
            {
                quiltLocation = currentQuiltLocations.FirstOrDefault(p => p.QuiltId == quilt.Id && p.CurrentLocation != null &&
                                      p.CurrentLocation.IsConsigned && p.Active && !p.isDeleted);
            }
            if (userRole == UserRole.GlobalCompanyAdmin || userRole == UserRole.CustomerAdmin)
            {
                quiltLocation = currentQuiltLocations.FirstOrDefault(p => p.QuiltId == quilt.Id && p.CurrentLocation != null &&
                                      p.Active && !p.isDeleted);
            }
            else if (roleConfig.ShipmentLocationTypeId != null)
            {
                quiltLocation = currentQuiltLocations.FirstOrDefault(p => p.QuiltId == quilt.Id && p.CurrentLocation != null &&
                   ((roleConfig.ShipmentLocationTypeId == (int)LocationTypeEnum.ConsignedLocation) ? p.CurrentLocation.IsConsigned : p.CurrentLocation.LocationTypeId == roleConfig.ShipmentLocationTypeId) && p.Active && !p.isDeleted);
            }

            else if (roleConfig.ValidateUserMapping)
            {
                quiltLocation = currentQuiltLocations.FirstOrDefault(p => p.QuiltId == quilt.Id && p.CurrentLocation != null && p.LocationId == userMapping.LocationId && p.Active && !p.isDeleted);
            }
            if (shipment.ShipmentTypeId == (int)ShipmentTypeEnum.InternalTransfer && quilt.AssignedToCustomer.HasValue && quilt.AssignedToCustomer.Value)
            {
                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"{shipment.ShipmentType.Type} not allowd as {inventoryType} {inventory} is assigned to customer. ");
                return false;
            }
            if (quiltLocation == null && !roleConfig.AssignAndShipAllowed)
            {
                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"{inventoryType} {inventory} not in your inventory");
                return false;
            }
            else
            {
                if ((userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser) && quiltLocation != null && quiltLocation.Order != null)
                {
                    if (quiltLocation.Order.Id != order.Id)
                    {
                        HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"{inventoryType} {inventory} is assigned to some other Customer/Order.");
                        return false;
                    }
                    else
                    {
                        if (order?.OrderTypeId == (int)OrderTypeEnum.Transfer)
                        {
                            var orderInfo = order.OrderInfo.FirstOrDefault(m => m.PartNumber.PartNumber == quilt.QuiltSeries.InventoryMappings.PartNumber);
                            //if (orderInfo != null)
                            //{
                            //    if (orderInfo.PackNum == null || orderInfo.PackNum == 0)
                            //    {
                            //        HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"{inventoryType} {inventory} does not have a valid Pack Number.");
                            //        return false;
                            //    }
                            //}
                            if (orderInfo == null)
                            {
                                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Invalid part number for Quilt {quilt.SerialNumber}.");
                                return false;
                            }
                        }
                    }
                }
                var status = quiltLocation != null ? quiltLocation.QuiltStatus : quilt.QuiltStatus;

                if (!ValidateShipmentConfiguration(inventoryType, status.Id, status.Status, roleConfig.Id, inventory, invalidQuilts, errorDetails, destinationLocation, shipment.ShipmentType, shipmentConfigs, out adjustEOL))
                {
                    if (customer != null && customer.SpecialCustomer && quilt.ProtectedCount >= customer.EOL)
                    {
                        if (quiltLocation != null && quiltLocation.Order != null && quiltLocation.Order.CustomerId != customer.Id && quilt.ProtectedCount >= quiltLocation.Order.Customer.EOL)
                        {
                            if (invalidQuilts.Count > 0)
                            {
                                invalidQuilts.RemoveAt(invalidQuilts.Count - 1);
                            }
                            if (errorDetails.Count > 0)
                            {
                                errorDetails.RemoveAt(errorDetails.Count - 1);
                            }
                            if (!string.IsNullOrEmpty(customer.Message))
                                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Quilt has reached its maximum uses. Please DO NOT use!! Please return/dispose of… Quilt {inventory} {customer.Message}.");
                            else
                                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Quilt has reached its maximum uses. Please DO NOT use!! Please return/dispose of… Quilt {inventory} reached its EOL cycle.");
                        }
                    }
                    return false;
                }
            }
            if (customer != null)
            {
                if (quilt.Customer != null && !customer.IsFreightForwarder && quilt.Customer.SpecialCustomer && quilt.CustomerId.HasValue && quilt.CustomerId != customer.Id)
                {
                    HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Quilt {quilt.SerialNumber} is private to customer.");
                    return false;
                }
                if (customer.SpecialCustomer)
                {
                    if (adjustEOL)
                    {
                        if (quilt.ProtectedCount < customer.EOL)
                        {
                            quilt.ProtectedCount += 1;
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.EOLIncreasedBy, Reference = $"{1}" });
                            if (quilt.ProtectedCount == customer.EOL)
                            {
                                maxReachedCounts.Add(quilt.SerialNumber);
                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, CustomerId = (customer != null) ? customer.Id : null, LocationId = (destinationLocation != null) ? destinationLocation.Id : null, OrderId = (order != null) ? order.Id : null, QuiltStatusId = quilt.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.EOLReached, Reference = $"{quilt.Id}" });
                            }
                        }
                        else
                        {
                            if (quiltLocation != null && quiltLocation.Order != null && quiltLocation.Order.CustomerId != customer.Id && quilt.ProtectedCount < quiltLocation.Order.Customer.EOL)
                            {
                                quilt.ProtectedCount += 1;
                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.EOLIncreasedBy, Reference = $"{1}" });
                                if (quilt.ProtectedCount == quiltLocation.Order.Customer.EOL)
                                {
                                    maxReachedCounts.Add(quilt.SerialNumber);
                                    _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, CustomerId = (customer != null) ? customer.Id : null, LocationId = (destinationLocation != null) ? destinationLocation.Id : null, OrderId = (order != null) ? order.Id : null, QuiltStatusId = quilt.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.EOLReached, Reference = $"{quilt.Id}" });
                                }
                            }
                            else
                            {
                                HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Quilt has reached its maximum uses. Please DO NOT use!! Please return/dispose of… Quilt {inventory} reached its EOL cycle.");
                                return false;
                            }
                        }
                    }
                }
                else
                {
                    if (adjustEOL)
                    {
                        quilt.ProtectedCount += 1;
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.EOLIncreasedBy, Reference = $"{1}" });
                    }
                }
            }


            if (shipFromLocation == 0)
            {
                if (userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser)
                {
                    shipFromLocation = (quilt != null && quilt.LocationId != null) ? quilt.LocationId.Value : 0;
                }
                else if (userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser)
                {
                    if (quilt.LocationId != userMapping.LocationId)
                    {
                        _baseViewModel.ChangeState($"{inventoryType} {inventory} is not in your inventory.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    shipFromLocation = (int)(userMapping.LocationId ?? 0);
                }
                else if (quiltLocation != null)
                {
                    if (custGroupId > 0)
                    {
                        //var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                        if (!custIds.Contains((int)(quiltLocation?.CurrentLocation?.CustomerId ?? 0)))
                        {
                            _baseViewModel.ChangeState($"{inventoryType} {inventory} is not in your inventory.", HttpStatusCode.BadRequest);
                            return false;
                        }
                    }
                    shipFromLocation = quiltLocation.LocationId.Value;
                }
                //else if (roleConfig.AssignAndShipAllowed)
                //{
                //    shipFromLocation = 1;
                //}
                else
                {
                    HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Unable to ship {inventoryType} {inventory}.");
                    return false;
                }
            }
            else
            {
                if (userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser)
                {
                    currentLocation = (quilt != null && quilt.LocationId != null) ? quilt.LocationId.Value : 0;
                }
                else if (userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser)
                {
                    currentLocation = (int)(userMapping.LocationId ?? 0);
                }
                else if (quiltLocation != null)
                {
                    if (custGroupId > 0)
                    {
                        //var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                        if (!custIds.Contains((int)(quiltLocation?.CurrentLocation?.CustomerId ?? 0)))
                        {
                            _baseViewModel.ChangeState($"{inventoryType} {inventory} is not in your inventory.", HttpStatusCode.BadRequest);
                            return false;
                        }
                    }
                    currentLocation = quiltLocation.LocationId.Value;
                }
                //else if (roleConfig.AssignAndShipAllowed)
                //{
                //    currentLocation = 1;
                //}
                else
                {
                    HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Unable to ship {inventoryType} {inventory}.");
                    return false;
                }
                if (currentLocation != shipFromLocation)
                {
                    HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"{inventoryType} {inventory} not available at same location.");
                    return false;
                }
            }

            if (quiltLocation != null)
            {
                quiltMapping = currentQuiltMappings.FirstOrDefault(p => p.QuiltId == quilt.Id && p.OrderId == quiltLocation.OrderId && p.Active && !p.isDeleted);
                if (quiltMapping == null)
                {
                    HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Quilt {quilt.SerialNumber} has invalid customer mapping.");
                    return false;
                }
            }

            if (quiltLocation == null && roleConfig.AssignAndShipAllowed)
            {
                if (order != null && order.Id > 0)
                {
                    if (order.OrderInfo != null)
                    {
                        var orderInfos = order.OrderInfo.Where(m => m.PartNumber.PartNumber == quilt.QuiltSeries.InventoryMappings.PartNumber).ToList();
                        if (orderInfos == null || orderInfos.Count() <= 0)
                        {
                            HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"Invalid part number for Quilt {quilt.SerialNumber}.");
                            return false;
                        }
                        var orderInfo = orderInfos.FirstOrDefault(m => m.QuiltsRemaining > 0);
                        //if (orderInfo != null)
                        //{
                        //    if (order.OrderTypeId == (int)OrderTypeEnum.Transfer && (userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser)) 
                        //    {
                        //        if (orderInfo.PackNum == null || orderInfo.PackNum == 0)
                        //        {
                        //            HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"{inventoryType} {inventory} does not have a valid Pack Number.");
                        //            return false;
                        //        }
                        //    }
                        //}
                        if (orderInfo == null)
                        {
                            HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"You have reached the needed quantity for the part number {orderInfo?.PartNumber?.PartNumber} for this order.");
                            return false;
                        }
                        else
                        {
                            orderInfo.QuiltsRemaining--;
                        }

                    }
                    else
                    {
                        HandleInvalidInventory(invalidQuilts, errorDetails, inventory, $"You have reached the needed quantity for this order.");
                        return false;
                    }
                }
                if (shipment.ShipmentTypeId != (int)ShipmentTypeEnum.InternalTransfer)
                {
                    unassignedInventory = true;
                    quiltMapping = new QuiltMappings();
                    quiltLocation = new QuiltLocation();
                    quiltMapping.Order = quiltLocation.Order = order;
                    quiltMapping.Quilt = quiltLocation.Quilt = quilt;


                    quilt.AssignedToCustomer = true;

                    quilt.AssignedDate = DateTime.UtcNow;
                    if (customer != null && customer.SpecialCustomer)
                    {
                        //_dbContext.QuiltHistory.Add(new QuiltHistory() { OrderId = order.Id, QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.MarkedPrivateToCustomer, Reference = $"{(order.Customer.IsEpicoreIntegrated ? order.Customer.CustomerId : order.Customer.CustomerNumber)}" });
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { OrderId = order.Id, QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.MarkedPrivateToCustomer, Reference = $"{(order.Customer.IsEpicoreIntegrated ? order.Customer.CustomerId : order.Customer.CustomerNumber)}" });
                        quilt.IsPrivate = true;
                        quilt.CustomerId = customer.Id;
                    }
                    else
                    {
                        quilt.IsPrivate = false;
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.RemovedFromPrivateQuilt, Reference = $"{quilt.Id}" });
                        quilt.CustomerId = null;
                    }
                    if (order != null && order.OrderType.Type == OrderTypeEnum.Transfer.ToString())
                    {
                        quiltMapping.IsTransfer = quiltLocation.IsTransfer = true;
                    }
                    quiltMappings.Add(quiltMapping);
                    quiltLocations.Add(quiltLocation);
                }
                else
                {
                    quilt.LocationId = null;
                    shipment.ShipmentDetails.Add(new ShipmentDetail() { ShipmentId = shipment.Id, Quilt = quilt, QuiltStatusId = 2, ShipDate = shipment.ShippingDate });
                    return true;
                }
            }
            if ((userRole == UserRole.ConsignmentAdmin || userRole == UserRole.ConsignmentManager || userRole == UserRole.ConsignmentUser) && (destinationLocation.LocationTypeId == (int)LocationTypeEnum.CustomerLocation || destinationLocation.IsConsigned))
            {
                if (quiltLocation != null && quiltLocation.Order != null && quiltLocation.Order.Customer.Id != customer.Id)
                {
                    assignedToOtherCustomer = true;
                }
                if (quiltLocation?.Order?.OrderTypeId == (int)OrderTypeEnum.Transfer)
                {
                    quiltLocation.TransferOrder = quiltLocation.Order;
                }
                if (order?.OrderTypeId == (int)OrderTypeEnum.Purchased && order.IsSaleOrder == true)
                {
                    quiltLocation.Order = order;

                    var orderInfo = order.OrderInfo.FirstOrDefault(m => m.PartNumber.PartNumber == quilt.QuiltSeries.InventoryMappings.PartNumber);
                    if (orderInfo != null)
                    {
                        orderInfo.QuiltsAdded++;
                    }
                    else
                    {
                        order.OrderInfo.Add(new OrderInfo() { OrderId = order.Id, QuiltsAdded = 1, QuiltsRemaining = 0, PartNumber = quilt.QuiltSeries.InventoryMappings });
                    }
                    ManageTransferOrders(transferOrders, quiltLocation, quilt, quilt.QuiltSeries.InventoryMappings);
                    quilt.IsConsigned = false;
                    quilt.TransferOrderId = order.Id;
                    QuiltMappings quiltMap = new()
                    {
                        Order = order,
                        Quilt = quilt,
                        QuiltStatusId = 2,
                        ShipmentId = shipment.Id
                    };
                    quiltMappings.Add(quiltMap);
                }
            }

            if (userRole == UserRole.MasterAdmin || userRole == UserRole.WarehouseUser || userRole == UserRole.ServiceCenterManager || userRole == UserRole.ServiceCenterUser)
            {
                quilt.QuiltStatusId = (int)InventoryStatusEnum.Shipped;
                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = (int)InventoryStatusEnum.Shipped, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{(int)InventoryStatusEnum.Shipped}" });
                if ((quiltMapping != null) && quiltMapping.IsTransfer == true)
                {
                    quiltMapping.Quilt.IsConsigned = true;
                    quiltMapping.Quilt.TransferOrderId = quiltMapping.Order.Id;
                }
            }
            if ((userRole == UserRole.CustomerAdmin || userRole == UserRole.GlobalCompanyAdmin || userRole == UserRole.CustomerManager || userRole == UserRole.CustomerUser) && quiltMapping.QuiltStatusId == (int)InventoryStatusEnum.Retired && quiltLocation.QuiltStatusId == (int)InventoryStatusEnum.Retired)
            {
                //quiltMapping.QuiltStatusId =  (int)InventoryStatusEnum.Retired;
                quiltLocation.QuiltStatusId = (int)InventoryStatusEnum.Shipped;
            }
            else
            {
                quiltMapping.QuiltStatusId = quiltLocation.QuiltStatusId = (int)InventoryStatusEnum.Shipped;
            }
            quiltMapping.ShipmentId = quiltLocation.ShipmentId = shipment.Id;
            quiltLocation.CurrentLocation = null;
            quiltLocation.LocationId = null;
            quilt.Location = null;
            quilt.LocationId = null;
            ShipmentDetail shipmentDetail = new ShipmentDetail() { ShipmentId = shipment.Id, Quilt = quilt, QuiltStatusId = 2, ShipDate = shipment.ShippingDate };
            shipment.ShipmentDetails.Add(shipmentDetail);
            return true;
        }
        public async Task<bool> ReceiveMockPallet(ReceiveShipmentViewModel model, int userType, Location destinationLocation, Order order, int userId = 0)
        {
            var pallet = _dbContext.Pallets.FirstOrDefault(p => p.Id == model.MockPalletId && !p.isDeleted);
            if (pallet == null)
            {
                _baseViewModel.ChangeStatePopup($"Invalid Pallet", HttpStatusCode.BadRequest);
                return false;
            }
            var palletMapping = _dbContext.PalletMappings.FirstOrDefault(p => p.Pallet.SerialNumber == pallet.SerialNumber && p.PalletStatusId == 2 && !p.isDeleted);
            if (palletMapping == null)
            {
                _baseViewModel.ChangeStatePopup($"Pallet {palletMapping?.Pallet.SerialNumber} not eligible to be received", HttpStatusCode.BadRequest);
                return false;
            }
            if (model.Inventories == null || model.Inventories.Count() == 0)
            {
                _baseViewModel.ChangeStatePopup($"Please add quilts against mock pallet {palletMapping?.Pallet.SerialNumber}.", HttpStatusCode.BadRequest);
                return false;
            }
            int count = 0;
            int maxQuilts = pallet.TotalQuilts;
            if (model.Inventories.Count() > maxQuilts)
            {
                _baseViewModel.ChangeStatePopup($"No. of quilts are greater than the allowed quantity for mock pallet.", HttpStatusCode.BadRequest);
                return false;
            }
            var shipment = _dbContext.Shipments.FirstOrDefault(s => s.Id == palletMapping.ShipmentId);
            if (shipment != null && destinationLocation != null)
            {
                if (destinationLocation.Id != shipment.DestinationId)
                {
                    _baseViewModel.ChangeStatePopup($"Mock pallet {palletMapping?.Pallet.SerialNumber} not eligible to be received for {destinationLocation?.Name}", HttpStatusCode.BadRequest);
                    return false;
                }
                else
                {
                    var receivedQuilts = _dbContext.Quilts.Where(m => m.PalletId == pallet.Id).Select(m => m.SerialNumber).AsEnumerable();
                    if (receivedQuilts != null && receivedQuilts.Count() > 0)
                    {
                        model.Inventories = model.Inventories.Except(receivedQuilts);
                        count = receivedQuilts.Count();
                    }

                    List<ShipmentDetail> shipmentDetails = new List<ShipmentDetail>();
                    List<QuiltReceiveHistory> receivingHistory = new List<QuiltReceiveHistory>();
                    List<string> invalidQuils = new List<string>();
                    var sourceLocationId = shipment?.SourceId;
                    foreach (var inventory in model.Inventories)
                    {
                        var quilt = _dbContext.Quilts.FirstOrDefault(q => q.SerialNumber == inventory);
                        if (quilt == null)
                        {
                            invalidQuils.Add(inventory);
                        }
                        if (userType == 1)
                        {
                            var quiltMapping = _dbContext.QuiltMappings.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && q.QuiltStatusId == 1);
                            if (quiltMapping == null)
                            {
                                //quilt not assigned to customer
                                invalidQuils.Add(inventory);
                            }
                            var quiltLocationForMasterAdmin = _dbContext.QuiltLocations.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && q.Order.Id == order.Id && q.QuiltStatusId == 2 && !q.isDeleted);
                            if (quiltLocationForMasterAdmin == null)
                            {
                                //quilt already shipped
                                invalidQuils.Add(inventory);
                            }

                            quiltMapping.Active = false;
                            quiltMapping.ShipmentId = shipment.Id;
                            quiltLocationForMasterAdmin.Active = false;
                            quilt.QuiltStatusId = 5;
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = 5, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{5}" });
                            quilt.AssignedToCustomer = false;
                        }
                        var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && q.QuiltStatusId == 1 && q.CurrentLocation.Id == sourceLocationId);
                        if (quiltLocation == null)
                        {
                            //Quilt not shipped in mock pallet
                            invalidQuils.Add(inventory);
                        }
                        pallet.Quilts?.Add(quilt);
                        quiltLocation.LocationId = destinationLocation.Id;
                        quiltLocation.ShipmentId = shipment.Id;
                        //ManageInventoryScaned(shipment.SourceId, quiltLocation?.Order?.OrderType?.Id);
                        //ManageInventoryScaned(shipment.DestinationId, quiltLocation?.Order?.OrderType?.Id);
                        shipmentDetails.Add(new ShipmentDetail() { ShipmentId = shipment.Id, Quilt = quilt, QuiltStatusId = 1, ShipDate = shipment.ShippingDate, ReceiveDate = DateTime.UtcNow });

                        count++;
                        receivingHistory.Add(new QuiltReceiveHistory() { QuiltId = quilt.Id, SourceId = shipment.SourceId, DestinationId = destinationLocation.Id, UserId = userId, ReceiveDate = DateTime.UtcNow });

                    }
                    if (count > maxQuilts)
                    {
                        _baseViewModel.ChangeStatePopup($"Mock pallet {pallet.SerialNumber} can have max {maxQuilts} quilts", HttpStatusCode.BadRequest);
                        return false;
                    }

                    if (count == maxQuilts)
                    {
                        palletMapping.CompanyId = null;
                        palletMapping.CustomerGroupId = null;
                        palletMapping.LocationId = destinationLocation?.Id;
                        palletMapping.PalletStatusId = 1;
                        pallet.isDeleted = true;
                        if (userType == 1)
                        {
                            shipment.Active = false;
                        }
                        _baseViewModel.ChangeStatePopup("Mock pallet Shipment Received Successfully", HttpStatusCode.OK);
                    }
                    else
                    {
                        if (count > 0)
                        {
                            shipment.ShipmentDetails = shipmentDetails;
                            _dbContext.QuiltReceiveHistories.AddRange(receivingHistory);
                            _dbContext.SaveChanges();
                        }
                        if (invalidQuils.Count > 0)
                        {
                            _baseViewModel.ChangeStatePopup($"{count} out of {maxQuilts} quilt for Mock pallet {pallet.SerialNumber} received Successfully.Some serial number can't be received please verify and try again.", HttpStatusCode.OK, 0, invalidQuils);
                        }
                        else
                        {
                            _baseViewModel.ChangeStatePopup($"{count} out of {maxQuilts} quilt for Mock pallet {pallet.SerialNumber} received Successfully.", HttpStatusCode.OK);
                        }
                    }
                    return true;
                }
            }
            else
            {
                _baseViewModel.ChangeStatePopup($"Invalid mock pallet.", HttpStatusCode.BadRequest);
                return false;
            }
        }
        public async Task<bool> ReceiveShipmentAsync(ReceiveShipmentViewModel model, int userType, int userId = 0, int custGroupId = 0)
        {
            try
            {
                var sysLocations = _dbContext.Locations.Include(m => m.Customer).ToList();
                var customerLocations = sysLocations.Where(l => l.LocationTypeId == (int)LocationTypeEnum.CustomerLocation && !l.IsConsigned && l.Active && !l.isDeleted).Select(l => l.Id).ToList();
                var serviceCenterLocations = sysLocations.Where(l => l.LocationTypeId == (int)LocationTypeEnum.ServiceCenterLocation && l.Active && !l.isDeleted).Select(l => l.Id).ToList();
                //List<int> customerIds = new List<int>();
                //if (model.CustomerId != null && model.CustomerId > 0)
                //{
                //    customerIds.Add((int)model.CustomerId);
                //}
                //if (!_parameterValidator.ValidateParameters(cusIds: customerIds))
                //{
                //    return false;
                //}
                Location destinationLocation = null;
                List<int> locations = new();
                Order order = null;
                Customer customer = null;

                int shipmentOrigin = 0;
                if (model == null)
                {
                    _baseViewModel.ChangeStatePopup("Invalid Inputs. Please try again.", HttpStatusCode.BadRequest);
                    return false;
                }
                if (model.OrderId != null && model.OrderId != 0)
                {
                    order = _dbContext.Orders.FirstOrDefault(o => o.Id == model.OrderId && !o.isDeleted);
                    if (order == null)
                    {
                        _baseViewModel.ChangeStatePopup("Invalid Order", HttpStatusCode.BadRequest);
                        return false;
                    }

                }
                if (model.CustomerId != null && model.CustomerId != 0)
                {
                    customer = _dbContext.Customers.FirstOrDefault(c => c.Id == model.CustomerId && !c.isDeleted);
                    if (customer == null)
                    {
                        _baseViewModel.ChangeStatePopup("Invalid Customer", HttpStatusCode.BadRequest);
                        return false;
                    }
                }
                //else
                //{
                //    _baseViewModel.ChangeStatePopup("Invalid Customer", HttpStatusCode.BadRequest);
                //    return false;
                //}
                List<string> toEmails = new();
                var distributionList = _dbContext.DistributionList.Where(d => (d.EmailScenarioId == 3) && !d.isDeleted).ToList();
                foreach (var distribution in distributionList)
                {
                    var distributionMembers = distribution.DistributionListMembers.ToList();
                    foreach (var member in distributionMembers)
                    {
                        var user = _dbContext.Users.FirstOrDefault(u => u.Id == member.GroupMemberId && !u.isDeleted);
                        string toEmail = user?.Email;
                        toEmails.Add(toEmail);
                    }
                }
                var requestMail = new GroupMailRequest()
                {
                    ToEmails = toEmails,
                    Subject = "Incorrect Receive Update"
                };
                using var streamReader = new StreamReader("Templates/InvalidCustomerReceive.html");
                var mailContent = await streamReader.ReadToEndAsync();
                //if (userType == 1)
                //{
                //    destinationLocation = _dbContext.Locations.FirstOrDefault(l => l.Id == 1 && !l.isDeleted);
                //}
                string partNumber = "";
                List<string> invalidQuils = new();
                List<ReceiveShipmentErrorDetails> receiveShipmentErrorDetails = new List<ReceiveShipmentErrorDetails>();
                var quilts = new List<Quilt>();
                List<string> maxCountQuilts = new();
                List<Shipment> autoShipments = new();
                Dictionary<QuiltLocation, ShipmentDetail> dic = new();
                var validquilts = _dbContext.Quilts.Where(q => model.Inventories.Contains(q.SerialNumber) && !q.isDeleted).ToList();
                var quiltIds = validquilts.Select(m => m.Id);
                var pallets = _dbContext.Pallets.Include(m => m.Quilts).Where(q => model.Inventories.Contains(q.SerialNumber) && !q.isDeleted).ToList();
                var validQuiltSerialNumbers = validquilts.Select(m => m.SerialNumber).ToList();
                var validPalletSerialNumbers = pallets.Select(m => m.SerialNumber).ToList();
                var palletMappings = _dbContext.PalletMappings.Include(m => m.Shipment).Where(p => validPalletSerialNumbers.Contains(p.Pallet.SerialNumber)).ToList();
                var palletIds = pallets.Select(m => m.Id).ToList();
                var currentQuiltLocations = _dbContext.QuiltLocations.Include(m => m.Shipment).Where(p => (validQuiltSerialNumbers.Contains(p.Quilt.SerialNumber) || (p.Quilt.PalletId.HasValue && palletIds.Contains(p.Quilt.PalletId.Value))) && p.Active && !p.isDeleted).ToList();
                var currentQuiltMappings = _dbContext.QuiltMappings.Where(p => (validQuiltSerialNumbers.Contains(p.Quilt.SerialNumber) || (p.Quilt.PalletId.HasValue && palletIds.Contains(p.Quilt.PalletId.Value))) && p.Active && !p.isDeleted).ToList();
                var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                var palletStatues = _dbContext.PalletStatuses.ToList();

                if (userType == 5)
                {
                    destinationLocation = order != null ? order.ShipTo : null;
                }
                else if (userType == 11)
                {
                    foreach (var inventory in model.Inventories)
                    {
                        var quilt = validquilts.FirstOrDefault(q => q.SerialNumber == inventory && !q.isDeleted && q.Active);
                        if (quilt != null)
                        {
                            var quiltLocation = currentQuiltLocations.FirstOrDefault(q => q.QuiltId == quilt.Id && !q.isDeleted && q.Active);
                            if (quiltLocation != null)
                            {

                                if (quiltLocation.Shipment != null)
                                {
                                    var location = sysLocations.FirstOrDefault(l => l.Id == quiltLocation.Shipment.DestinationId);
                                    if (location != null)
                                    {
                                        if (custIds.Contains((int)(location.CustomerId ?? 0)))
                                        {
                                            destinationLocation = location;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            var pallet = pallets.FirstOrDefault(p => p.SerialNumber == inventory && !p.isDeleted && p.Active);
                            bool destinationFound = false;
                            if (pallet != null)
                            {
                                foreach (var quiltInPallet in pallet.Quilts.ToList())
                                {
                                    var quiltLocation = currentQuiltLocations.FirstOrDefault(q => q.QuiltId == quiltInPallet.Id && !q.isDeleted && q.Active);
                                    if (quiltLocation != null)
                                    {
                                        //var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                                        if (quiltLocation.Shipment != null)
                                        {
                                            var location = sysLocations.FirstOrDefault(l => l.Id == quiltLocation.Shipment.DestinationId);
                                            if (location != null)
                                            {
                                                if (custIds.Contains((int)(location.CustomerId ?? 0)))
                                                {
                                                    destinationLocation = location;
                                                    destinationFound = true;
                                                    break;
                                                }
                                            }
                                        }
                                    }

                                }
                                if (destinationFound)
                                {
                                    break;
                                }
                            }
                        }
                    }
                    if (destinationLocation == null)
                    {
                        invalidQuils = model.Inventories.ToList();
                        string invalidQuilts = "";
                        foreach (var quilt in invalidQuils)
                        {
                            invalidQuilts = invalidQuilts + quilt + ",";
                        }
                        invalidQuilts = invalidQuilts.Remove(invalidQuilts.Length - 1);
                        _baseViewModel.ChangeStatePopup($"Serial numbers {invalidQuilts} are not allowed to be received at this location.", HttpStatusCode.BadRequest, 0, invalidQuils);
                        return false;
                    }
                    locations = sysLocations.Where(l => l.Customer != null && l.Customer.CustGroupId == custGroupId && !l.isDeleted).Select(l => l.Id).ToList();
                }
                else
                {
                    var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                    destinationLocation = userMapping.Location;
                    locations = sysLocations.Where(l => l.CustomerId == ((customer != null) ? customer.Id : 0) && !l.isDeleted).Select(l => l.Id).ToList();
                }
                if (model.MockPalletId > 0)
                {
                    return await ReceiveMockPallet(model, userType, destinationLocation, order, userId);
                }
                var internalShipmentDetails = _dbContext.ShipmentDetails.Where(s => (quiltIds.Contains(s.QuiltId) || (s.Quilt.PalletId.HasValue && palletIds.Contains(s.Quilt.PalletId.Value))) && s.QuiltStatusId == 2).Select(s => s.ShipmentId).ToList();
                var internalShipment = _dbContext.Shipments.FirstOrDefault(s => internalShipmentDetails.Contains(s.Id) && s.ShipmentTypeId == (int)ShipmentTypeEnum.InternalTransfer);
                var customerLocationsForCustomer = sysLocations.Where(l => l.LocationTypeId == (int)LocationTypeEnum.CustomerLocation && !l.IsConsigned && l.Active && !l.isDeleted && l.CustomerId == ((customer != null) ? customer.Id : 0)).Select(l => l.Id).ToList();
                foreach (var inventory in model.Inventories)
                {
                    var quilt = validquilts.FirstOrDefault(q => q.SerialNumber == inventory && !q.isDeleted);
                    if (quilt == null)
                    {
                        var palletInventory = pallets.FirstOrDefault(p => p.SerialNumber == inventory && !p.isDeleted);
                        if (palletInventory == null)
                        {
                            ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                            {

                                SerialNumber = inventory,

                                InventoryStatusId = 0,

                                InventoryStatus = "",

                                InventoryType = "Pallet"

                            };

                            PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectSerialNumber.ToString());

                            invalidQuils.Add(inventory);

                            continue;

                        }
                        else
                        {
                            if (model.ReceiveAndCreatePallet)
                            {
                                _baseViewModel.ChangeStatePopup($"The scanned inventories already contains a pallet.", HttpStatusCode.BadRequest);
                                return false;
                            }
                        }

                        var palletMappingForValidation = palletMappings.FirstOrDefault(p => p.Pallet.SerialNumber == inventory && !p.isDeleted);
                        if (palletMappingForValidation != null)
                        {
                            if (destinationLocation != null && palletMappingForValidation.LocationId == destinationLocation.Id)
                            {
                                ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                                {

                                    SerialNumber = inventory,

                                    InventoryStatusId = 0,

                                    InventoryStatus = "",

                                    InventoryType = "Pallet"

                                };

                                PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.SameLocationAsDestination.ToString());

                                invalidQuils.Add(inventory);

                                continue;
                            }
                        }
                        PalletMappings mapping = null;
                        if (palletMappingForValidation != null
                            //&& palletMappingForValidation.Order == null
                            )
                        {
                            if ((userType == 1 || userType == 9 || userType == 10))
                            {//autoshipment flow
                                if ((palletMappingForValidation.PalletStatusId == (int)InventoryStatusEnum.Received
                                && !palletMappingForValidation.Location.IsConsigned))
                                {
                                    mapping = palletMappingForValidation;
                                }
                                else if (palletMappingForValidation.PalletStatusId == (int)InventoryStatusEnum.Shipped && palletMappingForValidation.ShipmentId != null)
                                {
                                    var palletShipment = palletMappingForValidation.Shipment;
                                    //var palletShipment = _dbContext.Shipments.FirstOrDefault(m => m.Id == palletMappingForValidation.ShipmentId);
                                    if (palletShipment != null)
                                    {
                                        var destinationLoc = sysLocations.FirstOrDefault(m => m.Id == palletShipment.DestinationId);
                                        if (destinationLoc != null && !destinationLoc.IsConsigned)
                                        {
                                            mapping = palletMappingForValidation;
                                        }
                                    }
                                }
                            }
                            else if (palletMappingForValidation.PalletStatusId == (int)InventoryStatusEnum.Shipped && palletMappingForValidation.ShipmentId != null)
                            {
                                var palletShipment = palletMappingForValidation.Shipment;
                                //var palletShipment = _dbContext.Shipments.FirstOrDefault(m => m.Id == palletMappingForValidation.ShipmentId);
                                if (palletShipment != null)
                                {
                                    if (locations.Contains(palletShipment.DestinationId))
                                    {
                                        //ff => customer 
                                        mapping = palletMappingForValidation;
                                    }
                                    else
                                    {
                                        //ff=>ff
                                        var sourceLocation = sysLocations.FirstOrDefault(m => m.Id == palletShipment.SourceId);
                                        var destLocation = sysLocations.FirstOrDefault(m => m.Id == palletShipment.DestinationId);
                                        if (sourceLocation != null && sourceLocation.Customer != null && sourceLocation.Customer.IsFreightForwarder
                                           && destLocation != null && destLocation.Customer != null && destLocation.Customer.IsFreightForwarder)
                                        {
                                            mapping = palletMappingForValidation;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {

                            var palletMappingForOrder = palletMappings.FirstOrDefault(p => p.Pallet.SerialNumber == inventory && (order == null || p.Order == order || p.CustomerGroupId == custGroupId) && !p.isDeleted);

                            if (palletMappingForOrder == null)
                            {
                                bool isConsigned = false;
                                var palletMappingForConsignementLocation = palletMappings.FirstOrDefault(p => p.Pallet.SerialNumber == inventory && !p.isDeleted);

                                if (palletMappingForConsignementLocation != null && palletMappingForConsignementLocation.Location != null)
                                {
                                    if (palletMappingForConsignementLocation.Location.IsConsigned)
                                    {
                                        isConsigned = true;
                                    }
                                }
                                ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                                {

                                    SerialNumber = inventory,

                                    InventoryStatusId = 0,

                                    InventoryStatus = "",

                                    InventoryType = "Pallet"

                                };
                                if (isConsigned)
                                {
                                    PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.ConsignedLocationError.ToString());
                                    invalidQuils.Add(inventory);
                                    continue;
                                }
                                else
                                {
                                    PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectOrderMapping.ToString());
                                    invalidQuils.Add(inventory);
                                    continue;
                                }
                            }
                        }
                        var palletMapping = palletMappings.FirstOrDefault(p => p.Pallet.SerialNumber == inventory && (order == null || p.Order == order || p.CustomerGroupId == custGroupId) && p.PalletStatusId == 2 && !p.isDeleted);
                        if (palletMapping == null)
                        {
                            if (mapping != null)
                            {
                                palletMapping = mapping;
                            }
                            else
                            {
                                ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                                {

                                    SerialNumber = inventory,

                                    InventoryStatusId = (int)(palletInventory.PalletStatusId ?? 0),

                                    InventoryStatus = palletInventory?.PalletStatus?.Status ?? "",

                                    InventoryType = "Pallet"

                                };

                                PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectInventoryStatus.ToString());
                                invalidQuils.Add(inventory);
                                continue;
                            }
                        }

                        palletMapping.LocationId = destinationLocation.Id;
                        if (destinationLocation.CustomerId.HasValue)
                        {
                            palletMapping.CompanyId = destinationLocation.CustomerId.Value;
                            palletMapping.CustomerGroupId = destinationLocation?.Customer?.CustGroupId;
                        }
                        palletMapping.PalletStatusId = 1;
                        if(userType != 1 && userType != 2 && userType != 9 && userType != 10) 
                        {
                            palletInventory.PalletStatusId = 1;
                        }
                        var shipment = palletMapping.Shipment;
                        //var shipment = _dbContext.Shipments.FirstOrDefault(s => s.Id == palletMapping.ShipmentId);
                        var quiltsInPallet = palletInventory.Quilts;
                        foreach (var quiltInPallet in quiltsInPallet)
                        {
                            int sourceId = 0;
                            QuiltLocation quiltLocation = null;
                            ShipmentDetail shipmentDetails = null;
                            bool maxCountReached = false;
                            var isValid = ReceiveQuilt(userType, quiltInPallet.SerialNumber, order, destinationLocation, customer, quiltInPallet, mailContent, requestMail, model.SendEmail, userId, locations, out shipmentDetails, out sourceId, out maxCountReached, out quiltLocation, out shipmentOrigin, receiveShipmentErrorDetails, currentQuiltMappings, currentQuiltLocations, sysLocations, internalShipment);
                            //var isValid = ReceiveQuilt(userType, quiltInPallet.SerialNumber, order, destinationLocation, customer, quiltInPallet, mailContent, requestMail, model.SendEmail, userId, locations);
                            if (!isValid)
                            {
                                invalidQuils.Add(quiltInPallet.SerialNumber);
                                continue;
                            }
                            else
                            {
                                quilts.Add(quiltInPallet);
                                //var quiltHistory = new QuiltHistory() { Quilt = quiltInPallet, QuiltId = quiltInPallet.Id, Customer = customer, CustomerId = customer.Id, QuiltActionId = 7, OrderId = order.Id, Order = order, LocationId = destinationLocation.Id, Location = destinationLocation };
                                //_dbContext.QuiltHistory.Add(quiltHistory);
                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quiltInPallet.Id, CustomerId = (customer != null) ? customer.Id : null, LocationId = (destinationLocation != null) ? destinationLocation.Id : null, OrderId = (order != null) ? order.Id : null, QuiltStatusId = quiltInPallet?.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.ReceivedAtLocation, Reference = $"{((destinationLocation != null) ? destinationLocation.Id : 0)}" });
                            }
                            if (maxCountReached)
                            {
                                maxCountQuilts.Add(quiltInPallet.SerialNumber);
                            }
                            if (shipmentDetails != null && sourceId > 0)
                            {
                                var autoShipment = autoShipments.FirstOrDefault(m => m.SourceId == sourceId);
                                if (autoShipment != null)
                                {
                                    if (customerLocations.Contains(sourceId) && serviceCenterLocations.Contains(destinationLocation.Id) && customer.IsProtectedShipment && model.IgnoreProtectedShipmentConfirmation)
                                    {
                                        autoShipment.ShipmentDetails.Add(shipmentDetails);
                                        if (sourceId != model.AutoshipSourceLocationId && customerLocationsForCustomer.Contains(model.AutoshipSourceLocationId))
                                        {
                                            var existingAutoShipment = autoShipments.FirstOrDefault(m => m.SourceId == model.AutoshipSourceLocationId);
                                            var newShipmentDetails = shipmentDetails;
                                            existingAutoShipment.ShipmentDetails.Add(newShipmentDetails);
                                        }
                                        quiltInPallet.ProtectedCount += model.ProtectedCount + 1;
                                        quiltInPallet.Pallet = null;
                                        quiltInPallet.PalletId = null;
                                        _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quiltInPallet.Id, QuiltActionId = (int)QuiltActionEnum.EOLIncreasedBy, Reference = $"{model.ProtectedCount + 1}" });
                                        if (quiltInPallet.ProtectedCount >= quiltInPallet.Customer?.EOL)
                                        {
                                            quiltInPallet.QuiltStatusId = 7; // Status For retired
                                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quiltInPallet.Id, QuiltStatusId = 7, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{7}" });
                                        }
                                    }
                                    else
                                    {
                                        autoShipment.ShipmentDetails.Add(shipmentDetails);
                                    }

                                }
                                else
                                {
                                    if (customerLocations.Contains(sourceId) && serviceCenterLocations.Contains(destinationLocation.Id) && customer.IsProtectedShipment)
                                    {
                                        if (model.IgnoreProtectedShipmentConfirmation)
                                        {
                                            if (sourceId != model.AutoshipSourceLocationId && customerLocationsForCustomer.Contains(model.AutoshipSourceLocationId))
                                            {
                                                autoShipment = new Shipment
                                                {
                                                    ShipmentETAId = 1,
                                                    SourceId = sourceId,
                                                    DestinationId = model.AutoshipSourceLocationId,
                                                    IsAutoShipment = true,
                                                    ShipmentTypeId = (int)ShipmentTypeEnum.Protected,
                                                    CustomerId = (customer != null) ? customer.Id : 0,
                                                    ShipmentNumber = "Autoship"
                                                };
                                                autoShipment.ShipmentDetails = new List<ShipmentDetail>() { shipmentDetails };
                                                autoShipments.Add(autoShipment);
                                            }

                                            var newAutoShipment = new Shipment
                                            {
                                                ShipmentETAId = 1,
                                                SourceId = model.AutoshipSourceLocationId,
                                                DestinationId = destinationLocation.Id,
                                                IsAutoShipment = true,
                                                ShipmentTypeId = (int)ShipmentTypeEnum.Protected,
                                                CustomerId = (customer != null) ? customer.Id : 0,
                                                ShipmentNumber = "Autoship"
                                            };
                                            var newShipmentDetails = shipmentDetails;
                                            newAutoShipment.ShipmentDetails = new List<ShipmentDetail>() { newShipmentDetails };
                                            autoShipments.Add(newAutoShipment);

                                            quiltInPallet.ProtectedCount += model.ProtectedCount + 1;
                                            quiltInPallet.Pallet = null;
                                            quiltInPallet.PalletId = null;
                                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quiltInPallet.Id, QuiltActionId = (int)QuiltActionEnum.EOLIncreasedBy, Reference = $"{model.ProtectedCount + 1}" });
                                            if (quiltInPallet.ProtectedCount >= quiltInPallet.Customer?.EOL)
                                            {
                                                quiltInPallet.QuiltStatusId = 7; // Status For retired
                                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quiltInPallet.Id, QuiltStatusId = 7, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{7}" });
                                            }
                                        }
                                        else
                                        {
                                            _baseViewModel.ChangeStateConfirm($"Please enter the EOL count and select the source location.", HttpStatusCode.BadRequest, 1, null);
                                            return true;
                                        }
                                    }
                                    else
                                    {
                                        autoShipment = new Shipment
                                        {
                                            ShipmentETAId = 1,
                                            SourceId = sourceId,
                                            DestinationId = destinationLocation.Id,
                                            IsAutoShipment = true,
                                            ShipmentTypeId = 2,
                                            CustomerId = (customer != null) ? customer.Id : 0,
                                            ShipmentNumber = "Autoship"
                                        };
                                        autoShipment.ShipmentDetails = new List<ShipmentDetail>() { shipmentDetails };
                                        autoShipments.Add(autoShipment);
                                    }
                                }
                                if (autoShipment != null)
                                {
                                    if (customerLocations.Contains(autoShipment.SourceId) && customerLocations.Contains(autoShipment.DestinationId))
                                    {
                                        autoShipment.ShipmentTypeId = (int)ShipmentTypeEnum.Protected;
                                    }
                                    else if (customerLocations.Contains(autoShipment.SourceId) && serviceCenterLocations.Contains(autoShipment.DestinationId))
                                    {
                                        autoShipment.ShipmentTypeId = (int)ShipmentTypeEnum.Reverse;
                                    }
                                    else if (serviceCenterLocations.Contains(autoShipment.SourceId) && serviceCenterLocations.Contains(autoShipment.DestinationId))
                                    {
                                        autoShipment.ShipmentTypeId = (int)ShipmentTypeEnum.InternalTransfer;
                                    }
                                }
                                if (quiltLocation != null && !dic.ContainsKey(quiltLocation))
                                    dic.Add(quiltLocation, shipmentDetails);
                            }

                        }

                        if (userType == 1 || userType == 2 || userType == 9 || userType == 10)
                        {
                            if (invalidQuils.Count() == 0 && shipment != null && shipment.ShipmentTypeId == (int)ShipmentTypeEnum.Reverse)
                            {
                                palletMapping.CompanyId = null;
                                palletMapping.CustomerGroupId = null;
                                palletInventory.Quilts = null;
                                palletInventory.isDeleted = true;
                                palletInventory.TotalQuilts = 0;
                            }
                        }
                    }
                    else
                    {
                        if (model.ReceiveAndCreatePallet)
                        {
                            if (string.IsNullOrEmpty(partNumber))
                            {
                                partNumber = quilt.QuiltSeries.InventoryMappings.PartNumber;
                            }
                            if (partNumber != quilt.QuiltSeries.InventoryMappings.PartNumber)
                            {
                                ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                                {

                                    SerialNumber = inventory,

                                    InventoryStatusId = 0,

                                    InventoryStatus = "",

                                    InventoryType = "Quilt"

                                };

                                PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectPartNumber.ToString());
                                invalidQuils.Add(inventory);
                                continue;
                            }
                            else
                            {
                                if (quilt.QuiltSeries.InventoryMappings.MaxQuilts.HasValue)
                                {
                                    if (quilts.Count < quilt.QuiltSeries.InventoryMappings.MaxQuilts.Value)
                                    {
                                    }
                                    else
                                    {
                                        _baseViewModel.ChangeStatePopup($"The max pallet count {quilt.QuiltSeries.InventoryMappings.MaxQuilts.Value} has been reached. Please remove some quilts and add them to the next pallet ID.", HttpStatusCode.BadRequest);
                                        return false;
                                    }
                                }
                                else
                                {
                                    // quilts.Add(quilt); 
                                }
                            }
                        }
                        int sourceId = 0;
                        ShipmentDetail shipmentDetails = null;
                        bool maxCountReached = false;
                        QuiltLocation quiltLocation = null;
                        var isValid = ReceiveQuilt(userType, inventory, order, destinationLocation, customer, quilt, mailContent, requestMail, model.SendEmail, userId, locations, out shipmentDetails, out sourceId, out maxCountReached, out quiltLocation, out shipmentOrigin, receiveShipmentErrorDetails, currentQuiltMappings, currentQuiltLocations, sysLocations, internalShipment);

                        if (maxCountReached)
                        {
                            maxCountQuilts.Add(quilt.SerialNumber);
                            if (model.ReceiveAndCreatePallet)
                            {
                                continue;
                            }
                        }
                        if (!isValid)
                        {
                            invalidQuils.Add(inventory);
                            continue;
                        }
                        else
                        {
                            quilts.Add(quilt);
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, CustomerId = (customer != null) ? customer.Id : null, LocationId = (destinationLocation != null) ? destinationLocation.Id : null, OrderId = (order != null) ? order.Id : null, QuiltStatusId = quilt.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.ReceivedAtLocation, Reference = $"{((destinationLocation != null) ? destinationLocation.Id : 0)}" });
                            //var quiltHistory = new QuiltHistory() { Quilt = quilt, QuiltId = quilt.Id, Customer = customer, CustomerId = customer.Id, QuiltActionId = 7, OrderId = order.Id, Order = order, LocationId = destinationLocation.Id, Location = destinationLocation };
                            //_dbContext.QuiltHistory.Add(quiltHistory);
                            if (shipmentDetails != null && sourceId > 0)
                            {
                                var autoShipment = autoShipments.FirstOrDefault(m => m.SourceId == sourceId);
                                if (autoShipment != null)
                                {
                                    if (customerLocations.Contains(sourceId) && serviceCenterLocations.Contains(destinationLocation.Id) && customer.IsProtectedShipment && model.IgnoreProtectedShipmentConfirmation)
                                    {
                                        autoShipment.ShipmentDetails.Add(shipmentDetails);
                                        if (sourceId != model.AutoshipSourceLocationId && customerLocationsForCustomer.Contains(model.AutoshipSourceLocationId))
                                        {
                                            var existingAutoShipment = autoShipments.FirstOrDefault(m => m.SourceId == model.AutoshipSourceLocationId);
                                            var newShipmentDetails = shipmentDetails;
                                            existingAutoShipment.ShipmentDetails.Add(newShipmentDetails);
                                        }
                                        quilt.ProtectedCount += model.ProtectedCount + 1;
                                        _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.EOLIncreasedBy, Reference = $"{model.ProtectedCount + 1}" });
                                        if (quilt.ProtectedCount >= quilt.Customer?.EOL)
                                        {
                                            quilt.QuiltStatusId = 7; // Status For retired
                                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = 7, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{7}" });
                                        }
                                    }
                                    else
                                    {
                                        autoShipment.ShipmentDetails.Add(shipmentDetails);
                                    }
                                }
                                else
                                {
                                    var sourceLoc = sysLocations.FirstOrDefault(m => m.Id == sourceId);
                                    if (sourceLoc != null)
                                    {
                                        if (customerLocations.Contains(sourceId) && serviceCenterLocations.Contains(destinationLocation.Id) && customer.IsProtectedShipment)
                                        {
                                            if (model.IgnoreProtectedShipmentConfirmation)
                                            {
                                                if (sourceId != model.AutoshipSourceLocationId && customerLocationsForCustomer.Contains(model.AutoshipSourceLocationId))
                                                {
                                                    autoShipment = new Shipment
                                                    {
                                                        ShipmentETAId = 1,
                                                        SourceId = sourceId,
                                                        DestinationId = model.AutoshipSourceLocationId,
                                                        IsAutoShipment = true,
                                                        ShipmentTypeId = (int)ShipmentTypeEnum.Protected,
                                                        CustomerId = (customer != null) ? customer.Id : 0,
                                                        ShipmentNumber = "Autoship"
                                                    };
                                                    //shipmentDetails.ShipmentId = autoShipment.Id;
                                                    //_dbContext.ShipmentDetails.Add(shipmentDetails);
                                                    autoShipment.ShipmentDetails = new List<ShipmentDetail>() { shipmentDetails };
                                                    //_dbContext.Shipments.Add(autoShipment);
                                                    autoShipments.Add(autoShipment);
                                                }

                                                var newAutoShipment = new Shipment
                                                {
                                                    ShipmentETAId = 1,
                                                    SourceId = model.AutoshipSourceLocationId,
                                                    DestinationId = destinationLocation.Id,
                                                    IsAutoShipment = true,
                                                    ShipmentTypeId = (int)ShipmentTypeEnum.Protected,
                                                    CustomerId = (customer != null) ? customer.Id : 0,
                                                    ShipmentNumber = "Autoship"
                                                };
                                                var newShipmentDetails = new ShipmentDetail();
                                                newShipmentDetails = shipmentDetails;
                                                //_dbContext.ShipmentDetails.Add(newShipmentDetails);
                                                //newShipmentDetails.ShipmentId = newAutoShipment.Id;
                                                newAutoShipment.ShipmentDetails = new List<ShipmentDetail>() { newShipmentDetails };
                                                //_dbContext.Shipments.Add(newAutoShipment);
                                                autoShipments.Add(newAutoShipment);

                                                quilt.ProtectedCount += model.ProtectedCount + 1;
                                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.EOLIncreasedBy, Reference = $"{model.ProtectedCount + 1}" });
                                                if (quilt.ProtectedCount >= quilt.Customer?.EOL)
                                                {
                                                    quilt.QuiltStatusId = 7; // Status For retired
                                                    _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = 7, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{7}" });
                                                }
                                            }
                                            else
                                            {
                                                _baseViewModel.ChangeStateConfirm($"Please enter the EOL count and select the source location.", HttpStatusCode.BadRequest, 1, null);
                                                return true;
                                            }
                                        }
                                        else
                                        {
                                            autoShipment = new Shipment
                                            {
                                                ShipmentETAId = 1,
                                                SourceId = sourceId,
                                                DestinationId = destinationLocation.Id,
                                                IsAutoShipment = true,
                                                ShipmentTypeId = destinationLocation.LocationTypeId.HasValue && destinationLocation.LocationTypeId.Value == (int)LocationTypeEnum.ServiceCenterLocation && sourceLoc.LocationTypeId.HasValue && sourceLoc.LocationTypeId.Value == (int)LocationTypeEnum.ServiceCenterLocation ? (int)ShipmentTypeEnum.InternalTransfer : (int)ShipmentTypeEnum.Reverse,
                                                CustomerId = (customer != null) ? customer.Id : 0,
                                                ShipmentNumber = "Autoship"
                                            };
                                            autoShipment.ShipmentDetails = new List<ShipmentDetail>() { shipmentDetails };
                                            autoShipments.Add(autoShipment);
                                        }
                                    }
                                }
                                if (autoShipment != null && customerLocations.Contains(autoShipment.SourceId) && customerLocations.Contains(autoShipment.DestinationId))
                                {
                                    autoShipment.ShipmentTypeId = (int)ShipmentTypeEnum.Protected;
                                }
                                else if (autoShipment != null && customerLocations.Contains(autoShipment.SourceId) && serviceCenterLocations.Contains(autoShipment.DestinationId))
                                {
                                    autoShipment.ShipmentTypeId = (int)ShipmentTypeEnum.Reverse;
                                }
                                else if (autoShipment != null && serviceCenterLocations.Contains(autoShipment.SourceId) && serviceCenterLocations.Contains(autoShipment.DestinationId))
                                {
                                    autoShipment.ShipmentTypeId = (int)ShipmentTypeEnum.InternalTransfer;
                                }
                                if (quiltLocation != null && !dic.ContainsKey(quiltLocation))
                                    dic.Add(quiltLocation, shipmentDetails);
                            }
                        }
                    }
                    if (quilt != null)
                    {
                        var pallet = quilt.Pallet;
                        if (pallet != null && pallet.Quilts != null)
                        {
                            pallet.Quilts.Remove(quilt);
                            pallet.TotalQuilts--;
                            if (pallet.Quilts.Count == 0)
                            {
                                pallet.isDeleted = true;
                            }
                        }
                        quilt.LocationId = destinationLocation.Id;
                    }
                }
                if (autoShipments.Count > 0)
                {
                    _dbContext.Shipments.AddRange(autoShipments);
                }
                if (model.ReceiveAndCreatePallet)
                {
                    if (model.IgnoreInvalidQuilts || (invalidQuils.Count == 0 && maxCountQuilts.Count == 0))
                    {
                        if ((userType == 5 || userType == 6) && (order.OrderTypeId == (int)OrderTypeEnum.Transfer) && serviceCenterLocations.Contains(shipmentOrigin))
                        {
                            var isValid = ValidatePackNumConditions(order, model.Inventories.Except(invalidQuils), validquilts, pallets);
                            if (!isValid)
                            {
                                return false;
                            }
                        }
                        if (userType == 5)
                            await addPallet(userType, quilts, userId, invalidQuils, order.ShipTo, order.Customer);
                        else
                            await addPallet(userType, quilts, userId, invalidQuils, destinationLocation);
                    }
                    else
                    {
                        if (invalidQuils.Count > 0)
                        {
                            if ((userType == 5 || userType == 6) && (order != null && order.OrderTypeId == (int)OrderTypeEnum.Transfer) && serviceCenterLocations.Contains(shipmentOrigin))
                            {
                                _baseViewModel.ChangeStatePopup($"Below quilts can't be received and added to a pallet due to following issues.", HttpStatusCode.BadRequest, 0, receiveShipmentErrorDetails);
                                return false;
                            }
                            if (invalidQuils.Count == model.Inventories.Count())
                            {
                                _baseViewModel.ChangeStatePopup($"Below quilts can't be received and added to a pallet due to following issues.", HttpStatusCode.BadRequest, 0, receiveShipmentErrorDetails);
                                return false;
                            }
                            else
                            {
                                string invalidQuilts = "";
                                foreach (var quilt in invalidQuils)
                                {
                                    invalidQuilts = invalidQuilts + quilt + ",";
                                }
                                invalidQuilts = invalidQuilts.Remove(invalidQuilts.Length - 1);
                                _baseViewModel.ChangeStateConfirm($"Below quilts can't be received and added to a pallet due to following issues. Please confirm if you want to continue with the valid quilts.", HttpStatusCode.BadRequest, 0, receiveShipmentErrorDetails);
                                return true;
                            }
                        }
                        if (maxCountQuilts.Count > 0)
                        {
                            if ((userType == 5 || userType == 6) && (order.OrderTypeId == (int)OrderTypeEnum.Transfer) && serviceCenterLocations.Contains(shipmentOrigin))
                            {
                                string invalidQuilts = "";
                                foreach (var quilt in maxCountQuilts)
                                {
                                    invalidQuilts = invalidQuilts + quilt + ",";
                                }
                                invalidQuilts = invalidQuilts.Remove(invalidQuilts.Length - 1);
                                _baseViewModel.ChangeStatePopup($"Serial numbers {invalidQuilts} cannot be added to a pallet as they reached their max EOL count..", HttpStatusCode.BadRequest, 0, maxCountQuilts);
                                return false;
                            }
                            if (maxCountQuilts.Count == model.Inventories.Count())
                            {
                                string invalidQuilts = "";
                                foreach (var quilt in maxCountQuilts)
                                {
                                    invalidQuilts = invalidQuilts + quilt + ",";
                                }
                                invalidQuilts = invalidQuilts.Remove(invalidQuilts.Length - 1);
                                _baseViewModel.ChangeStatePopup($"Serial numbers {invalidQuilts} can't be be added to a pallet as they reached their max EOL count.", HttpStatusCode.BadRequest, 0, maxCountQuilts);
                                return false;
                            }
                            else
                            {
                                string invalidQuilts = "";
                                foreach (var quilt in maxCountQuilts)
                                {
                                    invalidQuilts = invalidQuilts + quilt + ",";
                                }
                                invalidQuilts = invalidQuilts.Remove(invalidQuilts.Length - 1);
                                _baseViewModel.ChangeStateConfirm($"Serial numbers {invalidQuilts} can't be be added to a pallet as they reached their max EOL count. Please confirm if you want to continue.", HttpStatusCode.BadRequest, 0, maxCountQuilts);
                                return true;
                            }
                        }
                    }
                }
                else
                {
                    string message = "";
                    if (maxCountQuilts.Count > 0)
                    {
                        message = !string.IsNullOrEmpty((customer != null) ? customer.Message : "") ? $"Quilt has reached its maximum uses. Please DO NOT use!! Please return/dispose of… {customer.Message} {string.Join(',', maxCountQuilts)}" : $"Quilt has reached its maximum uses. Please DO NOT use!! Please return/dispose of… Mentioned quilts has reached their max EOL counts {string.Join(',', maxCountQuilts)}";
                    }
                    if (invalidQuils.Count > 0)
                    {
                        if (invalidQuils.Count == model.Inventories.Count())
                        {
                            _baseViewModel.ChangeStatePopup($"Below serial numbers can't be received due to following issues.", HttpStatusCode.BadRequest, 0, receiveShipmentErrorDetails);
                            return false;
                        }
                        else
                        {
                            if (model.IgnoreInvalidQuilts)
                            {
                                if ((userType == 5 || userType == 6) && (order.OrderTypeId == (int)OrderTypeEnum.Transfer) && serviceCenterLocations.Contains(shipmentOrigin))
                                {
                                    var isValid = ValidatePackNumConditions(order, model.Inventories.Except(invalidQuils), validquilts, pallets);
                                    if (!isValid)
                                    {
                                        return false;
                                    }
                                }
                                await _dbContext.SaveChangesAsync();
                                await UpdateAutoShipId(dic);
                                _baseViewModel.ChangeStatePopup($"Shipments received Successfully. {message}", HttpStatusCode.OK, 0, invalidQuils);
                            }
                            else
                            {
                                string invalidQuilts = "";
                                foreach (var quilt in invalidQuils)
                                {
                                    invalidQuilts = invalidQuilts + quilt + ",";
                                }
                                invalidQuilts = invalidQuilts.Remove(invalidQuilts.Length - 1);
                                _baseViewModel.ChangeStateConfirm($"Below Serial Numbers can't be received due to following issues. Would you like to receive the other quilts on this order?", HttpStatusCode.BadRequest, 0, receiveShipmentErrorDetails);
                                return true;
                            }
                        }
                    }
                    else
                    {
                        if ((userType == 5 || userType == 6) && (order.OrderTypeId == (int)OrderTypeEnum.Transfer) && serviceCenterLocations.Contains(shipmentOrigin))
                        {
                            var isValid = ValidatePackNumConditions(order, model.Inventories.Except(invalidQuils), validquilts, pallets);
                            if (!isValid)
                            {
                                return false;
                            }
                        }
                        await _dbContext.SaveChangesAsync();
                        await UpdateAutoShipId(dic);
                        _baseViewModel.ChangeStatePopup($"Shipments received Successfully. {message}", HttpStatusCode.OK);
                    }

                }
                var locationThreshold = _dbContext.LocationThreshold.Where(x => x.LocationId == destinationLocation.Id).ToList();
                var thresholdId = locationThreshold.Select(m => m.Id).ToList();
                var replenishedOrders = _dbContext.ReplenishedOrder.Where(x => thresholdId.Contains(x.ThresholdId));
                foreach (var quilt in quilts)
                {
                    var threshold = locationThreshold.FirstOrDefault(x => x.InventoryId == quilt.QuiltSeries.InventoryMappings.Id && x.LocationId == destinationLocation.Id);

                    var quiltsReceived = currentQuiltLocations.Where(c => !c.isDeleted && c.Active
                                                        //&& c.Order.OrderStatusId != (int)OrderStatusEnum.Closed
                                                        && !c.Order.isDeleted && (c.QuiltStatusId == (int)InventoryStatusEnum.Received)
                    && c.LocationId == destinationLocation.Id && c.Quilt.QuiltSeries.InventoryMappings.Id == quilt.QuiltSeries.InventoryMappings.Id).ToList();

                    int totalQuilts = quiltsReceived.Count + quilts.Count;

                    if (threshold != null && totalQuilts > 0 && totalQuilts > threshold.ThresholdValue)
                    {
                        var replenished = replenishedOrders.Where(x => x.ThresholdId == threshold.Id).OrderByDescending(m => m.Id).ToList();
                        if (replenished.Any())
                        {
                            replenished[0].IsProcessed = true;
                        }
                    }
                }
                _dbContext.SaveChanges();
                var token = GetAuthorizationToken();
                var loginHistory = _dbContext.LogInHistory.FirstOrDefault(l => l.Token == token && !l.isDeleted && l.Active);
                if (loginHistory != null)
                {
                    loginHistory.IsReceived = true;
                    if (loginHistory.LoginActivityDetails != null)
                    {
                        var existingLoginActivityDetail = loginHistory.LoginActivityDetails.FirstOrDefault(l => l.Order?.Id == order?.Id);
                        if (existingLoginActivityDetail != null)
                        {
                            existingLoginActivityDetail.ShipmentId = 0;
                            existingLoginActivityDetail.ReceivedCount += model.Inventories.Count() - invalidQuils.Count();
                        }
                        else
                        {
                            LoginActivityDetail loginActivityDetail = new LoginActivityDetail()
                            {
                                LogInHistoryId = loginHistory.Id,
                                Order = order,
                                ShipmentId = 0,
                                ReceivedCount = model.Inventories.Count() - invalidQuils.Count(),
                            };
                            loginHistory.LoginActivityDetails.Add(loginActivityDetail);
                        }
                    }
                    else
                    {
                        List<LoginActivityDetail> loginActivityDetails = new List<LoginActivityDetail>();
                        LoginActivityDetail loginActivityDetail = new LoginActivityDetail()
                        {
                            LogInHistoryId = loginHistory.Id,
                            Order = order,
                            ShipmentId = 0,
                            ReceivedCount = model.Inventories.Count() - invalidQuils.Count()
                        };
                        loginActivityDetails.Add(loginActivityDetail);
                        loginHistory.LoginActivityDetails = loginActivityDetails;
                    }
                    _dbContext.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeStatePopup(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }

        private async Task UpdateAutoShipId(Dictionary<QuiltLocation, ShipmentDetail> dic)
        {
            try
            {
                if (dic.Count > 0)
                {
                    foreach (var item in dic)
                    {
                        if (item.Value.ShipmentId > 0)
                            item.Key.ShipmentId = item.Value.ShipmentId;
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {

            }

        }

        private async Task<bool> addPallet(int userType, List<Quilt> quilts, int userId, List<string> invalidQuils, Location? shipToLocation = null, Customer? customer = null)
        {
            if (quilts.Count == 0)
            {
                _baseViewModel.ChangeStateConfirm($"Below serial number can't be added to pallet.", HttpStatusCode.BadRequest, 0, invalidQuils);
                return false;
            }
            else
            {
                int palletStatusId = (userType == 1 || userType == 2 || userType == 9 || userType == 10) ? (int)InventoryStatusEnum.Inspection : (int)InventoryStatusEnum.Received;
                var pallet = new Pallet
                {
                    Quilts = quilts,
                    TotalQuilts = quilts.Count,
                    PalletStatus = await _dbContext.PalletStatuses.FirstOrDefaultAsync(p => p.Id == palletStatusId),
                    PalletStatusId = palletStatusId,
                    SerialNumber = "TempNumber",
                    CreatedByCompany = (userType == 1 || userType == 9 || userType == 10)
                };
                await _dbContext.Pallets.AddAsync(pallet);
                var added = await _dbContext.SaveChangesAsync();
                if (added > 0)
                {
                    pallet.SerialNumber = GetNextPalletSerialNumber(pallet.Id);
                    var updatedSerialNumber = await _dbContext.SaveChangesAsync();
                    if (updatedSerialNumber > 0)
                    {
                        if (userType == 1 || userType == 2 || userType == 3 || userType == 4 || userType == 5 || userType == 6 || userType == 9 || userType == 10 || userType == 11)
                        {
                            var userMapping = (userType != 5) ? _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId) : null;
                            var location = (userType == 5 || userType == 11) ? shipToLocation : userMapping?.Location;
                            var company = (userType == 5) ? customer : userMapping?.Customer;
                            var custGroup = (userType == 11 || userType == 4) ? userMapping?.CustGroup : null;
                            var palletMapping = new PalletMappings
                            {
                                Pallet = pallet,
                                PalletStatusId = palletStatusId
                            };
                            if (company?.Id > 0)
                            {
                                palletMapping.CompanyId = company.Id;
                            }
                            if (custGroup?.Id > 0)
                            {
                                palletMapping.CustomerGroupId = custGroup?.Id;
                            }
                            if (location?.Id > 0)
                            {
                                palletMapping.LocationId = location.Id;
                            }
                            _dbContext.PalletMappings.Add(palletMapping);
                            var addedMapping = _dbContext.SaveChanges();
                            if (addedMapping <= 0)
                            {
                                //_dbContext.Pallets.Remove(pallet);
                                RemovePallet(pallet);
                                _dbContext.SaveChanges();
                                _baseViewModel.ChangeStatePopup("Quilts Received but could not add pallet.", HttpStatusCode.InternalServerError, 0, invalidQuils);
                            }
                            else
                            {
                                _baseViewModel.ChangeStatePopup("Quilts Received & Pallet Created Successfully.", HttpStatusCode.Created, 0, invalidQuils);
                            }
                        }
                    }
                    else
                    {
                        //_dbContext.Pallets.Remove(pallet);
                        RemovePallet(pallet);
                        _dbContext.SaveChanges();
                        _baseViewModel.ChangeStatePopup("Quilts Received but could not add pallet.", HttpStatusCode.InternalServerError, 0, invalidQuils);
                    }

                }
                return true;
            }
        }
        private void RemovePallet(Pallet pallet)
        {
            if (pallet != null)
            {
                pallet.Quilts = null;
                pallet.isDeleted = true;
                pallet.Active = false;
            }
        }
        private string GetNextPalletSerialNumber(int palletId)
        {
            char separator = 'A';
            int addedPalletId = palletId;
            int addedPalletSections = addedPalletId / 99999;
            int isDivisible = addedPalletId % 99999;
            string generatedSerialNumber = (addedPalletId - (99999 * addedPalletSections)).ToString().PadLeft(5, '0');
            if (isDivisible != 0)
            {
                for (int i = 1; i <= addedPalletSections; i++)
                {
                    separator++;
                }
            }
            else
            {
                for (int i = 1; i <= addedPalletSections - 1; i++)
                {
                    separator++;
                }
            }
            if (separator > 'Z')
            {
                _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.InternalServerError);
                return null;
            }
            return "PID" + separator + generatedSerialNumber;
        }
        public bool ReceiveQuilt(int userType, string inventory, Order order, Location destinationLocation, Customer customer, Quilt quilt, string mailContent, GroupMailRequest requestMail, bool sendEmail, int userId, List<int> locations, out ShipmentDetail shipDetails, out int sourceId, out bool maxCountReached, out QuiltLocation quiltLocation, out int shipmentOrigin, List<ReceiveShipmentErrorDetails> receiveShipmentErrorDetails,
            List<QuiltMappings> quiltMappings, List<QuiltLocation> quiltLocations, List<Location> sysLocations, Shipment? shipment)
        {
            shipmentOrigin = 0;
            sourceId = 0;
            shipDetails = null;
            maxCountReached = false;
            Shipment shipmentForMapping = null;
            Shipment PendingShipment = null;

            var consignedLocations = sysLocations.Where(l => l.IsConsigned && !l.isDeleted && l.Active).Select(l => l.Id).ToList();
            quiltLocation = null;
            var serviceLocations = sysLocations.Where(l => l.LocationTypeId == (int)LocationTypeEnum.ServiceCenterLocation && !l.isDeleted && l.Active).Select(l => l.Id).ToList();
            if (destinationLocation != null && quilt.LocationId == destinationLocation.Id)
            {
                ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()
                {

                    SerialNumber = inventory,

                    InventoryStatusId = 0,

                    InventoryStatus = "",

                    InventoryType = "Quilt"

                };
                PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.SameLocationAsDestination.ToString());
                _baseViewModel.ChangeState($"Quilt {inventory} not eligible to be received for {destinationLocation?.Name}", HttpStatusCode.BadRequest);
                return false;
            }
            //quiltLocationId = 0;
            if (userType == 1 || userType == 2 || userType == 9 || userType == 10)
            {
                var customerLocations = sysLocations.Where(l => l.LocationTypeId == (int)LocationTypeEnum.CustomerLocation && !l.IsConsigned && !l.isDeleted && l.Active).Select(l => l.Id).ToList();
                var quiltMapping = quiltMappings.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && q.Order == order && q.Active);
                if (quiltMapping == null)
                {
                    var quiltMappingTransfer = quiltMappings.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && q.IsTransfer == true && q.Active);
                    if (quiltMappingTransfer != null)
                    {
                        quiltMapping = quiltMappingTransfer;
                    }
                    else
                    {
                        if (shipment == null)
                        {
                            if (quilt.AssignedToCustomer.HasValue && !quilt.AssignedToCustomer.Value && quilt.LocationId.HasValue && quilt.LocationId != destinationLocation.Id)
                            {
                                shipDetails = new() { Quilt = quilt, QuiltStatusId = (int)InventoryStatusEnum.Received, ShipDate = DateTime.UtcNow, ReceiveDate = DateTime.UtcNow, QuiltId = quilt.Id };
                                sourceId = quilt.LocationId.Value;
                                quilt.LocationId = destinationLocation.Id;
                                return true;
                            }
                            else
                            {
                                ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                                {

                                    SerialNumber = inventory,

                                    InventoryStatusId = 0,

                                    InventoryStatus = "",

                                    InventoryType = "Quilt"

                                };
                                PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectOrderMapping.ToString());
                                _baseViewModel.ChangeState($"Quilt {inventory} not eligible to be received for {destinationLocation?.Name}", HttpStatusCode.BadRequest);
                                return false;
                            }
                        }
                    }
                }

                if (userType == 1 || userType == 2)
                {
                    quiltLocation = quiltLocations.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && q.QuiltStatusId == 2 && q.ShipmentId != null && serviceLocations.Contains(q.Shipment.DestinationId) && q.Shipment.ShipmentTypeId != (int)ShipmentTypeEnum.InternalTransfer && q.Active);
                    //if (quiltLocation == null)
                    //{
                    //    _baseViewModel.ChangeState($"Quilt {inventory} not eligible to be received for {destinationLocation?.Name}", HttpStatusCode.BadRequest);
                    //    return false;
                    //}
                    if (quiltLocation != null)
                    {
                        var destId = quiltLocation?.Shipment?.DestinationId;
                        destinationLocation = sysLocations.FirstOrDefault(l => l.Id == destId);
                    }
                }

                quiltLocation = quiltLocations.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && q.QuiltStatusId == 2 && q.ShipmentId != null && q.Shipment.DestinationId == destinationLocation.Id && q.Active);


                if (quiltLocation == null)
                {
                    quiltLocation = quiltLocations.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && (q.QuiltStatusId == 1 || q.QuiltStatusId == 2) && q.Order == order && q.Active);
                    //add autoshipment
                    if (quiltLocation != null)
                    {
                        if (consignedLocations.Contains(quiltLocation.Shipment.SourceId) || consignedLocations.Contains(quiltLocation.Shipment.DestinationId))
                        {
                            ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                            {

                                SerialNumber = inventory,

                                InventoryStatusId = 0,

                                InventoryStatus = "",

                                InventoryType = "Quilt"

                            };

                            PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.ConsignedLocationError.ToString());
                            return false;
                        }
                        if (quiltLocation.QuiltStatusId == (int)InventoryStatusEnum.Shipped)
                        {
                            PendingShipment = quiltLocation.Shipment;
                            sourceId = PendingShipment.DestinationId;
                        }
                        if ((quiltLocation.CurrentLocation == null) || !quiltLocation.CurrentLocation.IsConsigned)
                        {
                            shipDetails = new() { Quilt = quilt, QuiltStatusId = (int)InventoryStatusEnum.Received, ShipDate = DateTime.UtcNow, ReceiveDate = DateTime.UtcNow, QuiltId = quilt.Id };
                        }
                        else
                        {
                            ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                            {

                                SerialNumber = inventory,

                                InventoryStatusId = 0,

                                InventoryStatus = "",

                                InventoryType = "Quilt"

                            };

                            PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectOrderMapping.ToString());
                            return false;
                        }

                    }
                    else
                    {
                        if (shipment == null)
                        {
                            var quiltLocationForError = quiltLocations.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && !q.isDeleted && q.Active);

                            ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                            {

                                SerialNumber = inventory,

                                InventoryStatusId = (quiltLocationForError != null) ? quiltLocationForError.QuiltStatusId : (int)(quilt.QuiltStatusId ?? 0),

                                InventoryStatus = (quiltLocationForError != null) ? quiltLocationForError?.QuiltStatus?.Status ?? "" : quilt?.QuiltStatus?.Status ?? "",

                                InventoryType = "Quilt"

                            };

                            PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectInventoryStatus.ToString());
                            return false;
                        }
                    }

                }
                else
                {
                    shipmentForMapping = quiltLocation.Shipment;
                }
                if (shipment == null)
                {
                    var currentLoc = quiltLocation.CurrentLocation;
                    if (shipmentForMapping == null && PendingShipment == null && currentLoc == null)
                    {
                        ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                        {

                            SerialNumber = inventory,

                            InventoryStatusId = 0,

                            InventoryStatus = "",

                            InventoryType = "Quilt"

                        };

                        PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectOrderMapping.ToString());
                        return false;
                    }
                    quiltMapping.Active = false;
                    if (quiltMapping.QuiltStatusId == (int)InventoryStatusEnum.Shipped)
                        quiltMapping.QuiltStatusId = (int)InventoryStatusEnum.Received;
                    quiltLocation.Active = false;
                    quiltLocation.QuiltStatusId = (int)InventoryStatusEnum.Received;
                    quiltLocation.CurrentLocation = destinationLocation;

                    if (quiltMapping.QuiltStatusId != (int)InventoryStatusEnum.InActive && quiltMapping.QuiltStatusId != (int)InventoryStatusEnum.Retired && quiltMapping.QuiltStatusId != (int)InventoryStatusEnum.Cleaning
                        && quiltMapping.QuiltStatusId != (int)InventoryStatusEnum.Damaged && customerLocations.Contains((quiltLocation.Shipment != null && PendingShipment == null) ? ((quiltLocation.LocationId != null && quiltLocation.LocationId > 0) ? quiltLocation.LocationId ?? 0 : quiltLocation.Shipment.SourceId) : sourceId))
                    {
                        if (userType == 1 || userType == 2 || userType == 9 || userType == 10)
                        {
                            quilt.LocationId = destinationLocation?.Id;
                        }
                        quilt.QuiltStatusId = (int)InventoryStatusEnum.Inspection;
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = (int)InventoryStatusEnum.Inspection, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{(int)InventoryStatusEnum.Inspection}" });
                        quilt.Inspection++;
                    }
                    else
                    {
                        quilt.QuiltStatusId = quiltMapping.QuiltStatusId;
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = quiltMapping.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{quiltMapping.QuiltStatusId}" });
                    }
                    quilt.IsUsed = true;
                    quilt.Counter++;

                    //quilt.QuiltStatus = _dbContext.QuiltStatuses.FirstOrDefault(q => q.Id == (int)QuiltPalletStatusEnum.Inspection);
                    quilt.AssignedToCustomer = false;
                    if (shipmentForMapping != null)
                    {
                        maxCountReached = HandleQuiltMaxCount(customer, quilt, maxCountReached, shipmentForMapping, quiltMapping, quiltLocation);
                        if (maxCountReached) quilt.QuiltStatusId = (int)InventoryStatusEnum.InActive;
                        var shipmentDetailForMasterAdmin = shipmentForMapping.ShipmentDetails.FirstOrDefault(s => s.Quilt.Id == quilt.Id);
                        if (shipmentDetailForMasterAdmin != null)
                        {
                            shipmentDetailForMasterAdmin.QuiltStatusId = (int)InventoryStatusEnum.Received;
                            shipmentDetailForMasterAdmin.ReceiveDate = DateTime.UtcNow;
                        }
                        ManageInventoryScaned(destinationLocation, quiltLocation?.Order?.OrderType?.Id);
                        QuiltReceiveHistory history = new QuiltReceiveHistory() { QuiltId = quilt.Id, SourceId = shipmentForMapping.SourceId, DestinationId = destinationLocation.Id, UserId = userId, ReceiveDate = DateTime.UtcNow };
                        _dbContext.QuiltReceiveHistories.Add(history);
                    }
                    else if (PendingShipment != null)
                    {
                        maxCountReached = HandleQuiltMaxCount(customer, quilt, maxCountReached, PendingShipment, quiltMapping, quiltLocation);
                        if (maxCountReached) quilt.QuiltStatusId = (int)InventoryStatusEnum.InActive;
                        var shipmentDetailForMasterAdmin = PendingShipment.ShipmentDetails.FirstOrDefault(s => s.Quilt.Id == quilt.Id);
                        if (shipmentDetailForMasterAdmin != null)
                        {
                            shipmentDetailForMasterAdmin.QuiltStatusId = (int)InventoryStatusEnum.Received;
                            shipmentDetailForMasterAdmin.ReceiveDate = DateTime.UtcNow;
                        }
                        ManageInventoryScaned(destinationLocation, quiltLocation?.Order?.OrderType?.Id);
                        QuiltReceiveHistory history = new QuiltReceiveHistory() { QuiltId = quilt.Id, SourceId = PendingShipment.DestinationId, DestinationId = destinationLocation.Id, UserId = userId, ReceiveDate = DateTime.UtcNow };
                        _dbContext.QuiltReceiveHistories.Add(history);
                        sourceId = PendingShipment.DestinationId;
                    }
                    else if (currentLoc != null)
                    {
                        ManageInventoryScaned(destinationLocation, quiltLocation?.Order?.OrderType?.Id);
                        QuiltReceiveHistory history = new QuiltReceiveHistory() { QuiltId = quilt.Id, SourceId = currentLoc.Id, DestinationId = destinationLocation.Id, UserId = userId, ReceiveDate = DateTime.UtcNow };
                        _dbContext.QuiltReceiveHistories.Add(history);
                        sourceId = currentLoc.Id;
                    }
                }
                else
                {
                    var shipmentDetailForServiceCenter = shipment.ShipmentDetails.FirstOrDefault(s => s.Quilt.SerialNumber == inventory);
                    if (shipmentDetailForServiceCenter != null)
                    {
                        shipmentDetailForServiceCenter.QuiltStatusId = (int)InventoryStatusEnum.Received;
                        shipmentDetailForServiceCenter.ReceiveDate = DateTime.UtcNow;
                    }
                    if (shipment.DestinationId != destinationLocation.Id)
                    {
                        shipDetails = new() { Quilt = quilt, QuiltStatusId = (int)InventoryStatusEnum.Received, ShipDate = DateTime.UtcNow, ReceiveDate = DateTime.UtcNow, QuiltId = quilt.Id };
                        sourceId = shipment.DestinationId;
                    }
                    if (quilt.LocationId != null)
                    {
                        quilt.QuiltStatusId = (int)InventoryStatusEnum.Received;
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = (int)InventoryStatusEnum.Received, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{(int)InventoryStatusEnum.Received}" });
                    }
                    else
                    {
                        quilt.LocationId = destinationLocation.Id;
                    }
                }
                //if (shipDetails != null && quiltLocationForMasterAdmin!=null)
                //{
                //    quiltLocationForMasterAdmin.ShipmentId = shipDetails.ShipmentId;
                //}
            }
            if (userType == 3 || userType == 4 || userType == 5 || userType == 6 || userType == 11)
            {
                var quiltMapping = quiltMappings.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && ((customer != null) ? q.Order.CustomerId == customer.Id : true) && q.Active);

                if (order.OrderTypeId != (int)OrderTypeEnum.Transfer && order.ShipTo != null && customer != null && customer.IsFreightForwarder)
                {
                    quiltMapping = quiltMappings.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && q.Active);
                }

                if (quiltMapping == null)
                {
                    var quiltMappingForValidation = quiltMappings.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && q.Active);
                    if (quiltMappingForValidation == null && (userType == 5 || userType == 6))
                    {
                        ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()
                        {

                            SerialNumber = inventory,

                            InventoryStatusId = 0,

                            InventoryStatus = "",

                            InventoryType = "Quilt"

                        };

                        PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.ConsignedLocationError.ToString());
                        return false;
                    }
                    var quiltMappingTransfer = quiltMappings.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && q.IsTransfer == true && q.Active);
                    if (quiltMappingTransfer != null)
                    {
                        quiltMapping = quiltMappingTransfer;
                    }
                    else
                    {
                        //_baseViewModel.ChangeState($"Quilt {inventory} not eligible to be received for {destinationLocation?.Name}", HttpStatusCode.BadRequest);
                        ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                        {

                            SerialNumber = inventory,

                            InventoryStatusId = 0,

                            InventoryStatus = "",

                            InventoryType = "Quilt"

                        };

                        PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectOrderMapping.ToString());
                        return false;
                    }
                }
                quiltLocation = quiltLocations.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && ((customer != null) ? q.Order.CustomerId == customer.Id : true) && q.QuiltStatusId == (int)InventoryStatusEnum.Shipped && q.Shipment != null && ((q.Shipment.DestinationId == ((destinationLocation != null) ? destinationLocation.Id : 0)) || (userType == 5 && consignedLocations.Contains(q.Shipment.SourceId) && consignedLocations.Contains(q.Shipment.DestinationId))) && q.Active);


                if (order.OrderTypeId != (int)OrderTypeEnum.Transfer && order.ShipTo != null && customer != null && customer.IsFreightForwarder)
                {
                    quiltLocation = quiltLocations.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && q.QuiltStatusId == (int)InventoryStatusEnum.Shipped && q.Shipment != null && ((q.Shipment.DestinationId == ((destinationLocation != null) ? destinationLocation.Id : 0)) || (userType == 5 && consignedLocations.Contains(q.Shipment.SourceId) && consignedLocations.Contains(q.Shipment.DestinationId))) && q.Active);
                }

                if (quiltLocation == null)
                {
                    quiltLocation = quiltLocations.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && (q.QuiltStatusId == 1 || q.QuiltStatusId == 2) && ((customer != null) ? (q.Order.CustomerId == customer.Id ||
                     locations.Contains(q.Shipment.DestinationId)) : true) && !serviceLocations.Contains(q.Shipment.DestinationId) && q.Active);
                    //add autoshipment
                    if (quiltLocation != null)
                    {
                        if (consignedLocations.Contains(quiltLocation.Shipment.SourceId) || consignedLocations.Contains(quiltLocation.Shipment.DestinationId) || userType == 11)
                        {
                            ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                            {

                                SerialNumber = inventory,

                                InventoryStatusId = 0,

                                InventoryStatus = "",

                                InventoryType = "Quilt"

                            };

                            PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.ConsignedLocationError.ToString());
                            return false;
                        }
                        if (quiltLocation.QuiltStatusId == (int)InventoryStatusEnum.Shipped)
                        {
                            PendingShipment = quiltLocation.Shipment;
                        }
                        if (userType != 5 && userType != 6)
                        {
                            shipDetails = new() { Quilt = quilt, QuiltStatusId = (int)InventoryStatusEnum.Received, ShipDate = DateTime.UtcNow, ReceiveDate = DateTime.UtcNow, QuiltId = quilt.Id };
                        }
                        else
                        {
                            ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                            {

                                SerialNumber = inventory,

                                InventoryStatusId = 0,

                                InventoryStatus = "",

                                InventoryType = "Quilt"

                            };

                            PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.ConsignedLocationError.ToString());
                            return false;
                        }
                    }
                    else
                    {
                        var quiltLocationForError = quiltLocations.FirstOrDefault(q => q.Quilt.SerialNumber == inventory && !q.isDeleted && q.Active);

                        ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                        {

                            SerialNumber = inventory,

                            InventoryStatusId = (quiltLocationForError != null) ? quiltLocationForError.QuiltStatusId : (int)(quilt.QuiltStatusId ?? 0),

                            InventoryStatus = (quiltLocationForError != null) ? quiltLocationForError?.QuiltStatus?.Status ?? "" : quilt?.QuiltStatus?.Status ?? "",

                            InventoryType = "Quilt"

                        };

                        PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectInventoryStatus.ToString());
                        return false;
                    }
                }
                else
                {
                    shipmentForMapping = quiltLocation.Shipment;
                }
                if (quiltLocation != null)
                {
                    var currentLoc = quiltLocation.CurrentLocation;
                    if (shipmentForMapping != null)
                    {
                        shipmentOrigin = shipmentForMapping.SourceId;
                        if (currentLoc != destinationLocation)
                        {
                            if (quilt.QuiltStatusId == (int)InventoryStatusEnum.Shipped)
                            {
                                quilt.QuiltStatusId = (int)InventoryStatusEnum.Received;
                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = (int)InventoryStatusEnum.Received, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{(int)InventoryStatusEnum.Received}" });
                            }
                            if (quiltMapping.QuiltStatusId == (int)InventoryStatusEnum.Shipped)
                                quiltMapping.QuiltStatusId = (int)InventoryStatusEnum.Received;
                            quiltLocation.QuiltStatusId = (int)InventoryStatusEnum.Received;
                            quiltLocation.CurrentLocation = destinationLocation;
                            var shipmentDetailForCA = shipmentForMapping.ShipmentDetails.FirstOrDefault(s => s.Quilt.Id == quilt.Id);
                            if (shipmentDetailForCA != null)
                            {
                                shipmentDetailForCA.QuiltStatusId = (int)InventoryStatusEnum.Received;
                                shipmentDetailForCA.ReceiveDate = DateTime.UtcNow;
                            }
                            ManageInventoryScaned(destinationLocation, quiltLocation?.Order?.OrderType?.Id);
                            QuiltReceiveHistory history = new QuiltReceiveHistory() { QuiltId = quilt.Id, SourceId = shipmentForMapping.SourceId, DestinationId = destinationLocation.Id, UserId = userId, ReceiveDate = DateTime.UtcNow };
                            _dbContext.QuiltReceiveHistories.Add(history);
                            maxCountReached = HandleQuiltMaxCount(customer, quilt, maxCountReached, shipmentForMapping, quiltMapping, quiltLocation);
                        }
                        else
                        {
                            ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                            {

                                SerialNumber = inventory,

                                InventoryStatusId = 0,

                                InventoryStatus = "",

                                InventoryType = "Quilt"

                            };

                            PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectOrderMapping.ToString());
                            return false;
                        }
                    }
                    else if (PendingShipment != null)
                    {

                        if (quilt.QuiltStatusId == (int)InventoryStatusEnum.Shipped)
                        {
                            quilt.QuiltStatusId = (int)InventoryStatusEnum.Received;
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = (int)InventoryStatusEnum.Received, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{(int)InventoryStatusEnum.Received}" });
                        }
                        if (quiltMapping.QuiltStatusId == (int)InventoryStatusEnum.Shipped)
                            quiltMapping.QuiltStatusId = (int)InventoryStatusEnum.Received;
                        quiltLocation.QuiltStatusId = (int)InventoryStatusEnum.Received;
                        quiltLocation.CurrentLocation = destinationLocation;
                        var shipmentDetailForCA = PendingShipment.ShipmentDetails.FirstOrDefault(s => s.Quilt.Id == quilt.Id);
                        if (shipmentDetailForCA != null)
                        {
                            shipmentDetailForCA.QuiltStatusId = (int)InventoryStatusEnum.Received;
                            shipmentDetailForCA.ReceiveDate = DateTime.UtcNow;
                        }
                        ManageInventoryScaned(destinationLocation, quiltLocation?.Order?.OrderType?.Id);
                        QuiltReceiveHistory history = new QuiltReceiveHistory() { QuiltId = quilt.Id, SourceId = PendingShipment.DestinationId, DestinationId = destinationLocation.Id, UserId = userId, ReceiveDate = DateTime.UtcNow };
                        _dbContext.QuiltReceiveHistories.Add(history);
                        sourceId = PendingShipment.DestinationId;
                        maxCountReached = HandleQuiltMaxCount(customer, quilt, maxCountReached, PendingShipment, quiltMapping, quiltLocation);
                    }
                    else if (currentLoc != null)
                    {
                        if (currentLoc != destinationLocation)
                        {
                            if (quilt.QuiltStatusId == (int)InventoryStatusEnum.Shipped)
                            {
                                quilt.QuiltStatusId = (int)InventoryStatusEnum.Received;
                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = (int)InventoryStatusEnum.Received, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{(int)InventoryStatusEnum.Received}" });
                            }
                            if (quiltMapping.QuiltStatusId == (int)InventoryStatusEnum.Shipped)
                                quiltMapping.QuiltStatusId = (int)InventoryStatusEnum.Received;
                            quiltLocation.QuiltStatusId = (int)InventoryStatusEnum.Received;
                            quiltLocation.CurrentLocation = destinationLocation;
                            ManageInventoryScaned(destinationLocation, quiltLocation?.Order?.OrderType?.Id);
                            QuiltReceiveHistory history = new QuiltReceiveHistory() { QuiltId = quilt.Id, SourceId = currentLoc.Id, DestinationId = destinationLocation.Id, UserId = userId, ReceiveDate = DateTime.UtcNow };
                            _dbContext.QuiltReceiveHistories.Add(history);
                            sourceId = currentLoc.Id;
                        }
                        else
                        {
                            ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                            {

                                SerialNumber = inventory,

                                InventoryStatusId = 0,

                                InventoryStatus = "",

                                InventoryType = "Quilt"

                            };

                            PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectOrderMapping.ToString());
                            return false;
                        }
                    }
                    else
                    {
                        //_baseViewModel.ChangeState($"Quilt {inventory} not eligible to be received for {destinationLocation?.Name}", HttpStatusCode.BadRequest);
                        ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                        {

                            SerialNumber = inventory,

                            InventoryStatusId = 0,

                            InventoryStatus = "",

                            InventoryType = "Quilt"

                        };

                        PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.IncorrectOrderMapping.ToString());
                        return false;
                    }
                }
                else
                {
                    //_baseViewModel.ChangeState("Cannot receive this shipment.", HttpStatusCode.InternalServerError);
                    ReceiveShipmentErrorModel receiveShipmentErrorModel = new ReceiveShipmentErrorModel()

                    {

                        SerialNumber = inventory,

                        InventoryStatusId = 0,

                        InventoryStatus = "",

                        InventoryType = "Quilt"

                    };

                    PopulateReceiveShipmentErrorDetails(receiveShipmentErrorDetails, receiveShipmentErrorModel, ReceiveShipmentErrorTypeEnum.ReceiveError.ToString());
                    return false;
                }

            }


            return true;
        }

        private static bool HandleQuiltMaxCount(Customer customer, Quilt quilt, bool maxCountReached, Shipment shipment, QuiltMappings? quiltMapping, QuiltLocation? quiltMappingByLocationUser)
        {
            if (shipment.ShipmentTypeId == 1 && shipment.SourceId != 1 && shipment.DestinationId != 1 && customer.SpecialCustomer && quilt.ProtectedCount == customer.EOL)
            {
                if (quiltMappingByLocationUser != null && quiltMappingByLocationUser.Order != null && quilt.ProtectedCount == quiltMappingByLocationUser.Order.Customer.EOL)
                {
                    //quilt.QuiltStatusId = (int)QuiltPalletStatusEnum.InActive;
                    if (quiltMapping != null)
                    {
                        quiltMapping.QuiltStatusId = (int)InventoryStatusEnum.Retired;
                        //quiltMapping.Active = false;
                    }
                    if (quiltMappingByLocationUser != null)
                    {
                        quiltMappingByLocationUser.QuiltStatusId = (int)InventoryStatusEnum.Retired;
                        //quiltMappingByLocationUser.Active = false;
                    }
                    //quilt.AssignedToCustomer = false;
                    maxCountReached = true;
                }
            }
            return maxCountReached;
        }

        private void ManageInventoryScaned(Location destinationLocationForInventory, int? orderTypeId)
        {
            //var destinationLocationForInventory = _dbContext.Locations.FirstOrDefault(l => l.Id == locId && !l.isDeleted && l.Active);
            if (orderTypeId.HasValue && orderTypeId.Value == 1)
            {
                if (destinationLocationForInventory != null)
                {
                    if (destinationLocationForInventory.LeasedInventoryScanned == null || destinationLocationForInventory.LeasedInventoryScanned <= 0)
                    {
                        destinationLocationForInventory.LeasedInventoryScanned = 1;
                    }
                    else
                    {
                        destinationLocationForInventory.LeasedInventoryScanned++;
                    }
                }
            }
            else if (orderTypeId.HasValue && orderTypeId.Value == 2)
            {
                if (destinationLocationForInventory != null)
                {
                    if (destinationLocationForInventory.PurchasedInventoryScanned == null || destinationLocationForInventory.PurchasedInventoryScanned <= 0)
                    {
                        destinationLocationForInventory.PurchasedInventoryScanned = 1;
                    }
                    else
                    {
                        destinationLocationForInventory.PurchasedInventoryScanned++;
                    }
                }
            }
        }
        public async Task<IList<int>> VerifyInventoryNumbers(string[] inventoryNumbers, int customerId, string orderNumber, bool isPallet, int userType, int userId = 0)
        {
            IList<int> quiltIds = new List<int>();
            Order order = null;
            if (orderNumber != null)
            {
                order = _dbContext.Orders.FirstOrDefault(o => o.OrderNumber == orderNumber && !o.isDeleted);
                if (order == null)
                {
                    _baseViewModel.ChangeState("Invalid Order Number", HttpStatusCode.BadRequest);
                    return quiltIds;
                }
            }
            if (isPallet == false)
            {
                if (userType == 1)
                {
                    var location = _dbContext.Locations.FirstOrDefault(l => l.Id == 1 && !l.isDeleted);
                    foreach (string number in inventoryNumbers)
                    {
                        var quiltMapping = _dbContext.QuiltMappings.FirstOrDefault(q => q.Quilt.SerialNumber == number && q.QuiltStatusId == 3 && ((orderNumber != null) ? q.Order == order : q.Order.CustomerId == customerId) && q.Quilt.Pallet == null);
                        var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.Quilt.SerialNumber == number && q.CurrentLocation == location && ((orderNumber != null) ? q.Order == order : q.Order.CustomerId == customerId) && q.Quilt.Pallet == null);
                        if (quiltMapping != null && quiltLocation != null)
                        {
                            quiltIds.Add(quiltLocation.Quilt.Id);
                        }
                        else
                        {
                            quiltIds.Clear();
                            _baseViewModel.ChangeState("Inventory Number Failed the Validation", HttpStatusCode.InternalServerError);
                            return quiltIds;
                        }
                    }
                }
                else
                {
                    var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                    var location = userMapping?.Location;
                    foreach (string number in inventoryNumbers)
                    {
                        var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.Quilt.SerialNumber == number && q.CurrentLocation == location && ((orderNumber != null) ? q.Order == order : q.Order.CustomerId == customerId) && q.Quilt.Pallet == null);
                        if (quiltLocation != null)
                        {
                            quiltIds.Add(quiltLocation.Quilt.Id);
                        }
                        else
                        {
                            quiltIds.Clear();
                            _baseViewModel.ChangeState("Inventory Number Failed the Validation", HttpStatusCode.InternalServerError);
                            return quiltIds;
                        }
                    }
                }
            }
            else
            {
                if (userType == 1)
                {
                    var location = _dbContext.Locations.FirstOrDefault(l => l.Id == 1 && !l.isDeleted);
                    foreach (string number in inventoryNumbers)
                    {
                        var pallet = _dbContext.Pallets.FirstOrDefault(p => p.SerialNumber == number && !p.isDeleted);
                        if (pallet == null)
                        {
                            quiltIds.Clear();
                            _baseViewModel.ChangeState("Inventory Number Failed the Validation", HttpStatusCode.InternalServerError);
                            return quiltIds;
                        }
                        var quilts = pallet.Quilts;
                        foreach (var quilt in quilts)
                        {
                            var quiltMapping = _dbContext.QuiltMappings.FirstOrDefault(q => q.Quilt == quilt && q.QuiltStatusId == 3 && ((orderNumber != null) ? q.Order == order : q.Order.CustomerId == customerId));
                            var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.Quilt == quilt && ((orderNumber != null) ? q.Order == order : q.Order.CustomerId == customerId) && q.CurrentLocation == location);
                            if (quiltMapping != null && quiltLocation != null)
                            {
                                quiltIds.Add(quiltLocation.Quilt.Id);
                            }
                            else
                            {
                                quiltIds.Clear();
                                _baseViewModel.ChangeState("Inventory Number Failed the Validation", HttpStatusCode.InternalServerError);
                                return quiltIds;
                            }
                        }
                    }
                }
                else
                {
                    var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                    var location = userMapping?.Location;
                    foreach (string number in inventoryNumbers)
                    {
                        var pallet = _dbContext.Pallets.FirstOrDefault(p => p.SerialNumber == number && !p.isDeleted);
                        if (pallet == null)
                        {
                            quiltIds.Clear();
                            _baseViewModel.ChangeState("Inventory Number Failed the Validation", HttpStatusCode.InternalServerError);
                            return quiltIds;
                        }
                        var quilts = pallet.Quilts;
                        foreach (var quilt in quilts)
                        {
                            var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.Quilt == quilt && q.CurrentLocation == location && ((orderNumber != null) ? q.Order == order : q.Order.CustomerId == customerId));
                            if (quiltLocation != null)
                            {
                                quiltIds.Add(quiltLocation.Quilt.Id);
                            }
                            else
                            {
                                quiltIds.Clear();
                                _baseViewModel.ChangeState("Inventory Number Failed the Validation", HttpStatusCode.InternalServerError);
                                return quiltIds;
                            }
                        }
                    }
                }
            }
            return quiltIds;
        }

        public async Task<IEnumerable<QuiltMappings>> GetQuiltListByOrderNumberAsync(string orderNumber)
        {
            try
            {
                var order = _dbContext.Orders.FirstOrDefault(o => o.OrderNumber == orderNumber && !o.isDeleted);
                if (order == null)
                {
                    _baseViewModel.ChangeState("Invalid Order Number", HttpStatusCode.BadRequest);
                    return null;
                }
                List<int> custIds = new List<int>() { order.CustomerId };
                if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                {
                    return null;
                }
                var quiltList = _dbContext.QuiltMappings.Where(p => p.Order.OrderNumber == orderNumber &&
                                                       !p.isDeleted && p.QuiltStatusId == 3).ToList();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltList;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<ShipmentDetailsViewModel> GetShipmentDetailsByOrderNumberAsync(int shipmentId)
        {
            try
            {
                var shipmentDetails = await _dbContext.ShipmentDetails.Where(c => c.ShipmentId == shipmentId).ToListAsync();
                // IList<ShipmentDetailsViewModel> quiltViewModels = new List<ShipmentDetailsViewModel>();
                var shipment = await _dbContext.Shipments.FirstOrDefaultAsync(s => s.Id == shipmentId);
                var origin = _dbContext.Locations.FirstOrDefault(l => l.Id == shipment.SourceId && !l.isDeleted);
                var destination = _dbContext.Locations.FirstOrDefault(l => l.Id == shipment.DestinationId && !l.isDeleted);
                var quiltStatues = _dbContext.QuiltStatuses.ToList();
                var quiltModel = new ShipmentDetailsViewModel();
                quiltModel.OrderNumber = shipment?.Order?.OrderNumber;
                quiltModel.Origin = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(origin?.NickName) ? origin?.NickName : origin?.Name;
                quiltModel.Destination = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(destination?.NickName) ? destination?.NickName : destination?.Name;
                quiltModel.ShipmentNumber = shipment?.ShipmentNumber;
                quiltModel.AdditionalNotes = shipment.AdditionalNotes;
                List<ShipmentInfoViewModel> ShipmentInfo = new List<ShipmentInfoViewModel>();

                var shipdetails = (from sd in _dbContext.ShipmentDetails
                                   join
                                 qs in _dbContext.QuiltStatuses on sd.QuiltStatusId equals qs.Id
                                   where sd.ShipmentId == shipmentId
                                   select new ShipmentInfoViewModel()
                                   {
                                       SerialNumber = sd.Quilt.SerialNumber,
                                       Status = qs.Status,
                                       Date = sd.QuiltStatusId == 1 ? sd.ReceiveDate : sd.QuiltStatusId == 2 ? sd.ShipDate : null
                                   }).ToList();

                quiltModel.ShipmentInfo = new List<ShipmentInfoViewModel>();
                var shipmentStatusLookup = shipdetails
                                            .ToDictionary(x => x.SerialNumber, x => new { x.Status, x.Date });

                var data = (
                           from sd in _dbContext.ShipmentDetails
                           join q in _dbContext.Quilts
                                  on sd.QuiltId equals q.Id

                           join p in _dbContext.Pallets
                                   on q.PalletId equals p.Id into palletJoin
                           from p in palletJoin.DefaultIfEmpty()

                           join pm in _dbContext.PalletMappings
                                    on p.Id equals pm.PalletId into pmJoin
                           from pm in pmJoin.DefaultIfEmpty()

                           join ps in _dbContext.PalletStatuses
                                          on pm.PalletStatusId equals ps.Id into psJoin
                           from ps in psJoin.DefaultIfEmpty()

                           where sd.ShipmentId == shipmentId

                           select new
                           {
                               PalletSerial = p != null ? p.SerialNumber : null,
                               PalletStatus = ps != null ? ps.Status : null,
                               PalletDate = pm != null ? (DateTime?)pm.UpdatedDate : null,
                               QuiltSerial = q.SerialNumber
                           }
              ).ToList();


                quiltModel.Pallets = data
                        .Where(x => x.PalletSerial != null)
                        .GroupBy(x => new { x.PalletSerial, x.PalletStatus, x.PalletDate })
                        .Select(g => new PalletInfoViewModel
                        {
                            PalletSerialNumber = g.Key.PalletSerial,
                            Status = g.Key.PalletStatus,
                            Date = g.Key.PalletDate,
                            Quilts = g.Select(q => new ShipmentInfoViewModel
                            {
                                SerialNumber = q.QuiltSerial,
                                Status = shipmentStatusLookup.ContainsKey(q.QuiltSerial)
                                              ? shipmentStatusLookup[q.QuiltSerial].Status
                                              : null,
                                Date = shipmentStatusLookup.ContainsKey(q.QuiltSerial)
                                              ? shipmentStatusLookup[q.QuiltSerial].Date
                                              : null
                            }).ToList()
                        }).ToList();

                quiltModel.UnassignedQuilts = data
                          .Where(x => x.PalletSerial == null)
                          .Select(x => new ShipmentInfoViewModel
                          {
                              SerialNumber = x.QuiltSerial,
                              Status = shipmentStatusLookup.ContainsKey(x.QuiltSerial)
                                         ? shipmentStatusLookup[x.QuiltSerial].Status
                                         : null,
                              Date = shipmentStatusLookup.ContainsKey(x.QuiltSerial)
                                         ? shipmentStatusLookup[x.QuiltSerial].Date
                                         : null
                          })
                          .ToList();


                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltModel;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<bool> DeleteShipmentAsync(int shipmentId, int locationId, int companyId, int userType)
        {
            try
            {
                var serviceCenterLocations = _dbContext.Locations.Where(l => l.LocationTypeId == (int)LocationTypeEnum.ServiceCenterLocation).Select(l => l.Id);
                var shipment = _dbContext.Shipments.FirstOrDefault(s => s.Id == shipmentId && !s.isDeleted && s.Active);
                if (shipment == null)
                {
                    _baseViewModel.ChangeState("Shipment not found.", HttpStatusCode.InternalServerError);
                    return false;
                }
                if (userType != 1 && userType != 3)
                {
                    if (companyId <= 0 && (shipment.SourceId != locationId))
                    {
                        _baseViewModel.ChangeState("You can not delete the shipment of other location.", HttpStatusCode.InternalServerError);
                        return false;
                    }

                    else if (!serviceCenterLocations.Contains(locationId) && companyId > 0)
                    {
                        var locations = _dbContext.Locations.Where(l => l.CustomerId == companyId && !l.isDeleted && l.Active).Select(l => l.Id);
                        if (!locations.Contains(shipment.SourceId))
                        {
                            _baseViewModel.ChangeState("You can not delete the shipment of other company.", HttpStatusCode.InternalServerError);
                            return false;
                        }
                    }
                }
                if (shipment?.ShipmentDetails?.Where(s => s.QuiltStatusId == 1).Count() > 0)
                {
                    _baseViewModel.ChangeState("You can not delete this shipment as one of the quilt/pallet is already received.", HttpStatusCode.InternalServerError);
                    return false;
                }
                if (serviceCenterLocations.Contains(locationId))
                {
                    var quiltsForShipment = _dbContext.ShipmentDetails.Where(s => s.ShipmentId == shipmentId).Select(s => s.Quilt).Distinct().ToList();
                    foreach (var quilt in quiltsForShipment)
                    {
                        quilt.LocationId = locationId;
                        quilt.QuiltStatusId = 4;
                        quilt.AssignedToCustomer = false;
                    }
                    var quiltMappings = _dbContext.QuiltMappings.Where(q => q.ShipmentId == shipment.Id && q.QuiltStatusId == 2 && !q.isDeleted && q.Active).ToList();
                    //if (quiltMappings.Count() == 0)
                    //{
                    //    _baseViewModel.ChangeState("You can not delete this shipment.", HttpStatusCode.InternalServerError);
                    //    return false;
                    //}
                    foreach (var mapping in quiltMappings)
                    {
                        mapping.ShipmentId = null;
                        mapping.QuiltStatusId = 4;
                    }
                    var palletMappings = _dbContext.PalletMappings.Where(p => p.ShipmentId == shipment.Id && p.PalletStatusId == 2 && !p.isDeleted && p.Active).ToList();
                    //if (quiltMappings.Count() == 0)
                    //{
                    //    _baseViewModel.ChangeState("You can not delete this shipment.", HttpStatusCode.InternalServerError);
                    //    return false;
                    //}
                    foreach (var mapping in palletMappings)
                    {
                        mapping.ShipmentId = null;
                        mapping.PalletStatusId = 4;
                        mapping.LocationId = locationId;
                    }
                    var quiltLocations = _dbContext.QuiltLocations.Where(q => q.ShipmentId == shipment.Id && q.QuiltStatusId == 2 && !q.isDeleted && q.Active).ToList();
                    //if (quiltLocations.Count() == 0)
                    //{
                    //    _baseViewModel.ChangeState("You can not delete this shipment.", HttpStatusCode.InternalServerError);
                    //    return false;
                    //}
                    foreach (var quiltLocation in quiltLocations)
                    {
                        quiltLocation.ShipmentId = null;
                        quiltLocation.QuiltStatusId = 4;
                        var location = _dbContext.Locations.FirstOrDefault(l => l.Id == locationId);
                        quiltLocation.CurrentLocation = location;
                        if (quiltLocation?.Order?.OrderType?.Id == 1)
                        {
                            if (location != null)
                            {
                                if (location.LeasedInventoryScanned == null || location.LeasedInventoryScanned <= 0)
                                {
                                    location.LeasedInventoryScanned = 1;
                                }
                                else
                                {
                                    location.LeasedInventoryScanned++;
                                }
                            }
                        }
                        else if (quiltLocation?.Order?.OrderType?.Id == 2)
                        {
                            if (location != null)
                            {
                                if (location.PurchasedInventoryScanned == null || location.PurchasedInventoryScanned <= 0)
                                {
                                    location.PurchasedInventoryScanned = 1;
                                }
                                else
                                {
                                    location.PurchasedInventoryScanned++;
                                }
                            }
                        }
                        // update order info                    
                        foreach (var orderInfo in quiltLocation?.Order?.OrderInfo)
                        {
                            var partNumber = _dbContext.InventoryMappings.FirstOrDefault(i => i.Id == orderInfo.PartNumberId && !i.isDeleted);
                            if (partNumber != null)
                            {
                                orderInfo.QuiltsRemaining++;
                            }
                        }
                    }
                    _dbContext.ShipmentDetails.RemoveRange(shipment.ShipmentDetails);
                    //_dbContext.Shipments.Remove(shipment);
                    shipment.isDeleted = true;
                    shipment.Active = false;
                }
                else
                {
                    var quiltsForShipment = _dbContext.ShipmentDetails.Where(s => s.ShipmentId == shipmentId).Select(s => s.Quilt).Distinct().ToList();
                    foreach (var quilt in quiltsForShipment)
                    {
                        quilt.LocationId = locationId;
                        quilt.QuiltStatusId = 1;
                    }
                    var palletMappings = _dbContext.PalletMappings.Where(p => p.ShipmentId == shipment.Id && p.PalletStatusId == 2 && !p.isDeleted && p.Active).ToList();
                    foreach (var mapping in palletMappings)
                    {
                        mapping.ShipmentId = null;
                        mapping.PalletStatusId = 1;
                        mapping.LocationId = locationId;
                    }
                    var quiltLocations = _dbContext.QuiltLocations.Where(q => q.ShipmentId == shipment.Id && q.QuiltStatusId == 2 && !q.isDeleted && q.Active).ToList();
                    if (quiltLocations.Count() == 0)
                    {
                        _baseViewModel.ChangeState("You can not delete this shipment.", HttpStatusCode.InternalServerError);
                        return false;
                    }
                    var loc = _dbContext.Locations.FirstOrDefault(m => m.Id == shipment.SourceId);
                    bool adjustCount = false;
                    if (shipment.ShipmentTypeId == 1 && loc != null && loc.Customer.SpecialCustomer && shipment.SourceId != 1 && shipment.DestinationId != 1)
                    {
                        adjustCount = true;
                    }
                    foreach (var quiltLocation in quiltLocations)
                    {
                        var shipmentDetail = _dbContext.ShipmentDetails.Where(s => s.Quilt.Id == quiltLocation.Quilt.Id && s.QuiltStatusId == 1).OrderByDescending(s => s.ReceiveDate);
                        quiltLocation.ShipmentId = shipmentDetail.FirstOrDefault()?.ShipmentId;
                        quiltLocation.QuiltStatusId = 1;
                        if (adjustCount && quiltLocation.Quilt.ProtectedCount > 0)
                        {
                            quiltLocation.Quilt.ProtectedCount -= 1;
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quiltLocation.Quilt.Id, QuiltActionId = (int)QuiltActionEnum.EOLIncreasedBy, Reference = $"{-1}" });
                        }
                        var location = _dbContext.Locations.FirstOrDefault(l => l.Id == shipment.SourceId);
                        quiltLocation.CurrentLocation = location;
                        if (quiltLocation?.Order?.OrderType?.Id == 1)
                        {
                            if (location != null)
                            {
                                if (location.LeasedInventoryScanned == null || location.LeasedInventoryScanned <= 0)
                                {
                                    location.LeasedInventoryScanned = 1;
                                }
                                else
                                {
                                    location.LeasedInventoryScanned++;
                                }
                            }
                        }
                        else if (quiltLocation?.Order?.OrderType?.Id == 2)
                        {
                            if (location != null)
                            {
                                if (location.PurchasedInventoryScanned == null || location.PurchasedInventoryScanned <= 0)
                                {
                                    location.PurchasedInventoryScanned = 1;
                                }
                                else
                                {
                                    location.PurchasedInventoryScanned++;
                                }
                            }
                        }

                        // update order info 
                        foreach (var orderInfo in quiltLocation?.Order?.OrderInfo)
                        {
                            var partNumber = _dbContext.InventoryMappings.FirstOrDefault(i => i.Id == orderInfo.PartNumberId && !i.isDeleted);
                            if (partNumber != null)
                            {
                                orderInfo.QuiltsRemaining++;
                            }
                        }
                    }
                    _dbContext.ShipmentDetails.RemoveRange(shipment.ShipmentDetails);
                    //_dbContext.Shipments.Remove(shipment);
                    shipment.isDeleted = true;
                    shipment.Active = false;
                }
                _dbContext.SaveChanges();
                _baseViewModel.ChangeState("Shipment deleted successfully.", HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return false;
            }
        }

        public async Task SendShipmentETABreachMail()
        {
            var list = await (from s in _dbContext.Shipments
                              join se in _dbContext.ShipmentETAs on s.ShipmentETAId equals se.Id
                              join sd in _dbContext.ShipmentDetails on s.Id equals sd.ShipmentId
                              join sl in _dbContext.Locations on s.SourceId equals sl.Id
                              join dl in _dbContext.Locations on s.DestinationId equals dl.Id
                              where !s.isDeleted && s.Active
                              && se.MaxDay != null
                              select new
                              {
                                  ShipmentId = s.Id,
                                  s.ShipmentNumber,
                                  s.SourceId,
                                  s.CustomerId,
                                  ETA = s.CreatedDate.AddDays(se.MaxDay.Value),
                                  sd.ShipDate,
                                  sd.ReceiveDate,
                                  sd.QuiltStatusId,
                                  SourceLocation = sl.Name,
                                  DestinationLocation = dl.Name,
                                  SourceLocationTypeId = sl.LocationTypeId
                              }
                ).Where(e => e.ETA.Date < DateTime.Today).GroupBy(e => new { e.ShipmentId, e.ShipmentNumber, e.SourceId, e.CustomerId, e.ETA, e.SourceLocation, e.DestinationLocation, e.SourceLocationTypeId }).Select(
                s => new
                {
                    s.Key.ShipmentId,
                    s.Key.ShipmentNumber,
                    s.Key.SourceId,
                    s.Key.CustomerId,
                    ShipmentReceivedDate = s.Max(e => e.ReceiveDate),
                    ShippedDate = s.Max(e => e.ShipDate),
                    s.Key.SourceLocation,
                    s.Key.DestinationLocation,
                    s.Key.SourceLocationTypeId,
                    OrderCount = s.Count(),
                    count = s.Sum(e => e.QuiltStatusId != 2 ? 1 : 0),
                    ReceivedCount = s.Sum(e => e.ReceiveDate != null || e.QuiltStatusId == 1 ? 1 : 0)
                }
                ).Where(i => i.count < i.OrderCount).ToListAsync();

            foreach (var i in list)
            {
                using var streamReader = new StreamReader("Templates/ETABreach.html");
                var mailContent = await streamReader.ReadToEndAsync();
                GroupMailRequest groupMailRequest = new()
                {
                    ToEmails = await GetEmailList(i.SourceId, i.CustomerId, i.SourceLocationTypeId),
                    Subject = "ALERT: LESS QUILTS RECEIVED THAN SHIPPED"
                };
                mailContent = mailContent.Replace("@@ShipmentNumber@@", i.ShipmentNumber);
                mailContent = mailContent.Replace("@@ShippedDate@@", i.ShippedDate != null ? Convert.ToDateTime(i.ShippedDate).ToString("dd/MM/yyyy") : "");
                mailContent = mailContent.Replace("@@OrderCount@@", i.OrderCount.ToString());
                mailContent = mailContent.Replace("@@SourceLocation@@", i.SourceLocation);
                mailContent = mailContent.Replace("@@ReceivedCount@@", i.ReceivedCount.ToString());
                mailContent = mailContent.Replace("@@DestinationLocation@@", i.DestinationLocation);
                if (groupMailRequest.ToEmails.Any())
                    await _mailService.SendGroupEmailAsync(groupMailRequest, mailContent);
            }
        }
        private async Task<List<string>> GetEmailList(int sourceId, int customerId, int? locationTypeId)
        {
            List<string> list;

            if (locationTypeId == null)
            {
                int[] roles = new int[]
                {
                        1,2
                };
                List<int> userids = await (from ur in _dbContext.UserRoles
                                           where roles.Contains(ur.RoleId)
                                           select ur.UserId
                    ).ToListAsync();

                list = await (from dl in _dbContext.DistributionList
                              join dlm in _dbContext.DistributionListMember on dl.Id equals dlm.DistributionListId
                              join u in _dbContext.User on dlm.GroupMemberId equals u.Id
                              where !dl.isDeleted && dl.Active && dl.EmailScenarioId == 2
                              && userids.Contains(dl.OwnerId.Value)
                              select u.Email
                              ).ToListAsync();
            }
            else
            {
                List<int> userids = await (from um in _dbContext.UserMappings
                                           join ur in _dbContext.UserRoles on um.UserId equals ur.UserId
                                           join r in _dbContext.Roles on ur.RoleId equals r.Id
                                           where (um.LocationId == sourceId && (r.Name == UserRole.CustomerManager || r.Name == UserRole.CustomerUser))
                                           || (um.CustomerId == customerId && r.Name == UserRole.CustomerAdmin)
                                           select ur.UserId
                    ).ToListAsync();

                list = await (from dl in _dbContext.DistributionList
                              join dlm in _dbContext.DistributionListMember on dl.Id equals dlm.DistributionListId
                              join u in _dbContext.User on dlm.GroupMemberId equals u.Id
                              where !dl.isDeleted && dl.Active && dl.EmailScenarioId == 2
                              && userids.Contains(dl.OwnerId.Value)
                              select u.Email
                              ).ToListAsync();
            }
            return list;
        }

        public async Task<OrderCustCompDetailViewModel> GetOrdersByCompanyCustomer(OrdersByCompanyCustomerParameters parameters)
        {
            try
            {
                List<int> custIds = new List<int>();
                List<int> regionIds = new List<int>();
                if (parameters.CustomerId > 0)
                {
                    custIds.Add(parameters.CustomerId);
                }
                if (parameters.CompanyId > 0)
                {
                    regionIds.Add(parameters.CompanyId);
                }
                if (!_parameterValidator.ValidateParameters(cusIds: custIds, regIds: regionIds))
                {
                    return null;
                }

                var companies = (from c in _dbContext.Company
                                 select new CompanyModel()
                                 {
                                     Id = c.Id,
                                     CompanyName = c.Name,
                                 }).ToList();

                var customers = parameters.CompanyId != 0 ? (from cus in _dbContext.Customers
                                                             where cus.Company.Id == parameters.CompanyId
                                                             select new CustomerModel()
                                                             {
                                                                 Id = cus.Id,
                                                                 CustomerName = cus.Name,
                                                             }).ToList() : null;

                var orders = parameters.CustomerId != 0 ? (from o in _dbContext.Orders
                                                           where o.CustomerId == parameters.CustomerId
                                                           select new OrderModel()
                                                           {
                                                               Id = o.Id,
                                                               Order = o.OrderNumber,
                                                           }).ToList() : null;

                OrderCustCompDetailViewModel orderCustCompDetailModel = new()
                {
                    CompanyModels = companies,
                    CustomerModels = customers,
                    OrdersModels = orders
                };

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return orderCustCompDetailModel;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }


        public async Task<List<CustomerModel>> GetConsignedCustomer()
        {
            try
            {
                var consignedIds = await _dbContext.ConsignedCustomer.Where(c => !c.isDeleted && c.Active).Select(s => s.CustomerId).ToListAsync();

                var customers = (from cus in _dbContext.Customers
                                 where consignedIds.Contains(cus.Id)
                                 select new CustomerModel()
                                 {
                                     Id = cus.Id,
                                     CustomerName = cus.Name,
                                 }).ToList();

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return customers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        private Order? GetSalesOrderForConsignedCustomers(Customer customer)
        {
            Order order = new()
            {
                OrderType = _dbContext.OrderType.FirstOrDefault(o => o.Type.ToLower() == "purchased"),
                OrderDate = DateTime.Now,
                OrderStatus = _dbContext.OrderStatus.FirstOrDefault(o => o.Status.ToLower() == "open"),
                Customer = customer,
                IsSaleOrder = true
            };
            //List<string> invalidQuils = new List<string>();
            var orderNumber = GenerateSaleOrderNumber();
            if (orderNumber == "")
            {
                return null;
            }
            order.OrderNumber = orderNumber;
            order.OrderInfo = new List<OrderInfo>();
            //List<OrderInfo> orderInfos = new List<OrderInfo>();
            //order.OrderInfo = orderInfos;
            //Location shipToLocation = null;
            //foreach (var inventory in inventories)
            //{
            //    var quilt = _dbContext.Quilts.FirstOrDefault(q => q.SerialNumber == inventory && q.Active && !q.isDeleted);
            //    quilt.IsConsigned = false;
            //    if (quilt != null)
            //    {
            //        var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.Quilt.Id == quilt.Id && q.Order.OrderType.Id == 3);
            //        if (quiltLocation == null)
            //        {
            //            _baseViewModel.ChangeState($"The quilt {inventory} is invalid for this shipment.", HttpStatusCode.BadRequest);
            //            return null;
            //        }
            //        if (quiltLocation.Quilt.IsPrivate && quiltLocation.Order.Customer.Id != customer.Id)
            //        {
            //            _baseViewModel.ChangeState($"{inventory} is private to {quiltLocation.Order.Customer.Name} and can't be shipped to another customer.", HttpStatusCode.BadRequest);
            //            return null;
            //        }
            //        if (quiltLocation.Order.Customer.Id != customer.Id && !IgnoreInvalidQuilts)
            //        {
            //            _baseViewModel.ChangeStateConfirm($"The quilts are assigned to some other customer. Please confirm if you want to change the assignment to the selected customer.", HttpStatusCode.BadRequest);
            //            return null;
            //        }
            //        if (shipToLocation == null)
            //        {
            //            shipToLocation = quiltLocation.Order.ShipTo;
            //        }
            //        else if (shipToLocation != quiltLocation.Order.ShipTo)
            //        {
            //            _baseViewModel.ChangeState($"Please select quilts with same consigned locations.", HttpStatusCode.BadRequest);
            //            return null;
            //        }
            //        var quiltSeries = _dbContext.QuiltSeries.FirstOrDefault(q => q.Id == quilt.QuiltSeries.Id);
            //        var inventoryMapping = _dbContext.InventoryMappings.FirstOrDefault(i => i.Id == quiltSeries.InventoryMappings.Id);
            //        var orderInfo = order.OrderInfo.FirstOrDefault(o => o.PartNumberId == inventoryMapping.Id);
            //        if (orderInfo != null)
            //        {
            //            orderInfo.QuiltsAdded++;
            //        }
            //        else
            //        {
            //            OrderInfo newOrderInfo = new OrderInfo()
            //            {
            //                QuiltsAdded = 1,
            //                AddedOn = DateTime.Now,
            //                QuiltType = quilt.QuiltType,
            //                PartNumber = inventoryMapping,
            //                QuiltsRemaining = 0
            //            };
            //            order.OrderInfo.Add(newOrderInfo);
            //        }
            //        var transferOrder = transferOrders.FirstOrDefault(t => t.Id == quiltLocation.Order.Id);
            //        if(transferOrder != null) 
            //        {
            //            var transferOrderInfo = transferOrder.OrderInfo.FirstOrDefault(o => o.PartNumberId == inventoryMapping.Id);
            //            var orderInfoForPartNumber = quiltLocation.Order.OrderInfo.FirstOrDefault(o => o.PartNumberId == inventoryMapping.Id);
            //            if (transferOrderInfo != null)
            //            {
            //                transferOrderInfo.QuiltsAdded++;
            //            }
            //            else
            //            {
            //                OrderInfoViewModel newTransferOrderInfo = new OrderInfoViewModel()
            //                {
            //                    QuiltsAdded = 1,
            //                    AddedOn = DateTime.Now,
            //                    QuiltTypeId = quilt.QuiltType.Id,
            //                    PartNumberId = inventoryMapping.Id,
            //                    PartNumber = inventoryMapping.PartNumber,
            //                    QuiltsRemaining = 0,
            //                    OpenLine = (orderInfoForPartNumber != null) ? orderInfoForPartNumber.OpenLine : true
            //                };
            //                transferOrder.OrderInfo.Add(newTransferOrderInfo);
            //            }
            //        }
            //        else 
            //        {
            //            var orderInfoForPartNumber = quiltLocation.Order.OrderInfo.FirstOrDefault(o => o.PartNumberId == inventoryMapping.Id);
            //            OrderViewModel newTransferOrder = new OrderViewModel()
            //            {
            //                Id = quiltLocation.Order.Id,
            //                OrderStatusId = (int)(quiltLocation.Order.OrderStatusId ?? 0),
            //                CompanyName = quiltLocation.Order.Customer.Company.Name,
            //                CustNum = quiltLocation.Order.Customer.CustNum,
            //                PONumber = quiltLocation.Order.PONumber,
            //                SaleOrderCount = quiltLocation.Order.SaleOrderCount,
            //                ShipViaCode = quiltLocation.Order.ShipViaCode,
            //                CreatedDate = quiltLocation.Order.CreatedDate,
            //                OrderDate = quiltLocation.Order.OrderDate
            //            };
            //            OrderInfoViewModel newTransferOrderInfo = new OrderInfoViewModel()
            //            {
            //                QuiltsAdded = 1,
            //                AddedOn = DateTime.Now,
            //                QuiltTypeId = quilt.QuiltType.Id,
            //                PartNumberId = inventoryMapping.Id,
            //                PartNumber = inventoryMapping.PartNumber,
            //                QuiltsRemaining = 0,
            //                OpenLine = (orderInfoForPartNumber != null) ? orderInfoForPartNumber.OpenLine : true
            //            };
            //            newTransferOrder.OrderInfo.Add(newTransferOrderInfo);
            //            transferOrders.Add(newTransferOrder);
            //        }
            //    }
            //    else
            //    {
            //        var pallet = _dbContext.Pallets.FirstOrDefault(p => p.SerialNumber == inventory && !p.isDeleted && p.Active);
            //        if (pallet != null)
            //        {
            //            foreach (var quiltInpallet in pallet.Quilts)
            //            {
            //                var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.Quilt.Id == quiltInpallet.Id && q.Order.OrderType.Id == 3);
            //                if (quiltLocation == null)
            //                {
            //                    _baseViewModel.ChangeState($"The quilt {quiltInpallet.SerialNumber} in the pallet is invalid for this shipment.", HttpStatusCode.BadRequest);
            //                    return null;
            //                }
            //                if (quiltLocation.Quilt.IsPrivate && quiltLocation.Order.Customer.Id != customer.Id)
            //                {
            //                    _baseViewModel.ChangeState($"{quiltInpallet.SerialNumber} is private to {quiltLocation.Order.Customer.Name} and can't be shipped to another customer.", HttpStatusCode.BadRequest);
            //                    return null;
            //                }
            //                if (quiltLocation.Order.Customer.Id != customer.Id && !IgnoreInvalidQuilts)
            //                {
            //                    _baseViewModel.ChangeStateConfirm($"The quilts are assigned to some other customer. Please confirm if you want to change the assignment to the selected customer.", HttpStatusCode.BadRequest);
            //                    return null;
            //                }
            //                if (shipToLocation == null)
            //                {
            //                    shipToLocation = quiltLocation.Order.ShipTo;
            //                }
            //                else if (shipToLocation != quiltLocation.Order.ShipTo)
            //                {
            //                    _baseViewModel.ChangeState($"Please select quilts with same consigned locations.", HttpStatusCode.BadRequest);
            //                    return null;
            //                }
            //                quiltInpallet.IsConsigned = false;
            //                var quiltSeries = _dbContext.QuiltSeries.FirstOrDefault(q => q.Id == quiltInpallet.QuiltSeries.Id);
            //                var inventoryMapping = _dbContext.InventoryMappings.FirstOrDefault(i => i.Id == quiltSeries.InventoryMappings.Id);
            //                var orderInfo = order.OrderInfo?.FirstOrDefault(o => o.PartNumberId == inventoryMapping.Id);
            //                if (orderInfo != null)
            //                {
            //                    orderInfo.QuiltsAdded++;
            //                }
            //                else
            //                {
            //                    OrderInfo newOrderInfo = new OrderInfo()
            //                    {
            //                        QuiltsAdded = 1,
            //                        AddedOn = DateTime.Now,
            //                        QuiltType = quiltInpallet.QuiltType,
            //                        PartNumber = inventoryMapping,
            //                        QuiltsRemaining = 0
            //                    };
            //                    order.OrderInfo.Add(newOrderInfo);
            //                }
            //                var transferOrder = transferOrders.FirstOrDefault(t => t.Id == quiltLocation.Order.Id);
            //                if (transferOrder != null)
            //                {
            //                    var transferOrderInfo = transferOrder.OrderInfo.FirstOrDefault(o => o.PartNumberId == inventoryMapping.Id);
            //                    var orderInfoForPartNumber = quiltLocation.Order.OrderInfo.FirstOrDefault(o => o.PartNumberId == inventoryMapping.Id);
            //                    if (transferOrderInfo != null)
            //                    {
            //                        transferOrderInfo.QuiltsAdded++;
            //                    }
            //                    else
            //                    {
            //                        OrderInfoViewModel newTransferOrderInfo = new OrderInfoViewModel()
            //                        {
            //                            QuiltsAdded = 1,
            //                            AddedOn = DateTime.Now,
            //                            QuiltTypeId = quiltInpallet.QuiltType.Id,
            //                            PartNumberId = inventoryMapping.Id,
            //                            PartNumber = inventoryMapping.PartNumber,
            //                            QuiltsRemaining = 0,
            //                            OpenLine = (orderInfoForPartNumber != null) ? orderInfoForPartNumber.OpenLine : true
            //                        };
            //                        transferOrder.OrderInfo.Add(newTransferOrderInfo);
            //                    }
            //                }
            //                else
            //                {
            //                    var orderInfoForPartNumber = quiltLocation.Order.OrderInfo.FirstOrDefault(o => o.PartNumberId == inventoryMapping.Id);
            //                    OrderViewModel newTransferOrder = new OrderViewModel()
            //                    {
            //                        Id = quiltLocation.Order.Id,
            //                        OrderStatusId = (int)(quiltLocation.Order.OrderStatusId ?? 0),
            //                        CompanyName = quiltLocation.Order.Customer.Company.Name,
            //                        CustNum = quiltLocation.Order.Customer.CustNum,
            //                        PONumber = quiltLocation.Order.PONumber,
            //                        SaleOrderCount = quiltLocation.Order.SaleOrderCount,
            //                        ShipViaCode = quiltLocation.Order.ShipViaCode,
            //                        CreatedDate = quiltLocation.Order.CreatedDate,
            //                        OrderDate = quiltLocation.Order.OrderDate
            //                    };
            //                    OrderInfoViewModel newTransferOrderInfo = new OrderInfoViewModel()
            //                    {
            //                        QuiltsAdded = 1,
            //                        AddedOn = DateTime.Now,
            //                        QuiltTypeId = quiltInpallet.QuiltType.Id,
            //                        PartNumberId = inventoryMapping.Id,
            //                        PartNumber = inventoryMapping.PartNumber,
            //                        QuiltsRemaining = 0,
            //                        OpenLine = (orderInfoForPartNumber != null) ? orderInfoForPartNumber.OpenLine : true
            //                    };
            //                    newTransferOrder.OrderInfo.Add(newTransferOrderInfo);
            //                    transferOrders.Add(newTransferOrder);
            //                }
            //            }
            //        }
            //        else
            //        {
            //            return null;
            //        }
            //    }
            //}
            //order.QuiltsOrdered = order.TotalQuilts = order.OrderInfo.Sum(o => o.QuiltsAdded);
            //order.ShipTo = shipToLocation;
            //_dbContext.Orders.Add(order);
            //_dbContext.SaveChanges();
            //return order;

            return order;
        }

        private string GenerateSaleOrderNumber()
        {
            var quiltLocationOrder = _dbContext.QuiltLocations.Where(q => q.Order.OrderTypeId == 2 && q.IsTransfer == true).OrderByDescending(o => o.Order.OrderNumber).Select(o => o.Order.OrderNumber);
            if (quiltLocationOrder == null || quiltLocationOrder.Count() == 0)
            {
                return "C00001";
            }
            var orderNumber = quiltLocationOrder.First();
            if (orderNumber.Length != 6)
            {
                return "";
            }
            string firstCharacter = orderNumber.Substring(0, 1);
            if (firstCharacter.ToLower() != "c")
            {
                return "";
            }
            string lastCharacters = orderNumber.Substring(1, 5);
            var digit = Int32.Parse(lastCharacters);
            digit++;
            var updatedLastCharacters = digit.ToString().PadLeft(5, '0');
            return firstCharacter + updatedLastCharacters;
        }
        private static void ManageTransferOrders(List<OrderViewModel> transferOrders, QuiltLocation quiltLocation, Quilt quilt, InventoryMappings inventoryMapping)
        {
            var transferOrder = transferOrders.FirstOrDefault(t => t.Id == quiltLocation.TransferOrder.Id);
            string partNumber = (quilt.IsUsed && quilt.IsConsigned) ? inventoryMapping.PartNumber + "R" : inventoryMapping.PartNumber;

            if (transferOrder != null)
            {
                var transferOrderInfo = transferOrder.OrderInfo.FirstOrDefault(o => o.PartNumberId == inventoryMapping.Id && o.PartNum == partNumber);
                var orderInfoForPartNumber = quiltLocation.TransferOrder.OrderInfo.FirstOrDefault(o => o.PartNumberId == inventoryMapping.Id);
                if (transferOrderInfo != null)
                {
                    transferOrderInfo.QuiltsAdded++;
                }
                else
                {
                    OrderInfoViewModel newTransferOrderInfo = new()
                    {
                        QuiltsAdded = 1,
                        AddedOn = DateTime.Now,
                        QuiltTypeId = quilt.QuiltType.Id,
                        PartNumberId = inventoryMapping.Id,
                        PartNum = partNumber,
                        QuiltsRemaining = 0,
                        OpenLine = !(orderInfoForPartNumber != null) || orderInfoForPartNumber.OpenLine
                    };
                    transferOrder.OrderInfo.Add(newTransferOrderInfo);
                }
            }
            else
            {
                var orderInfoForPartNumber = quiltLocation.TransferOrder.OrderInfo.FirstOrDefault(o => o.PartNumberId == inventoryMapping.Id);
                OrderViewModel newTransferOrder = new()
                {
                    Id = quiltLocation.TransferOrder.Id,
                    OrderStatusId = (int)(quiltLocation.TransferOrder.OrderStatusId ?? 0),
                    CompanyName = quiltLocation.TransferOrder.Customer.Company.Name,
                    CustNum = quiltLocation.TransferOrder.Customer.CustNum,
                    PONumber = quiltLocation.TransferOrder.PONumber,
                    SaleOrderCount = quiltLocation.TransferOrder.SaleOrderCount,
                    ShipViaCode = quiltLocation.TransferOrder.ShipViaCode,
                    CreatedDate = quiltLocation.TransferOrder.CreatedDate,
                    OrderDate = quiltLocation.TransferOrder.OrderDate,
                    ShipToNum = quiltLocation.TransferOrder.ShipToNum
                };
                OrderInfoViewModel newTransferOrderInfo = new()
                {
                    QuiltsAdded = 1,
                    AddedOn = DateTime.Now,
                    QuiltTypeId = quilt.QuiltType.Id,
                    PartNumberId = inventoryMapping.Id,
                    PartNum = partNumber,
                    QuiltsRemaining = 0,
                    OpenLine = (orderInfoForPartNumber != null) ? orderInfoForPartNumber.OpenLine : true
                };
                newTransferOrder.OrderInfo.Add(newTransferOrderInfo);
                transferOrders.Add(newTransferOrder);
            }
        }
        private bool addSellOrderInEicor(List<OrderViewModel> transferOrders, string airwayBillNo, string orderNumber)
        {
            bool retValue = true;
            foreach (var tOrder in transferOrders)
            {
                //var orderDateString = tOrder.OrderDate.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'");
                //var createdDateString = ((DateTime)(tOrder.CreatedDate)).ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'");
                var todayDate = DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'");
                var saleOrderMappings = _dbContext.SaleOrderMappings.Count(s => s.TransferOrderId == tOrder.Id);
                AddSaleOrder saleOrder = new AddSaleOrder()
                {
                    OpenOrder = tOrder.OrderStatusId != 4,
                    VoidOrder = false,
                    Company = tOrder.CompanyName,
                    CustNum = (int)tOrder.CustNum,
                    PONum = tOrder.PONumber + "-" + (saleOrderMappings + 1),
                    ShipToNum = tOrder.ShipToNum,
                    ShipViaCode = tOrder.ShipViaCode,
                    RequestDate = todayDate,
                    OrderDate = todayDate,
                    NeedByDate = todayDate,
                    InvoiceComment = airwayBillNo,
                    QuiltTrackerOrder_c = orderNumber

                };
                List<Orderdtl> OrderDtls = new List<Orderdtl>();
                int count = 1;
                foreach (var orderInfo in tOrder.OrderInfo)
                {
                    Orderdtl orderDtl = new Orderdtl()
                    {
                        VoidLine = false,
                        OpenLine = orderInfo.OpenLine,
                        Company = tOrder.CompanyName,
                        OrderNum = 0,
                        OrderLine = count,
                        PartNum = orderInfo.PartNum,
                        OrderQty = orderInfo.QuiltsAdded,
                        SellingQuantity = orderInfo.QuiltsAdded
                    };
                    OrderDtls.Add(orderDtl);
                    count++;
                }
                saleOrder.OrderDtls = OrderDtls.ToArray();
                var saleOrderCreated = _epicoreSyncService.CreateSaleOrder(Constants.EpicoreCreateSaleOrderInitialUrl + saleOrder.Company + Constants.EpicoreCreateSaleOrderFinalUrl, saleOrder, tOrder.Id);
                retValue = saleOrderCreated.Result;
                if (saleOrderCreated.Result)
                {
                    var tord = _dbContext.Orders.FirstOrDefault(o => o.Id == tOrder.Id);
                    if (tord != null)
                    {
                        tord.SaleOrderCount = (tord.SaleOrderCount != null) ? tord.SaleOrderCount + 1 : 1;
                    }
                    //_dbContext.SaveChanges();
                }

            }
            return retValue;
        }

        private List<InventoryByPackNum>? PreparePackNumCounts(Order order, IEnumerable<string> inventories, List<Quilt> quilts, List<Pallet> pallets)
        {
            List<InventoryByPackNum> invetoryListByPackNum = new List<InventoryByPackNum>();
            foreach (var inventory in inventories)
            {
                var quilt = quilts.FirstOrDefault(q => q.SerialNumber == inventory && !q.isDeleted && q.Active);
                if (quilt != null)
                {
                    var key = quilt?.QuiltSeries?.InventoryMappings.PartNumber;
                    var orderInfo = order.OrderInfo?.FirstOrDefault(o => o.PartNumber?.PartNumber == key);
                    var packNum = orderInfo?.PackNum;
                    if (packNum == 0 || packNum == null)
                    {
                        var inventoriesByPartNumber = GetInventoriesByPartNumber(inventories, key, quilts);
                        _baseViewModel.ChangeStatePopup($" Order does not contain valid packnum for the quilts scanned {inventoriesByPartNumber} for part number {key}", HttpStatusCode.BadRequest);
                        return null;
                    }
                    PopulateInventoryListByPackNum(invetoryListByPackNum, packNum, key);
                }
                else
                {
                    var pallet = pallets.FirstOrDefault(p => p.SerialNumber == inventory && !p.isDeleted && p.Active);
                    if (pallet != null)
                    {
                        foreach (var quiltInPallet in pallet.Quilts)
                        {
                            var key = quiltInPallet?.QuiltSeries?.InventoryMappings.PartNumber;
                            var orderInfo = order.OrderInfo?.FirstOrDefault(o => o.PartNumber?.PartNumber == key);
                            var packNum = orderInfo?.PackNum;
                            if (packNum == 0 || packNum == null)
                            {
                                var inventoriesByPartNumber = GetInventoriesByPartNumber(inventories, key, pallet.Quilts.ToList());
                                _baseViewModel.ChangeStatePopup($" Order does not contain valid packnum for the quilts scanned {inventoriesByPartNumber} for part number {key}", HttpStatusCode.BadRequest);
                                return null;
                            }
                            PopulateInventoryListByPackNum(invetoryListByPackNum, packNum, key);
                        }
                    }
                }
            }
            return invetoryListByPackNum;
        }

        private void PopulateInventoryListByPackNum(List<InventoryByPackNum>? invetoryListByPackNum, int? packNum, string partNumber)
        {
            var inventoryForPackNum = invetoryListByPackNum.FirstOrDefault(i => i.PackNum == packNum);
            if (inventoryForPackNum != null)
            {
                if (inventoryForPackNum.InventoriesByPartNumber.ContainsKey(partNumber))
                {
                    inventoryForPackNum.InventoriesByPartNumber[partNumber]++;
                }
                else
                {
                    inventoryForPackNum.InventoriesByPartNumber.Add(partNumber, 1);
                }
            }
            else
            {
                Dictionary<string, int> inventoryByPartNumber = new Dictionary<string, int>()
                {
                    {partNumber, 1 }
                };
                inventoryForPackNum = new InventoryByPackNum()
                {
                    PackNum = packNum,
                    InventoriesByPartNumber = inventoryByPartNumber
                };
                invetoryListByPackNum.Add(inventoryForPackNum);
            }
        }

        private string GetInventoriesByPartNumber(IEnumerable<string> inventories, string? partNumber, List<Quilt> quilts)
        {
            string inventoriesByPartNumber = "";
            var partnumberQuilts = quilts.Where(q => (inventories.Contains(q.SerialNumber) || (q.Pallet != null && inventories.Contains(q.Pallet.SerialNumber))) && q.QuiltSeries != null && q.QuiltSeries.InventoryMappings.PartNumber == partNumber).ToList();
            foreach (var quilt in partnumberQuilts)
            {
                inventoriesByPartNumber = " " + inventoriesByPartNumber + quilt.SerialNumber + ",";
            }
            inventoriesByPartNumber = inventoriesByPartNumber.Remove(inventoriesByPartNumber.Length - 1);
            return inventoriesByPartNumber;
        }

        private bool ValidatePackNumConditions(Order order, IEnumerable<string> inventories, List<Quilt> quilts, List<Pallet> pallets)
        {
            var packNumCounts = PreparePackNumCounts(order, inventories, quilts, pallets);
            if (packNumCounts == null)
            {
                return false;
            }
            foreach (var packNumItem in packNumCounts)
            {
                var orderInfos = order.OrderInfo.Where(o => o.PackNum == packNumItem.PackNum);
                foreach (var orderInfo in orderInfos)
                {
                    if (!packNumItem.InventoriesByPartNumber.ContainsKey(orderInfo?.PartNumber?.PartNumber) || orderInfo.QuiltsAdded != packNumItem.InventoriesByPartNumber[orderInfo?.PartNumber?.PartNumber])
                    {
                        string partNumberDetails = "";
                        foreach (var orderInfoDetail in orderInfos)
                        {
                            partNumberDetails = partNumberDetails + " " + orderInfoDetail.QuiltsAdded.ToString() + " quilts of " + orderInfoDetail.PartNumber.PartNumber + ",";
                        }
                        partNumberDetails = partNumberDetails.Remove(partNumberDetails.Length - 1);
                        _baseViewModel.ChangeStatePopup($"Transfer Order must contain all the quilts ordered for all part numbers for a single packnumber. This shipment should have {partNumberDetails}", HttpStatusCode.BadRequest);
                        return false;
                    }
                }
                if (orderInfos.FirstOrDefault(o => o.IsReceiptDone != true) != null)
                {
                    AutomateTransferReceiptModel receiptModel = new AutomateTransferReceiptModel()
                    {
                        Company = order.Customer.Company.Name,
                        PackNum = (int)(packNumItem.PackNum ?? 0)
                    };
                    var isReceived = _epicoreSyncService.AutomateTransferOrderReceipt(receiptModel).Result;
                    if (isReceived)
                    {
                        foreach (var orderInfo in orderInfos)
                        {
                            orderInfo.IsReceiptDone = true;
                        }
                    }
                }
            }
            return true;
        }

        private string GetAuthorizationToken()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            string authorization = httpContext.Request.Headers["Authorization"];
            string token = "";
            if (!string.IsNullOrEmpty(authorization) && authorization.ToLower().StartsWith("bearer"))
                token = authorization.Substring(7); // trim 'Bearer ' from the start
            return token;
        }


        private void NormalizeOptionalShipmentFields(AddShipmentViewModel model)
        {
            // ETA
            if (!model.ShipmentETAId.HasValue || model.ShipmentETAId <= 0)
            {
                model.ShipmentETAId = null;
            }

            // Carrier
            if (!model.CarrierId.HasValue || model.CarrierId <= 0)
            {
                model.CarrierId = null;
            }

            if (string.IsNullOrWhiteSpace(model.CarrierName))
            {
                model.CarrierName = null;
            }
        }




        private void PopulateReceiveShipmentErrorDetails(List<ReceiveShipmentErrorDetails> receiveShipmentErrorDetails, ReceiveShipmentErrorModel receiveShipmentErrorModel, string shipmentErrorType)
        {
            var receiveShipmentErrorType = receiveShipmentErrorDetails.FirstOrDefault(r => r.ReceiveShipmentErrorType == shipmentErrorType);
            if (receiveShipmentErrorType != null)
            {
                if (receiveShipmentErrorType.ReceiveShipmentErrorModels != null && receiveShipmentErrorType.ReceiveShipmentErrorModels.Count > 0)
                {
                    receiveShipmentErrorType.ReceiveShipmentErrorModels.Add(receiveShipmentErrorModel);
                }
                else
                {
                    List<ReceiveShipmentErrorModel> receiveShipmentErrorModels = new List<ReceiveShipmentErrorModel>() { receiveShipmentErrorModel };
                    receiveShipmentErrorType.ReceiveShipmentErrorModels = receiveShipmentErrorModels;
                }
            }
            else
            {
                List<ReceiveShipmentErrorModel> receiveShipmentErrorModels = new List<ReceiveShipmentErrorModel>() { receiveShipmentErrorModel };
                ReceiveShipmentErrorDetails receiveShipmentErrorDetail = new ReceiveShipmentErrorDetails()
                {
                    ReceiveShipmentErrorModels = receiveShipmentErrorModels,
                    ReceiveShipmentErrorType = shipmentErrorType
                };
                receiveShipmentErrorDetails.Add(receiveShipmentErrorDetail);
            }
        }
    }
}