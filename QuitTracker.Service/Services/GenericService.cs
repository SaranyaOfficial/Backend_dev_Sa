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
using QuitTracker.Service.Helpers;
using QuiltTracker.Shared.ViewModel.Order;
using QuitTracker.Service.IServices;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class GenericService : IGenericService
    {
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;

        public GenericService(QTDBContext dbContext, BaseViewModel baseViewModel)
        {
            this._dbContext = dbContext;
            this._baseViewModel = baseViewModel;
        }
        public async Task<IEnumerable<City>> GetCitiesAsync()
        {
            try
            {
                return await _dbContext.Cities.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<City> GetCityByIdAsync(int id)
        {
            try
            {
                return await _dbContext.Cities.FindAsync(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<City> GetCityByNameAsync(string name)
        {
            try
            {
                return await _dbContext.Cities.SingleOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<bool> CityExists(string name)
        {
            try
            {
                return await _dbContext.Cities.AnyAsync(c => c.Name.ToLower() == name.ToLower());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return false;
            }
        }

        public async Task<IEnumerable<Country>> GetCountriesAsync()
        {
            try
            {
                //var country = await _dbContext.Country.OrderBy(m=>m.Name).ToListAsync();
                var country = _dbContext.Country.OrderBy(c => c.Name).ToList();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return country;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<State>> GetStateByCountryId(int countryId)
        {
            try
            {
                var states = await _dbContext.States.OrderBy(m => m.Name).Where(c => c.CountryId == countryId).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);

                return states;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public Task<State> GetStateByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<State>> GetStatesAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<OrderType>> GetOrderTypesAsync()
        {
            try
            {
                var orderTypes = await _dbContext.OrderType.ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);

                return orderTypes;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<IEnumerable<CountryViewModel>> GetCompaniesAsync()
        {
            try
            {
                var companies = await _dbContext.Company.Where(m => m.IsActive).OrderBy(m => m.Name).ToListAsync();
                var companyData = companies.Select(s => new CountryViewModel()
                {
                    Id = s.Id,
                    Name = s.Name,
                    Region = s.Region,
                    //Continent = s.Continent
                });
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return companyData;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<OrderStatus>> GetOrderStatusesAsync()
        {
            try
            {
                var orderStatuses = await _dbContext.OrderStatus.ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);

                return orderStatuses;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<IEnumerable<LocationType>> GetLocationTypesAsync()
        {
            try
            {
                // var country = await _dbContext.Country.ToListAsync();
                var locationType = await _dbContext.LocationTypes.Where(l => l.Id != 1).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locationType;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<List<MasterQuiltTypeViewModel>> GetQuiltTypesAsync()
        {
            try
            {
                var quiltTypes = await _dbContext.QuiltTypes.OrderBy(q => q.Type).ToListAsync();
                var masterQuiltTypeViewModel = quiltTypes.Select(s => new MasterQuiltTypeViewModel()
                {
                    Id = s.Id,
                    Name = s.Type,
                    MasterQuiltTypeId = s.MasterQuiltTypeId
                }).ToList();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, masterQuiltTypeViewModel);
                return masterQuiltTypeViewModel;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<List<MasterQuiltTypeViewModel>> GetQuiltTypesAndCustFacingDescAsync(string role, int userId, int orderTypeId)
        {
            try
            {
                List<MasterQuiltTypeViewModel> masterQuiltTypeViewModel = new();
                if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin || role == UserRole.CustomerManager))
                {
                    int[] custIds = Array.Empty<int>();
                    bool consigned = orderTypeId == (int)OrderTypeEnum.Transfer;
                    var userMapping = _dbContext.UserMappings.FirstOrDefault(m => m.UserId == userId);
                    if (userMapping?.CustGroupId != null)
                    {
                        custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == userMapping.CustGroupId).Select(c => c.CustomerId).ToArray();
                    }

                    var ffCustomerIds = _dbContext.Customers.Where(c => c.IsFreightForwarder && !c.isDeleted && c.Active).Select(c => c.Id).ToList();

                    masterQuiltTypeViewModel = _dbContext.QuiltLocations.Where(m => !m.isDeleted && m.Active && m.Order.OrderTypeId == orderTypeId
                && m.QuiltStatusId == (int)InventoryStatusEnum.Received
                && (m.CurrentLocation == null || m.CurrentLocation.Customer.CustGroupId == userMapping.CustGroupId)
                || (User.Role == UserRole.CustomerAdmin && m.CurrentLocation != null && m.CurrentLocation.Customer != null && ffCustomerIds.Contains(m.CurrentLocation.CustomerId ?? 0) && custIds.Contains(m.Order.CustomerId) && (m.Quilt.IsConsigned == consigned))).GroupBy(m => new { m.Quilt.QuiltSeries.InventoryMappings.CustomerFacingDescription, m.Quilt.QuiltType.Type, m.Quilt.QuiltType.Id, m.Quilt.QuiltType.MasterQuiltTypeId }).Select(m => new MasterQuiltTypeViewModel
                {
                    Id = m.Key.Id,
                    Name = m.Key.CustomerFacingDescription == "" ? m.Key.Type : m.Key.CustomerFacingDescription,
                    MasterQuiltTypeId = m.Key.MasterQuiltTypeId
                }).Distinct().ToList();

                }
                else
                {
                    var quiltTypes = await _dbContext.QuiltTypes.OrderBy(q => q.Type).ToListAsync();
                    masterQuiltTypeViewModel = quiltTypes.Select(s => new MasterQuiltTypeViewModel()
                    {
                        Id = s.Id,
                        Name = s.Type,
                        MasterQuiltTypeId = s.MasterQuiltTypeId
                    }).ToList();
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, masterQuiltTypeViewModel);
                return masterQuiltTypeViewModel;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<IEnumerable<QuiltStatus>> GetQuiltStatusesAsync()
        {
            try
            {
                var quiltStatuses = await _dbContext.QuiltStatuses.OrderBy(q => q.Status).ToListAsync();
                quiltStatuses.Remove(quiltStatuses.FirstOrDefault(q => q.Status == "Active"));
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltStatuses;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<QuiltStatus>> GetInActiveQuiltStatusesAsync()
        {
            try
            {
                var quiltStatuses = await _dbContext.QuiltStatuses.Where(q => q.Status == InventoryStatusEnum.Retired.ToString() || q.Status == InventoryStatusEnum.InActive.ToString()).ToListAsync();
                quiltStatuses.Add(new QuiltStatus() { Id = 101, Status = "Retired-Damaged" });
                quiltStatuses.Add(new QuiltStatus() { Id = 102, Status = "Retired-Lost" });
                quiltStatuses.Add(new QuiltStatus() { Id = 103, Status = "Retired-Repurposed" });
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltStatuses;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<PalletStatus>> GetPalletStatusesAsync()
        {
            try
            {
                var palletStatuses = await _dbContext.PalletStatuses.OrderBy(p => p.Status).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return palletStatuses;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<QuiltStatus>> GetQuiltStatusesForReconcileAsync()
        {
            try
            {
                var quiltStatuses = await _dbContext.QuiltStatuses.OrderBy(q => q.Status).Where(q => q.Id >= 4).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltStatuses;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<ShipmentETA>> GetShipmentETAsAsync()
        {
            try
            {
                var shipmentETAs = await _dbContext.ShipmentETAs.ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return shipmentETAs;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<ShipmentType>> GetShipmentTypesAsync()
        {
            try
            {
                var shipmentTypes = await _dbContext.ShipmentTypes.ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return shipmentTypes;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<ReportType>> GetReportTypesAsync(string role)
        {
            try
            {
                //var roles = _dbContext.Roles.FirstOrDefault(x => x.Name == role);
                IEnumerable<ReportType> reportTypes = (from rt in _dbContext.ReportRoles
                                                       join
                                                       r in _dbContext.Roles on rt.RoleId equals r.Id
                                                       where rt.IsActive && r.Name.ToLower() == role.ToLower()
                                                       select rt.ReportTypes).ToList();
                    //await _dbContext.ReportRoles.Where(r => r.IsActive && r.RoleId == (roles != null ? roles.Id : 0)).Select(x => x.ReportTypes).ToListAsync();

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return reportTypes;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<InventoryMappings>> GetPartNumbersAsync()
        {
            try
            {
                var partNumbers = await _dbContext.InventoryMappings.Where(p => !p.isDeleted).OrderBy(m => m.PartNumber).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return partNumbers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }
        public async Task<IEnumerable<InventoryMappings>> GetPartNumbersForAutomatedPalletAsync()
        {
            try
            {
                var partNumbers = await _dbContext.InventoryMappings.Where(p => !p.isDeleted).OrderBy(m => m.PartNumber).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return partNumbers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }
        public async Task<IEnumerable<CustGroup>> GetCustGroupsAsync(bool? customGroupRequired)
        {
            try
            {
                List<CustGroup> custGroups = new List<CustGroup>();
                if (customGroupRequired.HasValue)
                {
                    custGroups = await _dbContext.CustGroups.Where(c => c.IsCustom == customGroupRequired && !c.isDeleted && c.Active).ToListAsync();
                }
                else
                {
                    custGroups = await _dbContext.CustGroups.Where(c => !c.isDeleted && c.Active).ToListAsync();
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return custGroups;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<IEnumerable<CustGroup>> GetCustGroupsForGlobalAdminAsync(int custGroupId)
        {
            try
            {
                var customers = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).Distinct().ToList();
                var custGroups = _dbContext.CustomerGroupMappings.Where(c => customers.Contains(c.CustomerId) && c.CustGroup != null && c.CustGroup.IsCustom).Select(c => c.CustGroup).Distinct().ToList();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return custGroups;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<IEnumerable<Continent>> GetContinentsAsync()
        {
            try
            {
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return _dbContext.Continent.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<IEnumerable<InventoryMappings>> GetCustomerFacingAsync(int customerGroupId)
        {
            try
            {
                var groupCustomers = _dbContext.CustomerGroupMappings.Where(m => m.CustGroupId == customerGroupId).ToList();
                if (groupCustomers == null)
                {
                    return null;
                }
                var customerIds = groupCustomers.Select(m => m.CustomerId).ToList();
                var orderIds = await _dbContext.Orders.Where(o => customerIds.Contains(o.CustomerId) 
                //&& o.OrderStatusId != 4
                && !o.isDeleted).Select(o => o.Id).ToListAsync();
                var partNumbers = await _dbContext.OrderInfo.Where(x => orderIds.Contains(x.OrderId)).Select(x => x.PartNumber.PartNumber).ToListAsync();
                var inventoryMappings = await _dbContext.InventoryMappings.Where(p => !p.isDeleted && partNumbers.Contains(p.PartNumber)).OrderBy(m => m.PartNumber).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return inventoryMappings;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<IEnumerable<GenericViewModel>> GetOrderNickName(int customerGroupId)
        {
            var groupCustomers = _dbContext.CustomerGroupMappings.Where(m => m.CustGroupId == customerGroupId).ToList();
            if (groupCustomers == null)
            {
                return null;
            }
            var customerIds = groupCustomers.Select(m => m.CustomerId).ToList();
            var nickNameOrders = await _dbContext.OrderNickName.Where(m => customerIds.Contains(m.CustomerId) && m.Active && !m.isDeleted).OrderBy(m => m.NickName).ToListAsync();

            var nickNameOrderData = nickNameOrders.Select(s => new GenericViewModel()
            {
                Id = s.Id,
                Name = s.NickName
            });
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            return nickNameOrderData;
        }

        public async Task<IEnumerable<GenericViewModel>> GetOrderNickNameFilter(int custGroupId)
        {
            var customerIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
            var nickNameOrders = await _dbContext.Orders.Where(m => customerIds.Contains(m.CustomerId) && m.OrderTypeId == (int)OrderTypeEnum.Leased && m.Active && !m.isDeleted).ToListAsync();
            List<string?> nickNamelst = nickNameOrders.Select(s => s.OrderNickName!=null ? s.OrderNickName.NickName : s.OrderNumber).ToList();
            nickNamelst = nickNamelst.Distinct().ToList();

            Dictionary<int, string?> nickNameValues = new();
            int key = 1;
            foreach (string? nickName in nickNamelst)
            {
                nickNameValues.Add(key, nickName);
                key++;
            }
            var nickNameOrderData = nickNameValues.Select(s => new GenericViewModel()
            {
                Id = s.Key,
                Name = s.Value
            });
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            return nickNameOrderData;
        }

        public async Task<BaseViewModel> AddOrderNickName(OrderNickNameModel orderNickNameModel, int customerId)
        {
            try
            {
                var orders = await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == orderNickNameModel.OrderId && o.OrderTypeId == (int)OrderTypeEnum.Leased && o.Active && !o.isDeleted);
                customerId = orders != null ? orders.CustomerId : 0;
                if (orders != null)
                {
                    if (!string.IsNullOrEmpty(orderNickNameModel?.NickName?.ToLower()))
                    {
                        var nickName = _dbContext.OrderNickName.FirstOrDefault(c => c.CustomerId == customerId && c.NickName == orderNickNameModel.NickName.ToLower() && c.Active && !c.isDeleted);
                        if (nickName != null)
                        {
                            _baseViewModel.ChangeState("An order with that Nick Name already exists. Try again with a different nick name or Select from DropDown.", HttpStatusCode.Ambiguous, id: nickName.Id);
                            return _baseViewModel;
                        }
                        else
                        {
                            OrderNickName orderNickName = new()
                            {
                                CustomerId = customerId,
                                NickName = orderNickNameModel.NickName
                            };
                            await _dbContext.OrderNickName.AddAsync(orderNickName);
                            var saved = await _dbContext.SaveChangesAsync();
                            if (saved > 0)
                                _baseViewModel.ChangeState("OrderNickName added successfully.", HttpStatusCode.Created, id: orderNickName.Id);

                            orderNickNameModel.NickNameId = orderNickName.Id;
                        }
                    }
                    if (orderNickNameModel?.NickNameId != null && orderNickNameModel?.NickNameId != 0)
                    {
                        orders.OrderNickNameId = orderNickNameModel?.NickNameId;
                    }
                    var orderSaved = await _dbContext.SaveChangesAsync();
                    if (orderSaved > 0)
                        _baseViewModel.ChangeState("Order details updated successfully.", HttpStatusCode.OK);
                    else
                        _baseViewModel.ChangeState("No changes made to order details.", HttpStatusCode.NotModified);

                    return _baseViewModel;
                }

                _baseViewModel.ChangeState("Order not found.", HttpStatusCode.BadRequest);
                return _baseViewModel;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return _baseViewModel;
            }
        }
    }
}
