using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Common;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Data.Model.Order;
using QuiltTracker.Data.Model.Repair;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Data;
using System.Net;
using System.Text.RegularExpressions;

namespace QuitTracker.Service.Services
{
    public class PalletService : IPalletService
    {
        private readonly QTDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;
        private readonly IQuiltService _quiltService;
        private readonly IQRCodeService _qrCodeService;
        private readonly IParameterValidatorService _parameterValidator;
        public PalletService(QTDBContext dbContext, IMapper mapper, IQuiltService quiltService ,IQRCodeService qrCodeService, BaseViewModel baseViewModel, IParameterValidatorService parameterValidator)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _quiltService = quiltService;
            _baseViewModel = baseViewModel;
            this._qrCodeService = qrCodeService;
            _parameterValidator = parameterValidator;
        }

        public async Task<IQueryable<Pallet>> GetPalletsAsync(string searchBy, string quiltSerialNumber, int quiltTypeId, int palletStatusId)
        {
            try
            {
                var palletMappingIds = _dbContext.PalletMappings.Where(p => !p.isDeleted && p.PalletStatusId != (int)InventoryStatusEnum.ReadyToShip && p.CompanyId == null && p.Location.LocationTypeId == (int)LocationTypeEnum.ServiceCenterLocation).Select(p => p.Pallet.Id);

                var pallets = _dbContext.Pallets.Where(p => palletMappingIds.Contains(p.Id) && !p.isDeleted && p.AssignedToCustomer != true
                                                                 && (p.SerialNumber.ToLower().Contains(searchBy))
                                                                 && (p.Quilts.FirstOrDefault(q => q.SerialNumber.ToLower().Contains(quiltSerialNumber)) != null)
                                                                      ).OrderByDescending(p => p.SerialNumber).AsQueryable();
                if (palletStatusId > 0)
                    pallets = pallets.Where(p => p.PalletStatus.Id == palletStatusId).AsQueryable();

                if (quiltTypeId > 0)
                    pallets = pallets.Where(p => p.Quilts.Any(q => q.QuiltTypeId == quiltTypeId)).AsQueryable();

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return pallets;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<PalletListForCompanyViewModel> GetPalletsForCompanyAsync(InventoryFilterParametersForCompany parameters, int custGroupId, int userId = 0, string role = "")
        {
            try
            {
                if (custGroupId > 0)
                {
                    List<int> custGpIds = new() { custGroupId };
                    if (!_parameterValidator.ValidateParameters(custGroupIds: custGpIds))
                    {
                        return null;
                    }
                }
                if (parameters.LocationId > 0)
                {
                    List<int> locationIds = new() { parameters.LocationId };
                    if (!_parameterValidator.ValidateParameters(locatIds: locationIds))
                    {
                        return null;
                    }
                }

                IQueryable<PalletMappings> palletMappings = _dbContext.PalletMappings.Include(m => m.Location).Where(p => !p.isDeleted
                                                                    && p.PalletStatusId != (int)InventoryStatusEnum.ReadyToShip && (parameters.PalletNumber == null || p.Pallet.SerialNumber.ToLower().Contains(parameters.PalletNumber ?? ""))
                                                                    && (parameters.SearchBy == null || p.Pallet.SerialNumber.ToLower().Contains(parameters.SearchBy ?? ""))
                                                                    && (parameters.QuiltSerialNumber == null || p.Pallet.Quilts.FirstOrDefault(q => q.SerialNumber.ToLower().Contains(parameters.QuiltSerialNumber)) != null)
                                                                    && !p.Pallet.isDeleted && p.Pallet.Active && (parameters.Description == null || p.Pallet.Description.ToLower().Contains(parameters.Description ?? ""))).AsQueryable();

                switch (role)
                {
                    case UserRole.ConsignmentAdmin:
                    case UserRole.ConsignmentManager:
                    case UserRole.ConsignmentUser:
                        {
                            var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                            var locations = _dbContext.Locations.Where(l => l.IsConsigned && ((userMapping == null) || l.Id == userMapping.LocationId) && !l.isDeleted && l.Active).Select(l => l.Id).ToList();
                            palletMappings = palletMappings.Where(p => locations.Contains(p.LocationId ?? 0) && p.PalletStatusId == 1).AsQueryable();
                            break;
                        }
                    case UserRole.ServiceCenterManager:
                    case UserRole.ServiceCenterUser:
                        {
                            //var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                            //var locations = _dbContext.Locations.Where(l => ((userMapping == null) || l.Id == userMapping.LocationId) && !l.isDeleted && l.Active).Select(l => l.Id).ToList();
                            palletMappings = palletMappings.Where(p => (!p.Pallet.AssignedToCustomer.HasValue || !p.Pallet.AssignedToCustomer.Value) &&
                            (!p.Pallet.IsMockPallet.HasValue || !p.Pallet.IsMockPallet.Value) && p.PalletStatusId != (int)InventoryStatusEnum.ReadyToShip && p.CompanyId == null && p.Location.LocationTypeId == (int)LocationTypeEnum.ServiceCenterLocation).AsQueryable();
                            break;
                        }

                    case UserRole.GlobalCompanyAdmin:
                    case UserRole.CustomerAdmin:
                    case UserRole.CustomerManager:
                        {
                            List<int> custIds = new();
                            custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                            //var locations = _dbContext.Locations.Where(l => custIds.Contains(l.CustomerId.Value) && !l.isDeleted && l.Active).Select(l => l.Id).ToList();
                            palletMappings = palletMappings.Where(p => p.Location != null && p.Location.CustomerId.HasValue && custIds.Contains(p.Location.CustomerId.Value) && (p.CustomerGroupId == custGroupId || custIds.Contains((int)(p.CompanyId ?? 0))) && p.PalletStatusId == 1).AsQueryable();
                            break;
                        }
                }

                if (parameters.LocationId > 0)
                    palletMappings = palletMappings.Where(p => p.LocationId == parameters.LocationId).AsQueryable();

                if (parameters.InventoryStatusId > 0)
                    palletMappings = palletMappings.Where(p => p.PalletStatusId == parameters.InventoryStatusId).AsQueryable();

                if (parameters.QuiltTypeId > 0)
                    palletMappings = palletMappings.Where(p => p.Pallet.Quilts.Any(q => q.QuiltTypeId == parameters.QuiltTypeId)).AsQueryable();

                //palletMappings = palletMappings.OrderByDescending(m => m.Pallet.SerialNumber);
                // --------------------------------------
                // ✅ APPLY SORTING (HERE)
                // --------------------------------------
                if (!string.IsNullOrEmpty(parameters.SortByColumn))
                {
                    switch (parameters.SortByColumn)
                    {
                        case "palletNumber":
                            palletMappings = parameters.IsAscending
                                ? palletMappings.OrderBy(x =>
                                    Convert.ToInt32(
                                        Regex.Replace(x.Pallet.SerialNumber ?? "", @"\D", "")
                                    ))
                                : palletMappings.OrderByDescending(x =>
                                    Convert.ToInt32(
                                        Regex.Replace(x.Pallet.SerialNumber ?? "", @"\D", "")
                                    ));
                            break;

                        case "location":
                            palletMappings = parameters.IsAscending
                                ? palletMappings.OrderBy(x =>
                                    (x.Location.Name ?? "").Substring(0, 1))
                                : palletMappings.OrderByDescending(x =>
                                    (x.Location.Name ?? "").Substring(0, 1));
                            break;

                        default:
                            palletMappings = parameters.IsAscending
                                ? palletMappings.OrderBy(x =>
                                    EF.Property<object>(x, parameters.SortByColumn))
                                : palletMappings.OrderByDescending(x =>
                                    EF.Property<object>(x, parameters.SortByColumn));
                            break;
                    }
                }

                int totalCount = palletMappings.Count();
                palletMappings = palletMappings.Skip((parameters.PageNumber - 1) * parameters.PageSize).Take(parameters.PageSize);

                List<PalletForCompanyViewModel> companyViewModel = new();
                var statues = _dbContext.PalletStatuses.ToList();
                var pallet = palletMappings.ToList();
                foreach (var mapping in pallet)
                {
                    //var location = _dbContext.Locations.FirstOrDefault(l => l.Id == mapping.LocationId);
                    //if (location == null)
                    //{
                    //    _baseViewModel.ChangeState("Invalid Location.", HttpStatusCode.InternalServerError);
                    //    return null;
                    //}
                    var palletStatus = statues.FirstOrDefault(p => p.Id == mapping.PalletStatusId);
                    PalletForCompanyViewModel model = new()
                    {
                        Id = mapping.Pallet.Id,
                        SerialNumber = mapping.Pallet.SerialNumber,
                        Description = mapping.Pallet.Description,
                        PalletStatusId = palletStatus.Id
                    };
                    model.PalletStatus = (model.PalletStatusId == 1) ? "On Hand" : palletStatus.Status;
                    //model.LocationId = location.Id;
                    //model.Location = location.Name;
                    model.LocationId = mapping.LocationId;
                    model.Location = mapping.Location?.Name;
                    model.CreatedDate = mapping.CreatedDate;
                    model.TotalQuilts = mapping.Pallet.TotalQuilts;
                    companyViewModel.Add(model);
                }

                var onHand = palletMappings.Count();
                var inventoryScanned = _dbContext.PalletMappings.Where(p => !p.isDeleted
                                                                 && p.Pallet.SerialNumber.ToLower().Contains(parameters.PalletNumber ?? "")
                                                                 && p.Pallet.Description.ToLower().Contains(parameters.Description ?? "")).ToList();
                if (custGroupId > 0)
                {
                    List<int> custIds = new();
                    custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                    inventoryScanned = inventoryScanned.Where(p => (custIds.Contains(p.CompanyId ?? 0) || p.CustomerGroupId == custGroupId)).ToList();
                }
                if (parameters.LocationId > 0)
                    inventoryScanned = inventoryScanned.Where(p => p.LocationId == parameters.LocationId).ToList();
                PalletListForCompanyViewModel palletList = new PalletListForCompanyViewModel();
                palletList.Pallets = new PagedList<PalletForCompanyViewModel>(companyViewModel, totalCount, parameters.PageNumber, parameters.PageSize);
                palletList.Onhand = onHand;
                palletList.InventoryScanned = inventoryScanned.Count();

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return palletList;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        //Add new for PalletLookup

        //public async Task<PalletLookUpViewModel> GetPalletLookUpAsync(string serialNumber, string? role, int userId)
        //{
        //    try
        //    {
        //        // Create empty response model
        //        var palletModel = new PalletLookUpViewModel();

        //        // Validate Pallet exists
        //        var pallet = await _dbContext.Pallets
        //            .FirstOrDefaultAsync(p => p.SerialNumber == serialNumber);

        //        if (pallet == null)
        //        {
        //            _baseViewModel.ChangeState(
        //                "Invalid Pallet Serial Number.",
        //                HttpStatusCode.NotFound);
        //            return palletModel;
        //        }

        //        // Get latest ACTIVE PalletMapping (CORE TABLE)
        //        var palletMapping = await _dbContext.PalletMappings
        //            .Include(p => p.Location)
        //            .OrderByDescending(p => p.Id)
        //            .FirstOrDefaultAsync(p =>
        //                p.PalletId == pallet.Id &&
        //                p.Active &&
        //                !p.isDeleted);

        //        if (palletMapping == null)
        //        {
        //            _baseViewModel.ChangeState(
        //                "Pallet is not assigned or in inspection state.",
        //                HttpStatusCode.NotFound);
        //            return palletModel;
        //        }

        //        // Fill basic Pallet details
        //        palletModel.SerialNumber = pallet.SerialNumber;
        //        palletModel.Description = pallet.Description;
        //        palletModel.TotalQuilts = pallet.TotalQuilts;

        //        // Status from PalletMappings
        //        palletModel.PalletStatusId = palletMapping.PalletStatusId;

        //        var palletStatus = await _dbContext.PalletStatuses
        //            .FirstOrDefaultAsync(s => s.Id == palletMapping.PalletStatusId);

        //        palletModel.PalletStatus = palletStatus?.Status;

        //        // Prepare Destination (Shipment logic)
        //        Location destination = null;

        //        if (palletMapping.ShipmentId != null)
        //        {
        //            var shipment = await _dbContext.Shipments
        //                .FirstOrDefaultAsync(s => s.Id == palletMapping.ShipmentId);

        //            if (shipment != null)
        //            {
        //                destination = await _dbContext.Locations
        //                    .FirstOrDefaultAsync(l =>
        //                        l.Id == shipment.DestinationId &&
        //                        !l.isDeleted);
        //            }
        //        }

        //        //Status-based CurrentLocation logic
        //        if (palletMapping.PalletStatusId ==2)
        //        {
        //            // Pallet moving → no current location
        //            palletModel.LocationId = null;
        //            palletModel.Location = null;
        //            palletModel.Destination = destination?.Name;
        //        }
        //        else
        //        {
        //            // Pallet at location
        //            palletModel.LocationId = palletMapping.LocationId;
        //            palletModel.Location = palletMapping.Location?.Name;
        //            palletModel.Destination = null;
        //        }

        //        //Success response
        //        _baseViewModel.ChangeState(
        //            BaseViewModel.SuccessMessage,
        //            HttpStatusCode.OK);

        //        return palletModel;
        //    }
        //    catch (Exception ex)
        //    {
        //        _baseViewModel.ChangeState(
        //            BaseViewModel.ErrorMessage,
        //            HttpStatusCode.InternalServerError);

        //        _baseViewModel.Exception = BaseViewModel.MapException(ex);
        //        return null;
        //    }
        //}

        //Add new for pallet lookup with Quilt detials 
        public async Task<PalletLookUpViewModel> GetPalletLookUpAsync(
    string serialNumber,
    string? role,
    int userId)
        {
            try
            {
                var palletModel = new PalletLookUpViewModel();

                // 1️⃣ Validate Pallet
                var pallet = await _dbContext.Pallets
                    .FirstOrDefaultAsync(p => p.SerialNumber == serialNumber);

                if (pallet == null)
                {
                    _baseViewModel.ChangeState(
                        "Invalid Pallet Serial Number.",
                        HttpStatusCode.NotFound);
                    return palletModel;
                }

                // 2️⃣ Get active Pallet Mapping
                var palletMapping = await _dbContext.PalletMappings
                    .Include(p => p.Location)
                    .OrderByDescending(p => p.Id)
                    .FirstOrDefaultAsync(p =>
                        p.PalletId == pallet.Id &&
                        p.Active &&
                        !p.isDeleted);

                if (palletMapping == null)
                {
                    _baseViewModel.ChangeState(
                        "Pallet is not assigned or in inspection state.",
                        HttpStatusCode.NotFound);
                    return palletModel;
                }

                // 3️⃣ Fill Pallet basic info
                palletModel.SerialNumber = pallet.SerialNumber;
                palletModel.Description = pallet.Description;
                palletModel.TotalQuilts = pallet.TotalQuilts;

                palletModel.PalletStatusId = palletMapping.PalletStatusId;

                var palletStatus = await _dbContext.PalletStatuses
                    .FirstOrDefaultAsync(s => s.Id == palletMapping.PalletStatusId);

                palletModel.PalletStatus = palletStatus?.Status;

                // 4️⃣ Shipment / Destination logic
                Location destination = null;

                if (palletMapping.ShipmentId != null)
                {
                    var shipment = await _dbContext.Shipments
                        .FirstOrDefaultAsync(s => s.Id == palletMapping.ShipmentId);

                    if (shipment != null)
                    {
                        destination = await _dbContext.Locations
                            .FirstOrDefaultAsync(l =>
                                l.Id == shipment.DestinationId &&
                                !l.isDeleted);
                    }
                }

                if (palletMapping.PalletStatusId == 2)
                {
                    palletModel.LocationId = null;
                    palletModel.Location = null;
                    palletModel.Destination = destination?.Name;
                }
                else
                {
                    palletModel.LocationId = palletMapping.LocationId;
                    palletModel.Location = palletMapping.Location?.Name;
                    palletModel.Destination = null;
                }

                // 5️⃣ GET QUILTS FOR PALLET (ORDER BASED – CORRECT)

                var quilts = await _dbContext.Quilts
    .Where(q => q.PalletId == pallet.Id)
    .ToListAsync();

                foreach (var quilt in quilts)
                {
                    var status = await _quiltService.GetQuiltStatusAsync(quilt.Id);

                    palletModel.Quilts.Add(new PalletQuiltViewModel
                    {
                        SerialNumber = quilt.SerialNumber,
                        Status = status
                    });
                }

                // 6️⃣ Success
                _baseViewModel.ChangeState(
                    BaseViewModel.SuccessMessage,
                    HttpStatusCode.OK);

                return palletModel;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(
                    BaseViewModel.ErrorMessage,
                    HttpStatusCode.InternalServerError);

                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Pallet> GetPalletByIdAsync(int palletId)
        {
            try
            {

                var pallet = await _dbContext.Pallets.FirstOrDefaultAsync(p => p.Id == palletId && !p.isDeleted);
                if (pallet == null)
                {
                    _baseViewModel.ChangeState("Pallet not found.", HttpStatusCode.BadRequest, id: palletId);
                    return null;
                }
                else
                {
                    var palletMapping = _dbContext.PalletMappings.FirstOrDefault(p => p.Pallet.Id == palletId && !p.isDeleted && p.Active);
                    if (palletMapping == null)
                    {
                        _baseViewModel.ChangeState("Pallet not found.", HttpStatusCode.BadRequest, id: palletId);
                        return null;
                    }
                    else
                    {
                        if (User.Role != UserRole.ServiceCenterManager && User.Role == UserRole.ServiceCenterUser)
                        {
                            if (!_parameterValidator.ValidateLocationForRole(new List<int?> { palletMapping.LocationId }))
                            {
                                return null;
                            }
                        }
                    }

                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: palletId);

                return pallet;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Pallet> DeletePalletAsync(int palletId)
        {
            try
            {
                var deletedPallet = await GetPalletByIdAsync(palletId);
                if (deletedPallet != null)
                {
                    deletedPallet.isDeleted = true;
                    var quilts = _dbContext.Quilts.Where(q => q.PalletId == deletedPallet.Id && !q.isDeleted).ToList();
                    foreach (var quilt in quilts)
                    {
                        quilt.Pallet = null;
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.RemovedFromPallet, Reference = $"{quilt.Id}" });
                    }
                    var palletMapping = _dbContext.PalletMappings.FirstOrDefault(p => p.Pallet.Id == palletId && !p.isDeleted);
                    if (palletMapping != null)
                    {
                        palletMapping.isDeleted = true;
                    }
                    var deleted = await _dbContext.SaveChangesAsync();
                    if (deleted > 0)
                        _baseViewModel.ChangeState("Pallet deleted successfully.", HttpStatusCode.OK, id: palletId);
                    else
                        _baseViewModel.ChangeState("Could not delete pallet.", HttpStatusCode.InternalServerError, id: palletId);
                }

                return deletedPallet;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<bool> UpdatePalletStatusAsync(int[] palletIds, int palletStatusId, int retiredStatusId, List<int> palletRepairTypes = null)
        {
            try
            {
                if (palletIds.Length > 0)
                {
                    List<int?> locationIds = _dbContext.PalletMappings
                        .Where(p => palletIds.Contains(p.Pallet.Id) && !p.isDeleted && p.Active)
                        .Select(p => p.LocationId)
                        .ToList();

                    if (locationIds.Count > 0 && !_parameterValidator.ValidateLocationForRole(locationIds))
                    {
                        return false;
                    }
                }

                var palletStatus = await _dbContext.PalletStatuses.FirstOrDefaultAsync(p => p.Id == palletStatusId);
                if (palletStatus == null)
                {
                    _baseViewModel.ChangeState("Selected Pallet Status Does Not Exist", HttpStatusCode.BadRequest);
                    return false;
                }

                foreach (int id in palletIds)
                {
                    var pallet = await _dbContext.Pallets
                        .Include(p => p.Quilts) // load quilts for updates
                        .FirstOrDefaultAsync(p => !p.isDeleted && p.Id == id);

                    if (pallet == null)
                    {
                        _baseViewModel.ChangeState("List of Pallet Ids is not correct", HttpStatusCode.BadRequest);
                        return false;
                    }

                    // --- original pallet update logic unchanged ---
                    if (palletStatusId == (int)InventoryStatusEnum.Retired)
                    {
                        if (retiredStatusId == 0 || (retiredStatusId != (int)InventoryStatusEnum.Damaged &&
                                                     retiredStatusId != (int)InventoryStatusEnum.Lost &&
                                                     retiredStatusId != (int)InventoryStatusEnum.RePurposed))
                        {
                            _baseViewModel.ChangeState($"Invalid Retired status for pallet {pallet.SerialNumber}", HttpStatusCode.BadRequest);
                            return false;
                        }
                    }

                    pallet.PalletStatusId = palletStatusId;

                    if (palletStatusId == (int)InventoryStatusEnum.InActive)
                    {
                        pallet.Active = false;
                        pallet.isDeleted = true;
                        foreach (var quilt in pallet.Quilts)
                        {
                            quilt.QuiltStatusId = palletStatusId;
                            quilt.PalletId = null;
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.RemovedFromPallet, Reference = $"{quilt.Id}" });
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = palletStatusId, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{palletStatusId}" });
                        }
                    }
                    else if (palletStatusId == (int)InventoryStatusEnum.Retired)
                    {
                        pallet.Active = false;
                        pallet.isDeleted = true;
                        foreach (var quilt in pallet.Quilts)
                        {
                            quilt.RetiredStatusId = retiredStatusId;
                            quilt.QuiltStatusId = palletStatusId;
                            quilt.PalletId = null;
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.RemovedFromPallet, Reference = $"{quilt.Id}" });
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = palletStatusId, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{palletStatusId}" });
                        }
                    }
                    else
                    {
                        foreach (var quilt in pallet.Quilts)
                        {
                            quilt.QuiltStatusId = palletStatusId;
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = palletStatusId, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{palletStatusId}" });
                        }
                        var palletMappings = _dbContext.PalletMappings.FirstOrDefault(p => p.Pallet.Id == pallet.Id);
                        if (palletMappings != null)
                        {
                            palletMappings.PalletStatusId = palletStatusId;
                        }
                    }
                }

                await _dbContext.SaveChangesAsync();

                // --- NEW FEATURE CALL ---
                if (palletRepairTypes != null && palletRepairTypes.Count > 0)
                {
                    await ProcessPalletRepairTypesAfterStatusUpdateAsync(palletIds, palletRepairTypes);
                }

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }

        private async Task ProcessPalletRepairTypesAfterStatusUpdateAsync(
            int[] palletIds,
            List<int> repairTypeIds
        )
        {
            if (repairTypeIds == null || repairTypeIds.Count == 0) return;

            var utcNow = DateTime.UtcNow;

            // Load repair types
            var repairTypes = await _dbContext.RepairTypes
                .Where(r => repairTypeIds.Contains(r.RepairTypeId) && r.IsActive)
                .ToListAsync();

            if (!repairTypes.Any()) return;

            foreach (var palletId in palletIds)
            {
                // Remove existing PalletRepairTypes for this pallet
                var existingPalletRepairTypes = await _dbContext.PalletRepairTypes
                    .Where(pr => pr.PalletId == palletId)
                    .ToListAsync();

                if (existingPalletRepairTypes.Any())
                {
                    _dbContext.PalletRepairTypes.RemoveRange(existingPalletRepairTypes);
                }

                // Insert new PalletRepairTypes
                foreach (var rt in repairTypes)
                {
                    _dbContext.PalletRepairTypes.Add(new PalletRepairType
                    {
                        PalletId = palletId,
                        RepairTypeId = rt.RepairTypeId,
                        CreatedDate = utcNow,
                        UpdatedDate = utcNow
                    });
                }

                // --- Update child quilts for consistency ---
                var pallet = await _dbContext.Pallets
                    .Include(p => p.Quilts)
                    .FirstOrDefaultAsync(p => p.Id == palletId);

                if (pallet == null) continue;

                foreach (var quilt in pallet.Quilts)
                {
                    // Remove old repair types for quilt
                    var existingQuiltRepairTypes = await _dbContext.QuiltRepairTypes
                        .Where(qr => qr.QuiltId == quilt.Id)
                        .ToListAsync();

                    if (existingQuiltRepairTypes.Any())
                    {
                        _dbContext.QuiltRepairTypes.RemoveRange(existingQuiltRepairTypes);
                    }

                    // Get latest QuiltHistory entry
                    var lastQuiltHistory = await _dbContext.QuiltHistory
                        .Where(qh => qh.QuiltId == quilt.Id && qh.QuiltActionId == (int)QuiltActionEnum.StatusChangedTo)
                        .OrderByDescending(qh => qh.CreatedDate)
                        .FirstOrDefaultAsync();

                    // Add repair types for quilt + history
                    foreach (var rt in repairTypes)
                    {
                        _dbContext.QuiltRepairTypes.Add(new QuiltRepairType
                        {
                            QuiltId = quilt.Id,
                            RepairTypeId = rt.RepairTypeId,
                            CreatedDate = utcNow,
                            UpdatedDate = utcNow
                        });

                        if (lastQuiltHistory != null)
                        {
                            _dbContext.QuiltRepairTypeHistories.Add(new QuiltRepairTypeHistory
                            {
                                QuiltHistoryId = lastQuiltHistory.Id,
                                RepairTypeId = rt.RepairTypeId,
                                CreatedDate = utcNow,
                                UpdatedDate = utcNow
                            });
                        }
                    }
                }
            }

            await _dbContext.SaveChangesAsync();
        }


        public async Task<Pallet> CreatePalletAsync(AddPalletViewModel model, int userTypeId, int userId = 0, int customerGroupId = 0)
        {
            try
            {
                Location? location = null;
                Customer? company = null;
                int? custGroupId = 0;
                if ((userTypeId == 1 || userTypeId == 7) && (model.QuiltSerialNumbers == null || model.QuiltSerialNumbers.Count == 0))
                {
                    _baseViewModel.ChangeState("Mock Pallet not allowed", HttpStatusCode.BadRequest);
                    return null;
                }
                var serials = model.QuiltSerialNumbers.Select(m => m.Trim()).ToArray();

                var validQuilts = _dbContext.Quilts.Where(q => serials.Contains(q.SerialNumber) && !q.isDeleted).ToList();
                //var pallets = _dbContext.Pallets.Where(q => serials.Contains(q.SerialNumber) && !q.isDeleted).ToList();
                
                var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                var validQuiltSerialNumbers = validQuilts.Select(m => m.SerialNumber);
                var currentQuiltMappings = _dbContext.QuiltLocations.Where(p => validQuiltSerialNumbers.Contains(p.Quilt.SerialNumber) && p.Active && !p.isDeleted).ToList();
                if (model.Id <= 0)
                {
                    var newPallet = _mapper.Map<Pallet>(model);
                    newPallet.SerialNumber = "TempNumber";
                    int palletStatusId = 0;
                    if (model.PalletStatusId > 5)
                    {
                        if ((userTypeId == 1 || userTypeId == 7))
                        {
                            if (model.PalletStatusId != (int)InventoryStatusEnum.Cleaning && model.PalletStatusId != (int)InventoryStatusEnum.Repairing)
                            {
                                _baseViewModel.ChangeState($"Pallet cannot be created for Retired/Lost/Inactive quilts.", HttpStatusCode.BadRequest);
                                return null;
                            }
                        }
                        else
                        {
                            _baseViewModel.ChangeState($"Pallet cannot be created for Retired/Lost/Inactive quilts.", HttpStatusCode.BadRequest);
                            return null;
                        }
                    }
                    if (userTypeId == 3)
                    {
                        palletStatusId = 1;
                    }
                    else
                    {
                        palletStatusId = model.PalletStatusId;
                    }
                    newPallet.PalletStatus = await _dbContext.PalletStatuses.FirstOrDefaultAsync(p => p.Id == palletStatusId);
                    var quilts = new List<Quilt>();
                    if (model.QuiltSerialNumbers != null)
                    {
                        var firstQuilt = model.QuiltSerialNumbers.First();
                        var quiltForMasterType = validQuilts.FirstOrDefault(q => q.SerialNumber == firstQuilt && q.Active && !q.isDeleted);
                        if (quiltForMasterType == null)
                        {
                            _baseViewModel.ChangeState($"Invalid Serial Number {firstQuilt} Passed in the list", HttpStatusCode.BadRequest);
                            return null;
                        }
                        var partNumber = quiltForMasterType.QuiltSeries?.InventoryMappings.PartNumber;
                        var firstQuiltLocation = currentQuiltMappings.FirstOrDefault(q => q.Quilt.Id == quiltForMasterType.Id);
                        if (userTypeId == 11)
                        {
                            company = firstQuiltLocation?.Order?.Customer;
                            custGroupId = customerGroupId;//passing login custGroupId for CA and GCA
                            location = firstQuiltLocation?.CurrentLocation;
                        }
                        foreach (var serialNumber in model.QuiltSerialNumbers)
                        {
                            if (validQuilts.Any(q => q.SerialNumber == serialNumber && q.Pallet == null && !q.isDeleted))
                            {
                                var quilt = validQuilts.FirstOrDefault(q => q.SerialNumber == serialNumber && q.Pallet == null && !q.isDeleted);
                                if (quilt == null)
                                {
                                    _baseViewModel.ChangeState("Invalid Serial Number Passed in the list", HttpStatusCode.BadRequest);
                                    return null;
                                }
                                if (quilt.LocationId != quiltForMasterType.LocationId)
                                {
                                    _baseViewModel.ChangeState("All quilts should have same current location.", HttpStatusCode.BadRequest);
                                    return null;
                                }
                                if (quilt.QuiltStatusId == (int)InventoryStatusEnum.ReadyToShip)
                                {
                                    _baseViewModel.ChangeState($"SerialNumber {serialNumber} is already assigned to customer.", HttpStatusCode.BadRequest);
                                    return null;
                                }
                                if (quilts.Contains(quilt)) { continue; }
                                if (quilt.QuiltStatusId != palletStatusId)
                                {
                                    _baseViewModel.ChangeState("You can select only same type of Quilt Status", HttpStatusCode.BadRequest);
                                    return null;
                                }
                                if (quilt.QuiltSeries.InventoryMappings.PartNumber != partNumber)
                                {
                                    _baseViewModel.ChangeState("You can select only Quilts with same Partnumber", HttpStatusCode.BadRequest);
                                    return null;
                                }
                                if (userTypeId == 3)
                                {
                                    if (firstQuiltLocation.QuiltStatusId != (int)InventoryStatusEnum.Received || firstQuiltLocation.CurrentLocation == null)
                                    {
                                        _baseViewModel.ChangeState("You can select quilts of Received Status Only", HttpStatusCode.BadRequest);
                                        return null;
                                    }
                                    
                                    location = userMapping?.Location;
                                    company = userMapping?.Customer;
                                    custGroupId = userMapping?.CustGroupId;
                                    var quiltLocation = currentQuiltMappings.FirstOrDefault(q => q.Quilt.Id == quilt.Id && q.CurrentLocation.Id == firstQuiltLocation.CurrentLocation.Id && q.QuiltStatusId == 1 && q.Active && !q.isDeleted);
                                    if (quiltLocation == null)
                                    {
                                        _baseViewModel.ChangeState("You can only select Received Status quilts which are at same location.", HttpStatusCode.BadRequest);
                                        return null;
                                    }
                                }
                                if (userTypeId == 4)
                                {
                                    if (firstQuiltLocation != null && firstQuiltLocation.QuiltStatusId != (int)InventoryStatusEnum.Received || firstQuiltLocation.CurrentLocation == null)
                                    {
                                        _baseViewModel.ChangeState("You can select quilts of Received Status Only", HttpStatusCode.BadRequest);
                                        return null;
                                    }
                                    //var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                                    location = userMapping?.Location;
                                    company = userMapping?.Customer;
                                    var quiltLocation = currentQuiltMappings.FirstOrDefault(q => q.Quilt.Id == quilt.Id && q.CurrentLocation == location && q.QuiltStatusId == 1 && q.Active && !q.isDeleted);
                                    if (quiltLocation == null)
                                    {
                                        _baseViewModel.ChangeState("You can only select Received Status quilts which are present at your location.", HttpStatusCode.BadRequest);
                                        return null;
                                    }
                                }
                                if (userTypeId == 5)
                                {
                                    if (firstQuiltLocation == null)
                                    {
                                        _baseViewModel.ChangeState($"Inventory {firstQuilt} is not valid.", HttpStatusCode.BadRequest);
                                        return null;
                                    }
                                    if (firstQuiltLocation.QuiltStatusId != (int)InventoryStatusEnum.Received || firstQuiltLocation.CurrentLocation == null)
                                    {
                                        _baseViewModel.ChangeState("You can select quilts of Received Status Only", HttpStatusCode.BadRequest);
                                        return null;
                                    }
                                    location = firstQuiltLocation.Order.ShipTo;
                                    company = firstQuiltLocation.Order.Customer;
                                    var quiltLocation = currentQuiltMappings.FirstOrDefault(q => q.Quilt.Id == quilt.Id && q.CurrentLocation.Id == firstQuiltLocation.CurrentLocation.Id && q.QuiltStatusId == 1 && q.Active && !q.isDeleted);
                                    if (quiltLocation == null)
                                    {
                                        _baseViewModel.ChangeState("You can only select Received Status quilts which are at same location.", HttpStatusCode.BadRequest);
                                        return null;
                                    }
                                }
                                if (userTypeId == 7)
                                {
                                    //var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                                    location = userMapping?.Location;
                                    company = userMapping?.Customer;
                                }
                                quilts.Add(quilt);
                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, CustomerId = (company != null) ? company.Id : null, LocationId = (location != null) ? location.Id : null, Pallet = newPallet, QuiltStatusId = quilt.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.AddedToPallet, Reference = $"{newPallet.Id}" });
                            }
                            else
                            {
                                _baseViewModel.ChangeState($"SerialNumber {serialNumber} is either the part of any other pallet or not a valid one.", HttpStatusCode.BadRequest);
                                return null;
                            }
                        }
                        newPallet.Quilts = quilts;
                    }

                    newPallet.TotalQuilts = quilts.Count;
                    if (newPallet.TotalQuilts == 0)
                    {
                        _baseViewModel.ChangeState("Selected Quilts are either the part of any other pallet or the serial number provided is not a valid one", HttpStatusCode.BadRequest);
                        return null;
                    }
                    if (userTypeId == 3)
                    {
                        newPallet.CreatedByCompany = true;
                    }
                    await _dbContext.Pallets.AddAsync(newPallet);
                    var added = await _dbContext.SaveChangesAsync();
                    if (added > 0)
                    {
                        newPallet.SerialNumber = GetNextPalletSerialNumber(newPallet.Id);
                        var updatedSerialNumber = await _dbContext.SaveChangesAsync();
                        if (updatedSerialNumber > 0)
                        {
                            _baseViewModel.ChangeState("Pallet added successfully.", HttpStatusCode.Created);
                        }
                        else
                        {
                            //_dbContext.Pallets.Remove(newPallet);
                            RemovePallet(newPallet);
                            _dbContext.SaveChanges();
                            _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.InternalServerError);
                            return null;
                        }
                        if (userTypeId == 3 || userTypeId == 5 || userTypeId == 7 || userTypeId == 1 || userTypeId == 11)
                        {
                            var palletMapping = new PalletMappings
                            {
                                Pallet = newPallet,
                                PalletStatusId = userTypeId == 7 || userTypeId == 1 ? palletStatusId : 1
                            };
                            if (company?.Id > 0)
                            {
                                palletMapping.CompanyId = company.Id;
                            }
                            if (location?.Id > 0)
                            {
                                palletMapping.LocationId = location.Id;
                            }
                            if (custGroupId > 0)
                            {
                                palletMapping.CustomerGroupId = custGroupId;
                            }
                            if (userTypeId == 1)
                            {
                                palletMapping.LocationId = quilts.Any() ? quilts[0].LocationId : null;
                            }

                            _dbContext.PalletMappings.Add(palletMapping);
                            var addedMapping = _dbContext.SaveChanges();
                            if (addedMapping <= 0)
                            {
                                //_dbContext.Pallets.Remove(newPallet);
                                RemovePallet(newPallet);
                                _dbContext.SaveChanges();
                                _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.InternalServerError);
                                return null;
                            }
                        }
                    }
                    else
                    {
                        _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.InternalServerError);
                        return null;
                    }
                    return newPallet;
                }
                var existingPallet = await GetPalletByIdAsync(model.Id);
                if (existingPallet == null)
                {
                    _baseViewModel.ChangeState("Its not a valid pallet.", HttpStatusCode.BadRequest);
                    return null;
                }
                if (existingPallet != null)
                {
                    existingPallet.Description = model.Description;
                    var quiltsInPallet = existingPallet.Quilts?.ToList();
                    string SerialNumber = model.QuiltSerialNumbers != null && model.QuiltSerialNumbers.Count > 0 ? model.QuiltSerialNumbers.First() :
                        "";
                    var firstQuilt = validQuilts.FirstOrDefault(q => q.SerialNumber == SerialNumber && !q.isDeleted && q.Active);
                    var firstQuiltLocation = currentQuiltMappings.FirstOrDefault(q => q.Quilt.Id == firstQuilt.Id);
                    if (userTypeId == 11)
                    {
                        company = firstQuiltLocation?.Order?.Customer;
                        location = firstQuiltLocation?.CurrentLocation;
                    }
                    //var quiltsInPallet = existingPallet.Quilts.Where(q => q.Pallet.SerialNumber.ToLower().Contains(existingPallet.SerialNumber ?? "")).ToList();
                    if (quiltsInPallet?.Count == 0 && !existingPallet.IsMockPallet.GetValueOrDefault())
                    {
                        _baseViewModel.ChangeState("Its not a valid pallet.", HttpStatusCode.BadRequest);
                        return null;
                    }
                    int? permissibleMasterQuiltTypeId = quiltsInPallet.FirstOrDefault()?.QuiltType?.MasterQuiltTypeId;

                    string partnumber = quiltsInPallet.FirstOrDefault()?.QuiltSeries.InventoryMappings.PartNumber;
                    var existingQuilts = existingPallet.Quilts;
                    existingPallet.Quilts?.Clear();
                    var quilts = new List<Quilt>();
                    if (model.QuiltSerialNumbers != null)
                    {
                        foreach (var serialNumber in model.QuiltSerialNumbers)
                        {
                            if (validQuilts.Any(q => q.SerialNumber == serialNumber && (q.Pallet == null || q.Pallet == existingPallet) && !q.isDeleted))
                            {
                                var quilt = validQuilts.FirstOrDefault(q => q.SerialNumber == serialNumber && (q.Pallet == null || q.Pallet == existingPallet) && !q.isDeleted);
                                if (quilt == null)
                                {
                                    _baseViewModel.ChangeState("Invalid Serial Number Passed in the list", HttpStatusCode.BadRequest);
                                    return null;
                                }
                                if (quilt.LocationId != firstQuilt.LocationId)
                                {
                                    _baseViewModel.ChangeState("All quilts should have same current location.", HttpStatusCode.BadRequest);
                                    return null;
                                }
                                if (quilts.Contains(quilt)) { continue; }
                                if (quilt.QuiltStatus.Id != existingPallet.PalletStatusId)
                                {
                                    _baseViewModel.ChangeState("You can select only same type of Quilt Status", HttpStatusCode.BadRequest);
                                    return null;
                                }
                                if (quilt.QuiltSeries.InventoryMappings.PartNumber != partnumber)
                                {
                                    _baseViewModel.ChangeState("You can select only Quilts with same Partnumber", HttpStatusCode.BadRequest);
                                    return null;
                                }
                                if (userTypeId == 3)
                                {
                                    //var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                                    location = userMapping?.Location;
                                    company = userMapping?.Customer;
                                    var quiltLocation = currentQuiltMappings.FirstOrDefault(q => q.Quilt.Id == quilt.Id && q.CurrentLocation == location && q.QuiltStatusId == 1 && q.Active && !q.isDeleted);
                                    if (quiltLocation == null)
                                    {
                                        _baseViewModel.ChangeState("You can only select Received Status quilts which are present in the location.", HttpStatusCode.BadRequest);
                                        return null;
                                    }
                                }
                                if (userTypeId == 5)
                                {
                                    var quiltLocation = currentQuiltMappings.FirstOrDefault(q => q.Quilt.Id == quilt.Id && q.CurrentLocation.Id == firstQuiltLocation.CurrentLocation.Id && q.QuiltStatusId == 1 && q.Active && !q.isDeleted);
                                    if (quiltLocation == null)
                                    {
                                        _baseViewModel.ChangeState("You can only select Received Status quilts which are at same location.", HttpStatusCode.BadRequest);
                                        return null;
                                    }
                                }
                                if (userTypeId == 7)
                                {
                                    //var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                                    location = userMapping?.Location;
                                    company = userMapping?.Customer;
                                }
                                if (existingQuilts == null || !existingQuilts.Contains(quilt))
                                {
                                    _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, CustomerId = (company != null) ? company.Id : null, LocationId = (location != null) ? location.Id : null, PalletId = existingPallet.Id, QuiltStatusId = quilt.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.AddedToPallet, Reference = $"{existingPallet.Id}" });
                                }
                                quilts.Add(quilt);
                            }
                        }
                    }
                    // int palletQuantity = 0;
                    if(existingQuilts != null && existingQuilts.Except(quilts) != null)
                    {
                        foreach(var quilt in existingQuilts.Except(quilts)) 
                        {
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, CustomerId = (company != null) ? company.Id : null, LocationId = (location != null) ? location.Id : null, PalletId = existingPallet.Id, QuiltStatusId = quilt.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.RemovedFromPallet, Reference = $"{existingPallet.Id}" });
                        }
                    }
                    existingPallet.Quilts = quilts;
                    if (existingPallet.IsMockPallet.GetValueOrDefault())
                    {
                        existingPallet.TotalQuilts = model.TotalQuilts;
                    }
                    else
                        existingPallet.TotalQuilts = quilts.Count;

                    if (existingPallet.TotalQuilts == 0)
                    {
                        RemovePallet(existingPallet);
                        //_dbContext.Pallets.Remove(existingPallet);
                    }
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                        _baseViewModel.ChangeState("Pallet details updated successfully.", HttpStatusCode.OK, id: existingPallet.Id);
                    else
                        _baseViewModel.ChangeState("No changes made to pallet details.", HttpStatusCode.NotModified, id: existingPallet.Id);
                }

                return existingPallet;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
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
        public string GetNextPalletSerialNumber(int palletId)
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
        public async Task<Pallet> CreatePalletForCompanyAsync(AddPalletForCompanyViewModel model)
        {
            try
            {
                if (model.Id <= 0)
                {
                    var newPallet = _mapper.Map<Pallet>(model);
                    newPallet.SerialNumber = "TempNumber";
                    newPallet.PalletStatus = await _dbContext.PalletStatuses.FirstOrDefaultAsync(p => p.Id == 1);
                    var quilts = new List<Quilt>();
                    if (model.QuiltSerialNumbers != null)
                    {
                        var firstQuilt = model.QuiltSerialNumbers.First();
                        var quiltForMasterType = await _dbContext.Quilts.FirstOrDefaultAsync(q => q.SerialNumber == firstQuilt && !q.isDeleted);
                        var masterTypeId = quiltForMasterType?.QuiltType?.MasterQuiltType?.Id;
                        foreach (var serialNumber in model.QuiltSerialNumbers)
                        {
                            if (await _dbContext.Quilts.AnyAsync(q => q.SerialNumber == serialNumber && q.Pallet == null && !q.isDeleted))
                            {
                                var quilt = await _dbContext.Quilts.FirstOrDefaultAsync(q => q.SerialNumber == serialNumber && !q.isDeleted);
                                if (quilt == null)
                                {
                                    _baseViewModel.ChangeState("Invalid Serial Number Passed in the list", HttpStatusCode.InternalServerError);
                                    return null;
                                }
                                if (quilts.Contains(quilt)) { continue; }
                                if (quilt.QuiltStatus.Id != 1)
                                {
                                    _baseViewModel.ChangeState("You can select only Received Quilts", HttpStatusCode.InternalServerError);
                                    return null;
                                }
                                if (quilt.QuiltType.MasterQuiltType.Id != masterTypeId)
                                {
                                    _baseViewModel.ChangeState("You can select only same type of Quilts", HttpStatusCode.InternalServerError);
                                    return null;
                                }
                                quilts.Add(quilt);
                            }
                        }
                        newPallet.Quilts = quilts;
                    }
                    newPallet.CreatedByCompany = true;
                    newPallet.TotalQuilts = quilts.Count();
                    if (newPallet.TotalQuilts == 0)
                    {
                        _baseViewModel.ChangeState("Selected Quilts are either the part of any other pallet or the serial number provided is not a valid one", HttpStatusCode.InternalServerError);
                        return null;
                    }
                    await _dbContext.Pallets.AddAsync(newPallet);
                    var added = await _dbContext.SaveChangesAsync();
                    if (added > 0)
                    {
                        char separator = 'A';
                        int addedPalletId = newPallet.Id;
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
                        newPallet.SerialNumber = "PID" + separator + generatedSerialNumber;
                        var updatedSerialNumber = await _dbContext.SaveChangesAsync();
                        if (updatedSerialNumber > 0)
                        {
                            _baseViewModel.ChangeState("Pallet added successfully.", HttpStatusCode.Created);
                        }
                        else
                        {
                            _dbContext.Pallets.Remove(newPallet);
                            _dbContext.SaveChanges();
                            _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.InternalServerError);
                            return null;
                        }
                        var palletMapping = new PalletMappings();
                        palletMapping.Pallet = newPallet;
                        palletMapping.PalletStatusId = 1;
                        if (model.CompanyId > 0)
                        {
                            palletMapping.CompanyId = model.CompanyId;
                            palletMapping.CustomerGroupId = _dbContext.Customers.FirstOrDefault(c => c.Id == model.CompanyId)?.CustGroupId;
                        }
                        if (model.LocationId > 0)
                        {
                            palletMapping.LocationId = model.LocationId;
                        }
                        _dbContext.PalletMappings.Add(palletMapping);
                        var addedMapping = _dbContext.SaveChanges();
                        if (addedMapping <= 0)
                        {
                            _dbContext.Pallets.Remove(newPallet);
                            _dbContext.SaveChanges();
                            _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.InternalServerError);
                            return null;
                        }
                    }
                    else
                    {
                        _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.InternalServerError);
                        return null;
                    }
                    return newPallet;
                }
                var existingPallet = await GetPalletByIdAsync(model.Id);
                if (existingPallet == null)
                {
                    _baseViewModel.ChangeState("Its not a valid pallet.", HttpStatusCode.InternalServerError);
                    return null;
                }
                if (existingPallet != null)
                {
                    existingPallet.Description = model.Description;
                    var quiltsInPallet = existingPallet.Quilts?.ToList();
                    //var quiltsInPallet = existingPallet.Quilts.Where(q => q.SerialNumber == existingPallet.SerialNumber).ToList();
                    if (quiltsInPallet?.Count == 0 && !existingPallet.IsMockPallet.GetValueOrDefault())
                    {
                        _baseViewModel.ChangeState("Its not a valid pallet.", HttpStatusCode.InternalServerError);
                        return null;
                    }
                    int? permissibleMasterQuiltTypeId = quiltsInPallet.FirstOrDefault()?.QuiltType?.MasterQuiltTypeId;
                    if (existingPallet.Quilts != null)
                        existingPallet.Quilts.Clear();
                    var quilts = new List<Quilt>();
                    if (model.QuiltSerialNumbers != null)
                    {
                        foreach (var serialNumber in model.QuiltSerialNumbers)
                        {
                            if (await _dbContext.Quilts.AnyAsync(q => q.SerialNumber == serialNumber && (q.Pallet == null || q.Pallet == existingPallet) && !q.isDeleted))
                            {
                                var quilt = await _dbContext.Quilts.FirstOrDefaultAsync(q => q.SerialNumber == serialNumber && !q.isDeleted);
                                if (quilt == null)
                                {
                                    _baseViewModel.ChangeState("Invalid Serial Number Passed in the list", HttpStatusCode.InternalServerError);
                                    return null;
                                }
                                if (quilts.Contains(quilt)) { continue; }
                                if (quilt.QuiltStatus.Id != 1)
                                {
                                    _baseViewModel.ChangeState("You can select only Received quilts.", HttpStatusCode.InternalServerError);
                                    return null;
                                }
                                if (quilt.QuiltType.MasterQuiltType.Id != permissibleMasterQuiltTypeId)
                                {
                                    _baseViewModel.ChangeState("You can select only same type of Quilts", HttpStatusCode.InternalServerError);
                                    return null;
                                }
                                quilts.Add(quilt);
                            }
                        }
                    }

                    existingPallet.Quilts = quilts;
                    if (existingPallet.IsMockPallet == true)
                    {
                        existingPallet.TotalQuilts = model.TotalQuilts;
                    }
                    else
                        existingPallet.TotalQuilts = quilts.Count();

                    if (existingPallet.TotalQuilts == 0)
                        _dbContext.Pallets.Remove(existingPallet);
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                        _baseViewModel.ChangeState("Pallet details updated successfully.", HttpStatusCode.OK, id: existingPallet.Id);
                    else
                        _baseViewModel.ChangeState("No changes made to pallet details.", HttpStatusCode.NotModified, id: existingPallet.Id);
                }

                return existingPallet;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Pallet> MergePalletAsync(MergePalletViewModel model, int userTypeId, int userId = 0)
        {
            try
            {
                Location location = null;
                Customer company = null;
                var existingPallet = await GetPalletByIdAsync(model.Id);
                if (existingPallet == null)
                {
                    _baseViewModel.ChangeState("Its not a valid pallet.", HttpStatusCode.InternalServerError);
                    return null;
                }
                var quiltsInPallet = existingPallet.Quilts?.ToList();
                if (quiltsInPallet?.Count == 0)
                {
                    _baseViewModel.ChangeState("Its not a valid pallet.", HttpStatusCode.InternalServerError);
                    return null;
                }
                int? permissibleMasterQuiltTypeId = quiltsInPallet[0].QuiltType.MasterQuiltTypeId;
                var permissiblePartNumber = quiltsInPallet[0].QuiltSeries.InventoryMappings.PartNumber;
                if (existingPallet != null)
                {
                    if (model.QuiltSerialNumbers != null)
                    {
                        foreach (var inventory in model.QuiltSerialNumbers)
                        {

                            var quilt = await _dbContext.Quilts.FirstOrDefaultAsync(q => q.SerialNumber == inventory && !q.isDeleted);
                            if (quilt == null)
                            {
                                _baseViewModel.ChangeState("Invalid Serial Number Passed in the list", HttpStatusCode.InternalServerError);
                                return null;
                            }
                            if (existingPallet.Quilts.Contains(quilt)) { continue; }
                            if (quilt.QuiltStatus.Id != existingPallet.PalletStatusId)
                            {
                                _baseViewModel.ChangeState("You can select only same type of Quilt Status", HttpStatusCode.InternalServerError);
                                return null;
                            }
                            if (quilt.QuiltType.MasterQuiltType.Id != permissibleMasterQuiltTypeId)
                            {
                                _baseViewModel.ChangeState("You can select only same type of Quilts", HttpStatusCode.InternalServerError);
                                return null;
                            }
                            if (quilt.QuiltSeries.InventoryMappings.PartNumber != permissiblePartNumber)
                            {
                                _baseViewModel.ChangeState("You can select only Quilts with same Partnumber", HttpStatusCode.InternalServerError);
                                return null;
                            }
                            if (userTypeId == 3)
                            {
                                var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                                location = userMapping?.Location;
                                company = userMapping?.Customer;
                                var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.Quilt.Id == quilt.Id && q.CurrentLocation == location && q.QuiltStatusId == 1);
                                if (quiltLocation == null)
                                {
                                    _baseViewModel.ChangeState("You can select quilts which are present in the location.", HttpStatusCode.InternalServerError);
                                    return null;
                                }
                            }
                            var pallet = quilt.Pallet;
                            if (pallet != null)
                            {
                                pallet.Quilts.Remove(quilt);
                                pallet.TotalQuilts--;
                                if (pallet.TotalQuilts == 0)
                                {
                                    //_dbContext.Pallets.Remove(pallet);
                                    pallet.isDeleted = true;
                                    pallet.Active = false;
                                }
                            }
                            var existingQuilts = existingPallet.Quilts;
                            if (existingQuilts == null || !existingQuilts.Contains(quilt))
                            {
                                _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, CustomerId = (company != null) ? company.Id : null, LocationId = (location != null) ? location.Id : null, PalletId = existingPallet.Id, QuiltStatusId = quilt.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.AddedToPallet, Reference = $"{existingPallet.Id}" });
                            }
                            existingPallet.Quilts?.Add(quilt);
                        }

                    }

                    existingPallet.TotalQuilts = existingPallet.Quilts.Count();
                    if (existingPallet.TotalQuilts == 0)
                        RemovePallet(existingPallet);
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                        _baseViewModel.ChangeState("Pallet Merged successfully.", HttpStatusCode.OK, id: existingPallet.Id);
                    else
                        _baseViewModel.ChangeState("We can't merge the same pallets or existing quilts here.", HttpStatusCode.NotModified, id: existingPallet.Id);
                }

                return existingPallet;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Pallet> CreateMockPalletAsync(int quiltsQuantity, int companyId, int locationId)
        {
            try
            {
                if (locationId > 0)
                {
                    List<int> locationIds = new List<int> { locationId };
                    if (!_parameterValidator.ValidateParameters(locatIds: locationIds))
                    {
                        return null;
                    }
                }
                var newPallet = new Pallet();
                newPallet.SerialNumber = "TempNumber";
                newPallet.TotalQuilts = quiltsQuantity;
                newPallet.IsMockPallet = true;
                newPallet.PalletStatusId = 1;
                newPallet.PalletStatus = _dbContext.PalletStatuses.FirstOrDefault(p => p.Id == 1);
                await _dbContext.Pallets.AddAsync(newPallet);
                var added = await _dbContext.SaveChangesAsync();
                if (added > 0)
                {
                    char separator = 'A';
                    int addedPalletId = newPallet.Id;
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
                    newPallet.SerialNumber = "PID" + separator + generatedSerialNumber;
                    var updatedSerialNumber = await _dbContext.SaveChangesAsync();
                    if (updatedSerialNumber > 0)
                    {
                        _baseViewModel.ChangeState("Pallet added successfully.", HttpStatusCode.Created);
                    }
                    else
                    {
                        RemovePallet(newPallet);
                        _dbContext.SaveChanges();
                        _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.InternalServerError);
                        return null;
                    }

                    var palletMapping = new PalletMappings();
                    palletMapping.Pallet = newPallet;
                    palletMapping.PalletStatusId = 1;
                    if (companyId > 0)
                    {
                        palletMapping.CompanyId = companyId;
                        palletMapping.CustomerGroupId = _dbContext.Customers.FirstOrDefault(c => c.Id == companyId)?.CustGroupId;
                    }
                    if (locationId > 0)
                    {
                        palletMapping.LocationId = locationId;
                    }
                    _dbContext.PalletMappings.Add(palletMapping);
                    var addedMapping = _dbContext.SaveChanges();
                    if (addedMapping <= 0)
                    {
                        RemovePallet(newPallet);
                        _dbContext.SaveChanges();
                        _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.InternalServerError);
                        return null;
                    }
                }
                else
                {
                    _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.InternalServerError);
                }
                return newPallet;

            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<byte[]> CreateAutomatedPalletAsync(string partNumber, List<string> QuiltSerialNumbers)
        {
            try
            {
                if (string.IsNullOrEmpty(partNumber))
                {
                    _baseViewModel.ChangeState($"Invalid Part Number.", HttpStatusCode.Accepted);
                }
                if (QuiltSerialNumbers == null || QuiltSerialNumbers.Count == 0)
                {
                    _baseViewModel.ChangeState($"Provide atleast one quilt to add in Pallet.", HttpStatusCode.Accepted);
                }
                var inventoryMapping = _dbContext.InventoryMappings.FirstOrDefault(m => m.PartNumber == partNumber);
                if (inventoryMapping == null)
                {
                    _baseViewModel.ChangeState($"Invalid Part Number.", HttpStatusCode.Accepted);
                    return null;
                }
                if (!inventoryMapping.MaxQuilts.HasValue)
                {
                    _baseViewModel.ChangeState($"Part Number doesn't have Max quilt quantity.", HttpStatusCode.Accepted);
                    return null;
                }
                var pallet = new Pallet();
                List<Quilt> quilts = new();
                foreach (var quiltSerialNumber in QuiltSerialNumbers)
                {
                    var quilt = _dbContext.Quilts.FirstOrDefault(m => m.SerialNumber == quiltSerialNumber);
                    if (quilt == null)
                    {
                        _baseViewModel.ChangeState($"Invalid Quilt serial number.", HttpStatusCode.Accepted);
                        return null;
                    }
                    if (pallet.Quilts?.Count >= inventoryMapping.MaxQuilts.Value)
                    {
                        _baseViewModel.ChangeState($"Pallet can have maximum {inventoryMapping.MaxQuilts.Value} Quilts.", HttpStatusCode.Accepted);
                        return null;
                    }
                    if (quilt.QuiltSeries.InventoryMappings.PartNumber != partNumber)
                    {
                        _baseViewModel.ChangeState($"Quilt {quilt.SerialNumber} doesn't belong to part number.", HttpStatusCode.Accepted);
                        return null;
                    }

                    if (quilt.PalletId != null)
                    {
                        _baseViewModel.ChangeState($"Quilt {quilt.SerialNumber} belongs to another pallet.", HttpStatusCode.Accepted);
                        return null;
                    }
                    if (quilt.QuiltStatusId != (int)InventoryStatusEnum.OnHand ||
                        (quilt.AssignedToCustomer.HasValue && quilt.AssignedToCustomer.Value))
                    {
                        _baseViewModel.ChangeState($"Quilt {quilt.SerialNumber} already assigned to customer.", HttpStatusCode.Accepted);
                        return null;

                    }
                    quilts.Add(quilt);
                }
                pallet.Quilts = quilts;
                pallet.PalletStatusId = (int)InventoryStatusEnum.OnHand;
                pallet.TotalQuilts = pallet.Quilts.Count;
                pallet.SerialNumber = "TempNumber";
                await _dbContext.Pallets.AddAsync(pallet);
                var added = await _dbContext.SaveChangesAsync();
                if (added > 0)
                {
                    pallet.SerialNumber = GetNextPalletSerialNumber(pallet.Id);
                    var updatedSerialNumber = await _dbContext.SaveChangesAsync();
                    if (updatedSerialNumber > 0)
                    {
                        var palletBytes = await _qrCodeService.GenratePalletQRCodesPdfFile(new string[] { pallet.SerialNumber });
                        if (palletBytes == null)
                        {
                            _baseViewModel.ChangeState("Pallet added successfully but Something went wrong while printing QRCode.", HttpStatusCode.Accepted);
                            return null;
                        }
                        else
                        {
                            _baseViewModel.ChangeState("Pallet added successfully.", HttpStatusCode.Created);
                            return palletBytes;
                        }
                    }
                    else
                    {
                        RemovePallet(pallet);
                        _dbContext.SaveChanges();
                        _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.Accepted);
                        return null;
                    }
                }
                else
                {
                    _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.Accepted);
                    return null;
                }
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState("Could not add pallet.", HttpStatusCode.Accepted);
                return null;
            }
        }
    }
}