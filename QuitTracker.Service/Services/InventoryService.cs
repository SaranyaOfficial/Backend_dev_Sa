using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Common;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Data.Model.Order;
using QuiltTracker.Data.Model.Shipment;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Linq;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;
        private readonly IMapper _mapper;
        private readonly IQuiltService _quiltService;
        private readonly IParameterValidatorService _parameterValidator;

        public InventoryService(QTDBContext dbContext, BaseViewModel baseViewModel, IMapper mapper, IQuiltService quiltService, IParameterValidatorService parameterValidator)
        {
            _dbContext = dbContext;
            _baseViewModel = baseViewModel;
            _mapper = mapper;
            _quiltService = quiltService;
            _parameterValidator = parameterValidator;
        }
        public async Task<IEnumerable<QuiltDefinition>> GetQuiltDefinitionsAsync()
        {
            try
            {
                var quiltDefinitions = await _dbContext.QuiltDefinition.Where(q => !q.isDeleted).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltDefinitions;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<QuiltDefinition> GetQuiltDefinitionByIdAsync(int quiltDefinitionId)
        {
            try
            {
                var quiltDefinition = await _dbContext.QuiltDefinition.FirstOrDefaultAsync(t => t.Id == quiltDefinitionId && !t.isDeleted);
                if (quiltDefinition == null)
                {
                    _baseViewModel.ChangeState("Quilt definition not found.", HttpStatusCode.BadRequest, id: quiltDefinitionId);
                    return null;
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: quiltDefinitionId);
                return quiltDefinition;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<QuiltDefinition> AddQuiltDefinitionAsync(QuiltDefinition quiltDefinitionModel)
        {
            try
            {
                if (quiltDefinitionModel.Id <= 0)
                {
                    await _dbContext.QuiltDefinition.AddAsync(quiltDefinitionModel);
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                    {
                        _baseViewModel.ChangeState("Quilt definition Added Successfully.", HttpStatusCode.Created, id: quiltDefinitionModel.Id);
                        return quiltDefinitionModel;
                    }
                    _baseViewModel.ChangeState("Could not add quilt definition.", HttpStatusCode.InternalServerError);
                    return null;
                }

                var existingDefinition = await GetQuiltDefinitionByIdAsync(quiltDefinitionModel.Id);
                if (existingDefinition != null)
                {
                    existingDefinition.Description = quiltDefinitionModel.Description;
                    existingDefinition.Type = quiltDefinitionModel.Type;
                    existingDefinition.PartNumber = quiltDefinitionModel.PartNumber;
                    existingDefinition.MaxPallet = quiltDefinitionModel.MaxPallet;

                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                        _baseViewModel.ChangeState("Quilt definition updated successfully", HttpStatusCode.OK, id: quiltDefinitionModel.Id);

                    else
                        _baseViewModel.ChangeState("No changes made to quilt definition.", HttpStatusCode.NotModified, id: quiltDefinitionModel.Id);
                }
                return existingDefinition;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<QuiltDefinition> DeleteQuiltDefinitionAsync(int quiltDefinitionId)
        {
            try
            {
                var deletedDefinition = await GetQuiltDefinitionByIdAsync(quiltDefinitionId);
                if (deletedDefinition == null)
                {
                    _baseViewModel.ChangeState("Quilt definition not found.", HttpStatusCode.BadRequest, id: quiltDefinitionId);
                    return null;
                }
                deletedDefinition.isDeleted = true;
                var saved = await _dbContext.SaveChangesAsync();
                if (saved > 0)
                {
                    _baseViewModel.ChangeState("Quilt definition deleted successfully.", HttpStatusCode.OK, id: quiltDefinitionId);
                    return deletedDefinition;
                }

                else
                {
                    _baseViewModel.ChangeState("Could not delete quilt definition.", HttpStatusCode.NotModified, id: quiltDefinitionId);
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<IEnumerable<QuiltSize>> GetQuiltSizesAsync()
        {
            try
            {
                var quiltSizes = await _dbContext.QuiltSize.Where(q => !q.isDeleted).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltSizes;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<QuiltSize> GetQuiltSizeByIdAsync(int quiltSizeId)
        {
            try
            {
                var quiltSize = await _dbContext.QuiltSize.FirstOrDefaultAsync(t => t.Id == quiltSizeId && !t.isDeleted);
                if (quiltSize == null)
                {
                    _baseViewModel.ChangeState("Quilt size not found.", HttpStatusCode.BadRequest, id: quiltSizeId);
                    return null;
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: quiltSizeId);
                return quiltSize;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<QuiltSize> AddQuiltSizeAsync(QuiltSize quiltSizeModel)
        {
            try
            {
                if (quiltSizeModel.Id <= 0)
                {
                    await _dbContext.QuiltSize.AddAsync(quiltSizeModel);
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                    {
                        _baseViewModel.ChangeState("Quilt size added successfully.", HttpStatusCode.Created, id: quiltSizeModel.Id);
                        return quiltSizeModel;
                    }
                    _baseViewModel.ChangeState("Could not add quilt size.", HttpStatusCode.InternalServerError);
                    return null;
                }

                var existingSize = await GetQuiltSizeByIdAsync(quiltSizeModel.Id);
                if (existingSize != null)
                {
                    existingSize.Size = quiltSizeModel.Size;
                    existingSize.Type = quiltSizeModel.Type;

                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                        _baseViewModel.ChangeState("Quilt size updated successfully", HttpStatusCode.OK, id: quiltSizeModel.Id);

                    else
                        _baseViewModel.ChangeState("No changes made to quilt size.", HttpStatusCode.NotModified, id: quiltSizeModel.Id);

                    return quiltSizeModel;
                }
                _baseViewModel.ChangeState("Quilt size not found.", HttpStatusCode.BadRequest, id: quiltSizeModel.Id);
                return quiltSizeModel;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<QuiltSize> DeleteQuiltSizeAsync(int quiltSizeId)
        {
            try
            {
                var deletedSize = await GetQuiltSizeByIdAsync(quiltSizeId);
                if (deletedSize == null)
                {
                    _baseViewModel.ChangeState("Quilt size not found.", HttpStatusCode.BadRequest, id: quiltSizeId);
                    return null;
                }
                deletedSize.isDeleted = true;
                var saved = await _dbContext.SaveChangesAsync();
                if (saved > 0)
                {
                    _baseViewModel.ChangeState("Quilt size deleted successfully.", HttpStatusCode.OK, id: quiltSizeId);
                    return deletedSize;
                }

                else
                {
                    _baseViewModel.ChangeState("Could not delete quilt size.", HttpStatusCode.NotModified, id: quiltSizeId);
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<IEnumerable<QuiltConstruction>> GetQuiltConstructionsAsync()
        {
            try
            {
                var quiltConstructions = await _dbContext.QuiltConstruction.Where(q => !q.isDeleted).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltConstructions;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<QuiltConstruction> GetQuiltConstructionByIdAsync(int quiltConstructionId)
        {
            try
            {
                var quiltConstruction = await _dbContext.QuiltConstruction.FirstOrDefaultAsync(t => t.Id == quiltConstructionId && !t.isDeleted);
                if (quiltConstruction == null)
                {
                    _baseViewModel.ChangeState("Quilt construction not found.", HttpStatusCode.BadRequest, id: quiltConstructionId);
                    return null;
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: quiltConstructionId);
                return quiltConstruction;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<QuiltConstruction> AddQuiltConstructionAsync(QuiltConstruction quiltConstructionModel)
        {
            try
            {
                if (quiltConstructionModel.Id <= 0)
                {
                    await _dbContext.QuiltConstruction.AddAsync(quiltConstructionModel);
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                    {
                        _baseViewModel.ChangeState("Quilt construction Added Successfully.", HttpStatusCode.Created, id: quiltConstructionModel.Id);
                        return quiltConstructionModel;
                    }
                    _baseViewModel.ChangeState("Could not add quilt construction.", HttpStatusCode.InternalServerError);
                    return null;
                }

                var existingConstruction = await GetQuiltConstructionByIdAsync(quiltConstructionModel.Id);
                if (existingConstruction != null)
                {
                    existingConstruction.Construction = quiltConstructionModel.Construction;
                    existingConstruction.Type = quiltConstructionModel.Type;

                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                        _baseViewModel.ChangeState("Quilt construction updated successfully", HttpStatusCode.OK, id: quiltConstructionModel.Id);

                    else
                        _baseViewModel.ChangeState("No changes made to quilt construction.", HttpStatusCode.NotModified, id: quiltConstructionModel.Id);

                    return quiltConstructionModel;
                }
                _baseViewModel.ChangeState("Quilt construction not found.", HttpStatusCode.BadRequest, id: quiltConstructionModel.Id);
                return quiltConstructionModel;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<QuiltConstruction> DeleteQuiltConstructionAsync(int quiltConstructionId)
        {
            try
            {
                var deletedConstruction = await GetQuiltConstructionByIdAsync(quiltConstructionId);
                if (deletedConstruction == null)
                {
                    _baseViewModel.ChangeState("Quilt construction not found.", HttpStatusCode.BadRequest, id: quiltConstructionId);
                    return null;
                }
                deletedConstruction.isDeleted = true;
                var saved = await _dbContext.SaveChangesAsync();
                if (saved > 0)
                {
                    _baseViewModel.ChangeState("Quilt construction deleted successfully.", HttpStatusCode.OK, id: quiltConstructionId);
                    return deletedConstruction;
                }

                else
                {
                    _baseViewModel.ChangeState("Could not delete quilt construction.", HttpStatusCode.NotModified, id: quiltConstructionId);
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<AssignQuiltModel> AssignQuilt(int quiltId, Order order, List<int?> permissibleQuiltTypes, QuiltStatus quiltStatus, Location warehouseLocation, QTDBContext _context, int userType, List<Quilt> validQuilts, List<QuiltLocation> existingMappings)
        {
            AssignQuiltModel assignQuiltModel = new();
            if (order == null)
            {
                _baseViewModel.ChangeState("Invalid Order Selected", HttpStatusCode.BadRequest);
                return assignQuiltModel;
            }
            var quilt = validQuilts.FirstOrDefault(q => q.Id == quiltId && !q.isDeleted);
            if (quilt == null)
            {
                _baseViewModel.ChangeState($"Quilt {quilt.SerialNumber} is Invalid", HttpStatusCode.BadRequest, id: quiltId);
                return assignQuiltModel;
            }
            if (quilt.QuiltStatusId != (int)InventoryStatusEnum.OnHand)
            {
                _baseViewModel.ChangeState($"Quilt {quilt.SerialNumber} status is not OnHand", HttpStatusCode.BadRequest, id: quiltId);
                return assignQuiltModel;
            }
            if (quilt.IsPrivate && quilt.CustomerId != order.CustomerId)
            {
                _baseViewModel.ChangeState($"Quilt {quilt.SerialNumber} is Private to customer '{quilt.Customer.Name}', can't be assigned to other customers.", HttpStatusCode.BadRequest, id: quiltId);
                return assignQuiltModel;
            }
            //var orderInfo = order.OrderInfo.FirstOrDefault(m => m.PartNumber.PartNumber == quilt.QuiltSeries.InventoryMappings.PartNumber);
            //if (orderInfo==null)
            //{
            //    _baseViewModel.ChangeState($"Invalid part number for Quilt {quilt.SerialNumber}", HttpStatusCode.BadRequest, id: quiltId);
            //    return assignQuiltModel;
            //}
            var existingQuiltMapping = existingMappings.FirstOrDefault(q => q.Order.Id == order.Id && q.Quilt.Id == quiltId && q.Active && !q.isDeleted);
            if (existingQuiltMapping == null)
            {
                int flag = 0;
                var orderInfos = order.OrderInfo.Where(o => o.OrderId == order.Id && o.QuiltTypeId == quilt.QuiltType.Id);
                if (orderInfos == null || orderInfos.Count() == 0)
                {
                    _baseViewModel.ChangeState($"Invalid part number for Quilt {quilt.SerialNumber}.", HttpStatusCode.BadRequest);
                    return assignQuiltModel;
                }
                foreach (var info in orderInfos)
                {
                    if (info.QuiltsRemaining > 0)
                    {
                        info.QuiltsRemaining--;
                        flag = 1;
                        assignQuiltModel.OrderInfoId = info.Id;
                        break;
                    }
                }
                if (flag == 1)
                {
                    QuiltMappings quiltMappings = new();
                    if (order.OrderType.Type == OrderTypeEnum.Transfer.ToString())
                    {
                        quiltMappings.Order = order;
                        quiltMappings.Quilt = quilt;
                        quiltMappings.QuiltStatusId = 3;
                        quiltMappings.IsTransfer = true;
                        await _context.QuiltMappings.AddAsync(quiltMappings);
                        await _context.QuiltLocations.AddAsync(new QuiltLocation() { Order = order, Quilt = quilt, QuiltStatusId = 3, CurrentLocation = quilt.Location, IsTransfer = true });
                    }
                    else
                    {
                        quiltMappings.Order = order;
                        quiltMappings.Quilt = quilt;
                        quiltMappings.QuiltStatusId = 3;
                        await _context.QuiltMappings.AddAsync(quiltMappings);
                        await _context.QuiltLocations.AddAsync(new QuiltLocation() { Order = order, Quilt = quilt, QuiltStatusId = 3, CurrentLocation = quilt.Location });
                    }

                    assignQuiltModel.QuiltMappings = quiltMappings;
                    quilt.AssignedToCustomer = true;
                    quilt.Pallet = null;
                    quilt.PalletId = null;
                    _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.RemovedFromPallet, Reference = $"{quilt.Id}" });
                    quilt.QuiltStatusId = 3;
                    quilt.QuiltStatus = quiltStatus;
                    _context.QuiltHistory.Add(new QuiltHistory() { QuiltId = quiltId, QuiltStatusId = 3, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{(int)InventoryStatusEnum.ReadyToShip}" });
                    quilt.AssignedDate = DateTime.UtcNow;
                    _context.QuiltHistory.Add(new QuiltHistory() { OrderId = order.Id, QuiltId = quiltId, QuiltActionId = (int)QuiltActionEnum.AssignedToCustomer, Reference = $"{(order.Customer.IsEpicoreIntegrated ? order.Customer.CustomerId : order.Customer.CustomerNumber)}" });
                    if (order.Customer.SpecialCustomer)
                    {
                        _context.QuiltHistory.Add(new QuiltHistory() { OrderId = order.Id, QuiltId = quiltId, QuiltActionId = (int)QuiltActionEnum.MarkedPrivateToCustomer, Reference = $"{(order.Customer.IsEpicoreIntegrated ? order.Customer.CustomerId : order.Customer.CustomerNumber)}" });
                        quilt.IsPrivate = true;
                        quilt.CustomerId = order.CustomerId;
                    }
                    else
                    {
                        quilt.IsPrivate = false;
                        _context.QuiltHistory.Add(new QuiltHistory() { OrderId = order.Id, QuiltId = quiltId, QuiltActionId = (int)QuiltActionEnum.RemovedFromPrivateQuilt, Reference = $"{quilt.Id}" });
                    }
                }
                else
                {
                    _baseViewModel.ChangeState($"Order doesn't have enough unassigned quilts remaining for Partnumber {quilt.QuiltSeries.InventoryMappings.PartNumber} .", HttpStatusCode.BadRequest);
                    return assignQuiltModel;
                }
            }
            assignQuiltModel.Result = true;
            return assignQuiltModel;
        }

        public async Task<AssignQuiltModel> AssignPallet(int palletId, Order order, List<int?> permissibleQuiltTypes, PalletStatus palletStatus, Location warehouseLocation, QTDBContext _context, int userType, List<Pallet> pallets, PalletMappings existingPalletMapping, List<OrderInfo> orderInfo)
        {
            AssignQuiltModel assignQuiltModel = new();
            var pallet = pallets.FirstOrDefault(p => p.Id == palletId && !p.isDeleted);
            if (pallet == null)
            {
                _baseViewModel.ChangeState("Selected Pallet is Invalid", HttpStatusCode.BadRequest, id: palletId);
                return assignQuiltModel;
            }
            if (pallet.PalletStatusId != (int)InventoryStatusEnum.OnHand)
            {
                _baseViewModel.ChangeState($"Pallet {pallet.SerialNumber} status is not OnHand", HttpStatusCode.BadRequest, id: palletId);
                return assignQuiltModel;
            }
            var quiltsInPallets = pallet.Quilts;
            var palletCurrentLocation = quiltsInPallets?.First().Location;
            var invalidQuilt = quiltsInPallets?.Where(q => !permissibleQuiltTypes.Contains(q.QuiltTypeId));
            if (invalidQuilt.Any())
            {
                _baseViewModel.ChangeState($"Pallet {pallet.SerialNumber} Quilt type invalid for Order.", HttpStatusCode.BadRequest, id: palletId);
                return assignQuiltModel;
            }
            //var existingPalletMapping = palletMappings.FirstOrDefault(p => p.Pallet.Id == palletId && p.Active && !p.isDeleted);
            if (existingPalletMapping != null && existingPalletMapping.Order == null)
            {

                existingPalletMapping.Order = order;
                existingPalletMapping.PalletStatusId = 3;
                existingPalletMapping.CompanyId = order.CustomerId;
                existingPalletMapping.CustomerGroupId = order.Customer.CustGroupId;
                existingPalletMapping.LocationId = palletCurrentLocation?.Id;

                foreach (var quilt in pallet.Quilts)
                {
                    if (userType == 2 && quilt.IsPrivate && quilt.CustomerId != order.CustomerId)
                    {
                        _baseViewModel.ChangeState($"Quilt {quilt.SerialNumber} is Private to customer '{quilt.Customer.Name}', can't be assigned to other customers.", HttpStatusCode.BadRequest);
                        return assignQuiltModel;
                    }
                    int flag = 0;
                    var orderInfos = orderInfo.Where(m => m.PartNumber.PartNumber == quilt.QuiltSeries.InventoryMappings.PartNumber);
                    if (orderInfos == null || orderInfos.Count() == 0)
                    {
                        _baseViewModel.ChangeState($"Invalid part number for Quilt {quilt.SerialNumber}.", HttpStatusCode.BadRequest);
                        return assignQuiltModel;
                    }
                    foreach (var info in orderInfos)
                    {
                        if (info.QuiltsRemaining > 0)
                        {
                            info.QuiltsRemaining--;
                            flag = 1;
                            assignQuiltModel.OrderInfoId = info.Id;
                            break;
                        }
                    }
                    if (flag == 1)
                    {
                        QuiltMappings quiltMappings = new();
                        if (order.OrderType.Type == OrderTypeEnum.Transfer.ToString())
                        {
                            quiltMappings.Order = order;
                            quiltMappings.Quilt = quilt;
                            quiltMappings.QuiltStatusId = 3;
                            quiltMappings.IsTransfer = true;

                            await _dbContext.QuiltMappings.AddAsync(quiltMappings);
                            await _dbContext.QuiltLocations.AddAsync(new QuiltLocation() { Order = order, Quilt = quilt, QuiltStatusId = 3, CurrentLocation = quilt.Location, IsTransfer = true });
                        }
                        else
                        {
                            quiltMappings.Order = order;
                            quiltMappings.Quilt = quilt;
                            quiltMappings.QuiltStatusId = 3;
                            await _dbContext.QuiltMappings.AddAsync(quiltMappings);
                            // await _dbContext.QuiltMappings.AddAsync(new QuiltMappings() { Order = order, Quilt = quilt, QuiltStatusId = 3 });
                            await _dbContext.QuiltLocations.AddAsync(new QuiltLocation() { Order = order, Quilt = quilt, QuiltStatusId = 3, CurrentLocation = quilt.Location });
                        }

                        assignQuiltModel.QuiltMappings = quiltMappings;
                        quilt.AssignedToCustomer = true;
                        quilt.QuiltStatusId = 3;
                        //quilt.QuiltStatus = _dbContext.QuiltStatuses.FirstOrDefault(q => q.Id == 3);
                        _context.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltStatusId = 3, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{(int)InventoryStatusEnum.ReadyToShip}" });
                        quilt.AssignedDate = DateTime.UtcNow;
                        _context.QuiltHistory.Add(new QuiltHistory() { OrderId = order.Id, QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.AssignedToCustomer, Reference = $"{(order.Customer.IsEpicoreIntegrated ? order.Customer.CustomerId : order.Customer.CustomerNumber)}" });
                        if (order.Customer.SpecialCustomer)
                        {
                            _context.QuiltHistory.Add(new QuiltHistory() { OrderId = order.Id, QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.MarkedPrivateToCustomer, Reference = $"{(order.Customer.IsEpicoreIntegrated ? order.Customer.CustomerId : order.Customer.CustomerNumber)}" });
                            quilt.IsPrivate = true;
                            quilt.CustomerId = order.CustomerId;
                        }
                        else
                        {
                            quilt.IsPrivate = false;
                            _context.QuiltHistory.Add(new QuiltHistory() { OrderId = order.Id, QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.RemovedFromPrivateQuilt, Reference = $"{quilt.Id}" });
                            quilt.CustomerId = null;
                        }
                    }
                    else
                    {
                        _baseViewModel.ChangeState("Count of quilts which are there in pallet are more than the allowed quantity", HttpStatusCode.BadRequest);
                        return assignQuiltModel;
                    }
                }
                pallet.AssignedToCustomer = true;
                pallet.PalletStatusId = 3;
                pallet.PalletStatus = palletStatus;
            }

            assignQuiltModel.Result = true;
            return assignQuiltModel;
        }
        public async Task<bool> AssignInventory(AssignInventoryViewModel model, int userType)
        {
            try
            {
                var warehouseLocation = _dbContext.Locations.FirstOrDefault(l => l.Id == 1);
                var quiltStatus = _dbContext.QuiltStatuses.FirstOrDefault(q => q.Id == 3);
                var palletStatus = _dbContext.PalletStatuses.FirstOrDefault(p => p.Id == 3);
                var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.OrderNumber == model.OrderNumber && !o.isDeleted);
                if (order == null)
                {
                    _baseViewModel.ChangeState("Invalid Order Selected", HttpStatusCode.BadRequest);
                    return false;
                }
                var permissibleQuiltTypes = _dbContext.OrderInfo.Where(o => o.OrderId == order.Id).Select(o => o.QuiltTypeId).ToList();
                Dictionary<int, int> orderInfoDetails = new();
                int quiltAssigned = 0;
                int tempOrderInfoDetailId = 0;
                //var serials = model.QuiltSerialNumbers.Select(m => m.Trim()).ToArray();
                var quiltIds = model.QuiltIds.Distinct();
                var validQuilts = _dbContext.Quilts.Where(q => quiltIds.Contains(q.Id) && !q.isDeleted).ToList();
                var currentQuiltMappings = _dbContext.QuiltLocations.Where(p => quiltIds.Contains(p.QuiltId) && p.Active && !p.isDeleted).ToList();
                foreach (int quiltId in model.QuiltIds.Distinct())
                {
                    var retValue = await AssignQuilt(quiltId, order, permissibleQuiltTypes, quiltStatus, warehouseLocation, _dbContext, userType, validQuilts, currentQuiltMappings);
                    if (!retValue.Result)
                    {
                        return false;
                    }
                    //tempOrderInfoDetailId = AddOrderInfoDetail(retValue, orderInfoDetails, tempOrderInfoDetailId, ref quiltAssigned);
                }
                var palletIds = model.PalletIds.Distinct();
                var pallets = _dbContext.Pallets.Include(m => m.Quilts).Where(q => palletIds.Contains(q.Id) && !q.isDeleted).ToList();
                //var validPalletSerialNumbers = pallets.Select(m => m.SerialNumber);
                var palletMappings = _dbContext.PalletMappings.Where(p => palletIds.Contains(p.Pallet.Id)).ToList();
                Dictionary<int, int> orderInfoDetailsPallet = new();
                int palletAssigned = 0;
                int tempOrderInfoDetailPalletId = 0;
                var orderInfos = _dbContext.OrderInfo.Where(m => m.OrderId == order.Id).ToList();
                foreach (int palletId in model.PalletIds.Distinct())
                {
                    var palletMapping = palletMappings.FirstOrDefault(p => p.Pallet.Id == palletId && p.Active && !p.isDeleted);
                    var retValue = await AssignPallet(palletId, order, permissibleQuiltTypes, palletStatus, warehouseLocation, _dbContext, userType, pallets, palletMapping, orderInfos);
                    if (!retValue.Result)
                    {
                        return false;
                    }
                    //tempOrderInfoDetailPalletId = AddOrderInfoDetail(retValue, orderInfoDetailsPallet, tempOrderInfoDetailPalletId, ref palletAssigned);
                }
                await _dbContext.SaveChangesAsync();
                _baseViewModel.ChangeState("Inventory assigned successfully", HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return false;
            }
        }

        private int AddOrderInfoDetail(AssignQuiltModel retValue, Dictionary<int, int> orderInfoDetails, int tempOrderInfoDetailId, ref int quiltAssigned)
        {
            if (retValue.OrderInfoId > 0 && !orderInfoDetails.ContainsKey(retValue.OrderInfoId))
            {
                orderInfoDetails.Add(retValue.OrderInfoId, ++quiltAssigned);
                OrderInfoDetail orderInfoDetail = new()
                {
                    OrderInfoId = retValue.OrderInfoId,
                    QuiltsAssigned = quiltAssigned,
                    AssignedOn = DateTime.Now,
                    Active = true
                };
                _dbContext.OrderInfoDetail.Add(orderInfoDetail);
                _dbContext.SaveChanges();
                retValue.QuiltMappings.OrderInfoDetailId = orderInfoDetail.Id;
                tempOrderInfoDetailId = orderInfoDetail.Id;
            }
            else if (retValue.OrderInfoId > 0)
            {
                var orderInfo = _dbContext.OrderInfoDetail.FirstOrDefault(q => q.Id == tempOrderInfoDetailId && q.OrderInfoId == retValue.OrderInfoId);
                if (orderInfo != null)
                {
                    orderInfo.QuiltsAssigned = ++quiltAssigned;
                    _dbContext.Update(orderInfo);
                    retValue.QuiltMappings.OrderInfoDetailId = tempOrderInfoDetailId;
                }
            }
            _dbContext.QuiltMappings.Add(retValue.QuiltMappings);
            return tempOrderInfoDetailId;
        }

        public async Task<BaseViewModel> GetAllInventories(InventoryListFilterParameters parameters, int orderTypeId, int userTypeId, int userId = 0, string role = "", int? custGroupId = 0)
        {
            try
            {
                List<int> custIds = new List<int>();
                List<int> locationIds = new List<int>();
                // List<int> regionIds = new List<int>();
                if (!string.IsNullOrEmpty(parameters.OrderNumber))
                {
                    var order = _dbContext.Orders.FirstOrDefault(o => o.OrderNumber == parameters.OrderNumber && !o.isDeleted && o.Active);
                    if (order != null)
                    {
                        custIds.Add(order.CustomerId);
                    }
                }
                if (parameters.LocationId > 0)
                {
                    locationIds.Add(parameters.LocationId);
                }
                //if (companyId > 0)
                //{
                //    regionIds.Add(companyId);
                //}
                if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locationIds))
                {
                    return null;
                }
                //var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                List<int> custId = new();
                IList<InventoryListViewModel> inventories = new List<InventoryListViewModel>();

                IQueryable<Order> ordersQuery;
                // Apply filters to the query
                if (orderTypeId == 1)
                {
                    //if ((role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser) && userMapping != null)
                    //{
                    //    custId = _dbContext.Customers.Where(c => c.Company.Id == userMapping.RegionId && c.Active && !c.isDeleted).Select(c => c.Id).ToList();
                    //    ordersQuery = _dbContext.Orders.Include(m => m.Customer).Include(m => m.QuiltMappings)
                    //        .Where(o => o.OrderTypeId == orderTypeId && o.Customer.Active && !o.Customer.isDeleted
                    //            && o.OrderStatusId != 4 && !o.isDeleted && custId.Contains(o.CustomerId));
                    //}
                    //else 
                    if (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin)
                    {
                        custId = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                        ordersQuery = _dbContext.Orders.Include(m => m.Customer).Include(m => m.QuiltMappings)
                            .Where(o => o.OrderTypeId == orderTypeId && o.Customer.Active && !o.Customer.isDeleted
                                //&& o.OrderStatusId != 4 
                                && !o.isDeleted && custId.Contains(o.CustomerId) && o.QuiltMappings != null && o.QuiltMappings.Count > 0);
                    }
                    else
                    {
                        ordersQuery = _dbContext.Orders.Include(m => m.Customer).Include(m => m.QuiltMappings)
                            .Where(o => o.OrderTypeId == orderTypeId && o.Customer.Active && !o.Customer.isDeleted
                                //&& o.OrderStatusId != 4 
                                && !o.isDeleted && o.QuiltMappings != null && o.QuiltMappings.Count > 0);
                    }
                }
                else
                {
                    //if ((role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser) && userMapping != null)
                    //{
                    //    custId = _dbContext.Customers.Where(c => c.Company.Id == userMapping.RegionId && c.Active && !c.isDeleted).Select(c => c.Id).ToList();
                    //    ordersQuery = _dbContext.Orders.Include(m => m.Customer).Include(m => m.QuiltMappings)
                    //   .Where(o => (o.OrderTypeId == 2 || o.OrderTypeId == 3) && o.Customer.Active && !o.Customer.isDeleted
                    //     && o.OrderStatusId != 4 && !o.isDeleted && custId.Contains(o.CustomerId));
                    //}
                    //else 
                    if (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin)
                    {
                        custId = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                        ordersQuery = _dbContext.Orders.Include(m => m.Customer).Include(m => m.QuiltMappings)
                                .Where(o => (o.OrderTypeId == 2) && o.Customer.Active && !o.Customer.isDeleted
                                //&& o.OrderStatusId != 4 
                                && !o.isDeleted && custId.Contains(o.CustomerId) && o.QuiltMappings != null && o.QuiltMappings.Count > 0);
                    }
                    else
                    {
                        ordersQuery = _dbContext.Orders.Include(m => m.Customer).Include(m => m.QuiltMappings)
                            .Where(o => (o.OrderTypeId == 2 || o.OrderTypeId == 3) && o.Customer.Active && !o.Customer.isDeleted
                              //&& o.OrderStatusId != 4 
                              && !o.isDeleted && o.QuiltMappings != null && o.QuiltMappings.Count > 0);
                    }
                }

                if (!string.IsNullOrEmpty(parameters.CustomerNumber))
                {
                    ordersQuery = ordersQuery.Where(o => o.Customer.CustomerNumber.Contains(parameters.CustomerNumber));
                }

                if (!string.IsNullOrEmpty(parameters.CustomerName))
                {
                    ordersQuery = ordersQuery.Where(o => o.Customer.Name.Contains(parameters.CustomerName));
                }

                if (!string.IsNullOrEmpty(parameters.OrderNumber))
                {
                    ordersQuery = ordersQuery.Where(o => o.OrderNumber.Contains(parameters.OrderNumber));
                }
                if (!string.IsNullOrEmpty(parameters.QuiltSerialNumber))
                {
                    ordersQuery = ordersQuery.Where(o => o.QuiltMappings != null && o.QuiltMappings.Any(q => q.Quilt.SerialNumber == parameters.QuiltSerialNumber));
                }
                if (!string.IsNullOrEmpty(parameters.PalletSerialNumber))
                {
                    ordersQuery = ordersQuery.Where(o => o.QuiltMappings != null && o.QuiltMappings.Any(q => q.Quilt.Pallet != null && q.Quilt.Pallet.SerialNumber == parameters.PalletSerialNumber));
                }
                if (parameters.QuiltStatusId > 0)
                {
                    ordersQuery = ordersQuery.Where(o => o.QuiltMappings != null && o.QuiltMappings.Any(q => q.QuiltStatusId == parameters.QuiltStatusId));
                }

                // Execute the filtered query and apply pagination
                var orders = ordersQuery.OrderBy(o => o.CustomerId).AsQueryable();
                var pagedOrderList = PagedList<Order>.ToPagedQueryable(orders, parameters.PageNumber, parameters.PageSize);

                InventoryDetailsFilterParameters filterParameters = new()
                {
                    QuiltSerialNumber = parameters.QuiltSerialNumber,
                    QuiltStatusId = parameters.QuiltStatusId,
                    LocationId = parameters.LocationId,
                    ShipDate = parameters.ShipDate,
                    ReceiveDate = parameters.ReceiveDate,
                    PalletSerialNumber = parameters.PalletSerialNumber
                };

                foreach (var order in pagedOrderList)
                {
                    InventoryListViewModel model = new();
                    IEnumerable<InventoryViewModel> inventoryDetails = GetInventoryDetailsByOrderNumberForMasterAdmin(filterParameters, order.Id, role, userId, false).Result;

                    var customer = order.Customer;
                    if (customer != null)
                    {
                        model.CustomerId = (int)customer?.Id;
                        model.CustomerNumber = customer?.CustomerNumber;
                        model.CustomerName = customer?.Name;
                        model.OrderNumber = order.OrderNumber;
                        model.OrderId = order.Id;
                        model.OrderTypeId = (int)(order.OrderTypeId ?? 0);
                        model.QuiltsAssigned = order.QuiltMappings != null ? order.QuiltMappings.Count : 0;
                        model.ActiveQuilts = order.QuiltMappings != null ? order.QuiltMappings.Count(q => !q.isDeleted && q.Active && q.QuiltStatusId < 3) : 0;
                        model.Inventories = (inventoryDetails != null) ? inventoryDetails.ToList() : new List<InventoryViewModel>();
                        //if ((parameters.ShipDate != null || parameters.ReceiveDate != null || parameters.LocationId > 0) && (model.Inventories == null || model.Inventories.Count() == 0))
                        //{

                        //}
                        //else
                        //{
                        //if (model.Inventories != null && model.Inventories.Count() != 0)
                        //{
                        inventories.Add(model);
                        //}
                        //}
                    }
                }

                inventories = inventories.OrderBy(m => m.Inventories.Any() ? 0 : 1)
                                         .ThenBy(m => string.IsNullOrEmpty(m.OrderNumber) ? 1 : 0)
                                         .ToList();
                //var pagedInventoryList = PagedList<InventoryListViewModel>.ToPagedList(inventories, parameters.PageNumber, parameters.PageSize);
                var data = new
                {
                    TotalCount = pagedOrderList.TotalCount,
                    PageNumber = pagedOrderList.PageNumber,
                    PageSize = pagedOrderList.PageSize,
                    TotalPages = pagedOrderList.TotalPages,
                    HasPrevious = pagedOrderList.HasPrevious,
                    HasNext = pagedOrderList.HasNext,
                    Inventories = inventories
                };

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, data);
                return _baseViewModel;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<BaseViewModel> GetAllInventoriesForConsignmentAdmin(InventoryListFilterParameters parameters, int orderTypeId, int userId, string role)
        {
            try
            {
                List<int> custIds = new List<int>();
                List<int> locationIds = new List<int>();
                List<int> consignedCustIds = new();
                if (!string.IsNullOrEmpty(parameters.OrderNumber))
                {
                    var order = _dbContext.Orders.FirstOrDefault(o => o.OrderNumber == parameters.OrderNumber && !o.isDeleted && o.Active);
                    if (order != null)
                    {
                        custIds.Add(order.CustomerId);
                    }
                }
                if (parameters.LocationId > 0)
                {
                    locationIds.Add(parameters.LocationId);
                }
                if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locationIds))
                {
                    return _baseViewModel;
                }

                if (role == UserRole.ConsignmentAdmin)
                {
                    consignedCustIds = _dbContext.ConsignedCustomer.Where(m => m.Active).Select(m => m.CustomerId).ToList();
                }
                IList<InventoryListViewModel> inventories = new List<InventoryListViewModel>();

                // Apply filters to the query
                if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
                {
                    parameters.LocationId = (int)(_dbContext.UserMappings.Where(u => u.User.Id == userId).Select(c => c.LocationId).FirstOrDefault() ?? 0);
                }

                var quiltLocations = _dbContext.QuiltLocations.Where(q => q.Order.OrderTypeId == orderTypeId && q.Order.Customer.Active && !q.Order.Customer.isDeleted
                        //&& q.Order.OrderStatusId != 4 
                        && !q.Order.isDeleted && !q.isDeleted && q.Active && q.IsTransfer == true && (consignedCustIds.Count <= 0 || consignedCustIds.Contains(q.Order.CustomerId)) && (parameters.LocationId == 0 || q.Shipment.SourceId == parameters.LocationId || q.Shipment.DestinationId == parameters.LocationId || q.CurrentLocation.Id == parameters.LocationId));

                if (!string.IsNullOrEmpty(parameters.QuiltSerialNumber))
                {
                    quiltLocations = quiltLocations.Where(q => q.Quilt.SerialNumber == parameters.QuiltSerialNumber);
                }
                if (!string.IsNullOrEmpty(parameters.PalletSerialNumber))
                {
                    quiltLocations = quiltLocations.Where(q => q.Quilt.Pallet != null && q.Quilt.Pallet.SerialNumber == parameters.PalletSerialNumber);
                }
                if (parameters.QuiltStatusId > 0)
                {
                    quiltLocations = quiltLocations.Where(q => q.QuiltStatusId == parameters.QuiltStatusId);
                }
                var orderIds = quiltLocations.Select(q => q.OrderId);
                var ordersQuery = _dbContext.Orders.Where(o => orderIds.Contains(o.Id));

                if (!string.IsNullOrEmpty(parameters.CustomerNumber))
                {
                    ordersQuery = ordersQuery.Where(o => o.Customer.CustomerNumber.Contains(parameters.CustomerNumber));
                }

                if (!string.IsNullOrEmpty(parameters.CustomerName))
                {
                    ordersQuery = ordersQuery.Where(o => o.Customer.Name.Contains(parameters.CustomerName));
                }

                if (!string.IsNullOrEmpty(parameters.OrderNumber))
                {
                    ordersQuery = ordersQuery.Where(o => o.OrderNumber.Contains(parameters.OrderNumber));
                }

                // Execute the filtered query and apply pagination
                var orders = ordersQuery.OrderByDescending(o => o.OrderNumber).AsQueryable();
                var pagedOrderList = PagedList<Order>.ToPagedQueryable(orders, parameters.PageNumber, parameters.PageSize);

                InventoryDetailsFilterParameters filterParameters = new InventoryDetailsFilterParameters()
                {
                    QuiltSerialNumber = parameters.QuiltSerialNumber,
                    QuiltStatusId = parameters.QuiltStatusId,
                    LocationId = parameters.LocationId,
                    ShipDate = parameters.ShipDate,
                    ReceiveDate = parameters.ReceiveDate,
                    PalletSerialNumber = parameters.PalletSerialNumber
                };

                foreach (var order in pagedOrderList)
                {
                    InventoryListViewModel model = new InventoryListViewModel();
                    IEnumerable<InventoryViewModel> inventoryDetails = GetInventoryDetailsByOrderNumberForConsignmentAdmin(filterParameters, order.Id, userId, role, false).Result;

                    var customer = order.Customer;
                    if (customer != null)
                    {
                        model.CustomerId = (int)customer?.Id;
                        model.CustomerNumber = customer?.CustomerNumber;
                        model.CustomerName = customer?.Name;
                        model.OrderNumber = order.OrderNumber;
                        model.OrderId = order.Id;
                        var consignedQuiltLocations = _dbContext.QuiltLocations.Where(q => q.Order.Id == order.Id && q.IsTransfer == true && q.Active && !q.isDeleted).ToList();
                        model.QuiltsAssigned = (consignedQuiltLocations != null) ? consignedQuiltLocations.Count : 0;
                        //model.ActiveQuilts = order.QuiltMappings != null ? order.QuiltMappings.Count(q => !q.isDeleted && q.Active && q.QuiltStatusId < 3) : 0;
                        if (inventoryDetails != null && inventoryDetails.Count() > 0)
                        {
                            model.Inventories = inventoryDetails.ToList();
                        }
                        List<OrderDetailsModel> orderDetails = new List<OrderDetailsModel>();
                        if (order.OrderInfo != null && order.OrderInfo.Any())
                        {
                            var groups = order.OrderInfo.GroupBy(x => x.PartNumber).Select(o => new { PartNumber = o.Key }).ToList();
                            foreach (var group in groups)
                            {
                                OrderDetailsModel orderDetailsModel = new()
                                {
                                    PartNumber = group.PartNumber.PartNumber,
                                    QuiltsShipped = (consignedQuiltLocations != null) ? consignedQuiltLocations.Count(x => x.Quilt.QuiltSeries?.InventoryMappings.PartNumber == group.PartNumber.PartNumber) : 0
                                };
                                orderDetails.Add(orderDetailsModel);
                                //  orderDetailsModel.QuiltsShipped = info.QuiltsAdded - info.QuiltsRemaining;
                            }
                        }
                        model.OrderDetailsModels = orderDetails;
                        if ((parameters.ShipDate != null || parameters.ReceiveDate != null || parameters.LocationId > 0) && (model.Inventories == null || model.Inventories.Count() == 0))
                        {

                        }
                        else
                        {
                            inventories.Add(model);
                        }
                    }
                }

                inventories = inventories.OrderBy(m => m.Inventories.Any() ? 0 : 1)
                                         .ThenBy(m => string.IsNullOrEmpty(m.OrderNumber) ? 1 : 0)
                                         .ToList();

                var data = new
                {
                    TotalCount = pagedOrderList.TotalCount,
                    PageNumber = pagedOrderList.PageNumber,
                    PageSize = pagedOrderList.PageSize,
                    TotalPages = pagedOrderList.TotalPages,
                    HasPrevious = pagedOrderList.HasPrevious,
                    HasNext = pagedOrderList.HasNext,
                    Inventories = inventories
                };

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, data);
                return _baseViewModel;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<InventoryListForPurchasedCAViewModel> GetInventoryDetailsForCompanyAdminPurchased(InventoryDetailsFilterParameters parameters, int userId, int custGroupId, int locationId, int orderTypeId, bool allQuiltsRequired = true)
        {
            try
            {
                List<int> customerIds = new();
                List<int> custGroupIds = new();
                var ffCustomerIds = _dbContext.Customers.Where(c => c.IsFreightForwarder && !c.isDeleted && c.Active).Select(c => c.Id).ToList();
                var userMappings = _dbContext.UserMappings.FirstOrDefault(m => m.UserId == userId);

                if (userMappings != null && (userMappings.User.UserProperties.Role.Name == UserRole.GlobalCompanyAdmin || userMappings.User.UserProperties.Role.Name == UserRole.CustomerAdmin))
                {
                    customerIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == userMappings.CustGroupId).Select(m => m.CustomerId).ToList();
                    custGroupIds.Add(userMappings.CustGroupId ?? 0);
                }
                else
                {
                    List<int> customerIdsForCustGroup = new();
                    if (custGroupId > 0)
                    {
                        customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                        custGroupIds.Add(custGroupId);
                    }
                    customerIds = _dbContext.Customers.Where(c => customerIdsForCustGroup.Contains(c.Id) && c.Active && !c.isDeleted).Select(m => m.Id).ToList();
                }
                InventoryListForPurchasedCAViewModel inventories = new();
                List<InventoryForPurchasedCAViewModel> inventory = new();

                List<int> custIds = new List<int>();
                List<int> locationIds = new List<int>();
                if (!string.IsNullOrEmpty(parameters.OrderNumber))
                {
                    var order = _dbContext.Orders.FirstOrDefault(o => o.OrderNumber == parameters.OrderNumber && !o.isDeleted && o.Active);
                    if (order != null)
                    {
                        custIds.Add(order.CustomerId);
                    }
                }
                if (parameters.LocationId > 0)
                {
                    locationIds.Add(parameters.LocationId);
                }
                if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locationIds, custGroupIds: custGroupIds))
                {
                    return null;
                }
                var orderwithquilts =
                                                    //(customer != null && customer.SpecialCustomer) ?
                                                    //                                (from o in _dbContext.Orders
                                                    //                                 join q in _dbContext.QuiltLocations on o.Id equals q.Order.Id
                                                    //                                 where 
                                                    //                                 //(parameters.QuiltStatusId == 0 || q.QuiltStatusId == parameters.QuiltStatusId) &&
                                                    //                                 //((q.CurrentLocation.LocationTypeId == (int)LocationTypeEnum.ServiceCenterLocation &&
                                                    //                                 //q.Quilt.AssignedToCustomer == false && (q.Quilt.QuiltStatusId == (int)InventoryStatusEnum.Received
                                                    //                                 //) && q.Quilt.CustomerId == customer.Id && !q.isDeleted && !q.Active) || 
                                                    //                                 (o.CustomerId == customer.Id && o.OrderStatusId != (int)OrderStatusEnum.Closed && !q.isDeleted && q.Active)
                                                    //                                 && (parameters.LocationId == 0 || q.CurrentLocation.Id == parameters.LocationId)
                                                    //                                  && o.OrderTypeId == orderTypeId && !o.isDeleted &&
                                                    //                                 q.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") && (q.QuiltStatusId == (int)InventoryStatusEnum.Received) &&

                                                    //                                 q.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "")
                                                    //                                 select new
                                                    //                                 {
                                                    //                                     order = o,
                                                    //                                     quilt = q,
                                                    //                                     shipmentdetails = q.Shipment != null ? q.Shipment.ShipmentDetails.FirstOrDefault(m => m.Quilt.Id == q.Quilt.Id) : null
                                                    //                                 }).ToList() :
                                                    (from o in _dbContext.Orders
                                                     join q in _dbContext.QuiltLocations on o.Id equals q.Order.Id
                                                     where !q.isDeleted &&
                                                     (parameters.QuiltStatusId == 0 ? (q.QuiltStatusId == (int)InventoryStatusEnum.Received || q.QuiltStatusId == (int)InventoryStatusEnum.Cleaning) : q.QuiltStatusId == parameters.QuiltStatusId) &&
                                                     (parameters.LocationId == 0 || q.LocationId == parameters.LocationId)
                                                     && (q.CurrentLocation == null || !q.CurrentLocation.IsConsigned)
                                                     && (string.IsNullOrEmpty(parameters.OrderNickName) || (q.Order != null && q.Order.OrderNickName != null && q.Order.OrderNickName.NickName == parameters.OrderNickName) || (q.Order != null && q.Order.OrderNumber == parameters.OrderNickName))
                                                     && (parameters.PartNumberId == null || parameters.PartNumberId <= 0 || (q.Quilt.QuiltSeries.InventoryMappings.Id == parameters.PartNumberId))
                                                     && (string.IsNullOrEmpty(parameters.OrderNumber) || (q.Order != null ? q.Order.OrderNumber == parameters.OrderNumber : false))
                                                     && ((customerIds.Contains(q.Order.CustomerId) && q.QuiltStatusId == 1 && q.Order.Customer.SpecialCustomer && q.CurrentLocation != null) || customerIds.Contains((q.CurrentLocation != null) ? q.CurrentLocation.CustomerId ?? 0 : 0) || ((ffCustomerIds.Contains((q.CurrentLocation != null) ? q.CurrentLocation.CustomerId ?? 0 : 0) && customerIds.Contains(q.Order.CustomerId))))
                                                     && o.OrderTypeId == orderTypeId
                                                     //&& o.OrderStatusId != (int)OrderStatusEnum.Closed 
                                                     && !o.isDeleted
                                                     && ((customerIds.Contains(q.Order.CustomerId) && q.Order.Customer.SpecialCustomer && q.QuiltStatusId == 1 && q.CurrentLocation != null) || (q.Active && !q.isDeleted))
                                                     && q.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "")
                                                     && q.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "")
                                                     select new
                                                     {
                                                         order = o,
                                                         quilt = q,
                                                         shipmentdetails = q.Shipment != null ? q.Shipment.ShipmentDetails.FirstOrDefault(m => m.Quilt.Id == q.Quilt.Id) : null
                                                     }).ToList();

                if (parameters.ShipDate != null)
                {
                    orderwithquilts = orderwithquilts.Where(i => i.shipmentdetails != null && i.shipmentdetails.ShipDate.HasValue && i.shipmentdetails.ShipDate.Value.Date == parameters.ShipDate).ToList();
                }
                if (parameters.ReceiveDate != null)
                {
                    orderwithquilts = orderwithquilts.Where(i => i.shipmentdetails != null && i.shipmentdetails.ReceiveDate.HasValue && i.shipmentdetails.ReceiveDate.Value.Date == parameters.ReceiveDate).ToList();
                }

                if (!string.IsNullOrEmpty(parameters.SortByColumn))
                {
                    switch (parameters.SortByColumn.ToLower())
                    {
                        case "serialnumber":
                            orderwithquilts = (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.quilt.Quilt.SerialNumber).ToList() : orderwithquilts.OrderBy(c => c.quilt.Quilt.SerialNumber).ToList();
                            break;
                        //case "quiltstatus":
                        //    quiltMappingWithlocation = (parameters.SortDescendingOrder) ? quiltMappingWithlocation.OrderByDescending(c => c.quiltMapping.q).ToList() : quiltMappingWithlocation.OrderBy(c => c.quiltMapping.Quilt.SerialNumber).ToList();
                        //    break;
                        case "location":
                            orderwithquilts = (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.quilt?.CurrentLocation?.Name).ToList() : orderwithquilts.OrderBy(c => c.quilt?.CurrentLocation?.Name).ToList();
                            break;
                        case "shipdate":
                            orderwithquilts = (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.shipmentdetails?.ShipDate).ToList() : orderwithquilts.OrderBy(c => c.shipmentdetails?.ShipDate).ToList();
                            break;
                        case "receivedate":
                            orderwithquilts = (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.shipmentdetails?.ReceiveDate).ToList() : orderwithquilts.OrderBy(c => c.shipmentdetails?.ReceiveDate).ToList();
                            break;
                        default:
                            orderwithquilts = (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.quilt.Quilt.SerialNumber).ToList() : orderwithquilts.OrderBy(c => c.quilt.Quilt.SerialNumber).ToList();
                            break;
                    }
                }
                var pagedList = PagedList<dynamic>.ToPagedList(orderwithquilts, parameters.PageNumber, parameters.PageSize);
                foreach (var item in pagedList)
                {
                    InventoryForPurchasedCAViewModel model = new InventoryForPurchasedCAViewModel();
                    model.QuiltId = item.quilt.QuiltId;
                    model.OrderNumber = item.order.OrderNumber;
                    model.QuiltSerialNumber = (item.quilt.Quilt != null) ? item.quilt.Quilt.SerialNumber : "";
                    model.QuiltStatusId = (item.order.Customer.SpecialCustomer && item.quilt.LocationId != null && item.quilt.LocationId > 0) ? item.quilt.QuiltStatusId : (item.quilt.LocationId != null && item.quilt.LocationId > 0) ? item.quilt.QuiltStatusId : 2; // QuiltStatusId = 2 for shipped state in case of internal transfers;
                    model.QuiltStatus = (item.order.Customer.SpecialCustomer && item.quilt.LocationId != null && item.quilt.LocationId > 0) ? item.quilt.QuiltStatus?.Status : (item.quilt.LocationId != null && item.quilt.LocationId > 0) ? item.quilt.QuiltStatus?.Status : QuiltStatus.Shipped;
                    model.RetiredStatusId = item.quilt.Quilt.QuiltStatusId == (int)InventoryStatusEnum.Retired ? ((item.order.Customer.SpecialCustomer && item.quilt.Quilt.Location != null) ? (item.quilt.Quilt.RetiredStatusId ?? 0) : (item.quilt.Quilt.Location != null) ? (item.quilt.Quilt.RetiredStatusId ?? 0) : 2) : 0; // QuiltStatusId = 2 for shipped state in case of internal transfers;
                    model.RetiredStatus = item.quilt.Quilt.QuiltStatusId == (int)InventoryStatusEnum.Retired ? ((item.order.Customer.SpecialCustomer && item.quilt.Quilt.Location != null) ? item.quilt.Quilt.RetiredStatus?.Status : (item.quilt.Quilt.Location != null) ? item.quilt.Quilt.RetiredStatus?.Status : QuiltStatus.Shipped) : "";
                    model.LocationId = (item.quilt.CurrentLocation != null) ? item.quilt.CurrentLocation.Id : 0;
                    model.Location = (item.quilt.CurrentLocation != null) ? User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(item.quilt.CurrentLocation.NickName) ? item.quilt.CurrentLocation.NickName : item.quilt.CurrentLocation.Name : "";
                    //model.LocationId = (!item.quilt.Quilt.AssignedToCustomer && item.Active && !item.IsDeleted && item.order.Customer.SpecialCustomer) ? (item.quilt.Quilt.Location != null) ? item.quilt.Quilt.Location.Id : 0 : (item.quilt.CurrentLocation != null) ? item.quilt.CurrentLocation.Id : 0;
                    //model.Location = (!item.quilt.Quilt.AssignedToCustomer && item.Active && !item.IsDeleted && item.order.Customer.SpecialCustomer) ? (item.quilt.Quilt.Location != null) ? item.quilt.Quilt.Location.Name : "" : (item.quilt.CurrentLocation != null) ? item.quilt.CurrentLocation.Name : "";
                    model.PalletNumber = (item.quilt.Quilt != null) ? (item.quilt.Quilt.Pallet != null) ? item.quilt.Quilt.Pallet.SerialNumber : "" : "";
                    if (item.shipmentdetails != null)
                    {
                        model.ShipDate = item.shipmentdetails.ShipDate;
                        model.ReceiveDate = item.shipmentdetails.ReceiveDate;
                    }
                    inventory.Add(model);
                }

                var purchagedPagedList = new PagedList<InventoryForPurchasedCAViewModel>(inventory, orderwithquilts.Count(), pagedList.PageNumber, pagedList.PageSize);
                //var locationForInventoryScanned = _dbContext.Locations.FirstOrDefault(l => l.Id == locationId && !l.isDeleted && l.Active);
                //inventories.CompanyNumber = customer.CustomerNumber;
                //inventories.CompanyName = customer.Name;
                inventories.Inventories = purchagedPagedList;
                //inventories.InventoryScanned = locationForInventoryScanned?.PurchasedInventoryScanned;
                //inventories.OnHand = _dbContext.QuiltLocations.Where(q => q.Order.OrderType.Id == orderTypeId && q.QuiltStatusId == 1 && q.CurrentLocation.Id == locationId && q.Active && !q.isDeleted).AsQueryable().Count();
                //var quiltLocations = _dbContext.QuiltLocations.ToList();
                //if (orderTypeId == 1)
                //{
                //    inventories.OnHand = quiltLocations.Where(q => q.Order.OrderType.Id == 1 && q.QuiltStatusId == 1 && q.CurrentLocation.Id == locationId).AsQueryable().Count();
                //}
                //else
                //{
                //    inventories.OnHand = quiltLocations.Where(q => q.Order.OrderType.Id == 2 && q.QuiltStatusId == 1 && q.CurrentLocation.Id == locationId).AsQueryable().Count();
                //}
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return inventories;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }


        public async Task<InventoryListForPurchasedCAViewModel> GetInventoryDetailsForLocationUserPurchased(InventoryDetailsFilterParameters parameters, int companyId, int userId, int orderTypeId, bool allQuiltsRequired = true)
        {
            try
            {
                var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                var ffCustomerIds = _dbContext.Customers.Where(c => c.IsFreightForwarder && !c.isDeleted && c.Active).Select(c => c.Id).ToList();
                List<Customer> customer = new();
                List<int> custId;
                if (companyId == 0 && userMapping != null)
                {
                    customer = _dbContext.Customers.Where(c => c.Company.Id == userMapping.RegionId && c.Active && !c.isDeleted).ToList();
                    custId = customer.Select(x => x.Id).ToList();
                }
                else
                {
                    customer = _dbContext.Customers.Where(c => c.Id == companyId && c.Active && !c.isDeleted).ToList();
                    custId = customer.Select(x => x.Id).ToList();
                }

                //var orders = _dbContext.Orders.Where(o => o.CustomerId == customer.Id && o.OrderTypeId == 2 && o.OrderStatusId <= 3 && !o.isDeleted).ToList();
                InventoryListForPurchasedCAViewModel inventories = new();
                List<InventoryForPurchasedCAViewModel> inventory = new();
                if (userMapping == null)
                {
                    _baseViewModel.ChangeState("User's location not available.", HttpStatusCode.BadRequest);
                    return null;
                }
                var locationForUser = userMapping?.Location;
                List<int> custIds = new List<int>();
                List<int> locationIds = new List<int>();
                if (!string.IsNullOrEmpty(parameters.OrderNumber))
                {
                    var order = _dbContext.Orders.FirstOrDefault(o => o.OrderNumber == parameters.OrderNumber && !o.isDeleted && o.Active);
                    if (order != null)
                    {
                        custIds.Add(order.CustomerId);
                    }
                }
                if (parameters.LocationId > 0)
                {
                    locationIds.Add(parameters.LocationId);
                }
                if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locationIds))
                {
                    return null;
                }
                var orderwithquilts = (from o in _dbContext.Orders
                                       join q in _dbContext.QuiltLocations on o.Id equals q.Order.Id
                                       where (parameters.QuiltStatusId == 0 || q.QuiltStatusId == parameters.QuiltStatusId) && (parameters.LocationId == 0 || q.LocationId == parameters.LocationId)
                                       && (parameters.PartNumberId == null || parameters.PartNumberId <= 0 || q.Quilt.QuiltSeries.InventoryMappings.Id == parameters.PartNumberId)
                                       && (string.IsNullOrEmpty(parameters.OrderNumber) || (q.Order != null ? q.Order.OrderNumber == parameters.OrderNumber : false))
                                       && o.OrderTypeId == orderTypeId && o.OrderStatusId <= 3 && !o.isDeleted &&
                                       ((q.CurrentLocation != null && q.LocationId == userMapping.LocationId) ||
                                        (q.CurrentLocation == null && q.Shipment != null && q.Shipment.DestinationId == userMapping.LocationId)) &&
                                       q.QuiltStatusId != 3 && !q.isDeleted && q.Active && q.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "")
                                       && (q.CurrentLocation == null || !q.CurrentLocation.IsConsigned)
                                       && q.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "")
                                       select new
                                       {
                                           order = o,
                                           quilt = q,
                                           shipmentdetails = q.Shipment != null ? q.Shipment.ShipmentDetails.FirstOrDefault(m => m.Quilt.Id == q.Quilt.Id) : null
                                       }).ToList();

                if (parameters.ShipDate != null)
                {
                    orderwithquilts = orderwithquilts.Where(i => i.shipmentdetails != null && i.shipmentdetails.ShipDate.HasValue && i.shipmentdetails.ShipDate.Value.Date == parameters.ShipDate).ToList();
                }
                if (parameters.ReceiveDate != null)
                {
                    orderwithquilts = orderwithquilts.Where(i => i.shipmentdetails != null && i.shipmentdetails.ReceiveDate.HasValue && i.shipmentdetails.ReceiveDate.Value.Date == parameters.ReceiveDate).ToList();
                }
                if (!string.IsNullOrEmpty(parameters.SortByColumn))
                {
                    switch (parameters.SortByColumn.ToLower())
                    {
                        case "serialnumber":
                            orderwithquilts = (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.quilt.Quilt.SerialNumber).ToList() : orderwithquilts.OrderBy(c => c.quilt.Quilt.SerialNumber).ToList();
                            break;
                        //case "quiltstatus":
                        //    quiltMappingWithlocation = (parameters.SortDescendingOrder) ? quiltMappingWithlocation.OrderByDescending(c => c.quiltMapping.q).ToList() : quiltMappingWithlocation.OrderBy(c => c.quiltMapping.Quilt.SerialNumber).ToList();
                        //    break;
                        case "location":
                            orderwithquilts = (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.quilt?.CurrentLocation?.Name).ToList() : orderwithquilts.OrderBy(c => c.quilt?.CurrentLocation?.Name).ToList();
                            break;
                        case "shipdate":
                            orderwithquilts = (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.shipmentdetails?.ShipDate).ToList() : orderwithquilts.OrderBy(c => c.shipmentdetails?.ShipDate).ToList();
                            break;
                        case "receivedate":
                            orderwithquilts = (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.shipmentdetails?.ReceiveDate).ToList() : orderwithquilts.OrderBy(c => c.shipmentdetails?.ReceiveDate).ToList();
                            break;
                        default:
                            orderwithquilts = (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.quilt.Quilt.SerialNumber).ToList() : orderwithquilts.OrderBy(c => c.quilt.Quilt.SerialNumber).ToList();
                            break;
                    }
                }
                var pagedList = PagedList<dynamic>.ToPagedList(orderwithquilts, parameters.PageNumber, parameters.PageSize);
                foreach (var item in pagedList)
                {
                    InventoryForPurchasedCAViewModel model = new();
                    model.OrderNumber = item.order.OrderNumber;
                    model.QuiltId = item.quilt.Quilt.Id;
                    model.QuiltSerialNumber = (item.quilt.Quilt != null) ? item.quilt.Quilt.SerialNumber : "";
                    model.QuiltStatusId = item.quilt.QuiltStatusId;
                    model.QuiltStatus = item.quilt.QuiltStatus?.Status;
                    model.RetiredStatusId = item.quilt.Quilt.QuiltStatusId == (int)InventoryStatusEnum.Retired ? (item.quilt.Quilt.RetiredStatusId ?? 0) : 0;
                    model.RetiredStatus = item.quilt.Quilt.QuiltStatusId == (int)InventoryStatusEnum.Retired ? item.quilt.Quilt.RetiredStatus?.Status ?? "" : "";
                    model.LocationId = (item.quilt.CurrentLocation != null) ? item.quilt.CurrentLocation.Id : 0;
                    model.Location = (item.quilt.CurrentLocation != null) ? User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(item.quilt.CurrentLocation.NickName) ? item.quilt.CurrentLocation.NickName : item.quilt.CurrentLocation.Name : "";
                    model.PalletNumber = (item.quilt.Quilt != null) ? (item.quilt.Quilt.Pallet != null) ? item.quilt.Quilt.Pallet.SerialNumber : "" : "";
                    if (item.shipmentdetails != null)
                    {
                        model.ShipDate = item.shipmentdetails.ShipDate;
                        model.ReceiveDate = item.shipmentdetails.ReceiveDate;
                    }
                    inventory.Add(model);
                }

                var purchagedPagedList = new PagedList<InventoryForPurchasedCAViewModel>(inventory, orderwithquilts.Count(), pagedList.PageNumber, pagedList.PageSize);
                var locationForInventoryScanned = _dbContext.Locations.FirstOrDefault(l => l.Id == locationForUser.Id && !l.isDeleted && l.Active);
                var firstCustomer = customer.FirstOrDefault();
                inventories.CompanyNumber = companyId == 0 ? "" : firstCustomer?.CustomerNumber.ToString() ?? "";
                inventories.CompanyName = companyId == 0 ? "" : firstCustomer?.Name.ToString() ?? "";
                inventories.Inventories = purchagedPagedList;
                inventories.InventoryScanned = locationForInventoryScanned?.PurchasedInventoryScanned;
                // inventories.OnHand = _dbContext.QuiltLocations.Where(q => q.Order.OrderType.Id == 2 && q.QuiltStatusId == 1 && q.CurrentLocation.Id == locationForUser.Id).Count();
                var quiltLocations = _dbContext.QuiltLocations.ToList();
                if (orderTypeId == 1)
                {
                    inventories.OnHand = quiltLocations.Where(q => q.Order.OrderType.Id == 1 && q.QuiltStatusId == 1 && q.CurrentLocation.Id == locationForUser.Id).AsQueryable().Count();
                }
                else
                {
                    inventories.OnHand = quiltLocations.Where(q => q.Order.OrderType.Id == 2 && q.QuiltStatusId == 1 && q.CurrentLocation.Id == locationForUser.Id).AsQueryable().Count();
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return inventories;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<IEnumerable<InventoryViewModel>> GetInventoryDetailsByOrderNumberForCompanyAdmin(InventoryDetailsFilterParameters parameters, string orderNumber, bool allQuiltsRequired = true)
        {
            try
            {
                var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.OrderNumber == orderNumber && !o.isDeleted);
                if (order == null)
                {
                    _baseViewModel.ChangeState("Order not found.", HttpStatusCode.BadRequest);
                    return null;
                }
                var quiltLocations = _dbContext.QuiltLocations.Where(q => q.Order.Id == order.Id && !q.isDeleted && q.Active && q.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") && q.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "")).ToList();
                if (parameters.QuiltStatusId > 0)
                    quiltLocations = quiltLocations.Where(q => q.QuiltStatusId == parameters.QuiltStatusId).ToList();
                if (parameters.LocationId > 0)
                    quiltLocations = quiltLocations.Where(q => q.CurrentLocation.Id == parameters.LocationId).ToList();
                //var palletMappings = _dbContext.PalletMappings.Where(p => p.Order.Id == order.Id && !p.isDeleted).ToList();
                //var shipment = _dbContext.Shipments.FirstOrDefault(s => s.Order.Id == order.Id && !s.isDeleted);
                IList<InventoryViewModel> inventory = new List<InventoryViewModel>();
                int count = 0;
                foreach (var quilt in quiltLocations)
                {
                    //var shipment = _dbContext.Shipments.FirstOrDefault(s => s.Id == quilt.ShipmentId && !s.isDeleted);
                    InventoryViewModel model = new InventoryViewModel();
                    model.QuiltSerialNumber = (quilt.Quilt != null) ? quilt.Quilt.SerialNumber : "";
                    model.QuiltStatusId = quilt.QuiltStatusId;
                    //var quiltStatus = _dbContext.QuiltStatuses.FirstOrDefault(q => q.Id == quilt.QuiltStatusId);
                    //model.QuiltStatus = (quiltStatus != null) ? quiltStatus.Status : "";
                    model.QuiltStatus = quilt.QuiltStatus?.Status;
                    model.LocationId = (quilt.CurrentLocation != null) ? quilt.CurrentLocation.Id : 0;
                    model.Location = (quilt.CurrentLocation != null) ? quilt.CurrentLocation.Name : "";
                    model.PalletNumber = (quilt.Quilt != null) ? (quilt.Quilt.Pallet != null) ? quilt.Quilt.Pallet.SerialNumber : "" : "";
                    var shipmentDetail = quilt.Shipment?.ShipmentDetails?.FirstOrDefault(s => s.Quilt.Id == quilt.Quilt?.Id);
                    //var shipmentDates = shipment?.ShipmentDetails?.OrderByDescending(s => s.ShipDate);
                    //var receiveDates = shipment?.ShipmentDetails?.OrderByDescending(s => s.ReceiveDate);
                    //model.ShipDate = (shipmentDates?.Count() > 0) ? shipmentDates.First().ShipDate : null;
                    //model.ReceiveDate = (receiveDates?.Count() > 0) ? receiveDates.First().ReceiveDate : null;
                    model.ShipDate = (shipmentDetail != null) ? shipmentDetail.ShipDate : null;
                    model.ReceiveDate = (shipmentDetail != null) ? shipmentDetail.ReceiveDate : null;
                    //model.ShipDate = (quilt.QuiltStatusId == 1 || quilt.QuiltStatusId == 3) ? (shipment != null) ? shipment.UpdatedDate : null : quilt.UpdatedDate;
                    //model.ReceiveDate = (quilt.QuiltStatusId == 1) ? quilt.UpdatedDate : null;
                    model.TotalRecords = quiltLocations.Count();
                    inventory.Add(model);
                    count++;
                    if (allQuiltsRequired == false && count >= 2)
                    {
                        break;
                    }
                }
                if (parameters.ShipDate != null)
                {
                    inventory = inventory.Where(i => i.ShipDate == parameters.ShipDate).ToList();
                }
                if (parameters.ReceiveDate != null)
                {
                    inventory = inventory.Where(i => i.ReceiveDate == parameters.ReceiveDate).ToList();
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return inventory;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<PagedList<InventoryViewModel>> GetInventoryDetailsByOrderNumberNew(InventoryDetailsFilterParameters parameters, string orderNumber, int userId, int userType, bool allQuiltsRequired = true)
        {
            try
            {
                var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                if (userMapping == null)
                {
                    _baseViewModel.ChangeState("User's location not available.", HttpStatusCode.BadRequest);
                    return null;
                }

                var orderwithquilts = (userType == 4) ? (
                                                          _dbContext.QuiltLocations.
                                                         Where(q => (parameters.QuiltStatusId == 0 || q.QuiltStatusId == parameters.QuiltStatusId)
                                                         && (parameters.LocationId == 0 || q.CurrentLocation.Id == parameters.LocationId) &&
                                                         q.Order.OrderNumber == orderNumber && !q.Order.isDeleted 
                                                         //&& q.Order.OrderStatusId != 4 
                                                         && ((q.CurrentLocation != null && q.CurrentLocation.Id == userMapping.Location.Id) ||
                    (q.CurrentLocation == null && q.Shipment != null && q.Shipment.DestinationId == userMapping.Location.Id
                   )
                    ) && !q.isDeleted && q.Active && q.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") &&
                                                         q.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? ""))
                                                         ).AsQueryable()

                                         :
                                       (_dbContext.QuiltLocations.
                                       Where(q => (parameters.QuiltStatusId == 0 || q.QuiltStatusId == parameters.QuiltStatusId)
                                       && (parameters.LocationId == 0 || q.CurrentLocation.Id == parameters.LocationId) &&
                                       q.Order.OrderNumber == orderNumber && !q.Order.isDeleted 
                                       //&& q.Order.OrderStatusId != 4 
                                       &&
                                       !q.isDeleted && q.Active && q.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") &&
                                       q.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "")))
                                       .AsQueryable();


                if (parameters.ShipDate != null)
                {
                    orderwithquilts = orderwithquilts.Where(i => i.Shipment != null && i.Shipment.ShipmentDetails != null && i.Shipment.ShipmentDetails.Any(m => m.QuiltId == i.QuiltId && m.ShipDate.HasValue && m.ShipDate.Value.Date == parameters.ShipDate)).AsQueryable();
                }
                if (parameters.ReceiveDate != null)
                {
                    orderwithquilts = orderwithquilts.Where(i => i.Shipment != null && i.Shipment.ShipmentDetails != null && i.Shipment.ShipmentDetails.Any(m => m.QuiltId == i.QuiltId && m.ReceiveDate.HasValue && m.ReceiveDate.Value.Date == parameters.ReceiveDate)).AsQueryable();
                }
                if (!allQuiltsRequired)
                    parameters.PageSize = 2;
                var pagedList = PagedList<QuiltLocation>.ToPagedQueryable(orderwithquilts, parameters.PageNumber, parameters.PageSize);
                IList<InventoryViewModel> inventory = _mapper.Map<List<InventoryViewModel>>(pagedList);

                var leasedPagedList = new PagedList<InventoryViewModel>(inventory, orderwithquilts.Count(), pagedList.PageNumber, pagedList.PageSize);
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return leasedPagedList;
            }
            catch (Exception ex)
            {
                return null;
            }
            //return _baseViewModel;
        }
        //public async Task<PagedList<InventoryViewModel>> GetInventoryDetailsByOrderNumber(InventoryDetailsFilterParameters parameters, int orderId, int userId, int userType, bool allQuiltsRequired = true)
        //{
        //    try
        //    {
        //        var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
        //        if (userMapping == null)
        //        {
        //            _baseViewModel.ChangeState("User's location not available.", HttpStatusCode.BadRequest);
        //            return null;
        //        }
        //        var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId && !o.isDeleted);
        //        if (order == null)
        //        {
        //            _baseViewModel.ChangeState("Order not found.", HttpStatusCode.BadRequest);
        //            return null;
        //        }
        //        List<int> custIds = new List<int>() { order.CustomerId };
        //        List<int> locationIds = new List<int>();
        //        if (parameters.LocationId > 0)
        //        {
        //            locationIds.Add(parameters.LocationId);
        //        }
        //        if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locationIds))
        //        {
        //            return null;
        //        }
        //        var orderwithquilts = (userType == 4) ? (from o in _dbContext.Orders
        //                                                 join q in _dbContext.QuiltLocations on o.Id equals q.Order.Id
        //                                                 where (parameters.QuiltStatusId == 0 || q.QuiltStatusId == parameters.QuiltStatusId)
        //                                                 && (parameters.LocationId == 0 || q.CurrentLocation.Id == parameters.LocationId) &&
        //                                                 o.Id == orderId && !o.isDeleted 
        //                                                 //&& o.OrderStatusId != 4 
        //                                                 && ((q.CurrentLocation != null && q.CurrentLocation.Id == userMapping.Location.Id) ||
        //            (q.CurrentLocation == null && q.Shipment != null && q.Shipment.DestinationId == userMapping.Location.Id)
        //            ) && !q.isDeleted && q.Active && q.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") &&
        //                                                 q.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "")
        //                                                 select new
        //                                                 {
        //                                                     order = o,
        //                                                     quilt = q,
        //                                                     shipmentdetails = q.Shipment != null ? q.Shipment.ShipmentDetails.FirstOrDefault(m => m.Quilt.Id == q.Quilt.Id) : null
        //                                                 }).ToList()
        //                                 :
        //                               (from o in _dbContext.Orders
        //                                join q in _dbContext.QuiltLocations on o.Id equals q.Order.Id
        //                                where (parameters.QuiltStatusId == 0 || q.QuiltStatusId == parameters.QuiltStatusId)
        //                                && (parameters.LocationId == 0 || q.CurrentLocation.Id == parameters.LocationId) &&
        //                                o.Id == orderId && !o.isDeleted 
        //                                //&& o.OrderStatusId != 4 
        //                                &&
        //                                !q.isDeleted && q.Active && q.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") &&
        //                                q.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "")
        //                                select new
        //                                {
        //                                    order = o,
        //                                    quilt = q,
        //                                    shipmentdetails = q.Shipment != null ? q.Shipment.ShipmentDetails.FirstOrDefault(m => m.Quilt.Id == q.Quilt.Id) : null
        //                                }).ToList();
        //        //if (userType == 4)
        //        //{
        //        //    orderwithquilts = orderwithquilts.Where(m => m.order.OrderStatusId != 3 &&
        //        //    ((m.quilt.CurrentLocation != null && m.quilt.CurrentLocation.Id == userMapping.Location.Id) ||
        //        //    (m.quilt.CurrentLocation == null && m.quilt.Shipment != null && m.quilt.Shipment.DestinationId == userMapping.Location.Id)
        //        //    )).ToList();
        //        //}
        //        if (parameters.ShipDate != null)
        //        {
        //            orderwithquilts = orderwithquilts.Where(i => i.shipmentdetails != null && i.shipmentdetails.ShipDate.HasValue && i.shipmentdetails.ShipDate.Value.Date == parameters.ShipDate).ToList();
        //        }
        //        if (parameters.ReceiveDate != null)
        //        {
        //            orderwithquilts = orderwithquilts.Where(i => i.shipmentdetails != null && i.shipmentdetails.ReceiveDate.HasValue && i.shipmentdetails.ReceiveDate.Value.Date == parameters.ReceiveDate).ToList();
        //        }
        //        var pagedList = PagedList<dynamic>.ToPagedList(orderwithquilts, parameters.PageNumber, parameters.PageSize);
        //        IList<InventoryViewModel> inventory = new List<InventoryViewModel>();
        //        int count = 0;
        //        foreach (var item in pagedList)
        //        {
        //            InventoryViewModel model = new InventoryViewModel();
        //            model.QuiltSerialNumber = (item.quilt.Quilt != null) ? item.quilt.Quilt.SerialNumber : "";
        //            model.QuiltStatusId = item.quilt.QuiltStatusId;
        //            model.QuiltStatus = item.quilt.QuiltStatus?.Status;
        //            model.LocationId = (item.quilt.CurrentLocation != null) ? item.quilt.CurrentLocation.Id : 0;
        //            model.Location = (item.quilt.CurrentLocation != null) ? item.quilt.CurrentLocation.Name : "";
        //            model.PalletNumber = (item.quilt.Quilt != null) ? (item.quilt.Quilt.Pallet != null) ? item.quilt.Quilt.Pallet.SerialNumber : "" : "";

        //            if (item.shipmentdetails != null)
        //            {
        //                model.ShipDate = item.shipmentdetails.ShipDate;
        //                model.ReceiveDate = item.shipmentdetails.ReceiveDate;
        //            }
        //            inventory.Add(model);
        //            count++;
        //            if (allQuiltsRequired == false && count >= 2)
        //            {
        //                break;
        //            }

        //            //inventory.Add(model);
        //        }
        //        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
        //        var leasedPagedList = new PagedList<InventoryViewModel>(inventory, orderwithquilts.Count(), pagedList.PageNumber, pagedList.PageSize);
        //        return leasedPagedList;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
        //        _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
        //        return null;
        //    }
        //} 

        //----------------Working Sorting Funcnality 
        public async Task<PagedList<InventoryViewModel>> GetInventoryDetailsByOrderNumber(InventoryDetailsFilterParameters parameters,int orderId,int userId,int userType,bool allQuiltsRequired = true)
        {
            try
            {
                // -----------------------------
                // 1. USER VALIDATION
                // -----------------------------
                var userMapping = _dbContext.UserMappings
                    .FirstOrDefault(u => u.User.Id == userId);

                if (userMapping == null)
                {
                    _baseViewModel.ChangeState("User's location not available.", HttpStatusCode.BadRequest);
                    return null;
                }

                var order = await _dbContext.Orders
                    .FirstOrDefaultAsync(o => o.Id == orderId && !o.isDeleted);

                if (order == null)
                {
                    _baseViewModel.ChangeState("Order not found.", HttpStatusCode.BadRequest);
                    return null;
                }

                List<int> custIds = new() { order.CustomerId };
                List<int> locationIds = new();

                if (parameters.LocationId > 0)
                {
                    locationIds.Add(parameters.LocationId);
                }

                if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locationIds))
                {
                    return null;
                }

                // -----------------------------
                // 2. EF QUERY (NO PROJECTION)
                // -----------------------------
                var efQuery = _dbContext.QuiltLocations
                    .Include(q => q.Order)
                    .Include(q => q.CurrentLocation)
                    .Include(q => q.Shipment).ThenInclude(s => s.ShipmentDetails)
                    .Include(q => q.Quilt).ThenInclude(qt => qt.Pallet)
                    .Where(q =>
                        q.OrderId == orderId &&
                        q.Active &&
                        !q.isDeleted &&
                        q.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") &&
                        q.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "") &&
                        (parameters.QuiltStatusId == 0 || q.QuiltStatusId == parameters.QuiltStatusId) &&
                        (parameters.LocationId == 0 || q.LocationId == parameters.LocationId)
                    )
                    .ToList(); // BREAK EF HERE

                // -----------------------------
                // 3. APPLY USER TYPE RESTRICTION
                // -----------------------------
                if (userType == 4) // CustomerManager / CustomerUser
                {
                    efQuery = efQuery.Where(q =>
                        (q.CurrentLocation != null && q.CurrentLocation.Id == userMapping.Location.Id) ||
                        (q.CurrentLocation == null &&
                         q.Shipment != null &&
                         q.Shipment.DestinationId == userMapping.Location.Id)
                    ).ToList();
                }

                // -----------------------------
                // 4. IN-MEMORY PROJECTION
                // -----------------------------
                var query = efQuery
                    .Select(q => new
                    {
                        SerialNumber = q.Quilt.SerialNumber,
                        Status = q.QuiltStatus,
                        LocationId = q.LocationId ?? 0,
                        LocationName = q.CurrentLocation?.Name ?? "",
                        PalletNumber = q.Quilt.Pallet?.SerialNumber ?? "",
                        ShipmentDetailsList = q.Shipment?.ShipmentDetails?.ToList() ?? new List<ShipmentDetail>()
                    })
                    .AsQueryable();

                // -----------------------------
                // 5. SHIP/RECEIVE DATE FILTERS
                // -----------------------------
                if (parameters.ShipDate.HasValue)
                {
                    var d = parameters.ShipDate.Value.Date;
                    query = query.Where(x =>
                        x.ShipmentDetailsList.Any(s => s.ShipDate.HasValue && s.ShipDate.Value.Date == d));
                }

                if (parameters.ReceiveDate.HasValue)
                {
                    var d = parameters.ReceiveDate.Value.Date;
                    query = query.Where(x =>
                        x.ShipmentDetailsList.Any(s => s.ReceiveDate.HasValue && s.ReceiveDate.Value.Date == d));
                }

                // -----------------------------
                // 6. SORTING 
                // -----------------------------
                if (!string.IsNullOrEmpty(parameters.SortByColumn))
                {
                    string col = parameters.SortByColumn.ToLower();
                    bool desc = parameters.SortDescendingOrder;

                    query = col switch
                    {
                        "serialnumber" => desc ?
                            query.OrderByDescending(x => x.SerialNumber) :
                            query.OrderBy(x => x.SerialNumber),

                        "location" => desc ?
                            query.OrderByDescending(x => x.LocationName) :
                            query.OrderBy(x => x.LocationName),

                        "shipdate" => desc ?
                            query.OrderByDescending(x =>
                                x.ShipmentDetailsList.OrderByDescending(s => s.ShipDate)
                                                     .Select(s => s.ShipDate).FirstOrDefault()) :
                            query.OrderBy(x =>
                                x.ShipmentDetailsList.OrderBy(s => s.ShipDate)
                                                     .Select(s => s.ShipDate).FirstOrDefault()),

                        "receivedate" => desc ?
                            query.OrderByDescending(x =>
                                x.ShipmentDetailsList.OrderByDescending(s => s.ReceiveDate)
                                                     .Select(s => s.ReceiveDate).FirstOrDefault()) :
                            query.OrderBy(x =>
                                x.ShipmentDetailsList.OrderBy(s => s.ReceiveDate)
                                                     .Select(s => s.ReceiveDate).FirstOrDefault()),

                        _ => query
                    };
                }

                // -----------------------------
                // 7. PAGING (SAME AS SERVICE 1)
                // -----------------------------
                int totalCount = query.Count();
                int pageSize = parameters.PageSize;

                var pageItems = query
                    .Skip((parameters.PageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // -----------------------------
                // 8. MAP TO INVENTORY VIEWMODEL
                // -----------------------------
                var result = pageItems.Select(item =>
                {
                    var shipment = item.ShipmentDetailsList
                        .OrderByDescending(s => s.Id)
                        .FirstOrDefault();

                    return new InventoryViewModel
                    {
                        QuiltSerialNumber = item.SerialNumber,
                        QuiltStatusId = item.Status.Id,
                        QuiltStatus = item.Status.Status,
                        LocationId = item.LocationId,
                        Location = item.LocationName,
                        PalletNumber = item.PalletNumber,
                        ShipDate = shipment?.ShipDate,
                        ReceiveDate = shipment?.ReceiveDate
                    };
                }).ToList();

                // -----------------------------
                // 9. RETURN PAGED RESULT
                // -----------------------------
                return new PagedList<InventoryViewModel>(
                    result,
                    totalCount,
                    parameters.PageNumber,
                    pageSize
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }
        public async Task<IEnumerable<InventoryViewModel>> GetInventoryDetailsByOrderNumberForLocationUser(InventoryDetailsFilterParameters parameters, string orderNumber, int userId, bool allQuiltsRequired = true)
        {
            try
            {
                var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.OrderNumber == orderNumber && !o.isDeleted);
                if (order == null)
                {
                    _baseViewModel.ChangeState("Order not found.", HttpStatusCode.BadRequest);
                    return null;
                }
                var quiltLocations = _dbContext.QuiltLocations.Where(q => q.Order.Id == order.Id && q.QuiltStatusId != 3 && !q.isDeleted && q.Active && q.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") && q.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "")).ToList();
                var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                if (userMapping == null)
                {
                    _baseViewModel.ChangeState("User's location not available.", HttpStatusCode.BadRequest);
                    return null;
                }
                var locationForUser = userMapping?.Location;
                //var palletMappings = _dbContext.PalletMappings.Where(p => p.Order.Id == order.Id && !p.isDeleted).ToList();
                //var shipment = _dbContext.Shipments.FirstOrDefault(s => s.Order.Id == order.Id && (s.Source == location || s.Destination == location) && !s.isDeleted);
                if (parameters.QuiltStatusId > 0)
                    quiltLocations = quiltLocations.Where(q => q.QuiltStatusId == parameters.QuiltStatusId).ToList();
                if (parameters.LocationId > 0)
                    quiltLocations = quiltLocations.Where(q => q.CurrentLocation.Id == parameters.LocationId).ToList();
                IList<InventoryViewModel> inventory = new List<InventoryViewModel>();
                int count = 0;
                foreach (var quilt in quiltLocations)
                {

                    InventoryViewModel model = new InventoryViewModel();
                    model.QuiltSerialNumber = (quilt.Quilt != null) ? quilt.Quilt.SerialNumber : "";
                    model.QuiltStatusId = quilt.QuiltStatusId;
                    //var quiltStatus = _dbContext.QuiltStatuses.FirstOrDefault(q => q.Id == quilt.QuiltStatusId);
                    //model.QuiltStatus = (quiltStatus != null) ? quiltStatus.Status : "";
                    model.QuiltStatus = quilt.QuiltStatus?.Status;
                    model.LocationId = (quilt.CurrentLocation != null) ? quilt.CurrentLocation.Id : 0;
                    model.Location = (quilt.CurrentLocation != null) ? quilt.CurrentLocation.Name : "";
                    model.PalletNumber = (quilt.Quilt != null) ? (quilt.Quilt.Pallet != null) ? quilt.Quilt.Pallet.SerialNumber : "" : "";
                    //var shipmentDates = shipment?.ShipmentDetails?.OrderByDescending(s => s.ShipDate);
                    //var receiveDates = shipment?.ShipmentDetails?.OrderByDescending(s => s.ReceiveDate);
                    //var shipment = _dbContext.Shipments.FirstOrDefault(s => s.Id == quilt.ShipmentId && (s.SourceId == locationForUser.Id || s.DestinationId == locationForUser.Id) && !s.isDeleted);
                    //if (shipment != null)
                    //{
                    var shipmentDetail = quilt.Shipment?.ShipmentDetails?.FirstOrDefault(s => s.Quilt.Id == quilt.Quilt?.Id);
                    //model.ShipDate = (shipmentDates?.Count() > 0) ? shipmentDates.First().ShipDate : null;
                    //model.ReceiveDate = (receiveDates?.Count() > 0) ? receiveDates.First().ReceiveDate : null;
                    model.ShipDate = (shipmentDetail != null) ? shipmentDetail.ShipDate : null;
                    model.ReceiveDate = (shipmentDetail != null) ? shipmentDetail.ReceiveDate : null;
                    //model.ShipDate = (quilt.QuiltStatusId == 1) ? (shipment != null) ? shipment.UpdatedDate : null : quilt.UpdatedDate;
                    //model.ReceiveDate = (quilt.QuiltStatusId == 1) ? quilt.UpdatedDate : null;
                    //}
                    model.TotalRecords = quiltLocations.Count();
                    inventory.Add(model);
                    count++;
                    if (allQuiltsRequired == false && count >= 2)
                    {
                        break;
                    }

                }
                if (parameters.ShipDate != null)
                {
                    inventory = inventory.Where(i => i.ShipDate == parameters.ShipDate).ToList();
                }
                if (parameters.ReceiveDate != null)
                {
                    inventory = inventory.Where(i => i.ReceiveDate == parameters.ReceiveDate).ToList();
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return inventory;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }
        //public async Task<PagedList<InventoryViewModel>> GetInventoryDetailsByOrderNumberForMasterAdmin(InventoryDetailsFilterParameters parameters, int orderId, string role, int userId, bool allQuiltsRequired = true)
        //{
        //    try
        //    {
        //        var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
        //        List<int> custId = new();
        //        if ((role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser) && userMapping != null)
        //        {
        //            custId = _dbContext.Customers.Where(c => c.Company.Id == userMapping.RegionId && c.Active && !c.isDeleted).Select(c => c.Id).ToList();
        //        }
        //        var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId && !o.isDeleted);
        //        if (order == null)
        //        {
        //            _baseViewModel.ChangeState("Order not found.", HttpStatusCode.BadRequest);
        //            return null;
        //        }
        //        List<int> custIds = new List<int>() { order.CustomerId };
        //        List<int> locationIds = new List<int>();
        //        if (parameters.LocationId > 0)
        //        {
        //            //var location = _dbContext.Locations.FirstOrDefault(l => l.Id == parameters.LocationId && !l.isDeleted && l.Active && l.LocationTypeId != (int)LocationTypeEnum.ServiceCenterLocation);
        //            //if (location != null)
        //            //{
        //            locationIds.Add(parameters.LocationId);
        //            //}
        //        }
        //        if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locationIds))
        //        {
        //            return null;
        //        }
        //        //var quiltMappingWithlocation = (from qt in _dbContext.QuiltMappings.Include(m => m.Quilt).Include(m => m.Quilt.Pallet).Include(m => m.Order)
        //        //                                join
        //        //                             ql in _dbContext.QuiltLocations on qt.Quilt.Id equals ql.Quilt.Id
        //        //                                join
        //        //                             sd in _dbContext.Shipments.Include(m => m.ShipmentDetails) on qt.ShipmentId equals sd.Id into sd_jointable
        //        //                                from s in sd_jointable.DefaultIfEmpty()
        //        //                                where qt.Order == order && ql.Order == order && !qt.isDeleted && qt.Active && qt.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") && (custId.Count == 0 || custId.Contains(s.CustomerId) || custId.Contains(qt.Order.CustomerId))
        //        //                                && qt.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "") && !ql.isDeleted && ql.Active
        //        //                                && (parameters.QuiltStatusId == 0 || qt.QuiltStatusId == parameters.QuiltStatusId)
        //        //                                && (parameters.LocationId == 0 || ql.CurrentLocation.Id == parameters.LocationId)
        //        //                                select new
        //        //                                {
        //        //                                    quiltMapping = qt,
        //        //                                    quiltLocation = ql,
        //        //                                    shipmentdetails = s != null ? s.ShipmentDetails.FirstOrDefault(m => m.Quilt.Id == qt.Quilt.Id) : null
        //        //                                }).ToList();

        //        var quiltMappingWithlocation = _dbContext.QuiltLocations.Include(m => m.Order).Include(m => m.CurrentLocation).Include(m => m.Shipment).ThenInclude(m => m.ShipmentDetails)
        //            .Include(m => m.Quilt).ThenInclude(m => m.Pallet).Where(
        //                m => m.OrderId == orderId && m.Active && !m.isDeleted && m.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "")
        //                && m.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "")
        //                && (custId.Count == 0 || custId.Contains(m.Order.CustomerId))
        //                                        && (parameters.QuiltStatusId == 0 || m.QuiltStatusId == parameters.QuiltStatusId)
        //                                        && (parameters.LocationId == 0 || m.LocationId == parameters.LocationId)
        //            ).Select(m => new
        //            {
        //                SerialNumber = m.Quilt.SerialNumber,
        //                Status = m.QuiltStatus,
        //                LocationId = m.LocationId ?? 0,
        //                LocationName = m.CurrentLocation != null ? m.CurrentLocation.Name : "",
        //                PalletNumber = m.Quilt.PalletId.HasValue ? m.Quilt.Pallet.SerialNumber : "",
        //                shipmentdetails = m.Shipment != null && m.Shipment.ShipmentDetails != null ? m.Shipment.ShipmentDetails.FirstOrDefault(k => k.QuiltId == m.QuiltId) : null
        //            }
        //            ).AsQueryable();

        //        //(from qt in _dbContext.QuiltMappings.Include(m => m.Quilt).Include(m => m.Quilt.Pallet).Include(m => m.Order)
        //        //                            join
        //        //                         ql in _dbContext.QuiltLocations on qt.Quilt.Id equals ql.Quilt.Id
        //        //                            join
        //        //                         sd in _dbContext.Shipments.Include(m => m.ShipmentDetails) on qt.ShipmentId equals sd.Id into sd_jointable
        //        //                            from s in sd_jointable.DefaultIfEmpty()
        //        //                            where qt.Order == order && ql.Order == order && !qt.isDeleted && qt.Active && qt.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") && (custId.Count == 0 || custId.Contains(s.CustomerId) || custId.Contains(qt.Order.CustomerId))
        //        //                            && qt.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "") && !ql.isDeleted && ql.Active
        //        //                            && (parameters.QuiltStatusId == 0 || qt.QuiltStatusId == parameters.QuiltStatusId)
        //        //                            && (parameters.LocationId == 0 || ql.CurrentLocation.Id == parameters.LocationId)
        //        //                            select new
        //        //                            {
        //        //                                quiltMapping = qt,
        //        //                                quiltLocation = ql,
        //        //                                shipmentdetails = s != null ? s.ShipmentDetails.FirstOrDefault(m => m.Quilt.Id == qt.Quilt.Id) : null
        //        //                            }).ToList();

        //        //if (parameters.ShipDate != null)
        //        //{
        //        //    quiltMappingWithlocation = quiltMappingWithlocation.Where(i => i.shipmentdetails != null && i.shipmentdetails.ShipDate.HasValue && i.shipmentdetails.ShipDate.Value.Date == parameters.ShipDate).AsQueryable();
        //        //}
        //        //if (parameters.ReceiveDate != null)
        //        //{
        //        //    quiltMappingWithlocation = quiltMappingWithlocation.Where(i => i.shipmentdetails != null && i.shipmentdetails.ReceiveDate.HasValue && i.shipmentdetails.ReceiveDate.Value.Date == parameters.ReceiveDate).AsQueryable();
        //        //}

        //        if (parameters.ShipDate.HasValue)
        //        {
        //            quiltMappingWithlocation = quiltMappingWithlocation.Where(i => i.shipmentdetails.ShipDate != null &&
        //                                     i.shipmentdetails.ShipDate.Value.Date == parameters.ShipDate.Value.Date);
        //        }

        //        if (parameters.ReceiveDate.HasValue)
        //        {
        //            quiltMappingWithlocation = quiltMappingWithlocation.Where(i => i.shipmentdetails.ReceiveDate != null &&
        //                                     i.shipmentdetails.ReceiveDate.Value.Date == parameters.ReceiveDate.Value.Date);
        //        }

        //        //if (!string.IsNullOrEmpty(parameters.SortByColumn))
        //        //{
        //        //    switch (parameters.SortByColumn.ToLower())
        //        //    {
        //        //        case "serialnumber":
        //        //            quiltMappingWithlocation = (parameters.SortDescendingOrder) ? quiltMappingWithlocation.OrderByDescending(c => c.SerialNumber).AsQueryable() : quiltMappingWithlocation.OrderBy(c => c.SerialNumber).AsQueryable();
        //        //            break;
        //        //        //case "quiltstatus":
        //        //        //    quiltMappingWithlocation = (parameters.SortDescendingOrder) ? quiltMappingWithlocation.OrderByDescending(c => c.quiltMapping.q).ToList() : quiltMappingWithlocation.OrderBy(c => c.quiltMapping.Quilt.SerialNumber).ToList();
        //        //        //    break;
        //        //        case "location":
        //        //            quiltMappingWithlocation = (parameters.SortDescendingOrder) ? quiltMappingWithlocation.OrderByDescending(c => c.LocationName).AsQueryable() : quiltMappingWithlocation.OrderBy(c => c.LocationName).AsQueryable();
        //        //            break;
        //        //        case "shipdate":
        //        //            quiltMappingWithlocation = (parameters.SortDescendingOrder)
        //        //                ? quiltMappingWithlocation
        //        //                    .OrderByDescending(c => c.shipmentdetails == null)
        //        //                    .ThenByDescending(c => c.shipmentdetails!.ShipDate)
        //        //                : quiltMappingWithlocation
        //        //                    .OrderBy(c => c.shipmentdetails == null)
        //        //                    .ThenBy(c => c.shipmentdetails!.ShipDate);
        //        //            break;

        //        //        case "receivedate":
        //        //            quiltMappingWithlocation = (parameters.SortDescendingOrder)
        //        //                ? quiltMappingWithlocation
        //        //                    .OrderByDescending(c => c.shipmentdetails == null)
        //        //                    .ThenByDescending(c => c.shipmentdetails!.ReceiveDate)
        //        //                : quiltMappingWithlocation
        //        //                    .OrderBy(c => c.shipmentdetails == null)
        //        //                    .ThenBy(c => c.shipmentdetails!.ReceiveDate);
        //        //            break;


        //        //        default:
        //        //            quiltMappingWithlocation = (parameters.SortDescendingOrder) ? quiltMappingWithlocation.OrderByDescending(c => c.SerialNumber).AsQueryable() : quiltMappingWithlocation.OrderBy(c => c.SerialNumber).AsQueryable();
        //        //            break;
        //        //    }
        //        //}

        //        if (!string.IsNullOrEmpty(parameters.SortByColumn))
        //        {
        //            string col = parameters.SortByColumn.ToLower();
        //            bool desc = parameters.SortDescendingOrder;

        //            quiltMappingWithlocation = col switch
        //            {
        //                "serialnumber" => desc
        //                    ? quiltMappingWithlocation.OrderByDescending(c => c.SerialNumber)
        //                    : quiltMappingWithlocation.OrderBy(c => c.SerialNumber),

        //                "location" => desc
        //                    ? quiltMappingWithlocation.OrderByDescending(c => c.LocationName)
        //                    : quiltMappingWithlocation.OrderBy(c => c.LocationName),

        //                "shipdate" => desc
        //                    ? quiltMappingWithlocation.OrderByDescending(c => c.shipmentdetails != null ? c.shipmentdetails.ShipDate : null)
        //                    : quiltMappingWithlocation.OrderBy(c => c.shipmentdetails != null ? c.shipmentdetails.ShipDate : null),

        //                "receivedate" => desc
        //                    ? quiltMappingWithlocation.OrderByDescending(c => c.shipmentdetails != null ? c.shipmentdetails.ReceiveDate : null)
        //                    : quiltMappingWithlocation.OrderBy(c => c.shipmentdetails != null ? c.shipmentdetails.ReceiveDate : null),

        //                _ => quiltMappingWithlocation
        //            };
        //        }


        //        int count = 0;
        //        IList<InventoryViewModel> inventory = new List<InventoryViewModel>();

        //        var pagedList = PagedList<dynamic>.ToPagedQueryable(quiltMappingWithlocation, parameters.PageNumber, !allQuiltsRequired ? 2 : parameters.PageSize);
        //        var items = pagedList.ToList();
        //        //var statues = _dbContext.QuiltStatuses.ToList();
        //        foreach (var item in items)
        //        {
        //            InventoryViewModel model = new InventoryViewModel();
        //            // var shipment = _dbContext.Shipments.FirstOrDefault(s => s.Id == quilt.ShipmentId && !s.isDeleted);
        //            model.QuiltSerialNumber = item.SerialNumber;
        //            model.QuiltStatusId = item.Status.Id;
        //            int statusId = (int)item.Status.Id;
        //            //int.TryParse(item.quiltMapping.QuiltStatusId, out statusId);
        //            //var quiltStatus = statues.FirstOrDefault(q => q.Id == statusId);
        //            model.QuiltStatus = (item.Status != null) ? item.Status.Status : "";
        //            model.LocationId = item.LocationId;
        //            model.Location = item.LocationName;
        //            model.PalletNumber = item.PalletNumber;
        //            //model.LocationId = (item.quiltLocation.CurrentLocation != null) ? item.quiltLocation.CurrentLocation.Id : 0;
        //            //model.Location = (item.quiltLocation.CurrentLocation != null) ? item.quiltLocation.CurrentLocation.Name : "";
        //            //model.PalletNumber = (item.quiltMapping.Quilt.Pallet != null) ? item.quiltMapping.Quilt.Pallet.SerialNumber : "";
        //            if (item.shipmentdetails != null)
        //            {
        //                model.ShipDate = item.shipmentdetails.ShipDate;
        //                model.ReceiveDate = item.shipmentdetails.ReceiveDate;
        //            }
        //            inventory.Add(model);
        //            count++;
        //            if (allQuiltsRequired == false && count >= 2)
        //            {
        //                break;
        //            }
        //        }

        //        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
        //        var leasedPagedList = new PagedList<InventoryViewModel>(inventory, quiltMappingWithlocation.Count(), pagedList.PageNumber, pagedList.PageSize);
        //        return leasedPagedList;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("👉 BACKEND ERROR");
        //        Console.WriteLine("Message: " + ex.Message);
        //        Console.WriteLine("Inner: " + ex.InnerException?.Message);
        //        Console.WriteLine("StackTrace: " + ex.StackTrace);
        //        Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
        //        _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
        //        return null;
        //    }
        //}

        //Working code for Sorting-------------------
        public async Task<PagedList<InventoryViewModel>> GetInventoryDetailsByOrderNumberForMasterAdmin(InventoryDetailsFilterParameters parameters,int orderId,string role,int userId,bool allQuiltsRequired = true)
        {
            try
            {
                // -----------------------------
                // 1. SECURITY + VALIDATION
                // -----------------------------
                var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                List<int> custId = new();

                if ((role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser) && userMapping != null)
                {
                    custId = _dbContext.Customers
                        .Where(c => c.Company.Id == userMapping.RegionId && c.Active && !c.isDeleted)
                        .Select(c => c.Id)
                        .ToList();
                }

                var order = await _dbContext.Orders
                    .FirstOrDefaultAsync(o => o.Id == orderId && !o.isDeleted);

                if (order == null)
                {
                    _baseViewModel.ChangeState("Order not found.", HttpStatusCode.BadRequest);
                    return null;
                }

                List<int> custIds = new() { order.CustomerId };
                List<int> locationIds = new();

                if (parameters.LocationId > 0)
                {
                    locationIds.Add(parameters.LocationId);
                }

                if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locationIds))
                {
                    return null;
                }

                // ----------------------------------------------------------
                // 2. RUN EF QUERY WITHOUT PROJECTION (to avoid translation)
                // ----------------------------------------------------------
                var efQuery = _dbContext.QuiltLocations
                    .Include(m => m.Order)
                    .Include(m => m.CurrentLocation)
                    .Include(m => m.Shipment).ThenInclude(m => m.ShipmentDetails)
                    .Include(m => m.Quilt).ThenInclude(m => m.Pallet)
                    .Where(m =>
                        m.OrderId == orderId &&
                        m.Active &&
                        !m.isDeleted &&
                        m.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") &&
                        m.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "") &&
                        (custId.Count == 0 || custId.Contains(m.Order.CustomerId)) &&
                        (parameters.QuiltStatusId == 0 || m.QuiltStatusId == parameters.QuiltStatusId) &&
                        (parameters.LocationId == 0 || m.LocationId == parameters.LocationId))
                    .ToList(); 

                // ----------------------------------------------------------
                // 3. PROJECT IN MEMORY (EF no longer involved)
                // ----------------------------------------------------------
                var query = efQuery
                    .Select(m => new
                    {
                        SerialNumber = m.Quilt.SerialNumber,
                        Status = m.QuiltStatus,
                        LocationId = m.LocationId ?? 0,
                        LocationName = m.CurrentLocation != null ? m.CurrentLocation.Name : "",
                        PalletNumber = m.Quilt.PalletId.HasValue ? m.Quilt.Pallet.SerialNumber : "",
                        ShipmentDetailsList = m.Shipment?.ShipmentDetails?.ToList() ?? new List<ShipmentDetail>()
                    })
                    .AsQueryable();

                // -----------------------------
                // 4. FILTER BY SHIP & RECEIVE DATE
                // -----------------------------
                if (parameters.ShipDate.HasValue)
                {
                    var date = parameters.ShipDate.Value.Date;
                    query = query.Where(x =>
                        x.ShipmentDetailsList.Any(s => s.ShipDate.HasValue && s.ShipDate.Value.Date == date));
                }

                if (parameters.ReceiveDate.HasValue)
                {
                    var date = parameters.ReceiveDate.Value.Date;
                    query = query.Where(x =>
                        x.ShipmentDetailsList.Any(s => s.ReceiveDate.HasValue && s.ReceiveDate.Value.Date == date));
                }

                // -----------------------------
                // 5. SORTING (NOW SAFE)
                // -----------------------------
                if (!string.IsNullOrEmpty(parameters.SortByColumn))
                {
                    bool desc = parameters.SortDescendingOrder;
                    string col = parameters.SortByColumn.ToLower();

                    query = col switch
                    {
                        "serialnumber" => desc
                            ? query.OrderByDescending(x => x.SerialNumber)
                            : query.OrderBy(x => x.SerialNumber),

                        "location" => desc
                            ? query.OrderByDescending(x => x.LocationName)
                            : query.OrderBy(x => x.LocationName),

                        "shipdate" => desc
                            ? query.OrderByDescending(x =>
                                x.ShipmentDetailsList.OrderByDescending(s => s.ShipDate)
                                                     .Select(s => s.ShipDate)
                                                     .FirstOrDefault())
                            : query.OrderBy(x =>
                                x.ShipmentDetailsList.OrderBy(s => s.ShipDate)
                                                     .Select(s => s.ShipDate)
                                                     .FirstOrDefault()),

                        "receivedate" => desc
                            ? query.OrderByDescending(x =>
                                x.ShipmentDetailsList.OrderByDescending(s => s.ReceiveDate)
                                                     .Select(s => s.ReceiveDate)
                                                     .FirstOrDefault())
                            : query.OrderBy(x =>
                                x.ShipmentDetailsList.OrderBy(s => s.ReceiveDate)
                                                     .Select(s => s.ReceiveDate)
                                                     .FirstOrDefault()),

                        _ => query
                    };
                }

                // -----------------------------
                // 6. PAGING (MANUAL — avoids EF issues)
                // -----------------------------
                int totalCount = query.Count();
                int pageSize = !allQuiltsRequired ? 2 : parameters.PageSize;

                var pageItems = query
                    .Skip((parameters.PageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // -----------------------------
                // 7. MAP TO VIEWMODEL
                // -----------------------------
                List<InventoryViewModel> result = new();

                foreach (var item in pageItems)
                {
                    var model = new InventoryViewModel
                    {
                        QuiltSerialNumber = item.SerialNumber,
                        QuiltStatusId = item.Status.Id,
                        QuiltStatus = item.Status.Status,
                        LocationId = item.LocationId,
                        Location = item.LocationName,
                        PalletNumber = item.PalletNumber
                    };

                    var shipment = item.ShipmentDetailsList
                        .OrderByDescending(s => s.Id)
                        .FirstOrDefault();

                    model.ShipDate = shipment?.ShipDate;
                    model.ReceiveDate = shipment?.ReceiveDate;

                    result.Add(model);
                }

                // -----------------------------
                // 8. RETURN FINAL PAGED RESULT
                // -----------------------------
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);

                return new PagedList<InventoryViewModel>(
                    result,
                    totalCount,
                    parameters.PageNumber,
                    pageSize
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("👉 BACKEND ERROR");
                Console.WriteLine("Message: " + ex.Message);
                Console.WriteLine("Inner: " + ex.InnerException?.Message);
                Console.WriteLine("StackTrace: " + ex.StackTrace);

                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }


        public async Task<PagedList<InventoryViewModel>> GetInventoryDetailsByOrderNumberForConsignmentAdmin(InventoryDetailsFilterParameters parameters, int orderId, int userId, string role, bool allQuiltsRequired = true)
        {
            try
            {
                if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
                {
                    parameters.LocationId = (int)(_dbContext.UserMappings.Where(u => u.User.Id == userId).Select(c => c.LocationId).FirstOrDefault() ?? 0);
                }
                var order = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId && !o.isDeleted);
                if (order == null)
                {
                    _baseViewModel.ChangeState("Order not found.", HttpStatusCode.BadRequest);
                    return null;
                }
                List<int> custIds = new List<int>() { order.CustomerId };
                List<int> locationIds = new List<int>();
                if (parameters.LocationId > 0)
                {
                    locationIds.Add(parameters.LocationId);
                }
                if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locationIds))
                {
                    return null;
                }
                var quiltMappingWithlocation = (from ql in _dbContext.QuiltLocations
                                                join
                                                sd in _dbContext.Shipments.Include(m => m.ShipmentDetails) on ql.ShipmentId equals sd.Id into sd_jointable
                                                from s in sd_jointable.DefaultIfEmpty()
                                                where ql.Order == order && !ql.isDeleted && ql.Active && ql.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "")
                                                && ql.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "")
                                                && (parameters.QuiltStatusId == 0 || ql.QuiltStatusId == parameters.QuiltStatusId)
                                                && (parameters.LocationId == 0 || ql.CurrentLocation.Id == parameters.LocationId || s.SourceId == parameters.LocationId || s.DestinationId == parameters.LocationId)
                                                select new
                                                {
                                                    quiltLocation = ql,
                                                    shipmentdetails = s != null ? s.ShipmentDetails.FirstOrDefault(m => m.Quilt.Id == ql.Quilt.Id) : null
                                                }).ToList();

                if (parameters.ShipDate != null)
                {
                    quiltMappingWithlocation = quiltMappingWithlocation.Where(i => i.shipmentdetails != null && i.shipmentdetails.ShipDate.HasValue && i.shipmentdetails.ShipDate.Value.Date == parameters.ShipDate).ToList();
                }
                if (parameters.ReceiveDate != null)
                {
                    quiltMappingWithlocation = quiltMappingWithlocation.Where(i => i.shipmentdetails != null && i.shipmentdetails.ReceiveDate.HasValue && i.shipmentdetails.ReceiveDate.Value.Date == parameters.ReceiveDate).ToList();
                }
                if (!string.IsNullOrEmpty(parameters.SortByColumn))
                {
                    switch (parameters.SortByColumn.ToLower())
                    {
                        case "serialnumber":
                            quiltMappingWithlocation = (parameters.SortDescendingOrder) ? quiltMappingWithlocation.OrderByDescending(c => c.quiltLocation.Quilt.SerialNumber).ToList() : quiltMappingWithlocation.OrderBy(c => c.quiltLocation.Quilt.SerialNumber).ToList();
                            break;
                        //case "quiltstatus":
                        //    quiltMappingWithlocation = (parameters.SortDescendingOrder) ? quiltMappingWithlocation.OrderByDescending(c => c.quiltMapping.q).ToList() : quiltMappingWithlocation.OrderBy(c => c.quiltMapping.Quilt.SerialNumber).ToList();
                        //    break;
                        case "location":
                            quiltMappingWithlocation = (parameters.SortDescendingOrder) ? quiltMappingWithlocation.OrderByDescending(c => c.quiltLocation?.CurrentLocation?.Name).ToList() : quiltMappingWithlocation.OrderBy(c => c.quiltLocation?.CurrentLocation?.Name).ToList();
                            break;
                        case "shipdate":
                            quiltMappingWithlocation = (parameters.SortDescendingOrder) ? quiltMappingWithlocation.OrderByDescending(c => c.shipmentdetails?.ShipDate).ToList() : quiltMappingWithlocation.OrderBy(c => c.shipmentdetails?.ShipDate).ToList();
                            break;
                        case "receivedate":
                            quiltMappingWithlocation = (parameters.SortDescendingOrder) ? quiltMappingWithlocation.OrderByDescending(c => c.shipmentdetails?.ReceiveDate).ToList() : quiltMappingWithlocation.OrderBy(c => c.shipmentdetails?.ReceiveDate).ToList();
                            break;
                        default:
                            quiltMappingWithlocation = (parameters.SortDescendingOrder) ? quiltMappingWithlocation.OrderByDescending(c => c.quiltLocation.Quilt.SerialNumber).ToList() : quiltMappingWithlocation.OrderBy(c => c.quiltLocation.Quilt.SerialNumber).ToList();
                            break;
                    }
                }
                int count = 0;
                IList<InventoryViewModel> inventory = new List<InventoryViewModel>();
                var pagedList = PagedList<dynamic>.ToPagedList(quiltMappingWithlocation, parameters.PageNumber, parameters.PageSize);
                var statues = _dbContext.QuiltStatuses.ToList();
                foreach (var item in pagedList)
                {
                    InventoryViewModel model = new InventoryViewModel();
                    // var shipment = _dbContext.Shipments.FirstOrDefault(s => s.Id == quilt.ShipmentId && !s.isDeleted);
                    model.QuiltSerialNumber = item.quiltLocation.Quilt.SerialNumber;
                    model.QuiltStatusId = item.quiltLocation.QuiltStatusId;
                    int statusId = (int)item.quiltLocation.QuiltStatusId;
                    //int.TryParse(item.quiltMapping.QuiltStatusId, out statusId);
                    var quiltStatus = statues.FirstOrDefault(q => q.Id == statusId);
                    model.TransferOrderNumber = (item.quiltLocation.TransferOrder != null) ? item.quiltLocation.TransferOrder.OrderNumber : "";
                    model.QuiltStatus = (quiltStatus != null) ? quiltStatus.Status : "";
                    model.LocationId = (item.quiltLocation.CurrentLocation != null) ? item.quiltLocation.CurrentLocation.Id : 0;
                    model.Location = (item.quiltLocation.CurrentLocation != null) ? item.quiltLocation.CurrentLocation.Name : "";
                    model.PalletNumber = (item.quiltLocation.Quilt.Pallet != null) ? item.quiltLocation.Quilt.Pallet.SerialNumber : "";
                    if (item.shipmentdetails != null)
                    {
                        model.ShipDate = item.shipmentdetails.ShipDate;
                        model.ReceiveDate = item.shipmentdetails.ReceiveDate;
                    }
                    inventory.Add(model);
                    count++;
                    if (allQuiltsRequired == false && count >= 2)
                    {
                        break;
                    }
                }

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                var leasedPagedList = new PagedList<InventoryViewModel>(inventory, quiltMappingWithlocation.Count(), pagedList.PageNumber, pagedList.PageSize);
                return leasedPagedList;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<CompanyAdminLeasedModel> GetLeasedOrderDetailsForCompanyAdmin(InventoryListFilterParameters parameters, int custGroupId, int locationId)
        {
            try
            {
                List<int> customerIdsForCustGroup = new List<int>();
                List<int> custGroupIds = new() { custGroupId };
                if (custGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                }
                var customer
                    = _dbContext.Customers.Where(c => (custGroupId == 0 || customerIdsForCustGroup.Contains(c.Id)) && c.Active && !c.isDeleted).ToList();
                if (customer == null)
                {
                    _baseViewModel.ChangeState("Company not found.", HttpStatusCode.BadRequest);
                    return null;
                }
                List<int> custIds = new List<int>();
                List<int> locationIds = new List<int>();
                if (!string.IsNullOrEmpty(parameters.OrderNumber))
                {
                    var order = _dbContext.Orders.FirstOrDefault(o => o.OrderNumber == parameters.OrderNumber && !o.isDeleted && o.Active);
                    if (order != null)
                    {
                        custIds.Add(order.CustomerId);
                    }
                }
                if (parameters.LocationId > 0)
                {
                    locationIds.Add(parameters.LocationId);
                }
                if (!_parameterValidator.ValidateParameters(custGroupIds: custGroupIds, locatIds: locationIds))
                {
                    return null;
                }
                CompanyAdminLeasedModel inventories = new();
                List<InventoryForLeasedCAViewModel> inventory = new();

                var orderwithquilts = (customer != null && customer.Count > 0 && customer[0].SpecialCustomer) ?
                                        (from o in _dbContext.Orders
                                         join q in _dbContext.QuiltLocations on o.Id equals q.Order.Id
                                         where (parameters.QuiltStatusId == 0 || q.QuiltStatusId == parameters.QuiltStatusId) && q.CurrentLocation.LocationTypeId == (int)LocationTypeEnum.ServiceCenterLocation && q.Quilt.AssignedToCustomer == false && (q.Quilt.QuiltStatusId != (int)InventoryStatusEnum.Lost) && (parameters.LocationId == 0 || q.CurrentLocation.Id == locationId)
                                         && q.IsTransfer != true && (custGroupId == 0 || customerIdsForCustGroup.Contains(o.CustomerId)) && o.OrderTypeId == (int)OrderTypeEnum.Leased 
                                         //&& o.OrderStatusId != (int)OrderStatusEnum.Closed 
                                         && !o.isDeleted &&
                                         !q.isDeleted && !q.Active && q.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") &&
                                         q.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "")
                                         select new
                                         {
                                             order = o,
                                             quilt = q,
                                             shipmentdetails = q.Shipment != null ? q.Shipment.ShipmentDetails.FirstOrDefault(m => m.Quilt.Id == q.Quilt.Id) : null
                                         }).ToList() :
                                        (from o in _dbContext.Orders
                                         join q in _dbContext.QuiltLocations on o.Id equals q.Order.Id
                                         where (parameters.QuiltStatusId == 0 || q.QuiltStatusId == parameters.QuiltStatusId) && (parameters.LocationId == 0 || q.CurrentLocation.Id == locationId)
                                         && q.IsTransfer != true && (custGroupId == 0 || customerIdsForCustGroup.Contains(o.CustomerId)) && o.OrderTypeId == (int)OrderTypeEnum.Leased 
                                         //&& o.OrderStatusId != (int)OrderStatusEnum.Closed 
                                         && !o.isDeleted &&
                                         !q.isDeleted && q.Active && q.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") &&
                                         q.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "")
                                         select new
                                         {
                                             order = o,
                                             quilt = q,
                                             shipmentdetails = q.Shipment != null ? q.Shipment.ShipmentDetails.FirstOrDefault(m => m.Quilt.Id == q.Quilt.Id) : null
                                         }).ToList();


                if (orderwithquilts == null)
                {
                    _baseViewModel.ChangeState("Leased Order Not Found.", HttpStatusCode.BadRequest);
                    return null;
                }

                if (parameters.ShipDate != null)
                {
                    orderwithquilts = orderwithquilts.Where(i => i.shipmentdetails != null && i.shipmentdetails.ShipDate.HasValue && i.shipmentdetails.ShipDate.Value.Date == parameters.ShipDate).ToList();
                }
                if (parameters.ReceiveDate != null)
                {
                    orderwithquilts = orderwithquilts.Where(i => i.shipmentdetails != null && i.shipmentdetails.ReceiveDate.HasValue && i.shipmentdetails.ReceiveDate.Value.Date == parameters.ReceiveDate).ToList();
                }
                var pagedList = PagedList<dynamic>.ToPagedList(orderwithquilts, parameters.PageNumber, parameters.PageSize);
                foreach (var item in pagedList)
                {
                    InventoryForLeasedCAViewModel model = new()
                    {
                        OrderNumber = item.order.OrderNumber,
                        QuiltSerialNumber = (item.quilt.Quilt != null) ? item.quilt.Quilt.SerialNumber : "",
                        QuiltStatusId = (customer[0].SpecialCustomer && item.quilt.Quilt.Location != null) ? item.quilt.QuiltStatusId : (item.quilt.Quilt.Location != null) ? item.quilt.QuiltStatusId : 2, // QuiltStatusId = 2 for shipped state in case of internal transfers
                        QuiltStatus = (customer[0].SpecialCustomer && item.quilt.Quilt.Location != null) ? item.quilt.QuiltStatus?.Status : (item.quilt.Quilt.Location != null) ? item.quilt.QuiltStatus?.Status : QuiltStatus.Shipped,
                        LocationId = (customer[0].SpecialCustomer) ? (item.quilt.Quilt.Location != null) ? item.quilt.Quilt.Location.Id : 0 : (item.quilt.CurrentLocation != null) ? item.quilt.CurrentLocation.Id : 0,
                        Location = (customer[0].SpecialCustomer) ? (item.quilt.Quilt.Location != null) ? item.quilt.Quilt.Location.Name : "" : (item.quilt.CurrentLocation != null) ? item.quilt.CurrentLocation.Name : "",
                        PalletNumber = (item.quilt.Quilt != null) ? (item.quilt.Quilt.Pallet != null) ? item.quilt.Quilt.Pallet.SerialNumber : "" : ""
                    };
                    if (item.shipmentdetails != null)
                    {
                        model.ShipDate = item.shipmentdetails.ShipDate;
                        model.ReceiveDate = item.shipmentdetails.ReceiveDate;
                    }
                    inventory.Add(model);
                }

                var leasedPagedList = new PagedList<InventoryForLeasedCAViewModel>(inventory, orderwithquilts.Count, pagedList.PageNumber, pagedList.PageSize);
                var locationForInventoryScanned = _dbContext.Locations.FirstOrDefault(l => l.Id == locationId && !l.isDeleted && l.Active);
                inventories.CompanyNumber = customer[0].CustomerNumber;
                inventories.CompanyName = customer[0].Name;
                inventories.LeasedDetails = leasedPagedList;
                inventories.InventoryScanned = locationForInventoryScanned?.PurchasedInventoryScanned;
                inventories.OnHand = _dbContext.QuiltLocations.Where(q => q.Order.OrderType.Id == 1 && q.QuiltStatusId == 1 && q.CurrentLocation.Id == locationId).AsQueryable().Count();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return inventories;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<List<InventoryForConsignedOrders>> GetOrderDetailsForConsignmentAdmin(InventoryListFilterParameters parameters, int userId, string role, int? custGroupId = 0)
        {
            try
            {
                List<int> custIds = new List<int>();
                List<int> custGroupIds = new() { custGroupId ?? 0 };
                if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
                {
                    parameters.LocationId = (int)(_dbContext.UserMappings.Where(u => u.User.Id == userId).Select(c => c.LocationId).FirstOrDefault() ?? 0);
                }
                if (role == UserRole.ConsignmentAdmin)
                {
                    custIds = _dbContext.ConsignedCustomer.Where(m => m.Active).Select(m => m.CustomerId).ToList();
                }
                else
                {
                    custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }
                List<InventoryForConsignedOrders> inventory = new();
                List<int> customerIds = new List<int>();
                List<int> locationIds = new List<int>();
                if (!string.IsNullOrEmpty(parameters.OrderNumber))
                {
                    var order = _dbContext.Orders.FirstOrDefault(o => o.OrderNumber == parameters.OrderNumber && !o.isDeleted && o.Active);
                    if (order != null)
                    {
                        customerIds.Add(order.CustomerId);
                    }
                }
                if (parameters.LocationId > 0)
                {
                    locationIds.Add(parameters.LocationId);
                }
                if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locationIds, custGroupIds: custGroupIds))
                {
                    return null;
                }

                var orderwithquilts = (from o in _dbContext.Orders
                                       join ql in _dbContext.QuiltLocations on o.Id equals ql.Order.Id
                                       where
                                       (custIds.Count() <= 0 || custIds.Contains(ql.Order.CustomerId)) &&
                                       (parameters.QuiltStatusId == 0 || ql.QuiltStatusId == parameters.QuiltStatusId) &&
                                       (parameters.LocationId == 0 || ql.LocationId == parameters.LocationId) && (o.OrderTypeId == 3)
                                       && !ql.isDeleted && ql.Active &&
                                       ql.Quilt.SerialNumber.Contains(parameters.QuiltSerialNumber ?? "") &&
                                       ql.Quilt.Pallet.SerialNumber.Contains(parameters.PalletSerialNumber ?? "") && ql.Quilt.IsConsigned
                                       && (parameters.PartNumber == null || ql.Quilt.QuiltSeries.InventoryMappings.PartNumber == parameters.PartNumber)
                                       select new
                                       {
                                           order = o,
                                           quilt = ql,
                                           shipmentdetails = _dbContext.ShipmentDetails.FirstOrDefault(s => s.ShipmentId == ql.ShipmentId && s.Quilt.Id == ql.Quilt.Id)
                                       }).ToList();

                if (orderwithquilts == null)
                {
                    _baseViewModel.ChangeState("Consigned Orders Not Found.", HttpStatusCode.BadRequest);
                    return null;
                }
                if (!string.IsNullOrEmpty(parameters.OrderNumber))
                {
                    orderwithquilts = orderwithquilts.Where(o => o.order.OrderNumber.ToLower().Contains(parameters.OrderNumber.ToLower())).ToList();
                }
                if (!string.IsNullOrEmpty(parameters.CustomerName))
                {
                    orderwithquilts = orderwithquilts.Where(o => o.order.Customer.Name.ToLower().Contains(parameters.CustomerName.ToLower())).ToList();
                }
                if (parameters.ShipDate != null)
                {
                    orderwithquilts = orderwithquilts.Where(i => i.shipmentdetails != null && i.shipmentdetails.ShipDate.HasValue && i.shipmentdetails.ShipDate.Value.Date == parameters.ShipDate).ToList();
                }
                if (parameters.ReceiveDate != null)
                {
                    orderwithquilts = orderwithquilts.Where(i => i.shipmentdetails != null && i.shipmentdetails.ReceiveDate.HasValue && i.shipmentdetails.ReceiveDate.Value.Date == parameters.ReceiveDate).ToList();
                }

                //column sorting
                if (!string.IsNullOrEmpty(parameters.SortByColumn))
                {
                    orderwithquilts = parameters.SortByColumn.ToLower() switch
                    {
                        "serialnumber" => (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.quilt.Quilt.SerialNumber).ToList() : orderwithquilts.OrderBy(c => c.quilt.Quilt.SerialNumber).ToList(),
                        "consignedLocation" => (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.order.ShipTo?.Name).ToList() : orderwithquilts.OrderBy(c => c.order.ShipTo?.Name).ToList(),
                        "shipdate" => (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.shipmentdetails?.ShipDate).ToList() : orderwithquilts.OrderBy(c => c.shipmentdetails?.ShipDate).ToList(),
                        "receivedate" => (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.shipmentdetails?.ReceiveDate).ToList() : orderwithquilts.OrderBy(c => c.shipmentdetails?.ReceiveDate).ToList(),
                        "customer" => (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.order.Customer.Name).ToList() : orderwithquilts.OrderBy(c => c.order.Customer.Name).ToList(),
                        _ => (parameters.SortDescendingOrder) ? orderwithquilts.OrderByDescending(c => c.quilt.Quilt.SerialNumber).ToList() : orderwithquilts.OrderBy(c => c.quilt.Quilt.SerialNumber).ToList(),
                    };
                }
                var quiltStatuses = _dbContext.QuiltStatuses.ToList();
                var pagedList = PagedList<dynamic>.ToPagedList(orderwithquilts, parameters.PageNumber, parameters.PageSize);
                foreach (var item in pagedList)
                {
                    InventoryForConsignedOrders model = new();
                    model.OrderNumber = item.order.OrderNumber;
                    model.QuiltSerialNumber = (item.quilt.Quilt != null) ? item.quilt.Quilt.SerialNumber : "";
                    model.QuiltStatusId = item.quilt.QuiltStatusId;
                    var quiltStatus = quiltStatuses.FirstOrDefault(q => q.Id == item.quilt.QuiltStatusId);
                    model.QuiltStatus = quiltStatus.Status;
                    model.CustomerId = item.order.Customer.Id;
                    model.CustomerName = item.order.Customer.Name;
                    model.LocationId = (item.order.ShipTo != null) ? item.order.ShipTo.Id : 0;
                    model.Location = (item.order.ShipTo != null) ? item.order.ShipTo.Name : "";
                    model.PalletNumber = (item.quilt.Quilt != null) ? (item.quilt.Quilt.Pallet != null) ? item.quilt.Quilt.Pallet.SerialNumber : "" : "";
                    model.PartNumber = (item.quilt.Quilt != null) ? item.quilt.Quilt.QuiltSeries.InventoryMappings.PartNumber : "";
                    if (item.shipmentdetails != null)
                    {
                        model.ShipDate = item.shipmentdetails.ShipDate;
                        model.ReceiveDate = item.shipmentdetails.ReceiveDate;
                    }
                    inventory.Add(model);
                }
                var data = new
                {
                    TotalCount = pagedList.TotalCount,
                    PageNumber = pagedList.PageNumber,
                    PageSize = pagedList.PageSize,
                    TotalPages = pagedList.TotalPages,
                    HasPrevious = pagedList.HasPrevious,
                    HasNext = pagedList.HasNext,
                    Inventories = inventory
                };
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, data);
                return inventory;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }
        public async Task<bool> UpdateInventoryStatusAsync(string[] serialNumbers, int statusId, int userType)
        {
            try
            {
                var status = await _dbContext.QuiltStatuses.FirstOrDefaultAsync(p => p.Id == statusId);
                if (status == null)
                {
                    _baseViewModel.ChangeState("Selected Status Does Not Exist", HttpStatusCode.BadRequest);
                    return false;
                }
                foreach (string serialNumber in serialNumbers)
                {
                    var quilt = await _dbContext.Quilts.FirstOrDefaultAsync(q => !(q.isDeleted) && (q.SerialNumber == serialNumber));
                    if (quilt != null)
                    {
                        bool retValue = await _quiltService.UpdateQuiltStatus(statusId, userType, quilt.Id, status);
                        //if (quilt.Pallet != null)
                        //{
                        //    _baseViewModel.ChangeState($"{serialNumber} is already a part of a pallet", HttpStatusCode.BadRequest);
                        //    return false;
                        //}
                        //quilt.QuiltStatusId = statusId;
                        if (retValue)
                        {
                            continue;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    var pallet = await _dbContext.Pallets.FirstOrDefaultAsync(p => !(p.isDeleted) && (p.SerialNumber == serialNumber));
                    if (pallet != null)
                    {

                        pallet.PalletStatusId = statusId;
                        foreach (var quiltInPallet in pallet.Quilts)
                        {
                            quiltInPallet.QuiltStatusId = statusId;
                            _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quiltInPallet.Id, QuiltStatusId = statusId, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{statusId}" });
                        }
                    }
                    else
                    {
                        _baseViewModel.ChangeState($"{serialNumber} is not a valid quilt/pallet", HttpStatusCode.BadRequest);
                        return false;
                    }
                }
                _dbContext.SaveChanges();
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

        public async Task<IEnumerable<QuiltSeries>> GetQuiltSeriesAsync()
        {
            try
            {
                var quiltSeries = await _dbContext.QuiltSeries.Where(q => !q.isDeleted).OrderByDescending(q => q.CreatedDate).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltSeries;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<bool> GenerateQuiltSeriesAsync(GenerateQuiltSeriesViewModel model)
        {
            try
            {
                if (model.Quantity <= 0)
                {
                    _baseViewModel.ChangeState("Quantity should be greater than 0", HttpStatusCode.BadRequest);
                    return false;
                }
                if (model.SeriesStartNumber.Length != 4)
                {
                    _baseViewModel.ChangeState("Series Start Number Should be of 4 characters", HttpStatusCode.BadRequest);
                    return false;
                }
                if (model.PartNumberId <= 0 && (model.PartNumber == null || model.PartNumber.Length != 8))
                {
                    _baseViewModel.ChangeState("Incorrect Part Number Passed", HttpStatusCode.BadRequest);
                    return false;
                }
                if (model.Description.Length > 48)
                {
                    _baseViewModel.ChangeState("Description Should be less then 48 characters", HttpStatusCode.BadRequest);
                    return false;
                }
                List<int> locationIds = new List<int>();
                if (model.LocationId != null && model.LocationId > 0)
                {
                    locationIds.Add((int)model.LocationId);
                }
                if (!_parameterValidator.ValidateParameters(locatIds: locationIds))
                {
                    return false;
                }
                var quiltDefinition = _dbContext.QuiltDefinition.FirstOrDefault(q => q.Id == model.QuiltTypeId);
                var quiltConstruction = _dbContext.QuiltConstruction.FirstOrDefault(q => q.Id == model.QuiltConstructionId && !q.isDeleted);
                var quiltSize = _dbContext.QuiltSize.FirstOrDefault(q => q.Id == model.QuiltSizeId && !q.isDeleted);
                var quiltStatus = _dbContext.QuiltStatuses.FirstOrDefault(q => q.Id == 4);
                MasterQuiltType masterQuiltType = null;
                QuiltType quiltType = null;
                masterQuiltType = _dbContext.MasterQuiltTypes.FirstOrDefault(m => m.Type == quiltDefinition.Type + quiltConstruction.Type);
                if (masterQuiltType == null)
                {
                    masterQuiltType = new MasterQuiltType() { Type = quiltDefinition.Type + quiltConstruction.Type };
                    _dbContext.MasterQuiltTypes.Add(masterQuiltType);
                    _dbContext.SaveChanges();
                }
                quiltType = _dbContext.QuiltTypes.FirstOrDefault(m => m.Type == quiltDefinition.Type + quiltConstruction.Type + quiltSize.Type);
                if (quiltType == null)
                {
                    quiltType = new QuiltType() { Type = quiltDefinition.Type + quiltConstruction.Type + quiltSize.Type, MasterQuiltTypeId = masterQuiltType.Id, MasterQuiltType = masterQuiltType };
                    _dbContext.QuiltTypes.Add(quiltType);
                    _dbContext.SaveChanges();
                }
                InventoryMappings mapping = null;
                if (model.PartNumberId > 0)
                {
                    mapping = _dbContext.InventoryMappings.FirstOrDefault(i => i.Id == model.PartNumberId && !i.isDeleted);
                    if (mapping == null)
                    {
                        _baseViewModel.ChangeState("Invalid Part Number", HttpStatusCode.BadRequest);
                        return false;
                    }
                    else
                    {
                        mapping.MaxQuilts = model.MaxQuilts;
                        mapping.Description = model.Description;
                        mapping.CustomerFacingDescription = model.CustomerFacingDescription;
                    }
                }
                else
                {
                    var existingMapping = _dbContext.InventoryMappings.FirstOrDefault(i => i.PartNumber == model.PartNumber);
                    if (existingMapping != null)
                    {
                        _baseViewModel.ChangeState("Part Number already occupied. Please enter unique part number.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    mapping = new InventoryMappings()
                    {
                        PartNumber = model.PartNumber,
                        QuiltDefinition = quiltDefinition,
                        QuiltConstruction = quiltConstruction,
                        QuiltSize = quiltSize,
                        QuiltType = quiltType,
                        Weight = model.Weight,
                        MaxQuilts = model.MaxQuilts,
                        Description = model.Description,
                        CustomerFacingDescription = model.CustomerFacingDescription
                    };
                    await _dbContext.InventoryMappings.AddAsync(mapping);
                }
                string seriesStartPrefix = quiltDefinition.Type + quiltConstruction.Type + quiltSize.Type + mapping.PartNumber.Substring(mapping.PartNumber.Length - 4) + "A";
                string seriesStart = seriesStartPrefix + model.SeriesStartNumber;
                QuiltSeries newQuiltSeries = new()
                {
                    InventoryMappings = mapping,
                    QuiltSeriesStart = seriesStart,
                    QuiltSeriesEnd = "TEMP"
                };
                _dbContext.QuiltSeries.Add(newQuiltSeries);
                var existingQuilt = _dbContext.Quilts.FirstOrDefault(q => q.SerialNumber == seriesStart);
                if (existingQuilt != null)
                {
                    _baseViewModel.ChangeState("Quilt with the same serial number mentioned in the series already exists.", HttpStatusCode.BadRequest);
                    return false;
                }
                Quilt quilt = new()
                {
                    SerialNumber = seriesStart,
                    QuiltTypeId = quiltType.Id,
                    QuiltType = quiltType,
                    QuiltStatusId = 4,
                    QuiltStatus = quiltStatus,
                    AssignedToCustomer = false,
                    QuiltSeries = newQuiltSeries,
                    LocationId = model.LocationId ?? 0,
                    MfgLocationId = model.LocationId ?? 0
                };
                _dbContext.Quilts.Add(quilt);
                _dbContext.QuiltHistory.Add(new QuiltHistory() { Quilt = quilt, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, QuiltStatusId = 4, LocationId = quilt.LocationId, Reference = $"{(int)InventoryStatusEnum.ReadyToShip}" });
                string initialSeriesNumber = model.SeriesStartNumber;
                for (int i = 2; i <= model.Quantity; i++)
                {
                    string nextSeriesNumber = GetNextQuiltSeries(initialSeriesNumber);
                    if (nextSeriesNumber == initialSeriesNumber)
                    {
                        _baseViewModel.ChangeState("Mentioned Quantity is not possible to add fir the given series", HttpStatusCode.BadRequest);
                        return false;
                    }
                    var existingQuiltForSeries = _dbContext.Quilts.FirstOrDefault(q => q.SerialNumber == seriesStart);
                    if (existingQuiltForSeries != null)
                    {
                        _baseViewModel.ChangeState("Quilt with the same serial number mentioned in the series already exists.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    Quilt quiltToBeAdded = new()
                    {
                        SerialNumber = seriesStartPrefix + nextSeriesNumber,
                        QuiltTypeId = quiltType.Id,
                        QuiltType = quiltType,
                        QuiltStatusId = 4,
                        QuiltStatus = quiltStatus,
                        AssignedToCustomer = false,
                        QuiltSeries = newQuiltSeries,
                        LocationId = model.LocationId ?? 0,
                        MfgLocationId = model.LocationId ?? 0
                    };
                    _dbContext.Quilts.Add(quiltToBeAdded);
                    _dbContext.QuiltHistory.Add(new QuiltHistory() { Quilt = quiltToBeAdded, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, QuiltStatusId = 4, LocationId = quiltToBeAdded.LocationId, Reference = $"{(int)InventoryStatusEnum.ReadyToShip}" });
                    initialSeriesNumber = nextSeriesNumber;
                }
                _dbContext.SaveChanges();
                string seriesEnd = seriesStartPrefix + initialSeriesNumber;
                newQuiltSeries.QuiltSeriesEnd = seriesEnd;
                var saved = await _dbContext.SaveChangesAsync();
                if (saved > 0)
                {
                    _baseViewModel.ChangeState("Quilt Series Added Successfully.", HttpStatusCode.Created);
                    return true;
                }
                _baseViewModel.ChangeState("Could not add quilt series.", HttpStatusCode.InternalServerError);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return false;
            }
        }
        public async Task<bool> UpdatePartNumber(string partNumber, int maxQuilts, string customerFacingDescription)
        {
            try
            {
                if (string.IsNullOrEmpty(partNumber))
                {
                    _baseViewModel.ChangeState("Invalid Part Number", HttpStatusCode.BadRequest);
                    return false;
                }
                if (maxQuilts == 0)
                {
                    _baseViewModel.ChangeState("Max Quilt should be greater than 0", HttpStatusCode.BadRequest);
                    return false;
                }
                InventoryMappings mapping = null;
                mapping = await _dbContext.InventoryMappings.FirstOrDefaultAsync(i => i.PartNumber == partNumber && !i.isDeleted);
                if (mapping == null)
                {
                    _baseViewModel.ChangeState("Invalid Part Number", HttpStatusCode.BadRequest);
                    return false;
                }
                else
                {
                    mapping.MaxQuilts = maxQuilts;
                    mapping.CustomerFacingDescription = customerFacingDescription;
                    await _dbContext.SaveChangesAsync();
                    _baseViewModel.ChangeState("Part Number updated successfully.", HttpStatusCode.OK);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return false;
            }

        }
        public async Task<GenerateQuiltSeriesViewModel> GetInventoryMappingsByPartNumberAsync(int partNumberId)
        {
            try
            {
                var inventoryMapping = _dbContext.InventoryMappings.FirstOrDefault(i => i.Id == partNumberId && !i.isDeleted);
                var inventoryModel = _mapper.Map<GenerateQuiltSeriesViewModel>(inventoryMapping);
                inventoryModel.QuiltTypeIdForOrder = (inventoryMapping != null) ? inventoryMapping.QuiltType.Id : 0;
                var quiltSeries = _dbContext.QuiltSeries.Where(q => q.InventoryMappings == inventoryMapping).OrderByDescending(q => q.Id).ToList();
                var previousQuiltSeriesEnd = quiltSeries[0].QuiltSeriesEnd;
                var newQuiltSeriesNumber = GetNextQuiltSeries(previousQuiltSeriesEnd.Substring(previousQuiltSeriesEnd.Length - 4));
                var newQuiltSeriesStart = previousQuiltSeriesEnd.Substring(0, previousQuiltSeriesEnd.Length - 4) + newQuiltSeriesNumber;
                if (previousQuiltSeriesEnd == newQuiltSeriesStart)
                {
                    _baseViewModel.ChangeState("Next Series Not Possible for this part number", HttpStatusCode.BadRequest);
                    return null;
                }
                inventoryModel.SeriesStartNumber = newQuiltSeriesNumber;
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return inventoryModel;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public string GetNextQuiltSeries(string currentQuiltSeries)
        {
            char[] nextSeries = currentQuiltSeries.ToCharArray();
            int seriesFirstElement = nextSeries[0];
            int seriesSecondElement = nextSeries[1];
            int seriesThirdElement = nextSeries[2];
            int seriesFourthElement = nextSeries[3];
            if (seriesFourthElement == 90)
            {
                string str = string.Concat(nextSeries);
                return str;
            }
            else
            {
                if (nextSeries[3] == '9')
                {
                    if (nextSeries[2] == 'Z')
                    {
                        nextSeries[3] = 'A';
                        string str = string.Concat(nextSeries);
                        return str;
                    }
                    if (nextSeries[2] != '9')
                    {
                        nextSeries[3] = '0';
                        nextSeries[2]++;
                        string str = string.Concat(nextSeries);
                        return str;
                    }
                    if (nextSeries[2] == '9')
                    {
                        nextSeries[3] = '0';
                        if (nextSeries[1] == 'Z')
                        {
                            nextSeries[2] = 'A';
                            string str = string.Concat(nextSeries);
                            return str;
                        }
                        if (nextSeries[1] != '9')
                        {
                            nextSeries[2] = '0';
                            nextSeries[1]++;
                            string str = string.Concat(nextSeries);
                            return str;
                        }
                        if (nextSeries[1] == '9')
                        {
                            nextSeries[2] = '0';
                            if (nextSeries[0] == 'Z')
                            {
                                nextSeries[1] = 'A';
                                string str = string.Concat(nextSeries);
                                return str;
                            }
                            if (nextSeries[0] != '9')
                            {
                                nextSeries[1] = '0';
                                nextSeries[0]++;
                                string str = string.Concat(nextSeries);
                                return str;
                            }
                            if (nextSeries[0] == '9')
                            {
                                nextSeries[1] = '0';
                                nextSeries[0] = 'A';
                                string str = string.Concat(nextSeries);
                                return str;
                            }
                        }
                    }
                    string origStr = string.Concat(nextSeries);
                    return origStr;
                }
                else
                {
                    nextSeries[3]++;
                    string str = string.Concat(nextSeries);
                    return str;
                }
            }
        }

        //public async Task<QuiltTotalDataViewModel> GetQuiltsTotalAsync(int companyId = 0, int userId = 0)
        //{
        //    var quilts = new QuiltTotalDataViewModel();
        //    try
        //    {
        //        if (companyId == -1)
        //        {
        //            var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);

        //            quilts.NumberOfLeasedQuilts = _dbContext.QuiltLocations.Count(q => q.Order.OrderTypeId == 3 && ((userMapping == null) || ((q.CurrentLocation == null) ? (q.Order.ShipTo.Id == userMapping.LocationId) : (q.LocationId == userMapping.LocationId))) 
        //            //&& q.Order.OrderStatusId != (int)OrderStatusEnum.Closed 
        //            && !q.Order.isDeleted && q.Order.Active && !q.isDeleted && q.Active);

        //            quilts.NumberOfPurchasedQuilts = _dbContext.QuiltLocations.Count(q => q.Order.OrderTypeId == 2 && ((userMapping == null) || q.LocationId == userMapping.LocationId || q.Shipment.SourceId == userMapping.LocationId || q.Shipment.DestinationId == userMapping.LocationId) && q.Order.IsSaleOrder == true 
        //            //&& q.Order.OrderStatusId != (int)OrderStatusEnum.Closed 
        //            && !q.Order.isDeleted && q.Order.Active && !q.isDeleted && q.Active);
        //            quilts.TotalNumberOfQuilts = quilts.NumberOfLeasedQuilts + quilts.NumberOfPurchasedQuilts;
        //        }
        //        else if (companyId == 0)
        //        {
        //            var customers = _dbContext.Customers.Where(c => !c.isDeleted && c.Active).Select(c => c.Id);
        //            quilts.NumberOfLeasedQuilts = _dbContext.Orders.Where(o => !o.isDeleted && o.Active && o.OrderType.Id == 1 && o.OrderStatus.Id != 4 && customers.Contains(o.CustomerId)).Sum(o => o.TotalQuilts);
        //            quilts.NumberOfPurchasedQuilts = _dbContext.Orders.Where(o => !o.isDeleted && o.Active && o.OrderType.Id == 2 && o.OrderStatus.Id != 4 && customers.Contains(o.CustomerId)).Sum(o => o.TotalQuilts);
        //            quilts.TotalNumberOfQuilts = _dbContext.Quilts.Where(q => !q.isDeleted && q.Active).Count();
        //        }
        //        else if (companyId > 0)
        //        {
        //            quilts.NumberOfLeasedQuilts = _dbContext.Orders.Where(o => !o.isDeleted && o.Active && o.OrderType.Id == 1 && o.OrderStatus.Id != 4 && o.CustomerId == companyId).Sum(o => o.TotalQuilts);
        //            quilts.NumberOfPurchasedQuilts = _dbContext.Orders.Where(o => !o.isDeleted && o.Active && o.OrderType.Id == 2 && o.OrderStatus.Id != 4 && o.CustomerId == companyId).Sum(o => o.TotalQuilts);
        //            quilts.TotalNumberOfQuilts = quilts.NumberOfLeasedQuilts + quilts.NumberOfPurchasedQuilts;
        //        }
        //        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
        //        return quilts;

        //    }
        //    catch (Exception ex)
        //    {
        //        _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
        //        _baseViewModel.Exception = BaseViewModel.MapException(ex);
        //        return null;
        //    }
        //}

        public async Task<List<CustomerQuiltDistributionModel>> GetCustomerQuiltDistribution(PagingParameters parameters, int userId)
        {
            try
            {
                List<CustomerQuiltDistributionModel> customerQuilts = new();
                List<Order> custOrders = new();
                var orders = _dbContext.Orders.Include(m => m.OrderInfo).Where(o => o.OrderStatus.Id != 4 && !o.isDeleted && o.Active).ToList();

                var user = _dbContext.Users.Include(m => m.UserMappings).FirstOrDefault(u => u.Id == userId && !u.isDeleted);
                if (user == null)
                {
                    _baseViewModel.ChangeState("Invalid User", HttpStatusCode.BadRequest);
                    return null;
                }
                if (user.UserProperties.Role.Name.ToLower() != UserRole.MasterAdmin.ToLower())
                {
                    var userMapping = _dbContext.UserMappings.FirstOrDefault(m => m.UserId == userId);
                    if (userMapping == null)
                    {
                        _baseViewModel.ChangeState("Invalid User", HttpStatusCode.BadRequest);
                        return null;
                    }
                    //orders = orders.Where(m => m.Customer.Company.Id == userMapping.RegionId).ToList();
                }

                //orders = orders.OrderByDescending(m => m.OrderInfo != null && m.OrderInfo.Count > 0).ToList();
                orders = orders.OrderByDescending(m => m.CreatedDate).ToList();

                foreach (var order in orders)
                {
                    if (order.OrderTypeId == 3)
                    {
                        var packNumOrder = order.OrderInfo?.Where(x => x.OrderId == order.Id && x.PackNum != null).ToList();
                        if (packNumOrder.Any())
                        {
                            custOrders.Add(order);
                        }
                    }
                    else
                    {
                        custOrders.Add(order);
                    }
                }

                //  orders = orders.RemoveAll(x => x.OrderTypeId == 3 && x.OrderInfo.Where(c => c.PackNum == null));
                var pagedList = PagedList<Order>.ToPagedList(custOrders, parameters.PageNumber, parameters.PageSize);
                foreach (var order in pagedList)
                {
                    CustomerQuiltDistributionModel model = new()
                    {
                        CustomerId = order.Customer.Id,
                        CustomerName = order.Customer.Name,
                        CustomerNumber = order.Customer.CustomerNumber,
                        CompanyId = order.Customer.Company.Id,
                        CompanyName = order.Customer.Company?.Name,
                        OrderId = order.Id,
                        OrderTypeId = order.OrderTypeId.Value,
                        OrderNumber = order.OrderNumber,
                        QuiltsAdded = _dbContext.OrderInfo.Where(o => o.OrderId == order.Id).Sum(o => o.QuiltsAdded),
                        QuiltsAssigned = _dbContext.QuiltMappings.Where(q => q.Order.Id == order.Id && q.Active && !q.isDeleted).Count(),
                        QuiltsShipped = _dbContext.QuiltLocations.Where(q => q.Order.Id == order.Id && (q.QuiltStatusId == 1 || q.QuiltStatusId == 2) && q.Active && !q.isDeleted).Count()
                    };
                    model.QuiltsRemaining = model.QuiltsAdded - model.QuiltsAssigned;
                    if (order.ShipTo != null)
                    {
                        model.ShipTo = _mapper.Map<LocationViewModel>(order.ShipTo);
                    }
                    customerQuilts.Add(model);

                }
                //}
                var orderData = new
                {
                    TotalCount = pagedList.TotalCount,
                    PageNumber = pagedList.PageNumber,
                    PageSize = pagedList.PageSize,
                    TotalPages = pagedList.TotalPages,
                    HasPrevious = pagedList.HasPrevious,
                    HasNext = pagedList.HasNext,
                    Orders = customerQuilts.OrderByDescending(c => c.QuiltsRemaining).ToList(),
                };
                //var pagedModel = new PagedList<CustomerQuiltDistributionModel>(customerQuilts, orders.Count, parameters.PageNumber, parameters.PageSize);
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, orderData);
                return customerQuilts;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<List<InventoryForInStockOrders>> GetOrderDetailsForInStock(InStockFilterParameters parameters, int userId, string role)
        {
            try
            {
                List<int> locationIds = new List<int>();
                List<int> custIds = new();
                if (parameters.LocationId > 0)
                {
                    locationIds.Add(parameters.LocationId);
                }
                if (!_parameterValidator.ValidateParameters(locatIds: locationIds))
                {
                    return null;
                }
                if (role == UserRole.ConsignmentAdmin)
                {
                    custIds = _dbContext.ConsignedCustomer.Where(m => m.Active).Select(m => m.CustomerId).ToList();
                }
                if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
                {
                    parameters.LocationId = (int)(_dbContext.UserMappings.Where(u => u.User.Id == userId).Select(c => c.LocationId).FirstOrDefault() ?? 0);
                }

                List<InventoryForInStockOrders> inventory = new();
                var locations = await _dbContext.Locations.Where(l => l.IsConsigned && !l.isDeleted
                && (parameters.LocationId == 0 || l.Id == parameters.LocationId)).ToListAsync();

                foreach (var location in locations)
                {
                    var quiltLocations = await _dbContext.QuiltLocations.Where(l => l.LocationId == location.Id && l.Order.OrderTypeId == 3 && (custIds.Count <= 0 || custIds.Contains(l.Order.CustomerId))).GroupBy(l => new { l.Quilt.QuiltSeries.InventoryMappings.PartNumber, l.Quilt.QuiltSeries.InventoryMappings.QuiltSize.Size }).Select(l => new { partNumber = l.Key.PartNumber, count = l.Count(), size = l.Key.Size }).ToListAsync();

                    foreach (var quiltLocation in quiltLocations)
                    {
                        InventoryForInStockOrders model = new()
                        {
                            PartNumber = quiltLocation.partNumber,
                            Size = quiltLocation.size,
                            LocationId = location.Id,
                            Location = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(location.NickName) ? location.NickName : location.Name,
                            Quantity = quiltLocation.count
                        };
                        inventory.Add(model);
                    }
                }
                if (inventory == null)
                {
                    _baseViewModel.ChangeState("InStock Not Found.", HttpStatusCode.BadRequest);
                    return null;
                }
                var pagedList = PagedList<dynamic>.ToPagedList(inventory, parameters.PageNumber, parameters.PageSize);
                var data = new
                {
                    TotalCount = pagedList.TotalCount,
                    PageNumber = pagedList.PageNumber,
                    PageSize = pagedList.PageSize,
                    TotalPages = pagedList.TotalPages,
                    HasPrevious = pagedList.HasPrevious,
                    HasNext = pagedList.HasNext,
                    Inventories = pagedList
                };
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, data);
                return inventory;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<List<LocationThresholdValueModel>> GetLocationThresholds(PagingParameters parameters, int customerGroupId)
        {
            try
            {
                List<int> customerIdsForCustGroup = new();
                if (customerGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == customerGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }

                List<LocationThresholdValueModel> locationThresholdValueModels = new();
                var locationThreshold = await _dbContext.LocationThreshold.Where(c => customerIdsForCustGroup.Contains(c.Location.CustomerId ?? 0) && c.Active && !c.isDeleted && c.Location.Name.ToLower().Contains(parameters.SearchBy.ToLower())).ToListAsync();

                foreach (var location in locationThreshold)
                {
                    LocationThresholdValueModel locationThresholdValueModel = new()
                    {
                        Id = location.Id,
                        InventoryId = location.InventoryId,
                        PartNumber = location.InventoryMappings?.PartNumber,
                        CustomerFacingDescription = location.InventoryMappings?.CustomerFacingDescription,
                        LocationId = location.LocationId,
                        LocationName = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(location.Location?.NickName) ? location.Location?.NickName : location.Location?.Name,
                        ThresholdValue = location.ThresholdValue,
                        Quantity = location.Quantity
                    };
                    locationThresholdValueModels.Add(locationThresholdValueModel);
                }
                if (locationThresholdValueModels == null)
                {
                    _baseViewModel.ChangeState("Location Threshold Not Found.", HttpStatusCode.BadRequest);
                    return null;
                }
                var pagedList = PagedList<dynamic>.ToPagedList(locationThresholdValueModels, parameters.PageNumber, parameters.PageSize);
                var data = new
                {
                    pagedList.TotalCount,
                    pagedList.PageNumber,
                    pagedList.PageSize,
                    pagedList.TotalPages,
                    pagedList.HasPrevious,
                    pagedList.HasNext,
                    Thresholds = pagedList
                };
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, data);
                return locationThresholdValueModels;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<LocationThresholdValueModel> GetLocationThreshold(LocationThresholdParameters parameters)
        {
            try
            {
                LocationThresholdValueModel lthsModel = new();
                var locationThreshold = await _dbContext.LocationThreshold.FirstOrDefaultAsync(c => c.Id == parameters.ThresholdId && c.Active && !c.isDeleted);
                if (locationThreshold == null)
                {
                    _baseViewModel.ChangeState("Location Threshold Not Found.", HttpStatusCode.BadRequest);
                    return null;
                }

                lthsModel.Id = locationThreshold.Id;
                lthsModel.InventoryId = locationThreshold.InventoryId;
                lthsModel.PartNumber = locationThreshold.InventoryMappings?.PartNumber;
                lthsModel.CustomerFacingDescription = locationThreshold.InventoryMappings?.CustomerFacingDescription;
                lthsModel.LocationId = locationThreshold.LocationId;
                lthsModel.LocationName = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(locationThreshold.Location?.NickName) ? locationThreshold.Location?.NickName : locationThreshold.Location?.Name;
                lthsModel.ThresholdValue = locationThreshold.ThresholdValue;
                lthsModel.Quantity = locationThreshold.Quantity;

                _baseViewModel.Data = lthsModel;

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, lthsModel);
                return lthsModel;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<LocationThreshold?> AddLocationThresholdAsync(LocationThresholdModel model)
        {
            try
            {
                if (model.Id > 0)
                {
                    List<int> locationIds = new List<int>();
                    if (model.LocationId != null && model.LocationId > 0)
                    {
                        locationIds.Add((int)model.LocationId);
                    }
                    if (!_parameterValidator.ValidateParameters(locatIds: locationIds))
                    {
                        return null;
                    }
                    var locatonThreshold = _dbContext.LocationThreshold.FirstOrDefault(x => x.Id == model.Id);
                    if (locatonThreshold == null)
                    {
                        _baseViewModel.ChangeState("Locaton Threshold not found,", HttpStatusCode.BadRequest);
                        return null;
                    }
                    locatonThreshold.ThresholdValue = model.ThresholdValue;
                    locatonThreshold.Quantity = model.Quantity;
                    var update = await _dbContext.SaveChangesAsync();
                    if (update > 0)
                        _baseViewModel.ChangeState("Locaton Threshold updated successfully.", HttpStatusCode.OK, id: Convert.ToInt32(locatonThreshold.Id));

                    else
                        _baseViewModel.ChangeState("No changes made to Locaton Threshold", HttpStatusCode.NotModified, id: Convert.ToInt32(locatonThreshold.Id));

                    return locatonThreshold;
                }

                if (_dbContext.LocationThreshold.Any(x => x.InventoryId == model.InventoryId && x.LocationId == model.LocationId && x.Active && !x.isDeleted))
                {
                    _baseViewModel.ChangeState("Location Threshold already exists.", HttpStatusCode.BadRequest);
                    return null;
                }

                var locationThresholdModel = _mapper.Map<LocationThreshold>(model);
                await _dbContext.LocationThreshold.AddAsync(locationThresholdModel);
                var saved = await _dbContext.SaveChangesAsync();
                if (saved > 0)
                    _baseViewModel.ChangeState("Threshold Location added successfully.", HttpStatusCode.Created, id: locationThresholdModel.Id);

                return locationThresholdModel;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<BaseViewModel> GetCustomerInventoryOverviewAsync(string role, int userId, int orderTypeId, string? orderNumber, string? partNumber, int locationId, string? orderNickName)
        {
            List<int> custIds = new List<int>();
            List<int> locationIds = new List<int>();
            if (!string.IsNullOrEmpty(orderNumber))
            {
                var order = _dbContext.Orders.FirstOrDefault(o => o.OrderNumber == orderNumber && !o.isDeleted && o.Active);
                if (order != null)
                {
                    custIds.Add(order.CustomerId);
                }
            }
            if (locationId > 0)
            {
                locationIds.Add(locationId);
            }
            if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locationIds))
            {
                return null;
            }
            var currentUserLocationId = User.LocationId;            
            var currentUserCustGroupId = User.CustGroupId;
            //var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
            if (currentUserCustGroupId != null)
            {
                orderNumber = orderNumber ?? "";
                partNumber = partNumber ?? "";
                var quilts = _dbContext.QuiltLocations.Include(m => m.CurrentLocation)
                        .Include(m => m.Order).ThenInclude(m=>m.Customer)                        
                        .Include(m => m.Quilt).ThenInclude(m => m.QuiltSeries).ThenInclude(m => m.InventoryMappings).Where(c => !c.isDeleted && ((c.Order.Customer.SpecialCustomer && c.QuiltStatusId == 1 && c.CurrentLocation != null) || c.Active) && c.LocationId != null &&
                                                           (orderTypeId == 0 || c.Order.OrderTypeId == orderTypeId) &&
                                                           (string.IsNullOrEmpty(orderNickName) || (c.Order != null && c.Order.OrderNickName != null && c.Order.OrderNickName.NickName == orderNickName) || (c.Order != null && c.Order.OrderNumber == orderNickName)) &&
                                                          (locationId == 0 || c.LocationId == locationId) &&
                                                          (c.CurrentLocation == null || !c.CurrentLocation.IsConsigned) &&
                                                          (partNumber == "" || c.Quilt.QuiltSeries.InventoryMappings.PartNumber == partNumber) &&
                                                          (orderNumber == "" || c.Order.OrderNumber == orderNumber)
                                                          //&& c.Order.OrderStatusId != (int)OrderStatusEnum.Closed 
                                                          && !c.Order.isDeleted &&
                                                          (c.QuiltStatusId == (int)InventoryStatusEnum.Received)
                                                          ).AsQueryable();
                List<int>? customerIds = new();
                //if (userMapping.CustGroupId != null)
                //{
                    customerIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == currentUserCustGroupId).Select(c => c.CustomerId).ToList();
                //}

                switch (role)
                {
                    case UserRole.CustomerAdmin:
                    case UserRole.GlobalCompanyAdmin:
                        {
                            var ffCustomerIds = _dbContext.Customers.Where(c => c.IsFreightForwarder && !c.isDeleted && c.Active).Select(c => c.Id).ToList();
                            quilts = quilts.Where(m => m.CurrentLocation != null && (m.Order.Customer.SpecialCustomer || m.CurrentLocation.Customer != null) && currentUserCustGroupId.HasValue
                            && (customerIds.Contains(m.CurrentLocation.CustomerId ?? 0) || (customerIds.Contains(m.Order.CustomerId) && (m.CurrentLocation != null) && (m.QuiltStatusId == 1) && (m.Order.Customer.SpecialCustomer)) || ((ffCustomerIds.Contains(m.CurrentLocation.CustomerId ?? 0) && customerIds.Contains(m.Order.CustomerId))))
                            ).AsQueryable();
                            break;
                        }
                    //case UserRole.CustomerAdmin:
                    //    quilts = quilts.Where(m => m.CurrentLocation != null && m.CurrentLocation.Customer != null && userMapping.CustomerId.HasValue
                    //      && m.CurrentLocation.CustomerId == userMapping.CustomerId.Value).AsQueryable();
                    //    break;
                    case UserRole.CustomerManager:
                        quilts = quilts.Where(m => currentUserLocationId.HasValue
                         && m.LocationId == currentUserLocationId.Value).AsQueryable();
                        break;
                    default:
                        break;
                }
                var quiltData = await quilts.Select(q => new
                {
                    q.Quilt.QuiltSeries.InventoryMappings.Id,
                    q.Quilt.QuiltSeries.InventoryMappings.PartNumber,
                    q.Quilt.QuiltSeries.InventoryMappings.Description,
                    q.Quilt.QuiltSeries.InventoryMappings.CustomerFacingDescription,
                    q.LocationId,
                    Name = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(q.CurrentLocation.NickName) ? q.CurrentLocation.NickName : q.CurrentLocation.Name
                }).ToListAsync();

                var groupedQuilts = quiltData
                .GroupBy(q => new { q.Id, q.PartNumber, q.Description, q.CustomerFacingDescription })
                .Select(g => new QuiltDetailsByPartNumberViewModel
                {
                    InventoryId = g.Key.Id,
                    PartNumber = g.Key.PartNumber,
                    Description = g.Key.Description,
                    CustomerFacingDescription = g.Key.CustomerFacingDescription,
                    TotalQuilts = g.Count(),
                    LocationDetails = g.GroupBy(l => new { l.LocationId, l.Name })
                                       .Select(lg => new QuiltLocationDetail
                                       {
                                           LocationId = lg.Key.LocationId,
                                           LocationName = lg.Key.Name,
                                           QuiltsCount = lg.Count()
                                       }).ToList()
                }).ToList();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, groupedQuilts);
            }
            else
            {
                _baseViewModel.ChangeState("Invalid User.", HttpStatusCode.BadRequest);
                return _baseViewModel;
            }

            return _baseViewModel;
        }
        public async Task<List<ThresholdValueModel>> GetCustomerLocationThreshold(CustomerLocationThresholdParameters parameters)
        {
            try
            {
                List<int> customerIdsForCustGroup = new();
                if (parameters.CustomerGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == parameters.CustomerGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }

                if (!_parameterValidator.ValidateParameters(cusIds: customerIdsForCustGroup))
                {
                    return null;
                }
                List<ThresholdValueModel> thresholdValueModels = new();
                var lstThreshold = _dbContext.LocationThreshold.Where(q => customerIdsForCustGroup.Contains(q.Location.CustomerId ?? 0) && !q.isDeleted && q.Active).ToList();

                foreach (var item in lstThreshold)
                {
                    ThresholdValueModel thsModel = new();

                    var quiltsReceived = await _dbContext.QuiltLocations.Where(c => !c.isDeleted && c.Active && c.LocationId != null &&
                                                        (c.CurrentLocation == null || !c.CurrentLocation.IsConsigned) 
                                                        //&& c.Order.OrderStatusId != (int)OrderStatusEnum.Closed 
                                                        && !c.Order.isDeleted && (c.QuiltStatusId == (int)InventoryStatusEnum.Received)
                                                        && c.LocationId == item.LocationId && c.Quilt.QuiltSeries.InventoryMappings.Id == item.InventoryId).ToListAsync();

                    var replenished = _dbContext.ReplenishedOrder.Where(x => x.ThresholdId == item.Id).OrderByDescending(m => m.Id).ToList();

                    thsModel.ThresholdId = item.Id;
                    thsModel.LocationId = item.LocationId;
                    thsModel.LocationName = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(item.Location?.NickName) ? item.Location?.NickName : item.Location?.Name;
                    thsModel.InventoryId = item.InventoryId;
                    thsModel.PartNumber = item.InventoryMappings?.PartNumber;
                    thsModel.CustomerFacingDescription = item.InventoryMappings?.CustomerFacingDescription;
                    thsModel.ThresholdValue = item.ThresholdValue;
                    thsModel.ThresholdQuantity = item.Quantity;
                    thsModel.QuiltQuantity = quiltsReceived.Count;
                    thsModel.IsAccepted = replenished.Any();
                    thsModel.IsProcessed = replenished.Any() && replenished[0].IsProcessed;
                    thresholdValueModels.Add(thsModel);
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return thresholdValueModels;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

    }
}
