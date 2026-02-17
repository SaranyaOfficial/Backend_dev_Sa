using QuitTracker.Service.IServices;
using static QRCoder.PayloadGenerator;
using System.Text;
using Newtonsoft.Json;
using QuiltTracker.Shared.ViewModel.EpicoreModels;
using System.Text.Json;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data;
using AutoMapper;
using QuiltTracker.Shared.ViewModel;
using System.Net;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Order;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using QuiltTracker.Data.Model.Inventory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace QuitTracker.Service.Services
{
    public class EpicoreSyncService : IEpicoreSyncService
    {
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EpicoreSyncService> _logger;
        public EpicoreSyncService(QTDBContext dbContext, BaseViewModel baseViewModel, IConfiguration configuration, ILogger<EpicoreSyncService> logger)
        {
            _dbContext = dbContext;
            _baseViewModel = baseViewModel;
            _configuration = configuration;
            _logger = logger;
        }
        public async Task<bool> SyncCustomerData()
        {
            try
            {
                int newAdded = 0, updated = 0;
                var companies = _dbContext.Company.ToList();
                var countries = _dbContext.Country.ToList();
                var states = _dbContext.States.ToList();
                var cities = _dbContext.Cities.ToList();
                var customerGroups = _dbContext.CustomerGroups.ToList();
                string url = $"{Constants.EpicoreCustomerUrl}";
                string content = await GetEpicoreResponse(url);
                var customerData = JsonConvert.DeserializeObject<CustomerParentData>(content);
                var existingCustomers = _dbContext.Customers.Where(c => c.IsEpicoreIntegrated);
                foreach (var customer in existingCustomers)
                {
                    customer.isDeleted = true;
                    if (customer.CustGroup != null && customer.CustGroup.IsCustom)
                        customer.CustGroup.isDeleted = true;
                }
                var newCustomers = new List<Customer>();
                //var customers = MapCustomerResponse(customerData?.Value);
                foreach (var customer in customerData?.Value)
                {
                    try
                    {
                        var company = companies.FirstOrDefault(c => c.Name.ToLower() == customer.Customer_Company.ToLower());
                        var country = !string.IsNullOrEmpty(customer.Customer_Country) ? VerifyCountry(customer.Customer_Country, countries) : null;
                        var state = !string.IsNullOrEmpty(customer.Customer_State) ? VerifyState(customer.Customer_State, country, states) : null;
                        var city = !string.IsNullOrEmpty(customer.Customer_City) ? VerifyCity(customer.Customer_City, state, cities) : null;
                        var customerGroup = customerGroups.FirstOrDefault(c => c.Company == company && !string.IsNullOrEmpty(customer.Customer_GroupCode) && c.GroupCode == customer.Customer_GroupCode);
                        var existingCustomer = _dbContext.Customers.FirstOrDefault(c => !string.IsNullOrEmpty(customer.Customer_CustId) && c.CustomerId == customer.Customer_CustId && c.CustNum == customer.Customer_CustNum);
                        if (existingCustomer == null)
                        {
                            existingCustomer = newCustomers.FirstOrDefault(c => c.CustomerId == customer.Customer_CustId && c.CustNum == customer.Customer_CustNum);
                            if (existingCustomer == null)
                            {
                                existingCustomer = new();
                                MapCustomer(customer, company, customerGroup, existingCustomer, country, city);
                                newCustomers.Add(existingCustomer);
                                _dbContext.Customers.Add(existingCustomer);
                                newAdded++;
                            }
                            else
                            {
                                MapCustomer(customer, company, customerGroup, existingCustomer, country, city);
                            }
                        }
                        else
                        {
                            MapCustomer(customer, company, customerGroup, existingCustomer, country, city);
                            updated++;
                        }
                        await _dbContext.SaveChangesAsync();
                        //var customersWithSameGroup = _dbContext.Customers.Where(c => c.Name == existingCustomer.Name && c.CustomerNumber == existingCustomer.CustomerNumber && !c.isDeleted && c.Active).Select(c => c.Id);

                        CustGroup custGroupForCustomer = _dbContext.CustGroups.FirstOrDefault(c => c.IsCustom && (c.CustomerNumber == existingCustomer.CustomerNumber));
                        if (custGroupForCustomer == null)
                        {
                            //custGroupForCustomer = _dbContext.CustGroups.FirstOrDefault(c => c.IsCustom && c.Name == existingCustomer.Name && c.CustNum == customer.Customer_CustNum);
                            //if (custGroupForCustomer == null)
                            //{
                            CustGroup newCustGroup = new CustGroup()
                            {
                                Name = existingCustomer.Name,
                                CustomerNumber = existingCustomer.CustomerNumber,
                                PhoneNumber = existingCustomer.PhoneNumber,
                                SpecialCustomer = existingCustomer.SpecialCustomer,
                                CustNum = existingCustomer.CustNum,
                                City = existingCustomer.City,
                                Country = existingCustomer.Country,
                                CustomerType = existingCustomer.CustomerType,
                                CustomerTypeId = existingCustomer.CustomerTypeId,
                                IsFreightForwarder = existingCustomer.IsFreightForwarder,
                                IsCustom = true,
                                isDeleted = false,
                                Active = true,
                                Message = ""
                            };
                            _dbContext.CustGroups.Add(newCustGroup);
                            CustomerGroupMappings newCustomerGroupMappings = new CustomerGroupMappings()
                            {
                                Customer = existingCustomer,
                                CustomerId = existingCustomer.Id,
                                CustGroup = newCustGroup,
                                CustGroupId = newCustGroup.Id
                            };
                            _dbContext.CustomerGroupMappings.Add(newCustomerGroupMappings);
                            await _dbContext.SaveChangesAsync();
                            existingCustomer.CustGroupId = newCustGroup.Id;
                            //}

                        }
                        else
                        {
                            custGroupForCustomer.SpecialCustomer = existingCustomer.SpecialCustomer;
                            custGroupForCustomer.CustNum = existingCustomer.CustNum;
                            custGroupForCustomer.City = existingCustomer.City;
                            custGroupForCustomer.Country = existingCustomer.Country;
                            custGroupForCustomer.PhoneNumber = existingCustomer.PhoneNumber;
                            custGroupForCustomer.IsFreightForwarder = existingCustomer.IsFreightForwarder;
                            custGroupForCustomer.CustomerType = existingCustomer.CustomerType;
                            custGroupForCustomer.CustomerTypeId = existingCustomer.CustomerTypeId;
                            custGroupForCustomer.isDeleted = false;
                            if (custGroupForCustomer.Message == null) custGroupForCustomer.Message = "";
                            var custGroupMapping = _dbContext.CustomerGroupMappings.FirstOrDefault(c => c.CustomerId == existingCustomer.Id && c.CustGroup.IsCustom && !c.CustGroup.isDeleted && c.CustGroup.Active);
                            //var custGroup = custGroupMapping?.CustGroup;
                            if (custGroupMapping == null)
                            {
                                CustomerGroupMappings newCustomerGroupMappings = new CustomerGroupMappings()
                                {
                                    Customer = existingCustomer,
                                    CustomerId = existingCustomer.Id,
                                    CustGroup = custGroupForCustomer,
                                    CustGroupId = custGroupForCustomer.Id
                                };
                                _dbContext.CustomerGroupMappings.Add(newCustomerGroupMappings);
                                existingCustomer.CustGroupId = custGroupForCustomer.Id;
                            }
                            else
                            {
                                custGroupMapping.CustomerId = existingCustomer.Id;
                                custGroupMapping.CustGroupId = custGroupForCustomer.Id;
                                existingCustomer.CustGroupId = custGroupForCustomer.Id;
                            }

                        }
                        //else 
                        //{
                        //    custGroup.SpecialCustomer = existingCustomer.SpecialCustomer;
                        //    custGroup.CustNum = existingCustomer.CustNum;
                        //    custGroup.City = existingCustomer.City;
                        //    custGroup.PhoneNumber = existingCustomer.PhoneNumber;
                        //    custGroup.IsFreightForwarder = existingCustomer.IsFreightForwarder;
                        //    custGroup.CustomerType = existingCustomer.CustomerType;
                        //    custGroup.CustomerTypeId = existingCustomer.CustomerTypeId;
                        //    if(custGroup.Message==null) custGroup.Message = "";
                        //    custGroupMapping.CustomerId = existingCustomer.Id;
                        //    custGroupMapping.CustGroupId = custGroup.Id;
                        //    existingCustomer.CustGroupId = custGroup.Id;
                        //}
                        await _dbContext.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error while syncing customer {customer.Customer_Company} {customer.Customer_CustId} {customer.Customer_CustNum}. {ex.Message}");
                        continue;
                    }
                }
                //if (newCustomers.Count > 0)
                //{
                //    _dbContext.Customers.AddRange(newCustomers);
                //}
                //await _dbContext.SaveChangesAsync();
                _baseViewModel.ChangeState($"Customers synced successfully. {customerData?.Value.Count} customer processed. {updated} customer updated. {newAdded} customer newly added.", HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(ex.Message, HttpStatusCode.InternalServerError);
                return false;
            }

        }

        private static void MapCustomer(CustomerData customer, Company? company, CustomerGroup? customerGroup, Customer? existingCustomer, Country? country, City? city)
        {
            existingCustomer.CustomerNumber = customer.Customer_CustId;
            existingCustomer.CustomerId = customer.Customer_CustId;
            existingCustomer.CustNum = customer.Customer_CustNum;
            existingCustomer.Name = customer.Customer_Name;
            existingCustomer.GroupCode = customer.Customer_GroupCode;
            existingCustomer.PhoneNumber = customer.Customer_PhoneNum;
            existingCustomer.Company = company;
            existingCustomer.CustomerGroup = customerGroup;
            existingCustomer.IsEpicoreIntegrated = true;
            existingCustomer.isDeleted = false;
            existingCustomer.Active = true;
            existingCustomer.SpecialCustomer = customer.Customer_CheckBox01;
            existingCustomer.SysRevID = customer.Customer_SysRevID;
            existingCustomer.Message = existingCustomer.Message ?? "";
            existingCustomer.City = city;
            existingCustomer.IsFreightForwarder = customer.Customer_FreightForwarder_c;
            existingCustomer.Country = country;
        }

        public async Task<bool> SyncCustomerGroupData()
        {
            try
            {
                int newAdded = 0, updated = 0;
                var companies = _dbContext.Company.ToList();
                string url = $"{Constants.EpicoreCustomerGroupUrl}";
                string content = await GetEpicoreResponse(url);
                var customerGroupData = JsonConvert.DeserializeObject<CustomerGroupParentData>(content);
                var existingCustomerGroups = _dbContext.CustomerGroups.ToList();
                foreach (var customerGroup in existingCustomerGroups)
                {
                    customerGroup.isDeleted = true;
                }
                //var customerGroups = MapCustomerGroupResponse(customerGroupData?.Value);
                foreach (var customerGroup in customerGroupData?.Value)
                {
                    try
                    {
                        var company = companies.FirstOrDefault(c => c.Name.ToLower() == customerGroup.CustGrup_Company.ToLower());
                        var existingCustomerGroup = _dbContext.CustomerGroups.FirstOrDefault(c => c.Company == company && !string.IsNullOrEmpty(customerGroup.CustGrup_GroupCode) && c.GroupCode == customerGroup.CustGrup_GroupCode);
                        if (existingCustomerGroup != null)
                        {
                            //if (existingCustomerGroup.SysRevID == customerGroup.CustGrup_SysRevID)
                            //{
                            //    continue;
                            //}
                            existingCustomerGroup.GroupDesc = customerGroup.CustGrup_GroupDesc;
                            existingCustomerGroup.isDeleted = false;
                            existingCustomerGroup.Active = true;
                            existingCustomerGroup.SysRevID = customerGroup.CustGrup_SysRevID;
                            await _dbContext.SaveChangesAsync();
                            updated++;
                        }
                        else
                        {
                            CustomerGroup currentCustomerGroup = new CustomerGroup()
                            {
                                GroupCode = customerGroup.CustGrup_GroupCode,
                                GroupDesc = customerGroup.CustGrup_GroupDesc,
                                Company = company,
                                isDeleted = false,
                                Active = true,
                                SysRevID = customerGroup.CustGrup_SysRevID
                            };
                            newAdded++;
                            _dbContext.CustomerGroups.Add(currentCustomerGroup);
                            await _dbContext.SaveChangesAsync();
                        }
                    }
                    catch (Exception ex)
                    {
                        continue;
                    }
                }
                //await _dbContext.SaveChangesAsync();
                _baseViewModel.ChangeState($"Customer Groups synced successfully. {customerGroupData?.Value.Count} customer groups processed. {updated} customer groups updated. {newAdded} customer groups newly added.", HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(ex.Message, HttpStatusCode.InternalServerError);
                return false;
            }

        }
        public async Task<bool> SyncShipToData()
        {
            try
            {
                int newAdded = 0, updated = 0;
                string url = $"{Constants.EpicoreShipToUrl}";
                string content = await GetEpicoreResponse(url);
                var shipToData = JsonConvert.DeserializeObject<ShipToParentData>(content);
                //_dbContext.Configuration.AutoDetectChangesEnabled = false;
                var existingShipTos = _dbContext.Locations.Where(l => !l.isDeleted);
                List<Location> processedShipTos = new List<Location>();
                var countries = _dbContext.Country.ToList();
                var states = _dbContext.States.ToList();
                var cities = _dbContext.Cities.ToList();
                var locationTypes = _dbContext.LocationTypes.ToList();
                var newLocations = new List<Location>();
                foreach (var shipTo in existingShipTos)
                {
                    shipTo.isDeleted = true;
                }
                //var shipTos = MapShipToResponse(shipToData?.Value);
                var companies = _dbContext.Company.ToList();
                foreach (var shipTo in shipToData?.Value)
                {
                    try
                    {
                        var company = companies.FirstOrDefault(c => c.Name.ToLower() == shipTo.ShipTo_Company.ToLower());
                        var country = !string.IsNullOrEmpty(shipTo.ShipTo_Country) ? VerifyCountry(shipTo.ShipTo_Country, countries) : null;
                        var state = !string.IsNullOrEmpty(shipTo.ShipTo_State) ? VerifyState(shipTo.ShipTo_State, country, states) : null;
                        var city = !string.IsNullOrEmpty(shipTo.ShipTo_City) ? VerifyCity(shipTo.ShipTo_City, state, cities) : null;
                        Customer customer = new Customer();
                        if (company != null)
                        {
                            customer = _dbContext.Customers.FirstOrDefault(c => c.CustNum == shipTo.ShipTo_CustNum && c.Company == company);
                            if (customer == null)
                            {
                                continue;
                            }
                            var existingShipTo = _dbContext.Locations.FirstOrDefault(c => c.CustomerId == ((customer != null) ? customer.Id : 0) && c.Address.ToLower().Trim() == shipTo.ShipTo_Address1.ToLower().Trim());
                            if (existingShipTo == null)
                            {
                                existingShipTo = newLocations.FirstOrDefault(c => c.CustomerId == ((customer != null) ? customer.Id : 0) && c.Address.ToLower().Trim() == shipTo.ShipTo_Address1.ToLower().Trim());
                                if (existingShipTo == null)
                                {
                                    Location currentShipTo = new Location();
                                    currentShipTo.CustomerId = customer?.Id ?? 0;
                                    MapShipToLocation(locationTypes, shipTo, country, state, city, currentShipTo);
                                    newLocations.Add(currentShipTo);
                                    processedShipTos.Add(currentShipTo);
                                    newAdded++;
                                }
                                else
                                {
                                    MapShipToLocation(locationTypes, shipTo, country, state, city, existingShipTo);
                                    processedShipTos.Add(existingShipTo);
                                }
                            }
                            else
                            {
                                MapShipToLocation(locationTypes, shipTo, country, state, city, existingShipTo);
                                processedShipTos.Add(existingShipTo);
                                updated++;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error while syncing shipto {shipTo.ShipTo_Company} {shipTo.ShipTo_CustNum} {shipTo.ShipTo_ShipToNum}. {ex.Message}");
                        continue;
                    }
                }
                if (newLocations.Count > 0)
                {
                    _dbContext.Locations.AddRange(newLocations);
                }
                var manualShipTos = existingShipTos.ToList().Except(processedShipTos).Where(l => !l.IsEpicoreIntegrated);
                foreach(var shipTo in manualShipTos) 
                {
                    shipTo.isDeleted = false;
                }
                await _dbContext.SaveChangesAsync();
                _baseViewModel.ChangeState($"ShipTo Locations synced successfully. {shipToData?.Value.Count} ShipTo Locations processed. {updated} ShipTo Locations updated. {newAdded} ShipTo Locations newly added.", HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(ex.Message, HttpStatusCode.InternalServerError);
                return false;
            }

        }

        private static void MapShipToLocation(List<LocationType> locationTypes, ShipToData shipTo, Country? country, State? state, City? city, Location currentShipTo)
        {
            currentShipTo.ShipToNum = shipTo.ShipTo_ShipToNum;
            currentShipTo.Name = shipTo.ShipTo_Name;
            currentShipTo.Address = shipTo.ShipTo_Address1;
            currentShipTo.Address2 = shipTo.ShipTo_Address2;
            currentShipTo.Address3 = shipTo.ShipTo_Address3;
            currentShipTo.Zip = shipTo.ShipTo_ZIP;
            currentShipTo.PhoneNumber = shipTo.ShipTo_PhoneNum;
            currentShipTo.isDeleted = (shipTo.ShipTo_NotUsedQT_c) ? true : false;
            currentShipTo.Active = (shipTo.ShipTo_NotUsedQT_c) ? false : true;
            currentShipTo.IsEpicoreIntegrated = true;
            currentShipTo.State = state;
            currentShipTo.Country = country;
            currentShipTo.City = (city != null) ? city.Name : "";
            currentShipTo.SysRevID = shipTo.ShipTo_SysRevID;
            currentShipTo.LocationType = locationTypes.FirstOrDefault(l => l.Name.ToLower() == "customer location");
            currentShipTo.IsConsigned = shipTo.ShipTo_Consignment_c;
            currentShipTo.RegionId = currentShipTo.Customer?.Company?.Id;
            currentShipTo.IsFreightForwarder = shipTo.Customer_FreightForwarder_c;
            currentShipTo.NotUsedQT = shipTo.ShipTo_NotUsedQT_c;
        }

        public async Task<bool> SyncOrderData()
        {
            try
            {
                int newAdded = 0, updated = 0;
                string content = await GetEpicoreResponse(Constants.EpicoreOrderUrl);
                var orderData = JsonConvert.DeserializeObject<OrderParentData>(content);
                string transfercontent = await GetEpicoreResponse(Constants.EpicoreTransferOrderUrl);
                var transferOrderData = JsonConvert.DeserializeObject<TFOrderParentData>(transfercontent);
                var existingOrders = _dbContext.Orders.Where(l => l.IsEpicoreIntegrated && !l.isDeleted);
                var orderStatuses = _dbContext.OrderStatus.ToList();
                var orderType = _dbContext.OrderType.FirstOrDefault(o => o.Type.ToLower() == "purchased");
                var transferOrderType = _dbContext.OrderType.FirstOrDefault(o => o.Type.ToLower() == "transfer");
                var partNumbers = _dbContext.InventoryMappings.Where(i => !i.isDeleted).ToList();
                //var orderInfos = _dbContext.OrderInfo.ToList();
                var shipTos = _dbContext.Locations.Where(l => (!l.isDeleted || l.NotUsedQT)).ToList();
                var customers = _dbContext.Customers.Where(c => !c.isDeleted).ToList();

                var newOrders = new List<Order>();
                foreach (var order in existingOrders)
                {
                    order.isDeleted = true;
                }
                var companies = _dbContext.Company.ToList();
                int processed = 0;
                foreach (var order in orderData?.Value.ToList().Where(o => o.OrderHed_OrderDate >= DateTime.Parse("05/09/2025")))
                {
                    processed++;
                    try
                    {
                        Location shipTo = null;
                        var company = companies?.FirstOrDefault(c => c.Name.ToLower() == order.OrderHed_Company.ToLower());
                        if (company != null)
                        {
                            var customer = customers?.FirstOrDefault(c => c.CustNum == order.OrderHed_CustNum && c.Company == company);
                            if (customer == null)
                            {
                                continue;
                            }
                            //if (!string.IsNullOrEmpty(order.OrderHed_ShipToNum))
                            //{
                            shipTo = shipTos.FirstOrDefault(s => s.Customer == customer && !string.IsNullOrEmpty(order.OrderHed_ShipToNum) && s.ShipToNum == order.OrderHed_ShipToNum);
                            //    if (shipTo == null)
                            //    {
                            //        continue;
                            //    }
                            //}
                            //if (shipTo != null && shipTo.NotUsedQT) 
                            //{
                            //    var newShipTo = shipTos.FirstOrDefault(s => s.Address.Trim().ToLower() == shipTo.Address.Trim().ToLower() && !s.NotUsedQT && s.Customer != null && s.Customer.IsFreightForwarder);
                            //    shipTo = newShipTo ?? shipTo;
                            //}
                            var partNumber = partNumbers.FirstOrDefault(p => !string.IsNullOrEmpty(order.OrderDtl_PartNum) && p.PartNumber == order.OrderDtl_PartNum);
                            //if (partNumber == null)
                            //{
                            //    continue;
                            //}
                            var existingOrder = _dbContext.Orders.FirstOrDefault(o => o.CustomerId == ((customer != null) ? customer.Id : 0) && o.OrderNumber.Trim().ToLower() == order.OrderHed_OrderNum.ToString().Trim().ToLower());
                            if (existingOrder == null)
                            {
                                existingOrder = newOrders.FirstOrDefault(o => o.CustomerId == ((customer != null) ? customer.Id : 0) && o.OrderNumber.Trim().ToLower() == order.OrderHed_OrderNum.ToString().Trim().ToLower());
                                if (existingOrder == null)
                                {
                                    Order currentOrder = new Order();
                                    currentOrder.CustomerId = customer?.Id ?? 0;
                                    currentOrder.OrderNumber = order.OrderHed_OrderNum.ToString();
                                    MapSaleOrder(orderStatuses, orderType, order, shipTo, partNumber, currentOrder);
                                    newAdded++;
                                    newOrders.Add(currentOrder);
                                }
                                else
                                {
                                    MapSaleOrder(orderStatuses, orderType, order, shipTo, partNumber, existingOrder);
                                }
                            }
                            else
                            {
                                MapSaleOrder(orderStatuses, orderType, order, shipTo, partNumber, existingOrder);
                                updated++;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error while syncing Order {order.OrderHed_Company} {order.OrderHed_CustNum} {order.OrderHed_OrderNum}. {ex.Message}");
                        continue;
                    }
                    if (processed > newAdded + updated)
                    {

                    }
                }
                foreach (var order in transferOrderData?.Value.ToList().Where(o => o.TFOrdHed_OrderDate >= DateTime.Parse("05/09/2025")))
                {
                    try
                    {
                        Location shipTo = null;
                        var company = companies.FirstOrDefault(c => c.Name.ToLower() == order.TFOrdHed_Company.ToLower());
                        if (company != null)
                        {
                            var customer = _dbContext.Customers.FirstOrDefault(c => c.CustNum == order.TFOrdHed_CustNum_c && c.Company == company);
                            if (customer == null)
                            {
                                continue;
                            }
                            shipTo = shipTos.FirstOrDefault(s => s.Customer == customer && !string.IsNullOrEmpty(order.TFOrdHed_ShipToNum_c) && s.ShipToNum == order.TFOrdHed_ShipToNum_c);
                            //if (shipTo == null)
                            //{
                            //    continue;
                            //}
                            var partNumber = partNumbers.FirstOrDefault(p => !string.IsNullOrEmpty(order.TFOrdDtl_PartNum) && p.PartNumber == order.TFOrdDtl_PartNum);
                            //if (partNumber == null)
                            //{
                            //    continue;
                            //}
                            var existingOrder = _dbContext.Orders.FirstOrDefault(o => o.CustomerId == ((customer != null) ? customer.Id : 0) && o.OrderNumber.Trim().ToLower() == order.TFOrdHed_TFOrdNum.Trim().ToLower());

                            if (existingOrder == null)
                            {
                                existingOrder = newOrders.FirstOrDefault(o => o.CustomerId == ((customer != null) ? customer.Id : 0) && o.OrderNumber.Trim().ToLower() == order.TFOrdHed_TFOrdNum.ToString().Trim().ToLower());
                                if (existingOrder == null)
                                {
                                    Order currentOrder = new Order();
                                    currentOrder.CustomerId = customer?.Id ?? 0;
                                    currentOrder.OrderNumber = order.TFOrdHed_TFOrdNum.ToString();
                                    MapTransferOrder(orderStatuses, transferOrderType, order, shipTo, partNumber, currentOrder);
                                    newAdded++;
                                    newOrders.Add(currentOrder);
                                }
                                else
                                {
                                    MapTransferOrder(orderStatuses, transferOrderType, order, shipTo, partNumber, existingOrder);
                                }
                            }
                            else
                            {
                                MapTransferOrder(orderStatuses, transferOrderType, order, shipTo, partNumber, existingOrder);
                                updated++;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error while syncing Order {order.TFOrdHed_Company} {order.TFOrdHed_CustNum_c} {order.TFOrdHed_TFOrdNum}. {ex.Message}");
                        continue;
                    }
                }
                if (newOrders.Count > 0)
                {
                    _dbContext.Orders.AddRange(newOrders);
                }
                await _dbContext.SaveChangesAsync();
                _baseViewModel.ChangeState($"Orders synced successfully. {orderData?.Value.Count + transferOrderData?.Value.Count} Orders processed. {updated} Orders updated. {newAdded} Orders newly added.", HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(ex.Message, HttpStatusCode.InternalServerError);
                return false;
            }

        }

        private static void MapTransferOrder(List<OrderStatus> orderStatuses, OrderType? transferOrderType, TFOrderData order, Location? shipTo, InventoryMappings? partNumber, Order? existingOrder)
        {
            existingOrder.OrderStatus = order.TFOrdHed_OpenOrder ? orderStatuses.FirstOrDefault(o => o.Status.ToLower() == "open") : orderStatuses.FirstOrDefault(o => o.Status.ToLower() == "closed");
            existingOrder.OrderDate = (DateTime)(order.TFOrdHed_OrderDate ?? DateTime.Now);
            existingOrder.PONumber = order.TFOrdHed_PO_c;
            existingOrder.CreatedDate = (DateTime)(order.TFOrdDtl_RequestDate ?? DateTime.Now);
            existingOrder.ShipToNum = order.TFOrdHed_ShipToNum_c;
            existingOrder.OrderType = transferOrderType;
            existingOrder.SysRevID = order.TFOrdDtl_SysRevID;
            existingOrder.ShipTo = shipTo ?? null;
            existingOrder.isDeleted = false;
            existingOrder.Active = true;
            existingOrder.IsEpicoreIntegrated = true;
            existingOrder.ShipViaCode = order.TFOrdHed_ShipViaCode;
            var existingOrderInfo = existingOrder.OrderInfo?.FirstOrDefault(o => o.OrderLine == order.TFOrdDtl_TFOrdLine);
            if (partNumber != null)
            {
                if (existingOrderInfo != null)
                {
                    existingOrderInfo.OpenLine = order.TFOrdDtl_OpenLine;
                    existingOrderInfo.PartNumber = partNumber;
                    existingOrderInfo.PackNum = order.TFShipDtl_PackNum;
                    existingOrderInfo.QuiltType = partNumber.QuiltType;
                    existingOrderInfo.QuiltsAdded = (int)(order.TFOrdDtl_OurStockQty ?? 0);
                    existingOrderInfo.QuiltsRemaining = (int)(order.TFOrdDtl_OurStockQty ?? 0);
                }
                else
                {
                    OrderInfo currentOrderInfo = new OrderInfo();
                    List<OrderInfo> orderInfos = new List<OrderInfo>();
                    currentOrderInfo.AddedOn = order.TFOrdDtl_RequestDate.HasValue ? order.TFOrdDtl_RequestDate.Value : DateTime.UtcNow;
                    currentOrderInfo.OpenLine = order.TFOrdDtl_OpenLine;
                    currentOrderInfo.OrderLine = order.TFOrdDtl_TFOrdLine;
                    currentOrderInfo.PartNumber = partNumber;
                    currentOrderInfo.PackNum = order.TFShipDtl_PackNum;
                    currentOrderInfo.QuiltType = partNumber.QuiltType;
                    currentOrderInfo.QuiltsAdded = (int)(order.TFOrdDtl_OurStockQty ?? 0);
                    currentOrderInfo.QuiltsRemaining = (int)(order.TFOrdDtl_OurStockQty ?? 0);
                    currentOrderInfo.OrderLine = order.TFOrdDtl_TFOrdLine;
                    if (existingOrder.OrderInfo == null)
                    {
                        existingOrder.OrderInfo = orderInfos;
                    }
                    existingOrder.OrderInfo.Add(currentOrderInfo);
                }
            }
            if (existingOrder.OrderInfo != null)
                existingOrder.TotalQuilts = existingOrder.OrderInfo.Sum(o => o.QuiltsAdded);
        }

        private static void MapSaleOrder(List<OrderStatus> orderStatuses, OrderType? orderType, OrderData order, Location? shipTo, InventoryMappings? partNumber, Order? existingOrder)
        {
            existingOrder.OrderStatus = order.OrderHed_OpenOrder ? orderStatuses.FirstOrDefault(o => o.Status.ToLower() == "open") : orderStatuses.FirstOrDefault(o => o.Status.ToLower() == "closed");
            existingOrder.OrderDate = (DateTime)(order.OrderHed_OrderDate ?? DateTime.Now);
            existingOrder.PONumber = order.OrderHed_PONum;
            existingOrder.CreatedDate = (DateTime)(order.OrderHed_RequestDate ?? DateTime.Now);
            existingOrder.ShipToCustNum = order.OrderHed_ShipToCustNum;
            existingOrder.ShipToNum = order.OrderHed_ShipToNum;
            existingOrder.OrderType = orderType;
            existingOrder.SysRevID = order.OrderHed_SysRevID;
            existingOrder.ShipTo = shipTo ?? null;
            existingOrder.isDeleted = false;
            existingOrder.Active = true;
            existingOrder.IsEpicoreIntegrated = true;
            existingOrder.ShipViaCode = order.OrderHed_ShipViaCode;
            if (partNumber != null)
            {
                var existingOrderInfo = existingOrder.OrderInfo?.FirstOrDefault(o => o.OrderLine == order.OrderDtl_OrderLine);
                if (existingOrderInfo != null)
                {
                    existingOrderInfo.OpenLine = order.OrderDtl_OpenLine;
                    existingOrderInfo.PartNumber = partNumber;
                    existingOrderInfo.QuiltType = partNumber.QuiltType;
                    existingOrderInfo.QuiltsAdded = (int)(order.OrderDtl_OrderQty ?? 0);
                    existingOrderInfo.QuiltsRemaining = (int)(order.OrderDtl_OrderQty ?? 0);
                }
                else
                {
                    OrderInfo currentOrderInfo = new OrderInfo();
                    List<OrderInfo> orderInfos = new List<OrderInfo>();
                    currentOrderInfo.AddedOn = order.OrderHed_RequestDate.HasValue ? order.OrderHed_RequestDate.Value : DateTime.UtcNow;
                    currentOrderInfo.OpenLine = order.OrderDtl_OpenLine;
                    currentOrderInfo.OrderLine = order.OrderDtl_OrderLine;
                    currentOrderInfo.PartNumber = partNumber;
                    currentOrderInfo.QuiltType = partNumber.QuiltType;
                    currentOrderInfo.QuiltsAdded = (int)(order.OrderDtl_OrderQty ?? 0);
                    currentOrderInfo.QuiltsRemaining = (int)(order.OrderDtl_OrderQty ?? 0);
                    currentOrderInfo.OrderLine = order.OrderDtl_OrderLine;
                    if (existingOrder.OrderInfo == null)
                    {
                        existingOrder.OrderInfo = orderInfos;
                    }
                    existingOrder.OrderInfo.Add(currentOrderInfo);
                }
            }
            if (existingOrder.OrderInfo != null)
                existingOrder.TotalQuilts = existingOrder.OrderInfo.Sum(o => o.QuiltsAdded);
        }
        public async Task<string> GetTransOrderReceipt(string url, string company, int? packNum)
        {
            string transReceipt = "";
            var httpClient = InitializeClient(url);
            httpClient.DefaultRequestHeaders.Add(Constants.CurrentCompanyHeader, company);
            httpClient.DefaultRequestHeaders.Add(Constants.PlantHeader, Constants.PlantValue);
            url = $"{_configuration["EpicorUrl"]}{_configuration["EpicorInstanceName"]}{Constants.EpicoreCreateSaleOrderInitialUrl}/{company}{Constants.EpicoreTransOrderReceipt}";
            var response = await httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                transReceipt = await response.Content.ReadAsStringAsync();
            }
            return transReceipt;
        }
        public async Task<bool> CreateSaleOrder(string url, AddSaleOrder saleOrder, int transferOrderId)
        {
            try
            {
                var httpClient = InitializeClient(url);
                httpClient.DefaultRequestHeaders.Add(Constants.CurrentCompanyHeader, saleOrder.Company);
                var orderstring = saleOrder.ToString();
                url = $"{_configuration["EpicorUrl"]}{url}";
                //var postcontent = new StringContent(saleOrder.ToString(), Encoding.UTF8, "application/json");
                // For debugging purposes
                var jsonContent = JsonConvert.SerializeObject(saleOrder);
                //var result = httpClient.PostAsync(url, jsonContent).Result;
                HttpResponseMessage result = httpClient.PostAsJsonAsync(url, saleOrder).Result;
                string content = string.Empty;

                using (StreamReader stream = new StreamReader(result.Content.ReadAsStreamAsync().Result))
                {
                    content = stream.ReadToEnd();
                }
                if (result.StatusCode == HttpStatusCode.Created)
                {
                    var saleOrderData = JsonConvert.DeserializeObject<SaleOrderResponse>(content);
                    ConfirmSaleOrderResponse confirmSaleOrderResponse = new ConfirmSaleOrderResponse()
                    {
                        Company = saleOrderData.Company,
                        OrderNum = saleOrderData.OrderNum,
                        ReadyToCalc = true
                    };
                    SaleOrderMappings saleOrderMapping = new SaleOrderMappings()
                    {
                        TransferOrderId = transferOrderId,
                        SellOrderNumber = saleOrderData.OrderNum.ToString(),
                        PONumber = saleOrder.PONum,
                        IsReadyToCalc = false
                    };
                    _dbContext.SaleOrderMappings.Add(saleOrderMapping);
                    HttpResponseMessage confirmResult = httpClient.PostAsJsonAsync(url, confirmSaleOrderResponse).Result;
                    if (confirmResult.StatusCode == HttpStatusCode.Created)
                    {
                        saleOrderMapping.IsReadyToCalc = true;
                        return true;
                    }
                    else
                    {
                        _logger.LogError(null, confirmResult.ToString());
                        saleOrderMapping.IsReadyToCalc = false;
                        return true;
                    }
                }
                else
                {
                    _logger.LogError(null, result.ToString());
                    return false;
                }
            }
            catch (Exception ex)
            {
                //throw;
                _logger.LogError(ex, ex.Message);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }

        }

        public async Task<bool> AutomateTransferOrderReceipt(AutomateTransferReceiptModel receiptModel)
        {
            try
            {
                var httpClient = InitializeClient($"{Constants.EpicoreautomateTranferReceiptUrl}");
                var receiptstring = receiptModel.ToString();
                var url = $"{_configuration["EpicorUrl"]}{_configuration["EpicorInstanceName"]}{Constants.EpicoreautomateTranferReceiptUrl}";
                //var postcontent = new StringContent(saleOrder.ToString(), Encoding.UTF8, "application/json");
                // For debugging purposes
                var jsonContent = JsonConvert.SerializeObject(receiptModel);
                //var result = httpClient.PostAsync(url, jsonContent).Result;
                HttpResponseMessage result = httpClient.PostAsJsonAsync(url, receiptModel).Result;
                string content = string.Empty;

                using (StreamReader stream = new StreamReader(result.Content.ReadAsStreamAsync().Result))
                {
                    content = stream.ReadToEnd();
                }
                if (result.StatusCode == HttpStatusCode.OK)
                {
                    return true;
                }
                else
                {
                    _logger.LogError(null, result.ToString());
                    return false;
                }
            }
            catch (Exception ex)
            {
                //throw;
                _logger.LogError(ex, ex.Message);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }

        }


        private async Task<string> GetEpicoreResponse(string url)
        {
            var httpClient = InitializeClient(url);
            HttpResponseMessage response = httpClient.GetAsync($"{_configuration["EpicorUrl"]}{_configuration["EpicorInstanceName"]}{url}").Result;
            string content = string.Empty;

            using (StreamReader stream = new StreamReader(response.Content.ReadAsStreamAsync().Result))
            {
                content = stream.ReadToEnd();
            }
            return content;
        }

        private HttpClient InitializeClient(string url)
        {
            HttpMessageHandler handler = new HttpClientHandler();

            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri($"{_configuration["EpicorUrl"]}{_configuration["EpicorInstanceName"]}{url}"),
                Timeout = new TimeSpan(0, 2, 0)
            };

            httpClient.DefaultRequestHeaders.Add(Constants.ContentType, Constants.JsonContentType);
            httpClient.DefaultRequestHeaders.Add(Constants.ApiKey, _configuration["EpicorApiKey"]);

            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(_configuration["EpicorCreds"]);
            string val = System.Convert.ToBase64String(plainTextBytes);
            httpClient.DefaultRequestHeaders.Add(Constants.Authorization, Constants.Basic + val);
            return httpClient;

        }


        private Country VerifyCountry(string countryName, List<Country> countries)
        {
            if (countryName.ToLower() == "usa" || countryName.ToLower() == "us" || countryName.ToLower() == "America" || countryName.ToLower() == "u.s.a" || countryName.ToLower() == "u.s" || countryName.ToLower() == "united states")
            {
                return countries.FirstOrDefault(c => c.Name == "United States of America");
            }
            if (countryName.ToLower() == "uk" || countryName.ToLower() == "united kingdom" || countryName.ToLower() == "u.k")
            {
                return countries.FirstOrDefault(c => c.Name == "United Kingdom (UK)");
            }
            if (countryName.ToLower() == "uae" || countryName.ToLower() == "united arab emirates" || (countryName.ToLower() == "u.a.e"))
            {
                return countries.FirstOrDefault(c => c.Name == "United Arab Emirate");
            }
            var country = countries.FirstOrDefault(c => c.Name.ToLower() == countryName.ToLower());
            if (country != null)
            {
                return country;
            }
            else
            {
                Country newCountry = new Country()
                {
                    Name = countryName
                };
                _dbContext.Country.Add(newCountry);
                countries.Add(newCountry);
                //_dbContext.SaveChanges();
                return newCountry;
            }
        }

        private State VerifyState(string stateName, Country? country, List<State> states)
        {
            var state = states.FirstOrDefault(s => s.Name.ToLower() == stateName.ToLower() && s.CountryId == country?.Id);
            if (state != null)
            {
                return state;
            }
            else
            {
                State newState = new State()
                {
                    Name = stateName,
                    CountryId = country?.Id,
                    Country = country
                };
                _dbContext.States.Add(newState);
                states.Add(newState);
                //_dbContext.SaveChanges();
                return newState;
            }
        }

        private City VerifyCity(string cityName, State? state, List<City> cities)
        {
            var city = cities.FirstOrDefault(c => c.Name.ToLower() == cityName.ToLower() && c.StateId == state?.Id);
            if (city != null)
            {
                return city;
            }
            else
            {
                City newCity = new City()
                {
                    Name = cityName,
                    StateId = state?.Id,
                    State = state
                };
                _dbContext.Cities.Add(newCity);
                cities.Add(newCity);
                //_dbContext.SaveChanges();
                return newCity;
            }
        }
    }
}
