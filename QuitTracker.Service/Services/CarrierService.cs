using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Net;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace QuitTracker.Service.Services
{
    public class CarrierService : ICarrierService
    {
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;
        private readonly IParameterValidatorService _parameterValidator;

        public CarrierService(QTDBContext dbContext, BaseViewModel baseViewModel, IParameterValidatorService parameterValidator)
        {
            _dbContext = dbContext;
            _baseViewModel = baseViewModel;
            _parameterValidator = parameterValidator;
        }

        public async Task<IQueryable<Carrier>> GetCarriersAsync(int customerGroupId, string sortByColumn, bool SortDescendingOrder = false, string searchBy = "")
        {
            try
            {
                List<int> custGroupIds = new() { customerGroupId };
                if (customerGroupId > 0 && User.Role != UserRole.ConsignmentManager && !_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                {
                    return null;
                }
                List<int> customerIdsForCustGroup = new();
                if (customerGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == customerGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }

                var carriers = _dbContext.Carriers.Where(c => !c.isDeleted
                                                                    && (c.CustomerId == null || customerIdsForCustGroup.Contains(c.CustomerId.Value)) && (c.Name.ToLower().Contains(searchBy)
                                                                        || c.PhoneNumber.ToLower().Contains(searchBy))).AsQueryable();

                switch (sortByColumn?.ToLower())
                {
                    case "name":
                        carriers = SortDescendingOrder
                        ? carriers.OrderByDescending(l => l.Name ?? "")
                            : carriers.OrderBy(l => l.Name ?? "");
                        break;

                    default:
                        // DEFAULT SORT: Name
                        carriers = SortDescendingOrder
                        ? carriers.OrderByDescending(l => l.Name ?? "")
                            : carriers.OrderBy(l => l.Name ?? "");
                        break;
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);

                return carriers;

                
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<Carrier> GetCarrierByIdAsync(int id)
        {
            try
            {
                var carrier = await _dbContext.Carriers.FirstOrDefaultAsync(c => c.Id == id && !c.isDeleted);
                if (carrier == null)
                {
                    _baseViewModel.ChangeState("Carrier not found.", HttpStatusCode.BadRequest, id: id);
                    return null;
                }
                //List<int> custIds = new List<int>() { carrier.CustomerId ?? 0 };
                //if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                //{
                //    return null;
                //}
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: id);

                return carrier;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Carrier> AddCarrier(AddCarrierViewModel model, bool allowDefaultUpdate)
        {
            try
            {
                int customerId = 0;
                if (model.CustomerGroupId > 0)
                {
                    customerId = _dbContext.CustomerGroupMappings.FirstOrDefault(c => c.CustGroupId == model.CustomerGroupId && c.CustGroup.IsCustom).CustomerId;
                }

                Carrier carrier = new();
                if (model.Id <= 0)
                {
                    var existingCustomer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == customerId && !c.isDeleted);
                    if (existingCustomer != null)
                    {
                        var masterCarrier = _dbContext.Carriers.FirstOrDefault(c => c.Name == model.Name.ToLower() && (c.CustomerId == null || c.CustomerId == customerId));
                        if (masterCarrier != null)
                        {
                            _baseViewModel.ChangeState("Carrier already exists.", HttpStatusCode.BadRequest);
                            return null;
                        }
                        carrier.Name = model.Name;
                        carrier.CustomerId = customerId;
                        carrier.PhoneNumber = model.PhoneNumber;
                        carrier.AdditionalNotes = model.AdditionalNotes;
                        carrier.IsPreferred = model.IsPreferred;
                        await _dbContext.Carriers.AddAsync(carrier);
                        var saved = await _dbContext.SaveChangesAsync();
                        if (saved > 0)
                        {
                            _baseViewModel.ChangeState("Carrier Added Successfully.", HttpStatusCode.Created, id: carrier.Id);
                            return carrier;
                        }
                        _baseViewModel.ChangeState("Could not add carrier.", HttpStatusCode.InternalServerError);
                        return null;
                    }
                    _baseViewModel.ChangeState("Customer not found.", HttpStatusCode.BadRequest);
                    return null;
                }
                else
                {
                    var existingCarrier = await GetCarrierByIdAsync(model.Id);
                    if (existingCarrier != null)
                    {
                        if (!existingCarrier.CustomerId.HasValue && !allowDefaultUpdate)
                        {
                            _baseViewModel.ChangeState(BaseViewModel.UnAuthrizeAccess, HttpStatusCode.Unauthorized, id: carrier.Id);
                            return existingCarrier;
                        }
                        var masterCarrier = _dbContext.Carriers.FirstOrDefault(c => c.Name == model.Name.ToLower() && c.CustomerId == null);
                        if (masterCarrier != null)
                        {
                            _baseViewModel.ChangeState("Name already taken.", HttpStatusCode.BadRequest);
                            return null;
                        }
                        existingCarrier.Name = model.Name;
                        existingCarrier.PhoneNumber = model.PhoneNumber;
                        existingCarrier.AdditionalNotes = model.AdditionalNotes;
                        if (existingCarrier.CustomerId.HasValue)
                            existingCarrier.IsPreferred = model.IsPreferred;
                        //existingCarrier.CustomerId = carrier.CustomerId;
                        var saved = await _dbContext.SaveChangesAsync();
                        if (saved > 0)
                            _baseViewModel.ChangeState("Carrier updated successfully.", HttpStatusCode.OK, id: existingCarrier.Id);
                        else
                            _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError, id: existingCarrier.Id);
                        return existingCarrier;
                    }
                    _baseViewModel.ChangeState("Carrier doesn't exists.", HttpStatusCode.InternalServerError);
                    return existingCarrier;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Carrier> DeleteCarrierAsync(int id)
        {
            try
            {
                var deletedCarrier = await GetCarrierByIdAsync(id);
                if (deletedCarrier == null)
                {
                    _baseViewModel.ChangeState("Invalid Carrier.", HttpStatusCode.BadRequest, id: id);
                }
                else
                {
                    //List<int> custIds = new() { deletedCarrier.CustomerId ?? 0 };
                    //if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                    //{
                    //    return null;
                    //}
                    if (deletedCarrier.CustomerId.HasValue)
                    {
                        deletedCarrier.isDeleted = true;
                        var deleted = await _dbContext.SaveChangesAsync();
                        if (deleted > 0)
                            _baseViewModel.ChangeState("Carrier deleted successfully.", HttpStatusCode.OK, id: deletedCarrier.Id);
                        else
                            _baseViewModel.ChangeState("Could not delete carrier.", HttpStatusCode.OK, id: deletedCarrier.Id);
                    }
                    else
                    {
                        _baseViewModel.ChangeState("Can't delete system protected Carrier.", HttpStatusCode.BadRequest, id: id);
                    }
                }
                return deletedCarrier;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<bool> CarrierExists(int id)
        {
            try
            {
                return await _dbContext.Carriers.AnyAsync(c => c.Id == id && !c.isDeleted);
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }

        public async Task<IEnumerable<Carrier>> GetPreferredCarriersByCustomerId(int? customerGroupId)
        {
            try
            {
                //var currentUserMapping = _dbContext.UserMappings.FirstOrDefault(u => u.UserId == User.UserId);
                var currentUserCustomerId = User.CustGroupId;
                var customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == customerGroupId).Select(c => c.CustomerId).Distinct().ToList();
                if (User.Role == UserRole.ConsignmentManager || User.Role == UserRole.ConsignmentUser)
                {
                    var custIds = _dbContext.ConsignedCustomer.Where(c => customerIdsForCustGroup.Contains(c.CustomerId)).Select(c => c.CustomerId).ToList();
                    if (custIds.Count <= 0)
                    {
                        _baseViewModel.ChangeStatePopup("You are not authorized to perform operations for this customer. ", HttpStatusCode.InternalServerError);
                        return null;
                    }
                }
                else
                {
                    if (!_parameterValidator.ValidateParameters(cusIds: customerIdsForCustGroup))
                    {
                        return null;
                    }
                }
                var carriers = await _dbContext.Carriers.Where(c => (customerIdsForCustGroup.Contains(c.CustomerId ?? 0) || c.CustomerId == null) && c.Active && !c.isDeleted).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);

                return carriers;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Carrier>> GetPreferredCarriersByCustomerGroupId(int? customerGroupId)
        {
            try
            {
                List<int> customerIdsForCustGroup = new();
                List<int> custGroupIds = new() { customerGroupId ?? 0 };
                if (customerGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == customerGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }

                if (User.Role == UserRole.ConsignmentManager || User.Role == UserRole.ConsignmentUser)
                {
                    var custIds = _dbContext.ConsignedCustomer.Select(c => c.CustomerId).ToList();
                    if (!custIds.Intersect(customerIdsForCustGroup).Any())
                    {
                        _baseViewModel.ChangeStatePopup("You are not authorized to perform operations for this customer. ", HttpStatusCode.InternalServerError);
                        return null;
                    }
                }
                else
                {
                    if (custGroupIds != null && custGroupIds.Count > 0 && !_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                    {
                        return null;
                    }
                }
                var carriers = await _dbContext.Carriers.Where(c => (c.CustomerId == null || customerIdsForCustGroup.Contains(c.CustomerId.Value)) && c.Active && !c.isDeleted).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);

                return carriers;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Carrier>> GetPreferredCarriersByOrderNumber(string orderNumber)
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
                var carriers = await _dbContext.Carriers.Where(c => (c.CustomerId == null || c.CustomerId == order.CustomerId) && c.IsPreferred && !c.isDeleted).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);

                return carriers;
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