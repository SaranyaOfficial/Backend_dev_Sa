using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Migrations;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Data.Model.Shipment;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuiltTracker.Shared.ViewModel.Dashboard;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuiltTracker.Shared.ViewModel.Order;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Linq;
using System.Net;
using static iTextSharp.text.pdf.PdfDocument;

namespace QuitTracker.Service.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;
        private readonly IMapper _mapper;
        private readonly IParameterValidatorService _parameterValidator;
        public DashboardService(QTDBContext dbContext, BaseViewModel baseViewModel, IMapper mapper, IParameterValidatorService parameterValidator)
        {
            _dbContext = dbContext;
            _baseViewModel = baseViewModel;
            _mapper = mapper;
            _parameterValidator = parameterValidator;
        }
        public async Task<BaseViewModel> GetInventoryOverviewChartData(InventoryGraphRequestModel model, int userId, string userType)
        {
            if (!model.CustomerGroupId.Contains(0) && !model.LocationId.Contains(0) && !_parameterValidator.ValidateParameters(custGroupIds: model.CustomerGroupId.ToList(), locatIds: model.LocationId.ToList()))
            {
                return _baseViewModel;
            }
            List<int> customerIdsForCustGroup = new();
            if (model.CustomerGroupId.Length > 0)
            {
                customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => model.CustomerGroupId.Contains(c.CustGroupId) && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
            }
            var response = new DashboardChartViewModel();
            var filterquilts = FilterDashboardChartData(model, userId, userType);
            if (filterquilts != null)
            {
                var q = filterquilts.Select(m => m.QuiltId).ToList();

                if (userType == UserRole.GlobalCompanyAdmin || userType == UserRole.CustomerAdmin || userType == UserRole.CustomerManager)
                {
                    //var quiltCustFacingDesc = filterquilts.Where(m => (model.QuiltSize == 0 || m.Quilt.QuiltTypeId.Value == model.QuiltSize)).GroupBy(m => new { m.Quilt.QuiltType.Type, m.Quilt.QuiltSeries.InventoryMappings.CustomerFacingDescription }).Select(g => new
                    //{
                    //    g.Key.Type,
                    //    g.Key.CustomerFacingDescription
                    //});

                    var quiltCustFacingDesc = filterquilts.Where(m => (model.QuiltSize == 0 || m.Quilt.QuiltTypeId.Value == model.QuiltSize)).GroupBy(m => (m.Quilt.QuiltSeries.InventoryMappings.CustomerFacingDescription != "" ? m.Quilt.QuiltSeries.InventoryMappings.CustomerFacingDescription : m.Quilt.QuiltType.Type));

                    response.TotalCount = quiltCustFacingDesc.Count();
                    response.Labels = quiltCustFacingDesc.Select(m => m.Key).ToList();
                    response.Series = quiltCustFacingDesc.Select(m => m.Count()).ToList();
                }
                else
                {
                    var quilts = filterquilts.Where(m => (model.QuiltSize == 0 || m.Quilt.QuiltTypeId.Value == model.QuiltSize)).GroupBy(m => m.Quilt.QuiltType.Type);
                    response.TotalCount = quilts.Count();
                    response.Labels = quilts.Select(m => m.Key).ToList();
                    response.Series = quilts.Select(m => m.Count()).ToList();
                }
                _baseViewModel.ChangeState("Success", System.Net.HttpStatusCode.OK, 0, response);
            }
            return _baseViewModel;
        }

        private IQueryable<QuiltLocation>? FilterDashboardChartData(DashboardGraphRequestModel model, int userId, string userType)
        {

            //var userMapping = _dbContext.UserMappings.FirstOrDefault(m => m.UserId == userId);
            int[] custIds = Array.Empty<int>();
            //if (userMapping == null && (userType != UserRole.MasterAdmin && userType != UserRole.ConsignmentAdmin))
            //{
            //    return null;
            //}
            //else
            //{
                model.Consigned = model.OrderTypeId == (int)OrderTypeEnum.Transfer;

                switch (userType)
                {
                    case UserRole.ServiceCenterManager:
                        //if (userMapping.RegionId.HasValue)
                        //    model.RegionId = new int[] { userMapping.RegionId.Value };
                        //else
                        //    return null;
                        //if (userMapping.LocationId.HasValue)
                        //    model.QuiltLoationId = userMapping.LocationId.Value;
                        //else
                        //    return null;
                        break;
                    case UserRole.ConsignmentAdmin:
                        var consignedCustIds = _dbContext.ConsignedCustomer.Where(m => m.Active).Select(m => m.CustomerId).ToArray();
                        var custGroupIds = _dbContext.CustomerGroupMappings.Where(c => consignedCustIds.Contains(c.CustomerId)).Select(c => c.CustGroupId).Distinct().ToArray();
                        if (custGroupIds.Length > 0)
                        {
                            if (model.CustomerGroupId.Length > 0)
                            {
                                foreach (var item in model.CustomerGroupId)
                                {
                                    if (!custGroupIds.Contains(item))
                                    {
                                        return null;
                                    }
                                }
                            }
                            else
                            {
                                model.CustomerGroupId = custGroupIds;
                            }
                        }
                        else
                            return null;
                        break;
                    case UserRole.ConsignmentManager:
                        //if (userMapping.RegionId.HasValue)
                        //    model.RegionId = new int[] { userMapping.RegionId.Value };
                        //else
                        //    return null;
                        if (User.CustGroupId.HasValue)
                            model.CustomerGroupId = new int[] { User.CustGroupId.Value };
                        else
                            return null;
                        if (User.LocationId.HasValue)
                            model.LocationId = new int[] { User.LocationId.Value };
                        else
                            return null;
                        break;
                    //case UserRole.CustomerAdmin:
                    //    if (userMapping.CustomerId.HasValue)
                    //        model.CustomerId = new int[] { userMapping.CustomerId.Value };
                    //    else
                    //        return null;
                    //    break;
                    case UserRole.CustomerManager:
                        if (User.CustGroupId.HasValue)
                            model.CustomerGroupId = new int[] { User.CustGroupId.Value };
                        else
                            return null;
                        if (User.LocationId.HasValue)
                            model.LocationId = new int[] { User.LocationId.Value };
                        else
                            return null;
                        break;
                    case UserRole.CustomerAdmin:
                    case UserRole.GlobalCompanyAdmin:
                        var custGroupId = User.CustGroupId;
                        var customersForGlobal = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                        //var custGroupsForGlobal = _dbContext.CustomerGroupMappings.Where(c => customersForGlobal.Contains(c.CustomerId)).Select(c => c.CustGroupId).ToList();
                        model.CustomerGroupId = _dbContext.CustomerGroupMappings.Where(c => customersForGlobal.Contains(c.CustomerId)).Select(c => c.CustGroupId).ToArray();
                        if (custGroupId != null)
                        {
                            custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToArray();

                            if (custIds.Length > 0)
                            {
                                //have to ask case for GCA
                                //if (model.CustomerId.Length > 0)
                                //{
                                //    foreach (var item in model.CustomerId)
                                //    {
                                //        if (!custIds.Contains(item))
                                //        {
                                //            return null;
                                //        }
                                //    }
                                //}
                                //else
                                //{
                                //    model.CustomerId = custIds;
                                //}
                            }
                            else
                                return null;
                        }
                        else
                            return null;
                        break;
                    case UserRole.MasterAdmin:
                        break;
                    default:
                        return null;
                }
                var countryMapping = _dbContext.CountryContinentMapping.Where(m => model.ContinentId.Contains(m.ContinentId.Value)).Select(m => m.CountryId).ToArray();

                // var quiltTypeId = _dbContext.InventoryMappings.Where(p => p.isDeleted && p.Active).Select(p => p.QuiltType.Id).ToArray();

                var ffCustomerIds = _dbContext.Customers.Where(c => c.IsFreightForwarder && !c.isDeleted && c.Active).Select(c => c.Id).ToList();
                var quilts = _dbContext.QuiltLocations.Include(m => m.Order).Include(m => m.Quilt).ThenInclude(m => m.QuiltType).Include(m => m.Quilt).ThenInclude(m => m.QuiltSeries).
                    ThenInclude(m => m.InventoryMappings).Where(m => !m.isDeleted && m.Active && m.Order.OrderTypeId == model.OrderTypeId
                 && m.QuiltStatusId == (int)InventoryStatusEnum.Received && m.Order != null && !m.Order.isDeleted && m.Order.Active && m.Order.OrderStatusId!=(int)OrderStatusEnum.Closed
                 && (string.IsNullOrEmpty(model.OrderNickName) || (m.Order.OrderTypeId != 1) || (m.Order.OrderNickName != null && m.Order.OrderNickName.NickName == model.OrderNickName) || (m.Order.OrderNumber == model.OrderNickName))
                 //&& (model.RegionId.Length == 0 || model.RegionId.Contains(m.Order.Customer.Company.Id))
                 && (model.ContinentId == null || model.ContinentId.Length == 0 || countryMapping.Contains(m.CurrentLocation != null ? m.CurrentLocation.State.CountryId : 0))
                 && (model.CustomerGroupId.Length == 0 || model.CustomerGroupId.Contains(m.CurrentLocation != null ? m.CurrentLocation.Customer.CustGroupId ?? 0 : 0)
                 || (User.Role == UserRole.CustomerAdmin && m.CurrentLocation != null && m.CurrentLocation.Customer != null && ffCustomerIds.Contains(m.CurrentLocation.CustomerId ?? 0) && custIds.Contains(m.Order.CustomerId)))
                 && (m.Quilt.IsConsigned == model.Consigned.Value)
                 && (model.LocationId.Length == 0 || model.LocationId.Contains(m.LocationId ?? 0))
                 && (model.QuiltLoationId == 0 || model.QuiltLoationId == m.Quilt.LocationId)
                 //&& ((User.Role != UserRole.CustomerAdmin) || (m.CurrentLocation != null && m.CurrentLocation.Customer != null && ffCustomerIds.Contains(m.CurrentLocation.CustomerId ?? 0)
                 //&& custIds.Contains(m.Order.CustomerId)
                 //))
                 );
                return quilts;
            //}
        }

        public async Task<BaseViewModel> GetUsageBySizeChartData(InventoryUsagesGraphRequestModel model, int userId, string userType)
        {
            var response = new DashboardChartViewModel();
            response.Series = new();
            response.Labels = new();

            if (!model.CustomerGroupId.Contains(0) && !model.LocationId.Contains(0) && !_parameterValidator.ValidateParameters(custGroupIds: model.CustomerGroupId.ToList(), locatIds: model.LocationId.ToList()))
            {
                return _baseViewModel;
            }
            var filterquilts = FilterDashboardChartData(model, userId, userType);
            if (filterquilts != null)
            {
                if (userType == UserRole.GlobalCompanyAdmin || userType == UserRole.CustomerAdmin || userType == UserRole.CustomerManager)
                {
                    var quilts = filterquilts.Where(m => (model.FromDate == null || m.CreatedDate.Date >= model.FromDate.Value.Date)
                && (model.ToDate == null || m.CreatedDate.Date <= model.ToDate.Value.Date)).GroupBy(m => new { m.Quilt.QuiltType.Type, m.Quilt.QuiltSeries.InventoryMappings.CustomerFacingDescription }).Select(m => new { QuiltType = m.Key.Type, CustomerFacingDescription = m.Key.CustomerFacingDescription, QuiltCount = m.Sum(x => x.Quilt.ProtectedCount) }).ToList();
                    response.TotalCount = quilts.Count();
                    foreach (var item in quilts)
                    {
                        if (item.QuiltCount > 0)
                        {
                            response.Labels.Add(item.CustomerFacingDescription == "" ? item.QuiltType : item.CustomerFacingDescription);
                            response.Series.Add(item.QuiltCount);
                        }
                    }
                }
                else
                {
                    var quilts = filterquilts.Where(m => (model.FromDate == null || m.CreatedDate.Date >= model.FromDate.Value.Date)
                && (model.ToDate == null || m.CreatedDate.Date <= model.ToDate.Value.Date)).GroupBy(m => m.Quilt.QuiltType.Type).Select(m => new { QuiltType = m.Key, QuiltCount = m.Sum(x => x.Quilt.ProtectedCount) }).ToList();
                    response.TotalCount = quilts.Count();
                    foreach (var item in quilts)
                    {
                        if (item.QuiltCount > 0)
                        {
                            response.Labels.Add(item.QuiltType);
                            response.Series.Add(item.QuiltCount);
                        }
                    }
                }
            }
            //response.Labels = quilts.Where(m => m.Sum(x => x.Quilt.ProtectedCount) > 0).Select(m => m.Key).ToArray();
            //response.Series = quilts.Where(m => m.Sum(x => x.Quilt.ProtectedCount) > 0).Select(m => m.Sum(x => x.Quilt.ProtectedCount)).ToArray();
            _baseViewModel.ChangeState("Success", System.Net.HttpStatusCode.OK, 0, response);
            return _baseViewModel;
        }

        public async Task<BaseViewModel> GetNewUsedChartData(InventoryGraphRequestModel model, int userId, string userType)
        {
            var response = new DashboardChartViewModel();
            if (!model.CustomerGroupId.Contains(0) && !model.LocationId.Contains(0) && !_parameterValidator.ValidateParameters(custGroupIds: model.CustomerGroupId.ToList(), locatIds: model.LocationId.ToList()))
            {
                return _baseViewModel;
            }
            var filterquilts = FilterDashboardChartData(model, userId, userType);
            if (filterquilts != null)
            {
                var quilts = filterquilts.Where(m => (model.QuiltSize == 0 || m.Quilt.QuiltTypeId.Value == model.QuiltSize));
                response.TotalCount = quilts.Count();
                response.Labels = new List<string> { "New", "Used" };
                response.Series = new List<int> { quilts.Where(m => m.Quilt.ProtectedCount == 0).Count(), quilts.Where(m => m.Quilt.ProtectedCount > 0).Count() };
            }
            _baseViewModel.ChangeState("Success", System.Net.HttpStatusCode.OK, 0, response);
            return _baseViewModel;
        }

        public async Task<BaseViewModel> GetTotalUsageChartData(InventoryUsagesGraphRequestModel model, int userId, string userType)
        {
            var response = new DashboardChartViewModel();

            if (!model.CustomerGroupId.Contains(0) && !model.LocationId.Contains(0) && !_parameterValidator.ValidateParameters(custGroupIds: model.CustomerGroupId.ToList(), locatIds: model.LocationId.ToList()))
            {
                return _baseViewModel;
            }

            var filterquilts = FilterDashboardChartData(model, userId, userType);
            if (filterquilts != null)
            {
                var quilts = filterquilts.Where(m => (model.FromDate == null || m.CreatedDate.Date >= model.FromDate.Value.Date)
            && (model.ToDate == null || m.CreatedDate.Date <= model.ToDate.Value.Date)).Select(m => new { m.Id, m.QuiltId, m.Quilt.ProtectedCount }).ToList();
                response.TotalCount = quilts.Count();
                response.Labels = new List<string> { "New", "Used" };
                response.Series = new List<int> { quilts.Where(m => m.ProtectedCount > 0).Count(), quilts.Where(m => m.ProtectedCount > 1).Sum(m => (m.ProtectedCount - 1)) };
            }
            _baseViewModel.ChangeState("Success", System.Net.HttpStatusCode.OK, 0, response);
            return _baseViewModel;
        }

        public async Task<BaseViewModel> GetRetiredQuiltsChartData(string userType)
        {
            var response = new DashboardChartViewModel();
            if (userType != UserRole.MasterAdmin)
            {
                _baseViewModel.ChangeState("Invalid User", System.Net.HttpStatusCode.BadRequest);
                return _baseViewModel;
            }

            var quilts = _dbContext.Quilts.Where(m => m.QuiltStatusId == (int)InventoryStatusEnum.Retired);
            response.Labels = new List<string> { "Disposed", "Repurposed" };
            response.Series = new List<int> { quilts.Where(m => m.RetiredStatusId == (int)InventoryStatusEnum.Damaged || m.RetiredStatusId == (int)InventoryStatusEnum.Lost).Count(), quilts.Where(m => m.RetiredStatusId == (int)InventoryStatusEnum.RePurposed).Count() };
            _baseViewModel.ChangeState("Success", System.Net.HttpStatusCode.OK, 0, response);
            return _baseViewModel;
        }

        public async Task<BaseViewModel> GetLocationMapData(int orderTypeId, int userId, string userType, int customerGroupId)
        {
            List<int> customerIdsForCustGroup = new();
            if (customerGroupId > 0)
            {
                customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == customerGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
            }

            var response = new DashboardMapViewModel();
            //var userMapping = _dbContext.UserMappings.FirstOrDefault(m => m.UserId == userId);
            //if ((userType != UserRole.MasterAdmin && userType != UserRole.ConsignmentAdmin) && userMapping == null)
            //{
            //    _baseViewModel.ChangeState("Invalid User", System.Net.HttpStatusCode.BadRequest);
            //    return _baseViewModel;
            //}
            bool Consigned = orderTypeId == (int)OrderTypeEnum.Transfer;
            int RegionId = 0;
            var LocationIds = Array.Empty<int>(); var CustomerIds = Array.Empty<int>();

            switch (userType)
            {
                case UserRole.ServiceCenterManager:
                    RegionId = User.RegionId != null ? User.RegionId.Value : 0;
                    break;
                case UserRole.ConsignmentAdmin:
                    CustomerIds = _dbContext.ConsignedCustomer.Where(m => m.Active).Select(m => m.CustomerId).ToArray();
                    break;
                case UserRole.ConsignmentManager:
                    //RegionId = userMapping.RegionId.Value;
                    //CustomerId = new int[] { userMapping.CustomerId.Value };
                    LocationIds = new int[] { (int)(User.LocationId ?? 0) };
                    break;
                //case UserRole.CustomerAdmin:
                //    CustomerIds = new int[] { userMapping.CustomerId.Value };
                //    break;
                case UserRole.CustomerManager:
                    //CustomerId = new int[] { userMapping.CustomerId.Value };
                    LocationIds = new int[] { (int)(User.LocationId ?? 0) };
                    break;
                case UserRole.CustomerAdmin:
                case UserRole.GlobalCompanyAdmin:
                    var custGroupId =   User.CustGroupId;
                    if (custGroupId != null)
                    {
                        var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToArray();
                        CustomerIds = custIds;
                    }
                    break;
                case UserRole.MasterAdmin:
                    break;
                default:
                    _baseViewModel.ChangeState("Invalid User", System.Net.HttpStatusCode.BadRequest);
                    return _baseViewModel;
            }
            if (CustomerIds.Length > 0 && customerIdsForCustGroup.Count > 0 && !CustomerIds.Intersect(customerIdsForCustGroup).Any())
            {
                _baseViewModel.ChangeState("Invalid Customer", System.Net.HttpStatusCode.BadRequest);
                return _baseViewModel;
            }
            //var locations = _dbContext.Locations.Where(c => c.Active && !c.isDeleted && c.LocationTypeId == (int)LocationTypeEnum.CustomerLocation &&
            //(RegionId == 0 || RegionId == c.Customer.Company.Id)
            //&& (customerGroupId == 0 || (customerIdsForCustGroup.Contains(c.CustomerId ?? 0)))
            //&& (CustomerIds.Length == 0 || (c.CustomerId.HasValue && CustomerIds.Contains(c.CustomerId.Value)))
            //&& (LocationIds.Length == 0 || LocationIds.Contains(c.Id))).Select(m => new MapLocation()
            //{
            //    Id = m.Id,
            //    LocationName = (User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(m.NickName)) ? m.NickName : m.Name,
            //    Latitude = m.Latitude,
            //    Longitude = m.Longitude,
            //    MapLocationQuilts = _dbContext.QuiltLocations.Where(k => k.Active && !k.isDeleted && k.CurrentLocation != null && k.CurrentLocation.Id == m.Id
            //    && k.Order != null && k.Order.OrderTypeId == orderTypeId)
            //    .GroupBy(j => (userType == UserRole.ServiceCenterManager || userType == UserRole.MasterAdmin) ? j.Quilt.QuiltSeries.InventoryMappings.PartNumber :
            //    j.Quilt.QuiltType.Type).Select(l => new MapLocationQuilt()
            //    {
            //        Size = l.Key,
            //        Quantity = l.Count()
            //    }).ToList()
            //});
            var activeQuilts = _dbContext.QuiltLocations.Where(m => !m.isDeleted && m.Active && m.Order.OrderTypeId == orderTypeId &&
            m.Quilt.QuiltStatusId == (int)InventoryStatusEnum.Received && m.Quilt.IsConsigned == Consigned &&
            (RegionId == 0 || RegionId == m.Order.Customer.Company.Id) && (CustomerIds.Length == 0 || CustomerIds.Contains(m.Order.CustomerId))
            && (LocationIds.Length == 0 || (m.LocationId.HasValue && LocationIds.Contains(m.LocationId.Value)))
            && m.Order.OrderStatusId.Value != (int)OrderStatusEnum.Closed);
            response.ActiveQuilts = activeQuilts.Count();
            response.MapLocations = new();
            response.ServiceCenterQuilts = _dbContext.Quilts.Where(m => m.Active && !m.isDeleted && (!m.AssignedToCustomer.HasValue || !m.AssignedToCustomer.Value) &&
            (m.QuiltStatusId == (int)InventoryStatusEnum.OnHand || m.QuiltStatusId == (int)InventoryStatusEnum.Inspection || m.QuiltStatusId == (int)InventoryStatusEnum.Cleaning)
               && m.LocationId.HasValue).Count();
            response.TotalQuilts = response.ActiveQuilts + response.ServiceCenterQuilts;
            int usedCount = activeQuilts.Sum(m => m.Quilt.ProtectedCount);
            response.AvgUsagePerQuilt = Math.Round((response.ActiveQuilts > 0 ? Convert.ToDouble(usedCount) / Convert.ToDouble(activeQuilts.Count(m => m.Quilt.ProtectedCount > 0)) : 0), 4);
            if (double.IsNaN(response.AvgUsagePerQuilt))
            {
                response.AvgUsagePerQuilt = 0;
            }
            _baseViewModel.ChangeState("Success", System.Net.HttpStatusCode.OK, 0, response);
            return _baseViewModel;
        }

        public async Task<BaseViewModel> GetCustomerRegionLocation(int userId, string userType, int customerGroupId)
        {
            List<int> customerIdsForCustGroup = new();
            if (customerGroupId > 0)
            {
                customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == customerGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
            }
            var userMapping = _dbContext.UserMappings.FirstOrDefault(m => m.UserId == userId);
            int RegionId = 0;
            var LocationIds = Array.Empty<int>(); var CustomerIds = Array.Empty<int>();
            switch (userType)
            {
                case UserRole.ServiceCenterManager:
                    RegionId = userMapping.RegionId ?? 0;
                    break;
                case UserRole.ConsignmentAdmin:
                    CustomerIds = _dbContext.ConsignedCustomer.Where(m => m.Active).Select(m => m.CustomerId).ToArray();
                    break;
                case UserRole.ConsignmentManager:
                    LocationIds = new int[] { (int)(userMapping.LocationId ?? 0) };
                    break;
                //case UserRole.CustomerAdmin:
                //    RegionId = userMapping.RegionId ?? 0;
                //    CustomerIds = new int[] { userMapping.CustomerId.Value };
                //    break;
                case UserRole.CustomerManager:
                    RegionId = userMapping.RegionId ?? 0;
                    //CustomerId = new int[] { userMapping.CustomerId.Value };
                    LocationIds = new int[] { (int)(userMapping.LocationId ?? 0) };
                    break;
                case UserRole.CustomerAdmin:
                case UserRole.GlobalCompanyAdmin:
                    var custGroupId = userMapping?.CustGroupId;
                    if (custGroupId != null)
                    {
                        var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToArray();
                        CustomerIds = custIds;
                    }
                    break;
                case UserRole.MasterAdmin:
                    break;
                default:
                    _baseViewModel.ChangeState("Invalid User", System.Net.HttpStatusCode.BadRequest);
                    return _baseViewModel;
            }
            if (CustomerIds.Length > 0 && customerIdsForCustGroup.Count > 0 && !CustomerIds.Intersect(customerIdsForCustGroup).Any())
            {
                _baseViewModel.ChangeState("Invalid Customer", System.Net.HttpStatusCode.BadRequest);
                return _baseViewModel;
            }
            var response = _dbContext.Company.Where(m => (RegionId == 0 || m.Id == RegionId)).Select(q =>
                            new
                            {
                                Id = q.Id,
                                RegionName = q.Region,
                                //Continent = q.Continent,
                                Locations = _dbContext.Locations.Where(l => l.Active && !l.isDeleted && l.LocationTypeId == (int)LocationTypeEnum.CustomerLocation
                                && (userType == UserRole.ConsignmentAdmin ? l.IsConsigned : true) && l.Customer.Company.Id == q.Id
                                && (customerGroupId == 0 || (customerIdsForCustGroup.Contains(l.CustomerId ?? 0)))
                                && (CustomerIds.Length == 0 || (l.CustomerId.HasValue && CustomerIds.Contains(l.CustomerId.Value)))
                                && (LocationIds.Length == 0 || LocationIds.Contains(l.Id))).Select(k =>
                                new
                                {
                                    Id = k.Id,
                                    LocationName = k.Name
                                }).ToList()
                            }
            ).ToList();
            _baseViewModel.Data = response;
            return _baseViewModel;
        }


        public async Task<BaseViewModel> GetCustomerContinentLocation(int userId, string userType, int customerGroupId)
        {
            List<int> customerIdsForCustGroup = new();
            if (customerGroupId > 0)
            {
                customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == customerGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
            }
            //var userMapping = _dbContext.UserMappings.FirstOrDefault(m => m.UserId == userId);
            var LocationIds = Array.Empty<int>(); var CustomerIds = Array.Empty<int>();
            var CountryIds = Array.Empty<int>();
            int? CountryId = 0;
            List<int> quiltlocations = new List<int>();
            switch (userType)
            {
                case UserRole.ConsignmentAdmin:
                    CustomerIds = _dbContext.ConsignedCustomer.Where(m => m.Active).Select(m => m.CustomerId).ToArray();
                    CountryIds = _dbContext.Customers.Where(c => CustomerIds.Contains(c.Id)).Select(c => (int)(c.City.State.CountryId ?? 0)).Distinct().ToArray();
                    break;
                case UserRole.ConsignmentManager:
                    LocationIds = new int[] { (int)(User.LocationId ?? 0) };
                    break;
                //case UserRole.CustomerAdmin:
                //    RegionId = userMapping.RegionId ?? 0;
                //    CustomerIds = new int[] { userMapping.CustomerId.Value };
                //    break;
                case UserRole.CustomerManager:
                    //CustomerId = new int[] { userMapping.CustomerId.Value };
                    LocationIds = new int[] { (int)(User.LocationId ?? 0) };
                    break;
                case UserRole.CustomerAdmin:
                case UserRole.GlobalCompanyAdmin:
                    var custGroupId = User.CustGroupId;
                    if (custGroupId != null)
                    {
                        var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToArray();
                        CustomerIds = custIds;
                        CountryIds = _dbContext.Customers.Where(c => CustomerIds.Contains(c.Id)).Select(c => (int)(c.City.State.CountryId ?? 0)).ToArray();
                    }
                    var ffCustomerIds = _dbContext.Customers.Where(c => c.IsFreightForwarder && !c.isDeleted && c.Active).Select(c => c.Id).ToList();

                    quiltlocations = _dbContext.QuiltLocations.Include(m => m.CurrentLocation).Include(m => m.Order).Where(m => m.CurrentLocation != null && (m.QuiltStatusId == 1) && (ffCustomerIds.Contains(m.CurrentLocation.CustomerId ?? 0) && CustomerIds.Contains(m.Order.CustomerId))).Select(m => m.LocationId ?? 0).ToList();
                    break;
                case UserRole.MasterAdmin:
                    break;
                    //default:
                    //    _baseViewModel.ChangeState("Invalid User", System.Net.HttpStatusCode.BadRequest);
                    //    return _baseViewModel;
            }
            if (CustomerIds.Length > 0 && customerIdsForCustGroup.Count > 0 && !CustomerIds.Intersect(customerIdsForCustGroup).Any())
            {
                _baseViewModel.ChangeState("Invalid Customer", System.Net.HttpStatusCode.BadRequest);
                return _baseViewModel;
            }

            //var continentMappings= _dbContext.CountryContinentMapping.ToList();
            var response = _dbContext.Continent.Select(q =>
                            new
                            {
                                Id = q.Id,
                                ContinentName = q.Name,
                                //Continent = q.Continent,
                                Locations = _dbContext.Locations.Where(l => l.Active && !l.isDeleted && l.LocationTypeId == (int)LocationTypeEnum.CustomerLocation
                                && (userType == UserRole.ConsignmentAdmin ? l.IsConsigned : true)
                                && (l.CustomerId.HasValue && _dbContext.CountryContinentMapping.Where(c => c.ContinentId == q.Id).Select(c => c.CountryId).ToList().Contains(l.CountryId))
                                && (customerGroupId == 0 || (customerIdsForCustGroup.Contains(l.CustomerId ?? 0)))
                                && (CustomerIds.Length == 0 || ((l.CustomerId.HasValue && CustomerIds.Contains(l.CustomerId.Value)) || quiltlocations.Contains(l.Id)))
                                && (LocationIds.Length == 0 || LocationIds.Contains(l.Id))).Select(k =>
                                new
                                {
                                    Id = k.Id,
                                    LocationName = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(k.NickName) ? k.NickName : k.Name,
                                }).ToList()
                            }
            ).ToList();
            _baseViewModel.ChangeState("Success", System.Net.HttpStatusCode.OK);
            _baseViewModel.Data = response;
            return _baseViewModel;
        }
        public async Task<QuiltMovementModel> GetAllQuiltsMovementForConsignmentAdmin(PagingParameters parameters, int orderTypeId, int regionId, int[] customerGroupIds, int[] locationIds, string? sortBy, bool? allDetailsRequired)
        {
            try
            {
                if (!customerGroupIds.Contains(0) && !locationIds.Contains(0) && !_parameterValidator.ValidateParameters(custGroupIds: customerGroupIds.ToList(), locatIds: locationIds.ToList()))
                {
                    return null;
                }

                List<int> customerIdsForCustGroup = new();
                if (customerGroupIds.Length > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => customerGroupIds.Contains(c.CustGroupId) && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }
                IEnumerable<CustGroup> custGroups = null;
                //List<Location> locations = new List<Location>();
                var activeCustomerIds = _dbContext.ConsignedCustomer.Where(c => !c.isDeleted && c.Active).Select(c => c.CustomerId).Distinct();
                var activeCustGroupIds = _dbContext.CustomerGroupMappings.Where(c => activeCustomerIds.Contains(c.CustomerId) && c.CustGroup != null).Select(c => c.CustGroupId).Distinct();

                //var activeCustomerIds = _dbContext.QuiltMappings.Where(q => q.Order.OrderType.Id == orderTypeId  && !q.isDeleted && q.Active).Select(q => q.Order.CustomerId);
                if (customerGroupIds.Count() > 0)
                    custGroups = _dbContext.CustGroups.Where(c => customerGroupIds.Contains(c.Id) && activeCustGroupIds.Contains(c.Id) && c.Active && !c.isDeleted && c.IsCustom).ToList();
                else
                    custGroups = _dbContext.CustGroups.Where(c => activeCustGroupIds.Contains(c.Id) && c.Active && !c.isDeleted && c.IsCustom).ToList();
                var pagedList = PagedList<CustGroup>.ToPagedList(custGroups, parameters.PageNumber, parameters.PageSize);
                IList<QuiltsMovementReportModel> quiltMovements = new List<QuiltsMovementReportModel>();
                foreach (var custGroup in pagedList)
                {
                    QuiltsMovementReportModel model = new QuiltsMovementReportModel();
                    IEnumerable<QuiltsDistributionModel> quiltDistributions = new List<QuiltsDistributionModel>();
                    quiltDistributions = GetQuiltsDistributionByCompanyIdForConsignmentAdmin(orderTypeId, custGroup.Id, locationIds, sortBy, allDetailsRequired).Result;
                    //var order = _dbContext.Orders.Where(or => or.CustomerId == customer.Id && or.OrderType.Id == orderTypeId && !or.isDeleted);
                    if (quiltDistributions != null)
                    {
                        model.CustomerId = custGroup.Id;
                        model.CustomerName = custGroup.Name;
                        model.QuiltsOrdered = _dbContext.QuiltLocations.Count(q => customerIdsForCustGroup.Contains(q.Order.CustomerId) && q.Order.OrderTypeId == ((orderTypeId == 1) ? 3 : 2) && q.IsTransfer == true && !q.isDeleted && q.Active);
                        model.QuiltsAssigned = _dbContext.QuiltLocations.Count(q => customerIdsForCustGroup.Contains(q.Order.CustomerId) && q.Order.OrderTypeId == ((orderTypeId == 1) ? 3 : 2) && q.IsTransfer == true && !q.isDeleted && q.Active);
                        model.QuiltsRemaining = 0;
                        model.ActiveQuilts = 0;
                        model.QuiltsDistributions = quiltDistributions.ToList();
                        quiltMovements.Add(model);
                        //var locationsInCustomer = _dbContext.Locations.Where(l => l.CustomerId == customer.Id && !l.isDeleted && l.Active);

                    }
                }
                QuiltMovementModel result = new QuiltMovementModel();
                result.QuiltMovements = quiltMovements;
                //result.Locations = locationModels;
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }
        public async Task<IEnumerable<QuiltsDistributionModel>> GetQuiltsDistributionByCompanyIdForConsignmentAdmin(int orderTypeId, int custGroupId, int[] locationIds, string? sortBy, bool? allQuiltsRequired = false)
        {
            try
            {
                //var quiltLocations = _dbContext.QuiltLocations.ToList();
                //var shipments = _dbContext.Shipments.ToList();
                var customersForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).Distinct().ToList();
                var allowedQuiltTypes = _dbContext.QuiltLocations.Where(q => q.Order.OrderTypeId == ((orderTypeId == 1) ? 3 : 2) && q.IsTransfer == true && !q.isDeleted && q.Active && customersForCustGroup.Contains(q.Order.CustomerId)).Select(q => q.Quilt.QuiltType.Id);
                var quiltTypes = _dbContext.QuiltTypes.Where(q => allowedQuiltTypes.Contains(q.Id)).ToList();
                var locations = (orderTypeId == 1) ? _dbContext.Locations.Where(l => l.Customer != null && customersForCustGroup.Contains(l.CustomerId ?? 0) && l.IsConsigned && !l.isDeleted && l.Active && ((locationIds.Count() > 0) ? (locationIds.Contains(l.Id)) : true)).ToList() :
                                 _dbContext.Locations.Where(l => l.Customer != null && customersForCustGroup.Contains(l.CustomerId ?? 0) && !l.IsConsigned && !l.isDeleted && l.Active && ((locationIds.Count() > 0) ? (locationIds.Contains(l.Id)) : true)).ToList();
                //var quiltTypeAndLocations = locations.SelectMany(x => quiltTypes, (x, y) => new { x, y });
                var consignedLocations = _dbContext.Locations.Where(l => l.IsConsigned && !l.isDeleted && l.Active && ((locationIds.Count() > 0) ? (locationIds.Contains(l.Id)) : true)).Select(l => l.Id).ToList();

                var partNumbers = _dbContext.InventoryMappings.Where(i => allowedQuiltTypes.Contains(i.QuiltType.Id)).Select(i => i.PartNumber).Distinct();
                var quiltTypeLocationsAndPartNumbers = from q in quiltTypes
                                                       from l in locations
                                                       from p in partNumbers
                                                       select new
                                                       {
                                                           x = l,
                                                           y = q,
                                                           z = p
                                                       };
                var quiltLocationAndShipment = (from ql in _dbContext.QuiltLocations.Include(m => m.CurrentLocation).Include(m => m.Quilt).Include(m => m.Order)
                                                join s in _dbContext.Shipments on ql.ShipmentId equals s.Id
                                                where ql.Active && s.Active && !ql.isDeleted && ql.Order.OrderTypeId == ((orderTypeId == 1) ? 3 : 2) && ql.IsTransfer == true
                                                select new { quiltLocation = ql, shipment = s }

                ).ToList();
                IList<QuiltsDistributionModel> quiltsDistribution = new List<QuiltsDistributionModel>();

                int count = 0;
                foreach (var quilt in quiltTypeLocationsAndPartNumbers)
                {
                    if (quilt.x != null && quilt.y != null && quilt.z != null)
                    {
                        QuiltsDistributionModel model = new QuiltsDistributionModel();

                        List<string> onHandQuilts = new List<string>();
                        List<string> inBoundQuilts = new List<string>();
                        List<string> supplierInBoundQuilts = new List<string>();
                        List<string> outBoundQuilts = new List<string>();
                        List<string> UsedCountQuilts = new List<string>();
                        model.LocationId = quilt.x.Id;
                        model.LocationName = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(quilt.x.NickName) ? quilt.x.NickName : quilt.x.Name;
                        model.QuiltType = quilt.y.Type;
                        model.PartNumber = quilt.z;

                        var onHandQuiltLst = quiltLocationAndShipment.Where(q => q.quiltLocation.QuiltStatusId == 1 && q.quiltLocation.Quilt.QuiltSeries.InventoryMappings.PartNumber == quilt.z && q.quiltLocation.CurrentLocation?.Id == quilt.x.Id && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && q.quiltLocation.Order.OrderType.Id == ((orderTypeId == 1) ? 3 : 2) && customersForCustGroup.Contains(q.quiltLocation.Order.CustomerId)).ToList();
                        model.Onhand = onHandQuiltLst.Count();

                        //for (int i = 0; i < 5 && i < onHandQuiltLst.Count; i++)
                        //{
                        //    string onHandQuilt = string.Empty;
                        //    onHandQuilt = onHandQuiltLst[i].quiltLocation.Quilt.SerialNumber;
                        //    onHandQuilts.Add(onHandQuilt);
                        //}
                        //onHandQuilts = onHandQuiltLst.Select(m => m.quiltLocation.Quilt.SerialNumber).Take(5).ToList();
                        //model.OnhandSerialNumber = onHandQuilts;


                        var inBoundQuiltLst = (orderTypeId == 1) ? quiltLocationAndShipment.Where(q => q.shipment.DestinationId == quilt.x.Id && q.quiltLocation.Quilt.QuiltSeries.InventoryMappings.PartNumber == quilt.z && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && q.quiltLocation.Order.OrderType.Id == ((orderTypeId == 1) ? 3 : 2) && customersForCustGroup.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2).ToList()
                                              : quiltLocationAndShipment.Where(q => q.shipment.DestinationId == quilt.x.Id && !consignedLocations.Contains(q.shipment.SourceId) && q.quiltLocation.Quilt.QuiltSeries.InventoryMappings.PartNumber == quilt.z && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && q.quiltLocation.Order.OrderType.Id == ((orderTypeId == 1) ? 3 : 2) && customersForCustGroup.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2).ToList();
                        model.Inbound = inBoundQuiltLst.Count();
                        //for (int i = 0; i < 5 && i < inBoundQuiltLst.Count; i++)
                        //{
                        //    string inBoundQuilt = string.Empty;
                        //    inBoundQuilt = inBoundQuiltLst[i].quiltLocation.Quilt.SerialNumber;
                        //    inBoundQuilts.Add(inBoundQuilt);
                        //}
                        //inBoundQuilts = inBoundQuiltLst.Select(m => m.quiltLocation.Quilt.SerialNumber).Take(5).ToList();
                        //model.InboundSerialNumber = inBoundQuilts;


                        if (orderTypeId == 2)
                        {
                            var supplierInBoundQuiltLst = quiltLocationAndShipment.Where(q => q.shipment.DestinationId == quilt.x.Id && consignedLocations.Contains(q.shipment.SourceId) && q.quiltLocation.Quilt.QuiltSeries.InventoryMappings.PartNumber == quilt.z && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && q.quiltLocation.Order.OrderType.Id == 2 && customersForCustGroup.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2).ToList();
                            model.SupplierInbound = supplierInBoundQuiltLst.Count();
                            //for (int i = 0; i < 5 && i < supplierInBoundQuiltLst.Count; i++)
                            //{
                            //    string supplierInBoundQuilt = string.Empty;
                            //    supplierInBoundQuilt = supplierInBoundQuiltLst[i].quiltLocation.Quilt.SerialNumber;
                            //    supplierInBoundQuilts.Add(supplierInBoundQuilt);
                            //}
                            supplierInBoundQuilts = supplierInBoundQuiltLst.Select(m => m.quiltLocation.Quilt.SerialNumber).Take(5).ToList();
                            model.SupplierInboundSerialNumber = supplierInBoundQuilts;
                        }

                        var outBoundQuiltLst = quiltLocationAndShipment.Where(q => q.shipment.SourceId == quilt.x.Id && q.quiltLocation.Quilt.QuiltSeries.InventoryMappings.PartNumber == quilt.z && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && q.quiltLocation.Order.OrderType.Id == ((orderTypeId == 1) ? 3 : 2) && customersForCustGroup.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2).ToList();
                        model.Outbound = outBoundQuiltLst.Count();
                        //for (int i = 0; i < 5 && i < outBoundQuiltLst.Count; i++)
                        //{
                        //    string outBoundQuilt = string.Empty;
                        //    outBoundQuilt = outBoundQuiltLst[i].quiltLocation.Quilt.SerialNumber;
                        //    outBoundQuilts.Add(outBoundQuilt);
                        //}
                        //outBoundQuilts = outBoundQuiltLst.Select(m => m.quiltLocation.Quilt.SerialNumber).Take(5).ToList();
                        //model.OutboundSerialNumber = outBoundQuilts;
                        model.OnhandSerialNumber = new List<string>();
                        model.InboundSerialNumber = new List<string>();
                        model.OutboundSerialNumber = new List<string>();
                        model.UsedSerialNumber = new List<string>();
                        var usedQuiltLst = quiltLocationAndShipment.Where(q => (q.shipment.SourceId == quilt.x.Id || q.shipment.DestinationId == quilt.x.Id || q.quiltLocation.CurrentLocation?.Id == quilt.x.Id) && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && q.quiltLocation.Quilt.QuiltSeries.InventoryMappings.PartNumber == quilt.z && q.quiltLocation.Order.OrderType.Id == ((orderTypeId == 1) ? 3 : 2) && customersForCustGroup.Contains(q.quiltLocation.Order.CustomerId) && (q.quiltLocation.QuiltStatusId == 2 || q.quiltLocation.QuiltStatusId == 1) && q.quiltLocation.Quilt.IsUsed == true).ToList();
                        model.UsedCount = usedQuiltLst.Count();
                        for (int i = 0; i < 5; i++)
                        {
                            if (onHandQuiltLst.Count >= i && onHandQuiltLst.Count > i)
                                model.OnhandSerialNumber.Add(onHandQuiltLst[i].quiltLocation.Quilt.SerialNumber);
                            if (inBoundQuiltLst.Count >= i && inBoundQuiltLst.Count > i)
                                model.InboundSerialNumber.Add(inBoundQuiltLst[i].quiltLocation.Quilt.SerialNumber);
                            if (outBoundQuiltLst.Count >= i && outBoundQuiltLst.Count > i)
                                model.OutboundSerialNumber.Add(outBoundQuiltLst[i].quiltLocation.Quilt.SerialNumber);
                            if (usedQuiltLst.Count >= i && usedQuiltLst.Count > i)
                                model.UsedSerialNumber.Add(usedQuiltLst[i].quiltLocation.Quilt.SerialNumber);
                        }
                        //UsedCountQuilts = usedQuiltLst.Select(m => m.quiltLocation.Quilt.SerialNumber).Take(5).ToList();
                        model.UsedSerialNumber = UsedCountQuilts;
                        //var location = _dbContext.Locations.FirstOrDefault(l => l.Id == model.LocationId);
                        model.Longitude = quilt.x.Longitude;
                        model.Latitude = quilt.x.Latitude;
                        model.QuiltsBreakdown = new List<QuiltDistributionBreakdownModel>();
                        if (model.Onhand > 0 || model.Consigned > 0 || model.Inbound > 0 || model.SupplierInbound > 0 || model.Outbound > 0 || model.RMAOutbound > 0 || model.UsedCount > 0)
                        {
                            var existingQuiltsDistribution = quiltsDistribution.FirstOrDefault(q => q.LocationId == model.LocationId);
                            if (existingQuiltsDistribution != null)
                            {
                                if (existingQuiltsDistribution.QuiltsBreakdown.Count() == 0)
                                {
                                    QuiltDistributionBreakdownModel breakdownInitialModel = new QuiltDistributionBreakdownModel()
                                    {
                                        QuiltType = existingQuiltsDistribution.QuiltType,
                                        Onhand = existingQuiltsDistribution.Onhand,
                                        Inbound = existingQuiltsDistribution.Inbound,
                                        Outbound = existingQuiltsDistribution.Outbound
                                    };
                                    existingQuiltsDistribution.QuiltsBreakdown.Add(breakdownInitialModel);
                                }
                                existingQuiltsDistribution.QuiltType = "Multiple";
                                existingQuiltsDistribution.Onhand += model.Onhand;
                                existingQuiltsDistribution.Inbound += model.Inbound;
                                existingQuiltsDistribution.Outbound += model.Outbound;

                                if (existingQuiltsDistribution.OnhandSerialNumber.Count < 5)
                                {
                                    for (int i = existingQuiltsDistribution.OnhandSerialNumber.Count; i < 5 && i < model.OnhandSerialNumber.Count; i++)
                                    {
                                        existingQuiltsDistribution.OnhandSerialNumber.Add(model.OnhandSerialNumber[i]);
                                    }
                                }

                                if (existingQuiltsDistribution.InboundSerialNumber.Count < 5)
                                {
                                    for (int i = existingQuiltsDistribution.InboundSerialNumber.Count; i < 5 && i < model.InboundSerialNumber.Count; i++)
                                    {
                                        existingQuiltsDistribution.InboundSerialNumber.Add(model.InboundSerialNumber[i]);
                                    }
                                }

                                if (existingQuiltsDistribution.OutboundSerialNumber.Count < 5)
                                {
                                    for (int i = existingQuiltsDistribution.OutboundSerialNumber.Count; i < 5 && i < model.OutboundSerialNumber.Count; i++)
                                    {
                                        existingQuiltsDistribution.OutboundSerialNumber.Add(model.OutboundSerialNumber[i]);
                                    }
                                }

                                QuiltDistributionBreakdownModel breakdownModel = new QuiltDistributionBreakdownModel()
                                {
                                    QuiltType = model.QuiltType,
                                    Onhand = model.Onhand,
                                    Inbound = model.Inbound,
                                    Outbound = model.Outbound
                                };

                                existingQuiltsDistribution.QuiltsBreakdown.Add(breakdownModel);
                            }
                            else
                            {
                                count++;
                                if (allQuiltsRequired == false && count > 2)
                                {
                                    break;
                                }
                                quiltsDistribution.Add(model);
                            }
                        }
                    }
                }
                switch (sortBy)
                {
                    case "location":
                        quiltsDistribution = quiltsDistribution.OrderBy(q => q.LocationName).ToList();
                        break;
                    case "quilt_type":
                        quiltsDistribution = quiltsDistribution.OrderBy(q => q.QuiltType).ToList();
                        break;
                    case "onhand":
                        quiltsDistribution = quiltsDistribution.OrderBy(q => q.Onhand).ToList();
                        break;
                    case "inbound":
                        quiltsDistribution = quiltsDistribution.OrderBy(q => q.Inbound).ToList();
                        break;
                    case "outbound":
                        quiltsDistribution = quiltsDistribution.OrderBy(q => q.Outbound).ToList();
                        break;
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltsDistribution;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<QuiltMovementModel> GetAllQuiltsMovement(PagingParameters parameters, int locationTypeId, int orderTypeId, int regionId, int[] customerGroupIds, int[] locationIds, string? sortBy, bool? allDetailsRequired, int? custGroupId = 0, string orderNickName = "")
        {
            try
            {
                //List<int> regionIds = new List<int>();
                //if (regionId > 0)
                //{
                //    regionIds.Add(regionId);
                //}
                if (!customerGroupIds.Contains(0) && !locationIds.Contains(0) && !_parameterValidator.ValidateParameters(custGroupIds: customerGroupIds.ToList(), locatIds: locationIds.ToList()))
                {
                    return null;
                }
                List<int> customerIdsForCustGroup = new();
                List<CustGroupViewModel> custGroups = new List<CustGroupViewModel>();


                var ffCustomerIds = _dbContext.Customers.Where(c => c.IsFreightForwarder && !c.isDeleted && c.Active).Select(c => c.Id).ToList();
                var ffLocation = _dbContext.Locations.Where(c => c.Customer != null && c.Customer.IsFreightForwarder && !c.Customer.isDeleted && c.Customer.Active && !c.isDeleted && c.Active)
                    .Select(m => new LocationViewModel
                    {
                        Id = m.Id,
                        Name = m.Name,
                        CustomerId = m.CustomerId ?? 0,
                        CustomerGroupId = m.Customer != null ? m.Customer.CustGroupId ?? 0 : 0,
                        LocationTypeId = m.LocationTypeId ?? 0,
                        Latitude = m.Latitude,
                        Longitude = m.Longitude,
                        IsConsigned = m.IsConsigned
                    }).ToList();
                var ffLocationIds = ffLocation.Select(m => m.Id).ToList();
                if (customerGroupIds.Length > 0 || custGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => (customerGroupIds.Contains(c.CustGroupId) || c.CustGroupId == custGroupId) && c.CustGroup.IsCustom).Select(c => c.CustomerId).Distinct().ToList();
                    custGroups = _dbContext.CustGroups.Where(m => m.Active && !m.isDeleted && customerGroupIds.Contains(m.Id) || m.Id == custGroupId).Select(m => new CustGroupViewModel() { Id = m.Id, Name = m.Name }).Distinct().ToList();
                }
                else
                {
                    custGroups = _dbContext.QuiltLocations.Include(m => m.Order).ThenInclude(m => m.Customer).ThenInclude(m => m.CustGroup)
                    .Where(c => c.Order.Active && !c.Order.isDeleted && c.Order.Customer != null && c.Order.Customer.CustGroup != null && ((orderTypeId == 1) ? (c.Order.OrderTypeId == orderTypeId) : (c.Order.OrderTypeId == 2 || c.Order.OrderTypeId == 3))
                && ((string.IsNullOrEmpty(orderNickName) || orderTypeId != 1) || (c.Order.OrderNickName != null && orderTypeId == 1 && c.Order.OrderNickName.NickName == orderNickName))
                && (customerIdsForCustGroup.Count == 0 || customerIdsForCustGroup.Contains(c.Order.CustomerId)
                || ((c.CurrentLocation != null && c.CurrentLocation.CustomerId.HasValue && ffCustomerIds.Contains(c.CurrentLocation.CustomerId.Value))))
                && c.Order.OrderStatusId != 4 && !c.isDeleted && c.Active).Select(m => new CustGroupViewModel() { Id = m.Order.Customer.CustGroup.Id, Name = m.Order.Customer.CustGroup.Name }).Distinct().ToList();
                }
                //IEnumerable<CustGroup> custGroups = null;
                //List<Location> locations = new List<Location>();

                var query = _dbContext.QuiltLocations.Include(m => m.Order).ThenInclude(m => m.Customer).ThenInclude(m => m.CustGroup)
                    .Where(c => c.Order.Active && !c.Order.isDeleted && c.Order.Customer != null && c.Order.Customer.CustGroup != null && ((orderTypeId == 1) ? (c.Order.OrderTypeId == orderTypeId) : (c.Order.OrderTypeId == 2 || c.Order.OrderTypeId == 3))
                && ((string.IsNullOrEmpty(orderNickName) || orderTypeId != 1) || (c.Order.OrderNickName != null && orderTypeId == 1 && c.Order.OrderNickName.NickName == orderNickName))
                && (customerIdsForCustGroup.Count == 0 || customerIdsForCustGroup.Contains(c.Order.CustomerId) ||
                ((c.CurrentLocation != null && c.CurrentLocation.CustomerId.HasValue && ffCustomerIds.Contains(c.CurrentLocation.CustomerId.Value))
                //|| (c.Shipment != null && (ffLocationIds.Contains(c.Shipment.SourceId) || ffLocationIds.Contains(c.Shipment.DestinationId)))
                ))
                && c.Order.OrderStatusId != 4 && !c.isDeleted && c.Active).AsQueryable();


                var activeOrders = query.Select(m => new { Id = m.OrderId, CustomerId = m.Order.CustomerId, CustGroupId = m.Order.Customer.CustGroupId, TotalQuilts = m.Order.TotalQuilts }).Distinct().ToList();

                //var activeOrders= _dbContext.Orders.Include(m => m.Customer).ThenInclude(m => m.CustGroup).Include(m => m.QuiltLocations).Where(c => c.Customer != null && c.Customer.CustGroup != null && ((orderTypeId == 1) ? (c.OrderTypeId == orderTypeId) : (c.OrderTypeId == 2 || c.OrderTypeId == 3))
                //&& ((string.IsNullOrEmpty(orderNickName) || orderTypeId != 1) || (c.OrderNickName != null && orderTypeId == 1 && c.OrderNickName.NickName == orderNickName))
                //&& (customerIdsForCustGroup.Count == 0 || customerIdsForCustGroup.Contains(c.CustomerId))
                //&& c.OrderStatusId != 4 && !c.isDeleted && c.Active && c.QuiltLocations != null && c.QuiltLocations.Count(m => !m.isDeleted && m.Active) > 0).Select(m => m.Customer.CustGroup).Distinct().ToList();
                //var activeCustomer = activeOrders.Select(c => c.Customer).Distinct().ToList();
                //var activeCustomerIds = activeCustomer.Select(m => m.Id).ToList();
                //var activeOrderIds = activeOrders.Select(c => c.Id).Distinct().ToList();
                //var activeCustGroupIds = _dbContext.CustomerGroupMappings.Where(c => activeCustomerIds.Contains(c.CustomerId) && c.CustGroup != null).Select(c => c.CustGroupId).Distinct().ToList();

                //var activeCustGroup = activeCustomer.Where(m => m.CustGroup != null && ((User.Role == UserRole.CustomerAdmin && custGroupId > 0) ? m.CustGroupId == custGroupId : true)).Select(m => m.CustGroup).Distinct().ToList();
                //var activeCustomerIds = _dbContext.QuiltMappings.Where(q => q.Order.OrderType.Id == orderTypeId  && !q.isDeleted && q.Active).Select(q => q.Order.CustomerId);
                //var customersForGlobal = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                //var custGroupsForGlobal = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == (custGroupId ?? 0)).Select(c => c.CustGroupId).ToList();
                //if (customerGroupIds.Count() > 0)
                //    custGroups = activeCustGroup.Where(c => (customerGroupIds.Contains(c.Id) && c.IsCustom && ((User.Role == UserRole.GlobalCompanyAdmin && custGroupsForGlobal != null && custGroupsForGlobal.Count > 0) ? custGroupsForGlobal.Contains(c.Id) : true))).ToList();
                //else
                //    custGroups = activeCustGroup.Where(c => (c != null && c.IsCustom && ((User.Role == UserRole.GlobalCompanyAdmin && custGroupsForGlobal != null && custGroupsForGlobal.Count > 0) ? custGroupsForGlobal.Contains(c.Id) : true))).ToList();
                //if (custGroupId > 0)
                //{
                //    custGroups = custGroups.Where(c => c.Id == custGroupId).ToList();
                //}

                var pagedList = PagedList<CustGroupViewModel>.ToPagedList(custGroups, (allDetailsRequired.HasValue && allDetailsRequired.Value ? 1 : parameters.PageNumber), allDetailsRequired.HasValue && allDetailsRequired.Value ? 10 : parameters.PageSize);
                var custGroupIds = pagedList.Select(m => m.Id).Distinct().ToList();
                var locations = _dbContext.Locations.Include(m => m.Customer).Where(m => (m.LocationTypeId == 2 || m.LocationTypeId == 3 || m.IsConsigned)
                && m.Customer != null && (customerIdsForCustGroup.Count == 0 ? custGroupIds.Contains(m.Customer.CustGroupId ?? 0) : (customerIdsForCustGroup.Contains(m.CustomerId.Value)))
                && m.Active && !m.isDeleted).Select(m => new LocationViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    CustomerId = m.CustomerId ?? 0,
                    CustomerGroupId = m.Customer != null ? m.Customer.CustGroupId ?? 0 : 0,
                    LocationTypeId = m.LocationTypeId ?? 0,
                    Latitude = m.Latitude,
                    Longitude = m.Longitude,
                    IsConsigned = m.IsConsigned
                }).ToList();
                IList<QuiltsMovementReportModel> quiltMovements = new List<QuiltsMovementReportModel>();
                foreach (var custGroup in pagedList)
                {
                    var customerFFLocations = ffLocation.Where(m => m.CustomerGroupId == custGroup.Id).Select(m => m.Id).ToList();
                    var customerLocationIds = locations.Where(m => m.CustomerGroupId == custGroup.Id).Select(m => m.Id).ToList();
                    QuiltsMovementReportModel model = new QuiltsMovementReportModel();
                    IEnumerable<QuiltsDistributionModel> quiltDistributions = new List<QuiltsDistributionModel>();
                    //customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c =>c.CustGroupId==custGroup.Id && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                    //customerIdsForCustGroup = activeCustomer.Where(m => m.CustGroupId == custGroup.Id).Select(m => m.Id).ToList();
                    List<QuiltLocationDistribution> mappings = _dbContext.QuiltLocations.Include(m => m.CurrentLocation)
                        .Include(m => m.Order)
                        .Include(m => m.Shipment)
                        .Include(m => m.Quilt).ThenInclude(m => m.QuiltSeries).ThenInclude(m => m.InventoryMappings)
                        .Where(c => activeOrders.Select(m => m.Id).ToList().Contains(c.Order.Id) && (c.Order.Customer.CustGroupId == custGroup.Id ||
                        //(m.CurrentLocation != null && m.CurrentLocation.Customer != null && ffCustomerIds.Contains(m.CurrentLocation.Customer.Id)) && m.CurrentLocation.Customer.CustGroupId == custGroup.Id)
                        ((c.CurrentLocation != null && c.CurrentLocation.Customer != null && c.CurrentLocation.CustomerId.HasValue && ffCustomerIds.Contains(c.CurrentLocation.CustomerId.Value) && c.CurrentLocation.Customer.CustGroupId == custGroup.Id)
                        //|| (c.Shipment != null && (customerFFLocations.Contains(c.Shipment.SourceId) || customerFFLocations.Contains(c.Shipment.DestinationId)))
                        ))
                        )
                        .Select(m => new QuiltLocationDistribution()
                        {
                            QuiltStatusId = m.QuiltStatusId,
                            Active = m.Active,
                            IsDeleted = m.isDeleted,
                            QuiltId = m.QuiltId,
                            SerialNumber = m.Quilt.SerialNumber,
                            SourceId = m.Shipment != null ? m.Shipment.SourceId : 0,
                            DestinationId = m.Shipment != null ? m.Shipment.DestinationId : 0,
                            QuiltTypeId = m.Quilt.QuiltTypeId ?? 0,
                            PartNumber = m.Quilt.QuiltSeries.InventoryMappings.PartNumber,
                            LocationId = m.CurrentLocation != null ? m.CurrentLocation.Id : 0,
                            IsUsed = m.Quilt.IsUsed,
                            LocationTypeId = m.CurrentLocation != null && m.CurrentLocation.LocationTypeId.HasValue ? m.CurrentLocation.LocationTypeId.Value : 0,
                            UsedCounter = m.Quilt.Counter,
                            IsConsigned = m.CurrentLocation != null ? m.CurrentLocation.IsConsigned : false,
                            LocationCustomerId = m.CurrentLocation != null && m.CurrentLocation.CustomerId.HasValue ? m.CurrentLocation.CustomerId.Value : 0,
                            LocationName = m.CurrentLocation != null ? m.CurrentLocation.Name : "",
                            QuiltType = m.Quilt.QuiltType != null ? m.Quilt.QuiltType.Type : "",
                            OrderId = m.OrderId,
                            GroupLocationId = m.CurrentLocation != null ? m.CurrentLocation.Id : m.Shipment != null &&(customerLocationIds.Contains(m.Shipment.SourceId)|| ffLocationIds.Contains(m.Shipment.SourceId)) ? m.Shipment.SourceId : m.Shipment != null && (customerLocationIds.Contains(m.Shipment.DestinationId) || ffLocationIds.Contains(m.Shipment.DestinationId)) ? m.Shipment.DestinationId: 0
                        }
                        ).ToList();

                    //var data = mappings.Where(m => m.GroupLocationId == 0).ToList();
                    quiltDistributions = GetQuiltsDistributionByCompanyId(locationTypeId, orderTypeId, custGroup.Id, locationIds, sortBy, customerIdsForCustGroup, mappings, ffCustomerIds, locations, allDetailsRequired);
                    



                    //var order = _dbContext.Orders.Where(or => or.CustomerId == customer.Id && or.OrderType.Id == orderTypeId && !or.isDeleted);
                    if (quiltDistributions != null)
                    {
                        model.CustomerId = custGroup.Id;
                        model.CustomerName = custGroup.Name;
                        var mappingOrderIds = mappings.Select(m => m.OrderId).Distinct().ToList();
                        //var orders = _dbContext.Orders.Where(o => customerIdsForCustGroup.Contains(o.CustomerId) && o.OrderType.Id == orderTypeId && !o.isDeleted && o.OrderStatusId != 4);
                        var orders = activeOrders.Where(o => mappingOrderIds.Contains(o.Id));
                        if (orders != null && orders.Count() > 0)
                        {
                            model.QuiltsOrdered = orders.Sum(o => o.TotalQuilts);
                            //var mappings = orders.SelectMany(m => m.QuiltLocations).ToList();
                            //var mappings = _dbContext.QuiltMappings.Where(q => customerIdsForCustGroup.Contains(q.Order.CustomerId) && q.Order.OrderType.Id == orderTypeId && q.Order.OrderStatusId != 4);
                            model.QuiltsAssigned = mappings.Count();
                            model.QuiltsRemaining = model.QuiltsOrdered - model.QuiltsAssigned;
                            model.ActiveQuilts = mappings.Where(q => (q.QuiltStatusId < 3) && !q.IsDeleted && q.Active).Count();
                        }
                        model.QuiltsDistributions = quiltDistributions.ToList();
                        quiltMovements.Add(model);
                        //var locationsInCustomer = _dbContext.Locations.Where(l => l.CustomerId == customer.Id && !l.isDeleted && l.Active);
                    }
                }
                QuiltMovementModel result = new QuiltMovementModel();
                result.QuiltMovements = quiltMovements;
                //result.Locations = locationModels;
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }
        public IEnumerable<QuiltsDistributionModel> GetQuiltsDistributionByCompanyId(int locationTypeId, int orderTypeId, int custGroupId, int[] locationIds, string? sortBy, List<int> customerIds, List<QuiltLocationDistribution> quiltLocations, List<int> ffCustomerIds, List<LocationViewModel> allLocations, bool? allQuiltsRequired = false)
        {
            try
            {
                //var customersForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).Distinct().ToList();
                var customersForCustGroup = customerIds;
                //var allowedQuiltTypes = _dbContext.QuiltLocations.Where(q => q.Order.OrderType.Id == orderTypeId && (customersForCustGroup.Contains(q.Order.CustomerId))).Select(q => q.Quilt.QuiltSeries.InventoryMappings).Distinct().ToList();

                //var allowedQuiltTypes = quiltLocations.Select(q => q.Quilt.QuiltSeries.InventoryMappings).Distinct().ToList();

                var newLocations = quiltLocations.SelectMany(m => new List<int>{ m.LocationId,m.SourceId,m.DestinationId}).Distinct().ToList();
                var locations = allLocations.Where(m => newLocations.Contains(m.Id)).ToList();
                //var locations = allLocations.Where(l => l.CustomerGroupId == custGroupId && ((locationTypeId == (int)LocationTypeEnum.CustomerLocation || locationTypeId == (int)LocationTypeEnum.ConsignedLocation) ? (l.LocationTypeId == locationTypeId) : (l.LocationTypeId == (int)LocationTypeEnum.CustomerLocation || l.IsConsigned)) && ((locationIds.Count() > 0) ? (locationIds.Contains(l.Id)) : true)).ToList();
                //var customerLocations = _dbContext.Locations.Where(l => l.Customer != null && customersForCustGroup.Contains(l.CustomerId ?? 0) && l.LocationTypeId == 2 && !l.isDeleted && l.Active && ((locationIds.Count() > 0) ? (locationIds.Contains(l.Id)) : true)).Select(l => l.Id).ToList();
                var customerLocations = locations.Select(m => m.Id).ToList();
                if (User.Role == UserRole.CustomerAdmin)
                {
                    //var ffCustomerIds = _dbContext.Customers.Where(c => c.IsFreightForwarder && !c.isDeleted && c.Active).Select(c => c.Id).ToList();
                    //var ffLocations = _dbContext.QuiltLocations.Where(m => m.CurrentLocation != null && m.CurrentLocation.Customer != null && (m.QuiltStatusId == 1) && (ffCustomerIds.Contains(m.CurrentLocation.CustomerId ?? 0) && customersForCustGroup.Contains(m.Order.CustomerId))).Select(m => m.CurrentLocation).Distinct().ToList();
                    var ffLocations = quiltLocations.Where(m => m.LocationCustomerId > 0 && (m.QuiltStatusId == 1) && (ffCustomerIds.Contains(m.LocationCustomerId))).Select(m => new LocationViewModel()
                    {
                        Id = m.LocationId,
                        Name = m.LocationName,
                        IsConsigned = m.IsConsigned,
                        CustomerId = m.LocationCustomerId
                    }).ToList().DistinctBy(m => m.Id).ToList();
                    if (ffLocations != null && ffLocations.Count > 0)
                    {
                        foreach (var item in ffLocations)
                        {
                            if (locations.Any(m => m.Id == item.Id))
                            {
                                continue;
                            }
                            else
                            {
                                locations.Add(item);
                            }
                        }

                    }
                }

                //var partNumbers = _dbContext.InventoryMappings.Where(i => allowedQuiltTypes.Contains(i.QuiltType.Id)).Select(i => i.PartNumber).Distinct();
                //var quiltTypeAndLocations = locations.SelectMany(x => quiltTypes, (x, y) => new { x, y });
                var quiltTypeAndLocations = quiltLocations.Select(m => new { m.QuiltTypeId, m.QuiltType, m.PartNumber }).Distinct().ToList();
                var quiltTypeLocationsAndPartNumbers = (from q in quiltTypeAndLocations
                                                        from l in locations
                                                        select new
                                                        {
                                                            w = q.QuiltType,
                                                            x = l,
                                                            y = q.QuiltTypeId,
                                                            z = q.PartNumber
                                                        }).ToList();
                //var quiltLocationAndShipment = (from ql in quiltLocations
                //                                join s in _dbContext.Shipments on ql.ShipmentId equals s.Id
                //                                where ql.Active && s.Active && customersForCustGroup.Contains(ql.Order.CustomerId)
                //                                select new { quiltLocation = ql, shipment = s }
                //).ToList();


                //var quiltLocationAndShipment = (from ql in quiltLocations
                //                                where ql.Active
                //                                select new { quiltLocation = ql, sourceId = ql.SourceId, destinationId = ql.DestinationId })
                //                                .ToList();

                var quiltLocationAndShipment = quiltLocations.Where(m => m.Active).ToList();
                IList<QuiltsDistributionModel> quiltsDistribution = new List<QuiltsDistributionModel>();

                int count = 0;
                int cc = -1;
                foreach (var quilt in quiltTypeLocationsAndPartNumbers)
                {
                    cc++;
                    if (quilt.x != null && quilt.y != null && quilt.z != null)
                    {
                        QuiltsDistributionModel model = new QuiltsDistributionModel();

                        List<string> onHandQuilts = new List<string>();
                        List<string> consignedQuilts = new List<string>();
                        List<string> inBoundQuilts = new List<string>();
                        List<string> outBoundQuilts = new List<string>();
                        List<string> supplierInBoundQuilts = new List<string>();
                        List<string> RMAOutBoundQuilts = new List<string>();
                        List<string> UsedCountQuilts = new List<string>();
                        model.LocationId = quilt.x.Id;
                        model.LocationName = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(quilt.x.NickName) ? quilt.x.NickName : quilt.x.Name;
                        model.QuiltType = quilt.w;
                        model.PartNumber = quilt.z;

                        if (locationTypeId != (int)LocationTypeEnum.ConsignedLocation)
                        {
                            var onHandQuiltLst = quiltLocationAndShipment.Where(q => q.QuiltStatusId == 1 && q.LocationTypeId == (int)LocationTypeEnum.CustomerLocation && q.LocationId == quilt.x.Id && q.QuiltTypeId == quilt.y && q.PartNumber == quilt.z).ToList();
                            model.Onhand = onHandQuiltLst.Count();

                            for (int i = 0; i < 5 && i < onHandQuiltLst.Count(); i++)
                            {
                                string onHandQuilt = string.Empty;
                                onHandQuilt = onHandQuiltLst[i].SerialNumber;
                                onHandQuilts.Add(onHandQuilt);
                            }
                            model.OnhandSerialNumber = onHandQuilts;
                        }
                        if (locationTypeId != (int)LocationTypeEnum.CustomerLocation)
                        {
                            var consignedQuiltLst = quiltLocationAndShipment.Where(q => q.QuiltStatusId == 1 && q.IsConsigned && q.LocationId == quilt.x.Id && q.QuiltTypeId == quilt.y && q.PartNumber == quilt.z).ToList();
                            model.Consigned = consignedQuiltLst.Count();

                            for (int i = 0; i < 5 && i < consignedQuiltLst.Count(); i++)
                            {
                                string consignedQuilt = string.Empty;
                                consignedQuilt = consignedQuiltLst[i].SerialNumber;
                                consignedQuilts.Add(consignedQuilt);
                            }
                            model.ConsignedSerialNumber = consignedQuilts;
                        }

                        var inBoundQuiltLst = quiltLocationAndShipment.Where(q => q.DestinationId == quilt.x.Id && customerLocations.Contains(q.SourceId) && q.QuiltTypeId == quilt.y && q.PartNumber == quilt.z && q.QuiltStatusId == 2).ToList();
                        model.Inbound = inBoundQuiltLst.Count();
                        for (int i = 0; i < 5 && i < inBoundQuiltLst.Count(); i++)
                        {
                            string inBoundQuilt = string.Empty;
                            inBoundQuilt = inBoundQuiltLst[i].SerialNumber;
                            inBoundQuilts.Add(inBoundQuilt);
                        }
                        model.InboundSerialNumber = inBoundQuilts;

                        var supplierInBoundQuiltLst = quiltLocationAndShipment.Where(q => q.DestinationId == quilt.x.Id && !customerLocations.Contains(q.SourceId) && q.QuiltTypeId == quilt.y && q.PartNumber == quilt.z && q.QuiltStatusId == 2).ToList();
                        model.SupplierInbound = supplierInBoundQuiltLst.Count();
                        for (int i = 0; i < 5 && i < supplierInBoundQuiltLst.Count(); i++)
                        {
                            string supplierInBoundQuilt = string.Empty;
                            supplierInBoundQuilt = supplierInBoundQuiltLst[i].SerialNumber;
                            supplierInBoundQuilts.Add(supplierInBoundQuilt);
                        }
                        model.SupplierInboundSerialNumber = supplierInBoundQuilts;

                        var outBoundQuiltLst = quiltLocationAndShipment.Where(q => q.SourceId == quilt.x.Id && customerLocations.Contains(q.DestinationId) && q.QuiltTypeId == quilt.y && q.PartNumber == quilt.z && q.QuiltStatusId == 2).ToList();
                        model.Outbound = outBoundQuiltLst.Count();
                        for (int i = 0; i < 5 && i < outBoundQuiltLst.Count(); i++)
                        {
                            string outBoundQuilt = string.Empty;
                            outBoundQuilt = outBoundQuiltLst[i].SerialNumber;
                            outBoundQuilts.Add(outBoundQuilt);
                        }
                        model.OutboundSerialNumber = outBoundQuilts;

                        var RMAOutBoundQuiltLst = quiltLocationAndShipment.Where(q => q.SourceId == quilt.x.Id && !customerLocations.Contains(q.DestinationId) && q.QuiltTypeId == quilt.y && q.PartNumber == quilt.z && q.QuiltStatusId == 2).ToList();
                        model.RMAOutbound = RMAOutBoundQuiltLst.Count();
                        for (int i = 0; i < 5 && i < RMAOutBoundQuiltLst.Count(); i++)
                        {
                            string RMAOutBoundQuilt = string.Empty;
                            RMAOutBoundQuilt = RMAOutBoundQuiltLst[i].SerialNumber;
                            RMAOutBoundQuilts.Add(RMAOutBoundQuilt);
                        }
                        model.RMAOutboundSerialNumber = RMAOutBoundQuilts;
                        var usedQuiltLst = quiltLocationAndShipment.Where(q => (q.SourceId == quilt.x.Id || q.DestinationId == quilt.x.Id || q.LocationId == quilt.x.Id) && q.QuiltTypeId == quilt.y && q.PartNumber == quilt.z && (q.QuiltStatusId == 2 || q.QuiltStatusId == 1) && q.IsUsed == true).ToList();
                        model.UsedCount = usedQuiltLst.Count();
                        //for (int i = 0; i < 5 && i < usedQuiltLst.Count; i++)
                        //{
                        //    string usedQuilt = string.Empty;
                        //    usedQuilt = usedQuiltLst[i].quiltLocation.Quilt.SerialNumber;
                        //    UsedCountQuilts.Add(usedQuilt);
                        //}
                        //model.UsedSerialNumber = UsedCountQuilts;
                        model.TotalUsedCount = usedQuiltLst.Sum(q => q.UsedCounter);
                        //var location = _dbContext.Locations.FirstOrDefault(l => l.Id == model.LocationId);
                        model.Longitude = quilt.x.Longitude;
                        model.Latitude = quilt.x.Latitude;
                        model.QuiltsBreakdown = new List<QuiltDistributionBreakdownModel>();
                        if (model.Onhand > 0 || model.Consigned > 0 || model.Inbound > 0 || model.Outbound > 0 || model.SupplierInbound > 0 || model.RMAOutbound > 0 || model.UsedCount > 0)
                        {
                            var existingQuiltsDistribution = quiltsDistribution.FirstOrDefault(q => q.LocationId == model.LocationId);
                            if (existingQuiltsDistribution != null)
                            {
                                if (existingQuiltsDistribution.QuiltsBreakdown.Count() == 0)
                                {
                                    QuiltDistributionBreakdownModel breakdownInitialModel = new QuiltDistributionBreakdownModel()
                                    {
                                        QuiltType = existingQuiltsDistribution.QuiltType,
                                        Onhand = existingQuiltsDistribution.Onhand,
                                        Inbound = existingQuiltsDistribution.Inbound,
                                        Outbound = existingQuiltsDistribution.Outbound,
                                        SupplierInbound = existingQuiltsDistribution.SupplierInbound,
                                        RMAOutbound = existingQuiltsDistribution.RMAOutbound
                                    };
                                    existingQuiltsDistribution.QuiltsBreakdown.Add(breakdownInitialModel);
                                }
                                existingQuiltsDistribution.QuiltType = "Multiple";
                                existingQuiltsDistribution.Onhand += model.Onhand;
                                existingQuiltsDistribution.Inbound += model.Inbound;
                                existingQuiltsDistribution.Outbound += model.Outbound;
                                existingQuiltsDistribution.SupplierInbound += model.SupplierInbound;
                                existingQuiltsDistribution.RMAOutbound += model.RMAOutbound;

                                if (existingQuiltsDistribution.OnhandSerialNumber.Count() < 5)
                                {
                                    for (int i = existingQuiltsDistribution.OnhandSerialNumber.Count; i < 5 && i < model.OnhandSerialNumber.Count; i++)
                                    {
                                        existingQuiltsDistribution.OnhandSerialNumber.Add(model.OnhandSerialNumber[i]);
                                    }
                                }

                                if (existingQuiltsDistribution.InboundSerialNumber.Count() < 5)
                                {
                                    for (int i = existingQuiltsDistribution.InboundSerialNumber.Count; i < 5 && i < model.InboundSerialNumber.Count; i++)
                                    {
                                        existingQuiltsDistribution.InboundSerialNumber.Add(model.InboundSerialNumber[i]);
                                    }
                                }

                                if (existingQuiltsDistribution.OutboundSerialNumber.Count() < 5)
                                {
                                    for (int i = existingQuiltsDistribution.OutboundSerialNumber.Count; i < 5 && i < model.OutboundSerialNumber.Count; i++)
                                    {
                                        existingQuiltsDistribution.OutboundSerialNumber.Add(model.OutboundSerialNumber[i]);
                                    }
                                }

                                if (existingQuiltsDistribution.SupplierInboundSerialNumber.Count() < 5)
                                {
                                    for (int i = existingQuiltsDistribution.SupplierInboundSerialNumber.Count; i < 5 && i < model.SupplierInboundSerialNumber.Count; i++)
                                    {
                                        existingQuiltsDistribution.SupplierInboundSerialNumber.Add(model.SupplierInboundSerialNumber[i]);
                                    }
                                }

                                if (existingQuiltsDistribution.RMAOutboundSerialNumber.Count() < 5)
                                {
                                    for (int i = existingQuiltsDistribution.RMAOutboundSerialNumber.Count; i < 5 && i < model.RMAOutboundSerialNumber.Count; i++)
                                    {
                                        existingQuiltsDistribution.RMAOutboundSerialNumber.Add(model.RMAOutboundSerialNumber[i]);
                                    }
                                }

                                QuiltDistributionBreakdownModel breakdownModel = new QuiltDistributionBreakdownModel()
                                {
                                    QuiltType = model.QuiltType,
                                    Onhand = model.Onhand,
                                    Inbound = model.Inbound,
                                    Outbound = model.Outbound,
                                    SupplierInbound = model.SupplierInbound,
                                    RMAOutbound = model.RMAOutbound
                                };

                                existingQuiltsDistribution.QuiltsBreakdown.Add(breakdownModel);
                            }
                            else
                            {
                                count++;
                                if (allQuiltsRequired == false && count > 2)
                                {
                                    break;
                                }
                                quiltsDistribution.Add(model);
                            }
                        }
                    }
                }
                switch (sortBy)
                {
                    case "location":
                        quiltsDistribution = quiltsDistribution.OrderBy(q => q.LocationName).ToList();
                        break;
                    case "quilt_type":
                        quiltsDistribution = quiltsDistribution.OrderBy(q => q.QuiltType).ToList();
                        break;
                    case "onhand":
                        quiltsDistribution = quiltsDistribution.OrderBy(q => q.Onhand).ToList();
                        break;
                    case "inbound":
                        quiltsDistribution = quiltsDistribution.OrderBy(q => q.Inbound).ToList();
                        break;
                    case "outbound":
                        quiltsDistribution = quiltsDistribution.OrderBy(q => q.Outbound).ToList();
                        break;
                    case "supplierinbound":
                        quiltsDistribution = quiltsDistribution.OrderBy(q => q.SupplierInbound).ToList();
                        break;
                    case "rmaoutbound":
                        quiltsDistribution = quiltsDistribution.OrderBy(q => q.RMAOutbound).ToList();
                        break;
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltsDistribution;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<QuiltsMovementReportForLocationUserModel?> GetQuiltsDistributionByLocationId(
             int orderTypeId, int customerGroupId, int locationId, int pageNumber, int pageSize, string? sortBy, string? orderNickName)
        {
            try
            {
                if (customerGroupId <= 0 || locationId <= 0)
                    return null;
                List<int> custGroupIds = new() { customerGroupId };
                List<int> locationIds = new() { locationId };

                if (!_parameterValidator.ValidateParameters(custGroupIds: custGroupIds, locatIds: locationIds))
                {
                    return null;
                }
                var customerIds = await _dbContext.CustomerGroupMappings
                    .Where(c => c.CustGroupId == customerGroupId && c.CustGroup.IsCustom)
                    .Select(c => c.CustomerId)
                    .ToListAsync();

                var customer = await _dbContext.Customers
                    .FirstOrDefaultAsync(c => customerIds.Contains(c.Id) && !c.isDeleted);

                var location = await _dbContext.Locations
                    .FirstOrDefaultAsync(l => l.Id == locationId && !l.isDeleted);

                if (customer == null || location == null)
                {
                    _baseViewModel.ChangeState("Invalid Customer or Location", HttpStatusCode.BadRequest);
                    return null;
                }

                var customerLocations = await _dbContext.Locations
                    .Where(l => customerIds.Contains(l.CustomerId ?? 0) && l.LocationType.Id == 2 && !l.isDeleted && l.Active)
                    .Select(l => l.Id)
                    .ToListAsync();

                var query = from ql in _dbContext.QuiltLocations
                            join s in _dbContext.Shipments on ql.ShipmentId equals s.Id
                            where ql.Active && s.Active &&
                                  ql.Order.OrderTypeId == orderTypeId &&
                                  customerIds.Contains(ql.Order.CustomerId) &&
                                  (string.IsNullOrEmpty(orderNickName) ||
                                   (ql.Order != null && ql.Order.OrderNickName != null && ql.Order.OrderNickName.NickName == orderNickName) ||
                                   (ql.Order != null && ql.Order.OrderNumber == orderNickName)) &&
                                  ((ql.CurrentLocation != null && ql.CurrentLocation.Id == locationId) ||
                                   (ql.QuiltStatusId == 2 && (s.DestinationId == locationId || s.SourceId == locationId)))
                            select new
                            {
                                QuiltStatusId = ql.QuiltStatusId,
                                CurrentLocationId = ql.CurrentLocation != null ? ql.CurrentLocation.Id : (int?)null,
                                SerialNumber = ql.Quilt.SerialNumber,
                                IsUsed = ql.Quilt.IsUsed,
                                PartNumber = ql.Quilt.QuiltSeries.InventoryMappings.PartNumber,
                                QuiltTypeId = ql.Quilt.QuiltType.Id,
                                QuiltTypeName = ql.Quilt.QuiltType.Type,
                                ShipmentSourceId = s.SourceId,
                                ShipmentDestinationId = s.DestinationId
                            };

                var data = await query.ToListAsync();

                var grouped = data
                    .GroupBy(x => new { x.PartNumber, x.QuiltTypeId, x.QuiltTypeName })
                    .ToList();

                var pagedGroups = grouped
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var result = new List<QuiltsDistributionForLocationUserModel>();
                foreach (var g in pagedGroups)
                {
                    var model = new QuiltsDistributionForLocationUserModel
                    {
                        PartNumber = g.Key.PartNumber,
                        QuiltType = g.Key.QuiltTypeName,
                        Onhand = g.Count(q => q.QuiltStatusId == 1 && q.CurrentLocationId == locationId),
                        OnhandSerialNumber = g.Where(q => q.QuiltStatusId == 1 && q.CurrentLocationId == locationId).Take(5).Select(q => q.SerialNumber).ToList(),
                        Inbound = g.Count(q => q.ShipmentDestinationId == locationId && customerLocations.Contains(q.ShipmentSourceId)),
                        InboundSerialNumber = g.Where(q => q.ShipmentDestinationId == locationId && customerLocations.Contains(q.ShipmentSourceId)).Take(5).Select(q => q.SerialNumber).ToList(),
                        SupplierInbound = g.Count(q => q.ShipmentDestinationId == locationId && !customerLocations.Contains(q.ShipmentSourceId)),
                        SupplierInboundSerialNumber = g.Where(q => q.ShipmentDestinationId == locationId && !customerLocations.Contains(q.ShipmentSourceId)).Take(5).Select(q => q.SerialNumber).ToList(),
                        Outbound = g.Count(q => q.ShipmentSourceId == locationId && customerLocations.Contains(q.ShipmentDestinationId)),
                        OutboundSerialNumber = g.Where(q => q.ShipmentSourceId == locationId && customerLocations.Contains(q.ShipmentDestinationId)).Take(5).Select(q => q.SerialNumber).ToList(),
                        RMAOutbound = g.Count(q => q.ShipmentSourceId == locationId && !customerLocations.Contains(q.ShipmentDestinationId)),
                        RMAOutboundSerialNumber = g.Where(q => q.ShipmentSourceId == locationId && !customerLocations.Contains(q.ShipmentDestinationId)).Take(5).Select(q => q.SerialNumber).ToList(),
                        UsedCount = g.Count(q => (q.ShipmentSourceId == locationId || q.ShipmentDestinationId == locationId || q.CurrentLocationId == locationId) && q.IsUsed == true)
                    };

                    if (model.Onhand > 0 || model.Inbound > 0 || model.Outbound > 0 || model.SupplierInbound > 0 || model.RMAOutbound > 0)
                        result.Add(model);
                }

                result = sortBy switch
                {
                    "quilt_type" => result.OrderBy(r => r.QuiltType).ToList(),
                    "onhand" => result.OrderBy(r => r.Onhand).ToList(),
                    "inbound" => result.OrderBy(r => r.Inbound).ToList(),
                    "supplier_inbound" => result.OrderBy(r => r.SupplierInbound).ToList(),
                    "outbound" => result.OrderBy(r => r.Outbound).ToList(),
                    "rma_outbound" => result.OrderBy(r => r.RMAOutbound).ToList(),
                    _ => result
                };

                var totalCount = grouped.Count;
                var modelOutput = new QuiltsMovementReportForLocationUserModel
                {
                    CustomerGroupId = customerGroupId,
                    LocationId = locationId,
                    Longitude = location.Longitude,
                    Latitude = location.Latitude,
                    CustomerAndLocationName = customer.Name + " - " + location.Name,
                    QuiltsDistributions = result,
                    QuiltsOnHand = data.Count(q => q.QuiltStatusId == 1 && q.CurrentLocationId == locationId),
                    PagingParameters = new PagingParameterValues
                    {
                        TotalCount = totalCount,
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                    }
                };

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return modelOutput;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n{ex.StackTrace}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }
    }

    public class QuiltLocationDistribution
    {
        public int QuiltStatusId { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
        public int QuiltId { get; set; }
        public string SerialNumber { get; set; }
        //public Location? CurrentLocation { get; }
        //public Shipment? Shipment { get; }
        public int SourceId { get; set; }
        public int DestinationId { get; set; }
        //public Quilt Quilt { get; set; }
        //public QuiltLocation QuiltLocation { get; set; }
        public int QuiltTypeId { get; set; }
        public string PartNumber { get; set; }
        public int LocationId { get; set; }
        public bool IsUsed { get; set; }
        public int LocationTypeId { get; set; }
        public int UsedCounter { get; set; }
        public bool IsConsigned { get; set; }
        public int LocationCustomerId { get; set; }
        public string LocationName { get; set; }
        public string QuiltType { get; set; }
        public int OrderId { get; set; }
        public int GroupLocationId { get; set; }
        //public QuiltLocationDistribution(int quiltStatusId, bool active, bool isDeleted, int quiltId, string serialNumber, int sourceId, int destinationId, int quiltTypeId, string partNumber, int locationId, bool isUsed, int locationTypeId, int usedCounter, bool isConsigned, int locationCustomerId, string locationName, string quiltType, int orderId)
        //{
        //    QuiltStatusId = quiltStatusId;
        //    Active = active;
        //    IsDeleted = isDeleted;
        //    QuiltId = quiltId;
        //    SerialNumber = serialNumber;
        //    //CurrentLocation = currentLocation;
        //    SourceId = sourceId;
        //    DestinationId = destinationId;
        //    //Quilt = quilt;
        //    //QuiltLocation = quiltLocation;
        //    QuiltTypeId = quiltTypeId;
        //    PartNumber = partNumber;
        //    LocationId = locationId;
        //    IsUsed = isUsed;
        //    LocationTypeId = locationTypeId;
        //    UsedCounter = usedCounter;
        //    IsConsigned = isConsigned;
        //    LocationCustomerId = locationCustomerId;
        //    LocationName = locationName;
        //    QuiltType = quiltType;
        //    OrderId = orderId;
        //}

        //public override bool Equals(object? obj)
        //{
        //    return obj is QuiltLocationDistribution other &&
        //           QuiltStatusId == other.QuiltStatusId &&
        //           Active == other.Active &&
        //           IsDeleted == other.IsDeleted &&
        //           QuiltId == other.QuiltId &&
        //           SerialNumber == other.SerialNumber &&
        //           EqualityComparer<Location?>.Default.Equals(CurrentLocation, other.CurrentLocation) &&
        //           EqualityComparer<Shipment?>.Default.Equals(Shipment, other.Shipment);
        //}

        //public override int GetHashCode()
        //{
        //    return HashCode.Combine(QuiltStatusId, Active, IsDeleted, QuiltId, SerialNumber, CurrentLocation, Shipment);
        //}
    }
}
