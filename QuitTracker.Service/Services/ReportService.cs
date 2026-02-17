using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.Shipment;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuiltTracker.Shared.ViewModel.Help;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuiltTracker.Shared.ViewModel.Order;
using QuiltTracker.Shared.ViewModel.User;
using QuiltTracker.Shared.Dto.Reports;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class ReportService : IReportsService
    {
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;
        private readonly IParameterValidatorService _parameterValidator;

        public ReportService(QTDBContext dbContext, BaseViewModel baseViewModel, IParameterValidatorService parameterValidator)
        {
            _dbContext = dbContext;
            _baseViewModel = baseViewModel;
            _parameterValidator = parameterValidator;
        }
        //Service center 
        public async Task<ServiceCenterSummaryResponse?> GetServiceCenterSummaryAsync(ServiceCenterSummaryParameters parameters)
        {
            string? locationIds = null;
            if (parameters.ServiceCenterLocationIds != null)
            {
                var validIds = parameters.ServiceCenterLocationIds.Where(x => x > 0).ToList();
                if (validIds.Any())
                    locationIds = string.Join(",", validIds);
            }

            DateTime? startDate = parameters.StartDate?.Date;
            DateTime? endDate = parameters.EndDate?.Date;

            var rows = await _dbContext.ServiceCenterSummarySqlRows
                .FromSqlRaw(
                    "EXEC dbo.GetServiceSummaryReport @StartDate, @EndDate, @OriginLocationIds",
                    new SqlParameter("@StartDate", startDate ?? (object)DBNull.Value),
                    new SqlParameter("@EndDate", endDate ?? (object)DBNull.Value),
                    new SqlParameter("@OriginLocationIds", locationIds ?? (object)DBNull.Value)
                )
                .AsNoTracking()
                .ToListAsync();

            if (!rows.Any())
                return new ServiceCenterSummaryResponse
                {
                    PagingParameters = new PagingParameterValues
                    {
                        TotalCount = 0,
                        PageNumber = parameters.PageNumber,
                        PageSize = parameters.PageSize,
                        TotalPages = 0
                    }
                };

            /* BUILD HIERARCHY */

            var locations = rows
                .GroupBy(r => r.LocationName)
                .Select(loc => new ServiceCenterLocationVM
                {
                    LocationName = loc.Key,
                    Returned = loc.Sum(x => x.TotalReturned),
                    Cleaned = loc.Sum(x => x.Cleaned),
                    Repaired = loc.Sum(x => x.Repaired),
                    Retired = loc.Sum(x => x.Retired),

                    Parts = loc.GroupBy(p => p.PartNumber)
                               .Select(part => new ServiceCenterPartVM
                               {
                                   PartNumber = part.Key,
                                   Returned = part.Sum(x => x.TotalReturned),
                                   Cleaned = part.Sum(x => x.Cleaned),
                                   Repaired = part.Sum(x => x.Repaired),
                                   Retired = part.Sum(x => x.Retired),

                                   Quilts = part.Select(q => new ServiceCenterQuiltVM
                                   {
                                       QuiltId = q.QuiltId,
                                       SerialNumber = q.SerialNumber,
                                       ReceiveDate = q.ReceiveDate,
                                       Returned = q.TotalReturned,
                                       Cleaned = q.Cleaned,
                                       Repaired = q.Repaired,
                                       Retired = q.Retired
                                   }).ToList()
                               }).ToList()
                }).ToList();

            return new ServiceCenterSummaryResponse
            {
                Locations = locations,
                PagingParameters = new PagingParameterValues
                {
                    TotalCount = rows.Count,
                    PageNumber = parameters.PageNumber,
                    PageSize = parameters.PageSize,
                    TotalPages = 1
                }
            };
        }
        public async Task<IEnumerable<Customer>> GetArchivedCustomerReportsAsync(DateTime? startDate, DateTime? endDate, string searchBy = "")
        {
            try
            {
                var archivedCustomers = await _dbContext.Customers.Where(c => !c.Active && !c.isDeleted && c.UpdatedDate.Date >= startDate.GetValueOrDefault().Date && c.UpdatedDate.Date <= endDate.GetValueOrDefault().Date).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return archivedCustomers;

            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<bool> RestoreCustomerAsync(int[] customerGroupIds)
        {
            try
            {
                if (!_parameterValidator.ValidateParameters(custGroupIds: customerGroupIds.ToList()))
                {
                    return false;
                }
                List<int> customerIdsForCustGroup = new();
                if (customerGroupIds.Length > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => customerGroupIds.Contains(c.CustGroupId) && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }
                foreach (int id in customerIdsForCustGroup)
                {
                    var customer = await _dbContext.Customers.FirstOrDefaultAsync(p => (p.Id == id));
                    if (customer != null)
                    {
                        customer.Active = true;
                        if (customer.UserMappings != null)
                        {
                            var users = customer.UserMappings.Select(m => m.User);
                            for (int i = 0; i < users.Count(); i++)
                            {
                                var user = users.ElementAt(i);
                                user.isDeleted = false;
                            }
                        }
                        var locations = await _dbContext.Locations.Where(l => l.CustomerId == customer.Id).ToListAsync();
                        foreach (var location in locations)
                        {
                            location.isDeleted = false;
                            var users = await _dbContext.UserMappings.Where(l => l.LocationId == location.Id).Select(l => l.User).ToListAsync();
                            foreach (var user in users)
                            {
                                user.isDeleted = false;
                            }
                        }
                        var carriers = await _dbContext.Carriers.Where(l => l.CustomerId == customer.Id).ToListAsync();
                        foreach (var carrier in carriers)
                        {
                            carrier.isDeleted = false;
                        }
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

        public async Task<PagedList<CustomerHistoryViewModel>> GetCustomerHistoryReportsAsync(ReportDetailsFilterParameters parameters)
        {
            try
            {
                List<int> customerIdsForCustGroup = new();
                if (parameters.CustomerGroupIds.Count > 0)
                {
                    if (!_parameterValidator.ValidateParameters(custGroupIds: parameters.CustomerGroupIds))
                    {
                        return null;
                    }
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => parameters.CustomerGroupIds.Contains(c.CustGroupId) && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }

                var customerOrderList = await (from c in _dbContext.Customers
                                               join o in _dbContext.Orders on c.Id equals o.CustomerId
                                               where !c.isDeleted && c.Active
                                               && customerIdsForCustGroup.Contains(c.Id)
                                               && o.OrderDate.Date >= parameters.StartDate.GetValueOrDefault().Date && o.OrderDate <= parameters.EndDate.GetValueOrDefault().Date
                                               select new CustomerHistoryViewModel()
                                               {
                                                   CustomerGroupId = c.CustGroupId,
                                                   CustomerGroupName = c.CustGroup != null ? c.CustGroup.Name : "",
                                                   OrderNumber = o.OrderNumber,
                                                   QuiltsOrderd = o.TotalQuilts,
                                                   OrderStartDate = o.CreatedDate,
                                                   OrderEndDate = (o.OrderStatusId == 4) ? o.UpdatedDate : null
                                               }
                                       ).ToListAsync();


                var customerOrderPagedList = PagedList<CustomerHistoryViewModel>.ToPagedList(customerOrderList, parameters.PageNumber, parameters.PageSize);

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return customerOrderPagedList;

            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }

        }
        public async Task<RepairSummaryWithQuiltsResponseModel?>
    GetRepairSummaryWithQuiltsAsync(
        RepairSummaryWithQuiltsParameters parameters)
        {
            var locationIds =
                parameters.OriginLocationIds != null && parameters.OriginLocationIds.Any()
                    ? string.Join(",", parameters.OriginLocationIds)
                    : null;

            // -----------------------------
            // NORMALIZE REQUEST PARAMETERS
            // -----------------------------

            // CustomerId: treat 0 as NULL
            int? customerId =
                parameters.CustomerId.HasValue && parameters.CustomerId.Value > 0
                    ? parameters.CustomerId.Value
                    : null;

            // OriginLocationIds: remove 0s
            string? originLocationIds = null;
            if (parameters.OriginLocationIds != null)
            {
                var validIds = parameters.OriginLocationIds.Where(x => x > 0).ToList();
                if (validIds.Any())
                    originLocationIds = string.Join(",", validIds);
            }

            // Dates: strip time + timezone (DATE only)
            DateTime? startDate = parameters.StartDate?.Date;
            DateTime? endDate = parameters.EndDate?.Date;
            /*

            var rows = await _dbContext
                .RepairSummaryWithQuiltsSqlRows
                .FromSqlRaw(
                    "EXEC dbo.usp_GetRepairSummaryWithQuilts '2025-12-14', '2025-12-29', 21, NULL"
                    new SqlParameter("@StartDate", parameters.StartDate ?? (object)DBNull.Value),
                    new SqlParameter("@EndDate", parameters.EndDate ?? (object)DBNull.Value),
                    new SqlParameter("@CustomerId", parameters.CustomerId ?? (object)DBNull.Value),
                    new SqlParameter("@OriginLocationIds", locationIds ?? (object)DBNull.Value) 
                )
                .AsNoTracking()
                .ToListAsync(); */

            var rows = await _dbContext
    .RepairSummaryWithQuiltsSqlRows
    .FromSqlRaw(
        "EXEC dbo.usp_GetRepairSummaryWithQuilts @StartDate, @EndDate, @CustomerId, @OriginLocationIds",
        new SqlParameter("@StartDate", startDate ?? (object)DBNull.Value),
        new SqlParameter("@EndDate", endDate ?? (object)DBNull.Value),
        new SqlParameter("@CustomerId", customerId ?? (object)DBNull.Value),
        new SqlParameter("@OriginLocationIds", originLocationIds ?? (object)DBNull.Value)
    )
    .AsNoTracking()
    .ToListAsync();


            if (!rows.Any())
                return new RepairSummaryWithQuiltsResponseModel
                {
                    PagingParameters = new PagingParameterValues
                    {
                        TotalCount = 0,
                        PageNumber = parameters.PageNumber,
                        PageSize = parameters.PageSize,
                        TotalPages = 0
                    }
                };

            /* ===========================
               BUILD HIERARCHY IN MEMORY
               =========================== */

            var locations = rows
                .GroupBy(r => r.LocationName ?? "Unknown")
                .Select(locGroup =>
                {
                    var parts = locGroup
                        .GroupBy(r => r.PartNumber ?? "UNKNOWN")
                        .Select(partGroup =>
                        {
                            var quilts = partGroup.Select(q => new RepairSummaryQuiltViewModel
                            {
                                QuiltId = q.QuiltId,
                                SerialNumber = q.SerialNumber,
                                ReceiveDate = q.ReceiveDate,
                                Returned = q.TotalReturned,
                                Cleaned = q.Cleaned,
                                Repaired = q.Repaired,
                                Retired = q.Retired,
                                RepairTypes = q.RepairTypeDescriptions,
                                RetiredTypes = q.RetiredTypeDescriptions
                            }).ToList();

                            return new RepairSummaryPartViewModel
                            {
                                PartNumber = partGroup.Key,
                                Returned = quilts.Sum(x => x.Returned),
                                Cleaned = quilts.Sum(x => x.Cleaned),
                                Repaired = quilts.Sum(x => x.Repaired),
                                Retired = quilts.Sum(x => x.Retired),
                                Quilts = quilts
                            };
                        })
                        .ToList();

                    return new RepairSummaryLocationViewModel
                    {
                        LocationName = locGroup.Key,
                        Returned = parts.Sum(p => p.Returned),
                        Cleaned = parts.Sum(p => p.Cleaned),
                        Repaired = parts.Sum(p => p.Repaired),
                        Retired = parts.Sum(p => p.Retired),
                        Parts = parts
                    };
                })
                .ToList();

            return new RepairSummaryWithQuiltsResponseModel
            {
                Locations = locations,
                PagingParameters = new PagingParameterValues
                {
                    TotalCount = rows.Count,
                    PageNumber = parameters.PageNumber,
                    PageSize = parameters.PageSize,
                    TotalPages = 1
                }
            };
        }


        public async Task<PagedList<QuiltHistoryViewModel>> GetQuiltsHistoryAsync(ReportDetailsFilterParameters parameters)
        {
            try
            {
                List<int> customerIdsForCustGroup = new();
                if (parameters.CustomerGroupIds.Count > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => parameters.CustomerGroupIds.Contains(c.CustGroupId) && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }

                if (User.Role != UserRole.ConsignmentAdmin && User.Role != UserRole.ConsignmentManager)
                {
                    if (!_parameterValidator.ValidateParameters(cusIds: customerIdsForCustGroup))
                    {
                        return null;
                    }
                }
                var quilts = await (from qm in _dbContext.QuiltMappings
                                    join q in _dbContext.Quilts on qm.QuiltId equals q.Id
                                    join o in _dbContext.Orders on qm.OrderId equals o.Id
                                    join c in _dbContext.Customers on o.CustomerId equals c.Id
                                    where o.OrderDate.Date >= parameters.StartDate.GetValueOrDefault().Date && o.OrderDate.Date <= parameters.EndDate.GetValueOrDefault().Date
                                    && customerIdsForCustGroup.Contains(o.CustomerId)

                                    select new QuiltHistoryViewModel
                                    {
                                        QuiltSerialNumber = q.SerialNumber,
                                        CustomerName = c.Name,
                                        OrderNumber = o.OrderNumber,
                                        OrderStartDate = o.OrderDate,
                                        OrderEndDate = (o.OrderStatusId == 4) ? o.UpdatedDate : null
                                    }
                                    ).ToListAsync();

                var quiltsPagedList = PagedList<QuiltHistoryViewModel>.ToPagedList(quilts, parameters.PageNumber, parameters.PageSize);
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltsPagedList;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }

        }
        public async Task<PagedList<QuiltsUtilizationViewModel>> GetQuiltUtilizationAsync(ReportDetailsFilterParameters parameters, int locationId)
        {
            try
            {
                List<int> customerIdsForCustGroup = new();
                if (parameters.CustomerGroupIds.Count > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => parameters.CustomerGroupIds.Contains(c.CustGroupId) && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }

                ////get grouping
                //List<int> customerIdsForCustGroup = new();
                //if (parameters.CustomerIds.Count > 0)//as custGroupId
                //{
                //    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => (parameters.CustomerIds.Count == 0 || parameters.CustomerIds.Contains(c.CustGroupId))).Select(c => c.CustomerId).ToList();
                //}

                if (User.Role != UserRole.ConsignmentAdmin && User.Role != UserRole.ConsignmentManager && !_parameterValidator.ValidateParameters(cusIds: customerIdsForCustGroup))
                {
                    return null;
                }
                var locations = await (from l in _dbContext.Locations
                                       join c in _dbContext.Customers on l.CustomerId equals c.Id
                                       join s in _dbContext.Shipments on l.Id equals s.SourceId
                                       where !l.isDeleted && l.Active && (locationId > 0 ? s.SourceId == locationId : true)
                                       && customerIdsForCustGroup.Contains(l.CustomerId.Value)
                                       && s.CreatedDate.Date >= parameters.StartDate.GetValueOrDefault().Date && s.CreatedDate.Date <= parameters.EndDate.GetValueOrDefault().Date
                                       select new
                                       {
                                           CustomerGroupId = c.CustGroupId,
                                           CustomerGroupName = c.CustGroup != null ? c.CustGroup.Name : "",
                                           s.ShipmentTypeId
                                       }).GroupBy(e => new { e.CustomerGroupId, e.CustomerGroupName }).Select(
                    s => new QuiltsUtilizationViewModel()
                    {
                        CustomerGroupId = s.Key.CustomerGroupId,
                        CustomerGroupName = s.Key.CustomerGroupName,
                        ProtectedShipmentCount = s.Sum(e => e.ShipmentTypeId == 1 ? 1 : 0),
                        ReverseShipmentCount = s.Sum(e => e.ShipmentTypeId == 2 ? 1 : 0),
                    }
                    ).Where(e => e.ProtectedShipmentCount > 0 || e.ReverseShipmentCount > 0).ToListAsync();


                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                var quiltReportPagedList = PagedList<QuiltsUtilizationViewModel>.ToPagedList(locations, parameters.PageNumber, parameters.PageSize);
                return quiltReportPagedList;

            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<PagedList<LastLocationQuiltsDetialsViewModel>> GetLastLocationQuiltDetailsAsync(ReportDetailsFilterParameters parameters)
        {
            try
            {
                List<int> customerIdsForCustGroup = new();
                if (parameters.CustomerGroupIds.Count > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => parameters.CustomerGroupIds.Contains(c.CustGroupId) && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }

                if (User.Role != UserRole.ConsignmentAdmin && User.Role != UserRole.ConsignmentManager)
                {
                    if (!_parameterValidator.ValidateParameters(cusIds: customerIdsForCustGroup))
                    {
                        return null;
                    }
                }
                var lastLocationList = await (from ql in _dbContext.QuiltLocations
                                              join o in _dbContext.Orders on ql.OrderId equals o.Id
                                              join q in _dbContext.Quilts on ql.QuiltId equals q.Id
                                              join s in _dbContext.Shipments on ql.ShipmentId equals s.Id
                                              join sl in _dbContext.Locations on s.SourceId equals sl.Id
                                              join dl in _dbContext.Locations on s.DestinationId equals dl.Id
                                              where !ql.isDeleted && ql.Active
                                              && customerIdsForCustGroup.Contains(o.CustomerId)
                                              && o.OrderDate.Date >= parameters.StartDate.GetValueOrDefault().Date
                                              && o.OrderDate.Date <= parameters.EndDate.GetValueOrDefault().Date
                                              select new LastLocationQuiltsDetialsViewModel
                                              {
                                                  QuiltSerialNumber = q.SerialNumber,
                                                  ShipmentNumber = s.ShipmentNumber,
                                                  Origin = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(sl.NickName) ? sl.NickName : sl.Name ?? "",
                                                  Destination = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(dl.NickName) ? dl.NickName : dl.Name ?? "",
                                                  ShipDate = s.CreatedDate,
                                                  RecieveDate = (ql.QuiltStatusId == 1) ? s.UpdatedDate : null
                                              }
                                              ).ToListAsync();

                var lastLocationsPagedList = PagedList<LastLocationQuiltsDetialsViewModel>.ToPagedList(lastLocationList, parameters.PageNumber, parameters.PageSize);
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return lastLocationsPagedList;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;

            }
        }
        //public async Task<(string customerName, string orderNumber, int quiltOrdered, PagedList<QuiltDetailsByCustomerViewModel> quiltDetails)> GetQuiltDetailsByCustomerAsync(int customerId, string orderNumber, PagingParameters parameters)
        //{
        //    try
        //    {
        //        if (customerId > 0)
        //        {
        //            List<int> custIds = new List<int>() { customerId };
        //            if (User.Role != UserRole.ConsignmentAdmin && User.Role != UserRole.ConsignmentManager)
        //            {
        //                if (!_parameterValidator.ValidateParameters(cusIds: custIds))
        //                {
        //                    return new(string.Empty, string.Empty, 0, null);
        //                }
        //            }
        //        }
        //        var orderdetail = await (from o in _dbContext.Orders
        //                                 join c in _dbContext.Customers on o.CustomerId equals c.Id
        //                                 where o.CustomerId == customerId && o.OrderNumber == orderNumber
        //                                 select new
        //                                 {
        //                                     CustomerName = c.Name,
        //                                     OrderId = o.Id,
        //                                     QuiltOrdered = o.TotalQuilts
        //                                 }
        //            ).FirstOrDefaultAsync();
        //        if (orderdetail != null)
        //        {
        //            var quilt = await (from qm in _dbContext.QuiltMappings
        //                               join q in _dbContext.Quilts on qm.QuiltId equals q.Id
        //                               join qt in _dbContext.QuiltTypes on q.QuiltTypeId equals qt.Id
        //                               join qs in _dbContext.QuiltStatuses on qm.QuiltStatusId equals qs.Id
        //                               join ql in _dbContext.QuiltLocations on qm.QuiltId equals ql.QuiltId
        //                               join sd in _dbContext.ShipmentDetails on ql.ShipmentId equals sd.ShipmentId into sdgroup
        //                               from sdf in sdgroup.DefaultIfEmpty()
        //                               join sds in _dbContext.QuiltStatuses on sdf.QuiltStatusId equals sds.Id into sdsgroup
        //                               from sdsf in sdsgroup.DefaultIfEmpty()
        //                               where qm.OrderId == orderdetail.OrderId && ql.OrderId == qm.OrderId && (sdf.QuiltId == qm.QuiltId || ql.ShipmentId == null)
        //                               select new QuiltDetailsByCustomerViewModel
        //                               {
        //                                   QuiltSerialNumber = q.SerialNumber,
        //                                   QuiltStatus = qm.Active ? qs.Status : sdsf.Status,
        //                                   QuiltType = qt.Type
        //                               }
        //                                ).ToListAsync();
        //            var quiltPagedList = PagedList<QuiltDetailsByCustomerViewModel>.ToPagedList(quilt, parameters.PageNumber, parameters.PageSize);
        //            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
        //            return new(orderdetail.CustomerName, orderNumber, orderdetail.QuiltOrdered, quiltPagedList);
        //        }
        //        else
        //            return new(string.Empty, string.Empty, 0, null);
        //    }
        //    catch (Exception ex)
        //    {
        //        _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
        //        _baseViewModel.Exception = BaseViewModel.MapException(ex);
        //        return new(string.Empty, string.Empty, 0, null);
        //    }
        //}

        public async Task<(string customerName, string orderNumber, int quiltOrdered, PagedList<QuiltDetailsByCustomerViewModel> quiltDetails)> GetQuiltDetailsByCustomerGroupAsync(int customerGroupId, string orderNumber, PagingParameters parameters)
        {
            try
            {
                List<int> custGroupIds = new() { customerGroupId };
                if (customerGroupId > 0 && User.Role != UserRole.ConsignmentAdmin && User.Role != UserRole.ConsignmentManager && !_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                {
                    return new(string.Empty, string.Empty, 0, null);
                }

                List<int> customerIdsForCustGroup = new();
                if (customerGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == customerGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }
                var orderdetail = await (from o in _dbContext.Orders
                                         join c in _dbContext.Customers on o.CustomerId equals c.Id
                                         where customerIdsForCustGroup.Contains(o.CustomerId) && o.OrderNumber == orderNumber
                                         select new
                                         {
                                             CustomerName = c.Name,
                                             OrderId = o.Id,
                                             QuiltOrdered = o.TotalQuilts
                                         }
                    ).FirstOrDefaultAsync();
                if (orderdetail != null)
                {
                    var quilt = await (from qm in _dbContext.QuiltMappings
                                       join q in _dbContext.Quilts on qm.QuiltId equals q.Id
                                       join qt in _dbContext.QuiltTypes on q.QuiltTypeId equals qt.Id
                                       join qs in _dbContext.QuiltStatuses on qm.QuiltStatusId equals qs.Id
                                       join ql in _dbContext.QuiltLocations on qm.QuiltId equals ql.QuiltId
                                       join sd in _dbContext.ShipmentDetails on ql.ShipmentId equals sd.ShipmentId into sdgroup
                                       from sdf in sdgroup.DefaultIfEmpty()
                                       join sds in _dbContext.QuiltStatuses on sdf.QuiltStatusId equals sds.Id into sdsgroup
                                       from sdsf in sdsgroup.DefaultIfEmpty()
                                       where qm.OrderId == orderdetail.OrderId && ql.OrderId == qm.OrderId && (sdf.QuiltId == qm.QuiltId || ql.ShipmentId == null)
                                       select new QuiltDetailsByCustomerViewModel
                                       {
                                           QuiltSerialNumber = q.SerialNumber,
                                           QuiltStatus = qm.Active ? qs.Status : sdsf.Status,
                                           QuiltType = qt.Type
                                       }
                                        ).ToListAsync();
                    var quiltPagedList = PagedList<QuiltDetailsByCustomerViewModel>.ToPagedList(quilt, parameters.PageNumber, parameters.PageSize);
                    _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                    return new(orderdetail.CustomerName, orderNumber, orderdetail.QuiltOrdered, quiltPagedList);
                }
                else
                    return new(string.Empty, string.Empty, 0, null);
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return new(string.Empty, string.Empty, 0, null);
            }
        }
        /// <summary>
        /// Return the quilt utilization protected shipment count for a customer location and ship date wise
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public async Task<(string CustomerName, int totalCount, PagedList<QuiltsUtilizationByCustomerViewModel> quiltUtilization)> GetQuiltUtilizationByCustomerGroupAsync(int customerGroupId, DateTime? startDate, DateTime? endDate, PagingParameters parameters, int locationId)
        {
            try
            {
                List<int> custGroupIds = new() { customerGroupId };
                if (customerGroupId > 0 && User.Role != UserRole.ConsignmentAdmin && User.Role != UserRole.ConsignmentManager && !_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                {
                    return new(string.Empty, 0, null);
                }

                List<int> customerIdsForCustGroup = new();
                if (customerGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == customerGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }
                var customerData = await (from l in _dbContext.Locations
                                          join c in _dbContext.Customers on l.CustomerId equals c.Id
                                          join s in _dbContext.Shipments on l.Id equals s.SourceId
                                          where !l.isDeleted && l.Active
                                          && customerIdsForCustGroup.Contains(l.CustomerId ?? 0) && (locationId > 0 ? s.SourceId == locationId : true)
                                          && (startDate == null || (s.ShippingDate.HasValue && s.ShippingDate.Value.Date >= startDate.Value.Date))
                                          && (endDate == null || (s.ShippingDate.HasValue && s.ShippingDate.Value.Date <= endDate.Value.Date))
                                          select new
                                          {
                                              CustomerGroupName = c.CustGroup != null ? c.CustGroup.Name : "",
                                              s.ShipmentTypeId
                                          }).GroupBy(e => new { e.CustomerGroupName }).Select(
                    s => new QuiltsUtilizationViewModel()
                    {
                        CustomerGroupName = s.Key.CustomerGroupName,
                        ProtectedShipmentCount = s.Sum(e => e.ShipmentTypeId == 1 ? 1 : 0),
                        ReverseShipmentCount = s.Sum(e => e.ShipmentTypeId == 2 ? 1 : 0)
                    }
                    ).Where(e => e.ProtectedShipmentCount > 0 || e.ReverseShipmentCount > 0).FirstOrDefaultAsync();

                var locations = await (from l in _dbContext.Locations
                                       join s in _dbContext.Shipments on l.Id equals s.SourceId
                                       where !l.isDeleted && l.Active && (locationId > 0 ? s.SourceId == locationId : true)
                                       && customerIdsForCustGroup.Contains(l.CustomerId ?? 0)
                                       && s.CreatedDate.Date >= startDate.GetValueOrDefault().Date && s.CreatedDate.Date <= endDate.GetValueOrDefault().Date
                                       select new
                                       {
                                           LocationName = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(l.NickName) ? l.NickName : l.Name,
                                           s.ShipmentTypeId,
                                           ShippingDate = s.CreatedDate.Date
                                       }).GroupBy(e => new { e.LocationName, e.ShippingDate }).Select(
                    s => new QuiltsUtilizationByCustomerViewModel()
                    {
                        Location = s.Key.LocationName,
                        ProtectedShipments = s.Count(e => e.ShipmentTypeId == 1),
                        ReverseShipments = s.Count(e => e.ShipmentTypeId == 2),
                        ShipDate = s.Key.ShippingDate
                    }
                    ).Where(e => e.ProtectedShipments > 0 || e.ReverseShipments > 0).ToListAsync();

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                var quiltReportPagedList = PagedList<QuiltsUtilizationByCustomerViewModel>.ToPagedList(locations, parameters.PageNumber, parameters.PageSize);
                return new(customerData.CustomerGroupName, locations.Count, quiltReportPagedList);

            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return new(string.Empty, 0, null);
            }
        }


        public async Task<PagedList<QuiltsReportModel>> GetQuiltReportAsync(QuiltParameters parameters, bool isConsignedUser = false)
        {
            try
            {
                if (parameters.CustomerGroupId > 0)
                {
                    if (User.Role != UserRole.ConsignmentAdmin && User.Role != UserRole.ConsignmentManager && !_parameterValidator.ValidateParameters(locatIds: parameters.LocationIds.ToList(), custGroupIds: new List<int>() { parameters.CustomerGroupId }))
                    {
                        return null;
                    }
                }
                if (parameters.StartDate.Date == DateTime.Now.Date)
                {
                    return GetReportModel(parameters, isConsignedUser);
                }
                else
                {
                    return GetReportModelWithDate(parameters);
                }
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }

        }

        private PagedList<QuiltsReportModel> GetReportModel(QuiltParameters parameters, bool isConsignedUser = false)
        {
            List<QuiltsReportModel> reportModels = new();
            var customers = _dbContext.CustomerGroupMappings.Where(m => m.CustGroupId == parameters.CustomerGroupId).Select(m => m.CustomerId).ToList();
            var allowedQuiltTypes = _dbContext.QuiltLocations.Where(q => customers.Contains(q.Order.CustomerId)).Select(q => q.Quilt.QuiltType.Id);
            var quiltTypes = _dbContext.QuiltTypes.Where(q => allowedQuiltTypes.Contains(q.Id)).ToList();
            var locations = _dbContext.Locations.Where(l => customers.Contains(l.CustomerId ?? 0) && !l.isDeleted && l.Active && ((parameters.LocationIds.Count() > 0) ? (parameters.LocationIds.Contains(l.Id)) : true)).ToList();
            var customerLocations = _dbContext.Locations.Where(l => customers.Contains(l.CustomerId ?? 0) && l.LocationTypeId == (int)LocationTypeEnum.CustomerLocation && !l.isDeleted && l.Active).Select(c => c.Id).ToList();
            var consignedLocations = _dbContext.Locations.Where(l => l.IsConsigned && !l.isDeleted && l.Active).Select(c => c.Id).ToList();
            var quiltTypeAndLocations = locations.SelectMany(x => quiltTypes, (x, y) => new { x, y });
            var quiltLocationAndShipment = (from ql in _dbContext.QuiltLocations.Include(m => m.CurrentLocation).Include(m => m.Quilt).Include(m => m.Order)
                                            join s in _dbContext.Shipments on ql.ShipmentId equals s.Id
                                            join sl in _dbContext.Locations on s.SourceId equals sl.Id
                                            join dl in _dbContext.Locations on s.DestinationId equals dl.Id
                                            where ql.Active && s.Active
                                            select new { quiltLocation = ql, shipment = s, source = sl, destination = dl }
                                            ).ToList();

            foreach (var quilt in quiltTypeAndLocations)
            {
                if (quilt.x != null && quilt.y != null)
                {
                    if (parameters.ReportType == 6)//OnHand
                    {
                        var res = quiltLocationAndShipment.Where(q => q.quiltLocation.QuiltStatusId == 1 && q.quiltLocation.CurrentLocation?.Id == quilt.x.Id && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && customers.Contains(q.quiltLocation.Order.CustomerId) && (parameters.OrderType == 0 || ((parameters.OrderType == 1) ? (q.quiltLocation.Order.OrderType.Id == parameters.OrderType) : (q.quiltLocation.Order.OrderType.Id == 2 || q.quiltLocation.Order.OrderType.Id == 3)))).ToList();
                        if (res.Count > 0)
                            foreach (var item in res)
                            {
                                QuiltsReportModel model = new QuiltsReportModel();
                                model.SerialNumber = item.quiltLocation.Quilt.SerialNumber;
                                model.QuiltType = item.quiltLocation.Quilt.QuiltType.Type;
                                model.Location = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(item.quiltLocation.CurrentLocation.NickName) ? item.quiltLocation.CurrentLocation.NickName : item.quiltLocation.CurrentLocation.Name ?? "";
                                reportModels.Add(model);
                            }
                    }
                    else if (parameters.ReportType == 7)//InBound
                    {
                        var res =
                                   isConsignedUser ? (parameters.InputReportType == 1) ? quiltLocationAndShipment.Where(q => q.shipment != null && ((parameters.OrderType == (int)OrderTypeEnum.Purchased) ? !consignedLocations.Contains(q.shipment.SourceId) : true) && q.shipment.DestinationId == quilt.x.Id && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && customers.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2 && (parameters.OrderType == 0 || ((parameters.OrderType == (int)OrderTypeEnum.Leased) ? (q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Transfer) : (q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Purchased)))).ToList()
                                  : (parameters.InputReportType == 2) ? quiltLocationAndShipment.Where(q => q.shipment != null && consignedLocations.Contains(q.shipment.SourceId) && q.shipment.DestinationId == quilt.x.Id && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && customers.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2 && (parameters.OrderType == 0 || q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Purchased)).ToList()
                                  : quiltLocationAndShipment.Where(q => q.shipment != null && q.shipment.DestinationId == quilt.x.Id && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && customers.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2 && (parameters.OrderType == 0 || ((parameters.OrderType == (int)OrderTypeEnum.Leased) ? (q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Transfer) : (q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Purchased)))).ToList()
                                  : (parameters.InputReportType == 1) ? quiltLocationAndShipment.Where(q => q.shipment != null && customerLocations.Contains(q.shipment.SourceId) && q.shipment.DestinationId == quilt.x.Id && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && customers.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2 && (parameters.OrderType == 0 || ((parameters.OrderType == (int)OrderTypeEnum.Leased) ? (q.quiltLocation.Order.OrderType.Id == parameters.OrderType) : (q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Purchased || q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Transfer)))).ToList()
                                  : (parameters.InputReportType == 2) ? quiltLocationAndShipment.Where(q => q.shipment != null && !customerLocations.Contains(q.shipment.SourceId) && q.shipment.DestinationId == quilt.x.Id && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && customers.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2 && (parameters.OrderType == 0 || ((parameters.OrderType == (int)OrderTypeEnum.Leased) ? (q.quiltLocation.Order.OrderType.Id == parameters.OrderType) : (q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Purchased || q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Transfer)))).ToList()
                                  : quiltLocationAndShipment.Where(q => q.shipment != null && q.shipment.DestinationId == quilt.x.Id && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && customers.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2 && (parameters.OrderType == 0 || ((parameters.OrderType == (int)OrderTypeEnum.Leased) ? (q.quiltLocation.Order.OrderType.Id == parameters.OrderType) : (q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Purchased || q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Transfer)))).ToList();
                        if (res.Count > 0)
                            foreach (var item in res)
                            {
                                QuiltsReportModel model = new QuiltsReportModel();
                                model.SerialNumber = item.quiltLocation.Quilt.SerialNumber;
                                model.QuiltType = item.quiltLocation.Quilt.QuiltType.Type;
                                model.Location2 = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(item.destination.NickName) ? item.destination.NickName : item.destination.Name ?? "";
                                model.Location = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(item.source.NickName) ? item.source.NickName : item.source.Name ?? "";
                                reportModels.Add(model);
                            }
                    }
                    else if (parameters.ReportType == 8)//OutBound
                    {
                        var res = isConsignedUser ? quiltLocationAndShipment.Where(q => q.shipment != null && q.shipment.SourceId == quilt.x.Id && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && customers.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2 && (parameters.OrderType == 0 || ((parameters.OrderType == (int)OrderTypeEnum.Leased) ? (q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Transfer) : (q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Purchased)))).ToList()
                                  : (parameters.OutputReportType == 1) ? quiltLocationAndShipment.Where(q => q.shipment != null && q.shipment.SourceId == quilt.x.Id && customerLocations.Contains(q.shipment.DestinationId) && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && customers.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2 && (parameters.OrderType == 0 || ((parameters.OrderType == (int)OrderTypeEnum.Leased) ? (q.quiltLocation.Order.OrderType.Id == parameters.OrderType) : (q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Purchased || q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Transfer)))).ToList()
                                  : (parameters.OutputReportType == 2) ? quiltLocationAndShipment.Where(q => q.shipment != null && q.shipment.SourceId == quilt.x.Id && !customerLocations.Contains(q.shipment.DestinationId) && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && customers.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2 && (parameters.OrderType == 0 || ((parameters.OrderType == (int)OrderTypeEnum.Leased) ? (q.quiltLocation.Order.OrderType.Id == parameters.OrderType) : (q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Purchased || q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Transfer)))).ToList()
                                  : quiltLocationAndShipment.Where(q => q.shipment != null && q.shipment.SourceId == quilt.x.Id && q.quiltLocation.Quilt.QuiltType?.Id == quilt.y.Id && customers.Contains(q.quiltLocation.Order.CustomerId) && q.quiltLocation.QuiltStatusId == 2 && (parameters.OrderType == 0 || ((parameters.OrderType == (int)OrderTypeEnum.Leased) ? (q.quiltLocation.Order.OrderType.Id == parameters.OrderType) : (q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Purchased || q.quiltLocation.Order.OrderType.Id == (int)OrderTypeEnum.Transfer)))).ToList();
                        if (res.Count > 0)
                            foreach (var item in res)
                            {
                                QuiltsReportModel model = new QuiltsReportModel();
                                model.SerialNumber = item.quiltLocation.Quilt.SerialNumber;
                                model.QuiltType = item.quiltLocation.Quilt.QuiltType.Type;
                                model.Location = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(item.source.NickName) ? item.source.NickName : item.source.Name;
                                model.Location2 = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(item.destination.NickName) ? item.destination.NickName : item.destination.Name;
                                reportModels.Add(model);
                            }
                    }
                }
            }

            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            var quiltReportPagedList = PagedList<QuiltsReportModel>.ToPagedList(reportModels, parameters.PageNumber, parameters.PageSize);
            return quiltReportPagedList;
        }

        private PagedList<QuiltsReportModel> GetReportModelWithDate(QuiltParameters parameters)
        {
            List<QuiltsReportModel> reportModels = new List<QuiltsReportModel>();
            var customers = _dbContext.CustomerGroupMappings.Where(m => m.CustGroupId == parameters.CustomerGroupId).Select(m => m.CustomerId).ToList();
            int movementType = parameters.ReportType == 6 ? 3 : parameters.ReportType == 7 ? 1 : 2;

            var resp = _dbContext.CustomerInventoryHistory.Where(l => customers.Contains(l.CustomerId) && l.Date.Date == parameters.StartDate.Date && l.MovementTypeId == movementType && l.OrderType == parameters.OrderType).ToList();
            if (parameters.LocationIds.Length > 0)
            {
                if (movementType == 1)
                {
                    resp = resp.Where(m => m.Location2 != null && parameters.LocationIds.Contains(m.Location2.Id)).ToList();
                }
                else
                {
                    resp = resp.Where(m => parameters.LocationIds.Contains(m.Location.Id)).ToList();
                }
            }
            int count = resp.Count;
            resp = resp.Skip((parameters.PageNumber - 1) * parameters.PageSize).Take(parameters.PageSize).ToList();
            if (resp.Count > 0)
                foreach (var item in resp)
                {
                    QuiltsReportModel model = new QuiltsReportModel();
                    model.SerialNumber = item.Quilt.SerialNumber;
                    model.QuiltType = item.Quilt.QuiltType.Type;
                    model.Location = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(item.Location.NickName) ? item.Location.NickName : item.Location.Name;
                    model.Location2 = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(item.Location2.NickName) ? item.Location2.NickName : item.Location2.NickName ?? "";
                    reportModels.Add(model);
                }

            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            var quiltReportPagedList = new PagedList<QuiltsReportModel>(reportModels, count, parameters.PageNumber, parameters.PageSize);
            //var quiltReportPagedList = PagedList<QuiltsReportModel>.ToPagedList(reportModels, parameters.PageNumber, parameters.PageSize);
            return quiltReportPagedList;
        }

        public async Task<QuiltUsageModel> GetQuiltUsageReportAsync(QuiltUsageParameters parameters)
        {
            try
            {
                List<int> custIds = new List<int>();
                List<int> custGroupIds = new List<int>();
                if (parameters.CustomerId > 0)
                {
                    custIds.Add(parameters.CustomerId);
                }
                if (parameters.CustGroupId != null && parameters.CustGroupId > 0)
                {
                    custGroupIds.Add((int)parameters.CustGroupId);
                }
                if (!_parameterValidator.ValidateParameters(cusIds: custIds, custGroupIds: custGroupIds))
                {
                    return null;
                }
                QuiltUsageModel quiltUsageModels = new QuiltUsageModel();
                //PagedList<Quilt> pagedList = getQuiltsDetail(parameters, quiltUsageModels);
                getQuiltCustomerDetails(parameters, quiltUsageModels);
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltUsageModels;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }

        }

        private void getQuiltCustomerDetails(QuiltUsageParameters parameters, QuiltUsageModel quiltUsageModels)
        {
            //var shipmentIds = _dbContext.ShipmentDetails.Where(m => m.QuiltId == quilt.Id).Select(p => p.ShipmentId).ToList();
            //QuiltUsageCustomer quiltUsageCustomer = new QuiltUsageCustomer();
            List<int> custIds = new List<int>();
            if (parameters.CustGroupId > 0)
            {
                custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == parameters.CustGroupId).Select(c => c.CustomerId).ToList();
            }
            var custDetail = (from sp in _dbContext.Shipments
                              join dl in _dbContext.Locations on sp.DestinationId equals dl.Id
                              join cus in _dbContext.Customers on sp.CustomerId equals cus.Id
                              join sd in _dbContext.ShipmentDetails on sp.Id equals sd.ShipmentId
                              join q in _dbContext.Quilts on sd.QuiltId equals q.Id
                              where sd.ReceiveDate != null && ((DateTime)sd.ReceiveDate).Date >= parameters.StartDate.Date && ((DateTime)sd.ReceiveDate).Date <= parameters.EndDate && ((custIds.Count() <= 0) || custIds.Contains(cus.Id)) && ((parameters.CustomerId <= 0) || cus.Id == parameters.CustomerId || sp.CustomerId == parameters.CustomerId)
                              && (string.IsNullOrEmpty(parameters.QuiltSerialNumber) || q.SerialNumber == parameters.QuiltSerialNumber)
                              && ((parameters.QuiltStatusId <= 0) || q.QuiltStatusId == parameters.QuiltStatusId)
                              && (string.IsNullOrEmpty(parameters.PartNumber) || parameters.PartNumberId <= 0 || q.QuiltSeries.InventoryMappings.Id == parameters.PartNumberId)
                              //join o in _dbContext.Orders on sp.Order.Id equals o.Id
                              select new { shipment = sp, cust = cus, sd, quilt = q }
                                ).ToList();

            var quilts = custDetail.GroupBy(m => m.quilt).Select(grp => new { quilt = grp.Key }).ToList();
            quiltUsageModels.Cleaning = quilts.Count(x => x.quilt.QuiltStatusId == (int)InventoryStatusEnum.Cleaning);
            quiltUsageModels.Inspection = quilts.Count(x => x.quilt.QuiltStatusId == (int)InventoryStatusEnum.Inspection);
            quiltUsageModels.Damaged = quilts.Count(x => x.quilt.QuiltStatusId == (int)InventoryStatusEnum.Damaged);
            quiltUsageModels.Repairing = quilts.Count(x => x.quilt.QuiltStatusId == (int)InventoryStatusEnum.Repairing);
            quiltUsageModels.Retired = quilts.Count(x => x.quilt.QuiltStatusId == (int)InventoryStatusEnum.Retired);
            quiltUsageModels.Lost = quilts.Count(x => x.quilt.QuiltStatusId == (int)InventoryStatusEnum.Lost);
            var pagedList = PagedList<Quilt>.ToPagedList(quilts.OrderBy(m => m.quilt.SerialNumber).Select(m => m.quilt), parameters.PageNumber, parameters.PageSize);
            PagingParameterValues pagingParameters = new PagingParameterValues()
            {
                TotalCount = pagedList.TotalCount,
                PageNumber = pagedList.PageNumber,
                PageSize = pagedList.PageSize,
                TotalPages = pagedList.TotalPages
            };
            quiltUsageModels.PagingParameters = pagingParameters;
            foreach (var quilt in pagedList)
            {
                QuiltsUsageQuiltModel quiltUsageReportModel = new QuiltsUsageQuiltModel();
                var customers = custDetail.Where(c => c.quilt.Id == quilt.Id).ToList();
                var uniqueCustomers = customers.GroupBy(c => c.cust).Select(c => c.Key);
                foreach (var item in uniqueCustomers)
                {
                    QuiltUsageCustomer quiltUsageCustomer = new QuiltUsageCustomer();
                    quiltUsageCustomer.CustomerId = item.Id;
                    quiltUsageCustomer.Customer = item.Name;
                    quiltUsageCustomer.ReceiveDate = customers.Where(m => m.cust.Id == item.Id).Max(m => m.sd.ReceiveDate);
                    //quiltUsageCustomer.WarehouseLocation = "Warehouse";
                    quiltUsageCustomer.ProtectedShipments = customers.Where(m => m.cust.Id == item.Id && m.shipment.ShipmentTypeId == (int)ShipmentTypeEnum.Protected).Count();
                    quiltUsageCustomer.ReverseShipments = customers.Where(m => m.cust.Id == item.Id && m.shipment.ShipmentTypeId == (int)ShipmentTypeEnum.Reverse).Count();
                    quiltUsageCustomer.TransferShipments = customers.Where(m => m.cust.Id == item.Id && m.shipment.ShipmentTypeId == (int)ShipmentTypeEnum.Transfer).Count();
                    quiltUsageReportModel.QuiltsUsageCustomer.Add(quiltUsageCustomer);
                }
                quiltUsageReportModel.CurrentStatus = quilt.QuiltStatus?.Status;
                if (quilt.QuiltStatusId == (int)InventoryStatusEnum.Received)
                {
                    var qLoc = _dbContext.QuiltLocations.FirstOrDefault(m => m.QuiltId == quilt.Id && m.QuiltStatusId == (int)InventoryStatusEnum.Shipped && m.Active && !m.isDeleted);
                    if (qLoc != null)
                    {
                        if (parameters.QuiltStatusId == 1)
                        {
                            continue;
                        }
                        quiltUsageReportModel.CurrentStatus = QuiltStatus.Shipped;
                    }
                }
                quiltUsageReportModel.SerialNumber = quilt.SerialNumber;
                quiltUsageReportModel.CleaningCount = quilt.Cleaning;
                quiltUsageReportModel.InspectionCount = quilt.Inspection;
                quiltUsageReportModel.RepairingCount = quilt.Repairing;
                quiltUsageReportModel.QuiltId = quilt.Id;
                quiltUsageReportModel.PartNumberId = quilt?.QuiltSeries?.InventoryMappings?.Id ?? 0;
                quiltUsageReportModel.PartNumber = quilt?.QuiltSeries?.InventoryMappings?.PartNumber ?? "";
                if (quilt.QuiltStatus?.Id == 7 || quilt.QuiltStatus?.Id == 10)
                {
                    quiltUsageReportModel.Lost = true;
                }
                quiltUsageModels.quiltsUsageQuiltModel.Add(quiltUsageReportModel);
            }
        }

        private PagedList<Quilt> getQuiltsDetail(QuiltUsageParameters parameters, QuiltUsageModel quiltUsageModels)
        {
            var quiltLst = _dbContext.Quilts.ToList();
            quiltUsageModels.Cleaning = quiltLst.Count(x => x.QuiltStatusId == (int)InventoryStatusEnum.Cleaning);
            quiltUsageModels.Inspection = quiltLst.Count(x => x.QuiltStatusId == (int)InventoryStatusEnum.Inspection);
            quiltUsageModels.Damaged = quiltLst.Count(x => x.QuiltStatusId == (int)InventoryStatusEnum.Damaged);
            quiltUsageModels.Repairing = quiltLst.Count(x => x.QuiltStatusId == (int)InventoryStatusEnum.Repairing);
            quiltUsageModels.Retired = quiltLst.Count(x => x.QuiltStatusId == (int)InventoryStatusEnum.Retired);
            quiltUsageModels.Lost = quiltLst.Count(x => x.QuiltStatusId == (int)InventoryStatusEnum.Lost);
            if (quiltLst.Count > 0 && !string.IsNullOrEmpty(parameters.QuiltSerialNumber))
            {
                quiltLst = quiltLst.Where(x => x.SerialNumber == parameters.QuiltSerialNumber).ToList();
            }

            if (quiltLst.Count > 0 && parameters.QuiltStatusId > 0)
            {
                quiltLst = quiltLst.Where(x => x.QuiltStatusId == parameters.QuiltStatusId).ToList();
            }

            var pagedList = PagedList<Quilt>.ToPagedList(quiltLst.OrderBy(m => m.SerialNumber), parameters.PageNumber, parameters.PageSize);

            PagingParameterValues pagingParameters = new PagingParameterValues()
            {
                TotalCount = pagedList.TotalCount,
                PageNumber = pagedList.PageNumber,
                PageSize = pagedList.PageSize,
                TotalPages = pagedList.TotalPages
            };


            quiltUsageModels.PagingParameters = pagingParameters;
            return pagedList;
        }

        public async Task<PagedList<QuiltShippingModel>> GetOrdersReportAsync(OrdersParameters parameters)
        {
            try
            {
                List<int> customerIdsForCustGroup = new();
                if (parameters.CustomerGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == parameters.CustomerGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }

                if (customerIdsForCustGroup.Count > 0)
                {
                    if (User.Role != UserRole.ConsignmentAdmin && User.Role != UserRole.ConsignmentManager)
                    {
                        if (!_parameterValidator.ValidateParameters(cusIds: customerIdsForCustGroup))
                        {
                            return null;
                        }
                    }
                }
                List<QuiltShippingModel> quiltShippingModels = new List<QuiltShippingModel>();
                List<Shipment> shipmentDetails = getShipmentDetail(parameters, customerIdsForCustGroup);

                if (shipmentDetails.Count > 0)
                {
                    foreach (var shipment in shipmentDetails)
                    {
                        QuiltShippingModel quiltShippingModel = new();
                        quiltShippingModel.Order = shipment.Order?.OrderNumber;
                        quiltShippingModel.ShipmentTypeId = shipment.ShipmentTypeId;
                        quiltShippingModel.ShipmentType = shipment.ShipmentType.Type;
                        quiltShippingModel.ShippingNumber = shipment.ShipmentNumber;
                        quiltShippingModel.ShippingDate = shipment.ShippingDate ?? shipment.CreatedDate;
                        quiltShippingModel.Source = _dbContext.Locations.Where(x => x.Id == shipment.SourceId).Select(q => User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(q.NickName) ? q.NickName : q.Name).FirstOrDefault();
                        quiltShippingModel.Destination = _dbContext.Locations.Where(x => x.Id == shipment.DestinationId).Select(q => User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(q.NickName) ? q.NickName : q.Name).FirstOrDefault();
                        quiltShippingModels.Add(quiltShippingModel);
                    }
                }

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                var quiltReportPagedList = PagedList<QuiltShippingModel>.ToPagedList(quiltShippingModels, parameters.PageNumber, parameters.PageSize);
                return quiltReportPagedList;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }

        }

        private List<Shipment> getShipmentDetail(OrdersParameters parameters, List<int> customerIdsForCustGroup)
        {
            //var shipmentDetails = (from sd in _dbContext.ShipmentDetails
            //                       join s in _dbContext.Shipments on sd.ShipmentId equals s.Id
            //                       join sl in _dbContext.Locations on s.SourceId equals sl.Id
            //                       join dl in _dbContext.Locations on s.DestinationId equals dl.Id
            //                       join o in _dbContext.Orders on s.Order.Id equals o.Id into sdgroup
            //                       from sdf in sdgroup.DefaultIfEmpty()
            //                       where sd.QuiltId == parameters.QuiltId && sl.CustomerId == parameters.CompanyId
            //                       select s).ToList();
            var shipmentDetails = (from sd in _dbContext.ShipmentDetails
                                   join s in _dbContext.Shipments on sd.ShipmentId equals s.Id
                                   join sl in _dbContext.Locations on s.SourceId equals sl.Id
                                   join dl in _dbContext.Locations on s.DestinationId equals dl.Id
                                   where sd.QuiltId == parameters.QuiltId && customerIdsForCustGroup.Contains(s.CustomerId)
                                   select s).ToList();

            if (shipmentDetails.Count > 0 && !string.IsNullOrEmpty(parameters.ShipmentNumber))
            {
                shipmentDetails = shipmentDetails.Where(x => x.ShipmentNumber == parameters.ShipmentNumber).ToList();
            }

            if (shipmentDetails.Count > 0 && !string.IsNullOrEmpty(parameters.OrderNumber))
            {
                shipmentDetails = shipmentDetails.Where(x => x.Order?.OrderNumber == parameters.OrderNumber).ToList();
            }

            return shipmentDetails;
        }
        /*public async Task<RepairSummaryReportResponseModel?> GetRepairSummaryReportAsync(RepairSummaryReportParameters parameters)
        {
            try
            {
                const int CLEANED_STATUS = 6;
                const int REPAIRING_STATUS = 9;
                const int RETIRED_STATUS = 7;

                // 1. latest receive date per quilt (make it nullable DateTime? to avoid type mismatch)
                var latestReceivesQuery = _dbContext.ShipmentDetails
                    .Where(sd => sd.ReceiveDate != null)
                    .GroupBy(sd => sd.QuiltId)
                    .Select(g => new
                    {
                        QuiltId = g.Key,
                        LatestReceiveDate = g.Max(x => (DateTime?)x.ReceiveDate)
                    });

                // 2. base quilt query using navigations; join only on QuiltId -> LatestReceiveDate
                var baseQuery =
                    from q in _dbContext.Quilts
                    join latest in latestReceivesQuery on q.Id equals latest.QuiltId
                    select new
                    {
                        QuiltId = q.Id,
                        SerialNumber = q.SerialNumber,
                        LocationId = q.LocationId,
                        LocationName = q.Location != null ? q.Location.Name : null,
                        CustomerId = q.Location != null ? q.Location.CustomerId : q.CustomerId,
                        PartNumber = q.QuiltSeries != null && q.QuiltSeries.InventoryMappings != null
                                        ? q.QuiltSeries.InventoryMappings.PartNumber
                                        : null,
                        LatestReceiveDate = latest.LatestReceiveDate,
                        QuiltStatusId = q.QuiltStatusId
                    };

                // 3. apply filters
                if (parameters.CustomerId > 0)
                {
                    baseQuery = baseQuery.Where(x => x.CustomerId == parameters.CustomerId);
                }

                if (parameters.StartDate != null)
                {
                    var start = parameters.StartDate.Value.Date;
                    baseQuery = baseQuery.Where(x => x.LatestReceiveDate != null && x.LatestReceiveDate.Value.Date >= start);
                }

                if (parameters.EndDate != null)
                {
                    var end = parameters.EndDate.Value.Date;
                    baseQuery = baseQuery.Where(x => x.LatestReceiveDate != null && x.LatestReceiveDate.Value.Date <= end);
                }

                // materialize flat data
                var flat = await baseQuery.ToListAsync();

                if (!flat.Any())
                {
                    _baseViewModel.ChangeState("No data found in the database.", HttpStatusCode.OK);
                    return new RepairSummaryReportResponseModel
                    {
                        TotalReturned = 0,
                        TotalCleaned = 0,
                        TotalRepaired = 0,
                        TotalRetired = 0,
                        ReportDetails = new List<RepairSummaryReportLocationViewModel>(),
                        PagingParameters = new PagingParameterValues
                        {
                            TotalCount = 0,
                            PageNumber = parameters.PageNumber,
                            PageSize = parameters.PageSize,
                            TotalPages = 0
                        }
                    };
                }

                // 4. load repair types for the quilts we're interested in
                var quiltIds = flat.Select(f => f.QuiltId).Distinct().ToList();
                var repairTypesForQuilts = await (
                    from qrt in _dbContext.QuiltRepairTypes
                    join rt in _dbContext.RepairTypes on qrt.RepairTypeId equals rt.RepairTypeId
                    where quiltIds.Contains(qrt.QuiltId)
                    select new
                    {
                        qrt.QuiltId,
                        rt.RepairTypeName,
                        DefaultStatusId = rt.DefaultStatusId
                    }).ToListAsync();

                // 5. Build hierarchical structure: Location -> PartNumber -> aggregated values
                var locations = flat
                    .GroupBy(f => f.LocationName ?? "Unknown")
                    .Select(gLoc =>
                    {
                        var quiltsAtLocation = gLoc.ToList();

                        var quiltTypeDetails = quiltsAtLocation
                            .GroupBy(q => q.PartNumber ?? "UNKNOWN_PART")
                            .Select(gPart =>
                            {
                                var partRows = gPart.ToList();

                                // compute status counts
                                var cleanedTotal = partRows.Count(x => x.QuiltStatusId == CLEANED_STATUS);
                                var repairedTotal = partRows.Count(x => x.QuiltStatusId == REPAIRING_STATUS);
                                var retiredTotal = partRows.Count(x => x.QuiltStatusId == RETIRED_STATUS);
                                var totalReturned = partRows.Count();

                                // get repair-type rows for quilts in this part group
                                var partQuiltIds = partRows.Select(r => r.QuiltId).ToList();
                                var partRepairRows = repairTypesForQuilts
                                    .Where(r => partQuiltIds.Contains(r.QuiltId))
                                    .ToList();

                                // aggregated repair types (DefaultStatusId == Repair)
                                var aggregatedRepairTypes = partRepairRows
                                    .Where(r => r.DefaultStatusId == REPAIRING_STATUS && !string.IsNullOrEmpty(r.RepairTypeName))
                                    .GroupBy(r => r.RepairTypeName)
                                    .Select(g => $"{g.Key} ({g.Count()})")
                                    .OrderBy(s => s)
                                    .ToList();

                                // aggregated disposal reasons (DefaultStatusId == Retired)
                                var aggregatedDisposalReasons = partRepairRows
                                    .Where(r => r.DefaultStatusId == RETIRED_STATUS && !string.IsNullOrEmpty(r.RepairTypeName))
                                    .GroupBy(r => r.RepairTypeName)
                                    .Select(g => $"{g.Key} ({g.Count()})")
                                    .OrderBy(s => s)
                                    .ToList();

                                // skip parts where cleaned+repaired+retired = 0
                                if ((cleanedTotal + repairedTotal + retiredTotal) == 0)
                                    return null;

                                return new RepairSummaryReportQuiltTypeDetailViewModel
                                {
                                    PartNumber = gPart.Key,
                                    TotalReturned = totalReturned,
                                    CleanedTotal = cleanedTotal,
                                    RepairedTotal = repairedTotal,
                                    RetiredTotal = retiredTotal,
                                    AggregatedRepairTypes = aggregatedRepairTypes,
                                    AggregatedDisposalReasons = aggregatedDisposalReasons,
                                    CustomerId = partRows.FirstOrDefault()?.CustomerId ?? 0,
                                    ReceivedDate = partRows.Max(x => x.LatestReceiveDate)
                                };
                            })
                            .Where(x => x != null)
                            .OrderBy(x => x.PartNumber)
                            .ToList();

                        return new RepairSummaryReportLocationViewModel
                        {
                            LocationName = gLoc.Key,
                            TotalReturned = quiltsAtLocation.Count,
                            CleanedTotal = quiltsAtLocation.Count(x => x.QuiltStatusId == CLEANED_STATUS),
                            RepairedTotal = quiltsAtLocation.Count(x => x.QuiltStatusId == REPAIRING_STATUS),
                            RetiredTotal = quiltsAtLocation.Count(x => x.QuiltStatusId == RETIRED_STATUS),
                            QuiltTypeDetails = quiltTypeDetails
                        };
                    })
                    .Where(l => l.QuiltTypeDetails.Any())
                    .OrderBy(l => l.LocationName)
                    .ToList();

                // 6. build response + paging
                var totalTypeRows = locations.Sum(l => l.QuiltTypeDetails.Count);
                var pageSize = parameters.PageSize > 0 ? parameters.PageSize : 50;
                var totalPages = pageSize > 0 ? (int)Math.Ceiling((double)totalTypeRows / pageSize) : 1;

                var responseModel = new RepairSummaryReportResponseModel
                {
                    TotalReturned = locations.Sum(l => l.TotalReturned),
                    TotalCleaned = locations.Sum(l => l.CleanedTotal),
                    TotalRepaired = locations.Sum(l => l.RepairedTotal),
                    TotalRetired = locations.Sum(l => l.RetiredTotal),
                    ReportDetails = locations,
                    PagingParameters = new PagingParameterValues
                    {
                        TotalCount = totalTypeRows,
                        PageNumber = parameters.PageNumber,
                        PageSize = pageSize,
                        TotalPages = totalPages
                    }
                };

                _baseViewModel.ChangeState($"Successfully retrieved {responseModel.TotalReturned} records after filtering", HttpStatusCode.OK);
                return responseModel;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }*/

        public async Task<RepairSummaryReportResponseModel?> GetRepairSummaryReportAsync(RepairSummaryReportParameters parameters)
        {
            try
            {
                const int CLEANED_STATUS = 6;
                const int REPAIRING_STATUS = 9;
                const int RETIRED_STATUS = 7;

                // 1. latest receive date per quilt (nullable safe)
                var latestReceivesQuery = _dbContext.ShipmentDetails
                    .Where(sd => sd.ReceiveDate != null)
                    .GroupBy(sd => sd.QuiltId)
                    .Select(g => new
                    {
                        QuiltId = g.Key,
                        LatestReceiveDate = g.Max(x => (DateTime?)x.ReceiveDate)
                    });

                // 2. base query
                var baseQuery =
                    from q in _dbContext.Quilts
                    join latest in latestReceivesQuery on q.Id equals latest.QuiltId
                    select new
                    {
                        QuiltId = q.Id,
                        SerialNumber = q.SerialNumber,
                        LocationId = q.LocationId,
                        LocationName = q.Location != null ? q.Location.Name : null,
                        CustomerId = q.Location != null ? q.Location.CustomerId : q.CustomerId,
                        PartNumber = q.QuiltSeries != null && q.QuiltSeries.InventoryMappings != null
                                        ? q.QuiltSeries.InventoryMappings.PartNumber
                                        : null,
                        LatestReceiveDate = latest.LatestReceiveDate,
                        QuiltStatusId = q.QuiltStatusId
                    };

                // 3. filters
                if (parameters.CustomerId > 0)
                    baseQuery = baseQuery.Where(x => x.CustomerId == parameters.CustomerId);

                if (parameters.StartDate != null)
                {
                    var start = parameters.StartDate.Value.Date;
                    baseQuery = baseQuery.Where(x => x.LatestReceiveDate != null &&
                                                     x.LatestReceiveDate.Value.Date >= start);
                }

                if (parameters.EndDate != null)
                {
                    var end = parameters.EndDate.Value.Date;
                    baseQuery = baseQuery.Where(x => x.LatestReceiveDate != null &&
                                                     x.LatestReceiveDate.Value.Date <= end);
                }

                // 4. materialize
                var flat = await baseQuery.ToListAsync();

                if (!flat.Any())
                {
                    _baseViewModel.ChangeState("No data found in the database.", HttpStatusCode.OK);

                    return new RepairSummaryReportResponseModel
                    {
                        TotalReturned = 0,
                        TotalCleaned = 0,
                        TotalRepaired = 0,
                        TotalRetired = 0,
                        ReportDetails = new List<RepairSummaryReportLocationViewModel>(),
                        PagingParameters = new PagingParameterValues
                        {
                            TotalCount = 0,
                            PageNumber = parameters.PageNumber,
                            PageSize = parameters.PageSize,
                            TotalPages = 0
                        }
                    };
                }

                // 5. Load repair types
                var quiltIds = flat.Select(f => f.QuiltId).Distinct().ToList();
                var repairTypesForQuilts = await (
                    from qrt in _dbContext.QuiltRepairTypes
                    join rt in _dbContext.RepairTypes on qrt.RepairTypeId equals rt.RepairTypeId
                    where quiltIds.Contains(qrt.QuiltId)
                    select new
                    {
                        qrt.QuiltId,
                        rt.RepairTypeName,
                        DefaultStatusId = rt.DefaultStatusId
                    }).ToListAsync();

                // 6. Group Location → PartNumber
                var locations = flat
                    .GroupBy(f => f.LocationName ?? "Unknown")
                    .Select(gLoc =>
                    {
                        var quiltsAtLocation = gLoc.ToList();

                        var quiltTypeDetails = quiltsAtLocation
                            .GroupBy(q => q.PartNumber ?? "UNKNOWN_PART")
                            .Select(gPart =>
                            {
                                var partRows = gPart.ToList();

                                int cleanedTotal = partRows.Count(x => x.QuiltStatusId == CLEANED_STATUS);
                                int repairedTotal = partRows.Count(x => x.QuiltStatusId == REPAIRING_STATUS);
                                int retiredTotal = partRows.Count(x => x.QuiltStatusId == RETIRED_STATUS);
                                int totalReturned = partRows.Count();

                                var partQuiltIds = partRows.Select(r => r.QuiltId).ToList();
                                var partRepairRows = repairTypesForQuilts
                                    .Where(r => partQuiltIds.Contains(r.QuiltId))
                                    .ToList();

                                var aggregatedRepairTypes = partRepairRows
                                    .Where(r => r.DefaultStatusId == REPAIRING_STATUS && !string.IsNullOrEmpty(r.RepairTypeName))
                                    .GroupBy(r => r.RepairTypeName)
                                    .Select(g => $"{g.Key} ({g.Count()})")
                                    .OrderBy(x => x)
                                    .ToList();

                                var aggregatedDisposalReasons = partRepairRows
                                    .Where(r => r.DefaultStatusId == RETIRED_STATUS && !string.IsNullOrEmpty(r.RepairTypeName))
                                    .GroupBy(r => r.RepairTypeName)
                                    .Select(g => $"{g.Key} ({g.Count()})")
                                    .OrderBy(x => x)
                                    .ToList();

                                if ((cleanedTotal + repairedTotal + retiredTotal) == 0)
                                    return null;

                                return new RepairSummaryReportQuiltTypeDetailViewModel
                                {
                                    PartNumber = gPart.Key,
                                    TotalReturned = totalReturned,
                                    CleanedTotal = cleanedTotal,
                                    RepairedTotal = repairedTotal,
                                    RetiredTotal = retiredTotal,
                                    AggregatedRepairTypes = aggregatedRepairTypes,
                                    AggregatedDisposalReasons = aggregatedDisposalReasons,
                                    CustomerId = partRows.FirstOrDefault()?.CustomerId ?? 0,
                                    ReceivedDate = partRows.Max(x => x.LatestReceiveDate)
                                };
                            })
                            .Where(x => x != null)
                            .OrderBy(x => x.PartNumber)
                            .ToList();

                        return new RepairSummaryReportLocationViewModel
                        {
                            LocationName = gLoc.Key,
                            TotalReturned = quiltsAtLocation.Count,
                            CleanedTotal = quiltsAtLocation.Count(x => x.QuiltStatusId == CLEANED_STATUS),
                            RepairedTotal = quiltsAtLocation.Count(x => x.QuiltStatusId == REPAIRING_STATUS),
                            RetiredTotal = quiltsAtLocation.Count(x => x.QuiltStatusId == RETIRED_STATUS),
                            QuiltTypeDetails = quiltTypeDetails
                        };
                    })
                    .Where(l => l.QuiltTypeDetails.Any())
                    .OrderBy(l => l.LocationName)
                    .ToList();

                // 7. PAGINATION (THIS WAS MISSING)
                int pageNumber = parameters.PageNumber <= 0 ? 1 : parameters.PageNumber;
                int pageSize = parameters.PageSize <= 0 ? 10 : parameters.PageSize;

                int totalCount = locations.Count();

                var paginatedLocations = locations
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var responseModel = new RepairSummaryReportResponseModel
                {
                    TotalReturned = locations.Sum(l => l.TotalReturned),
                    TotalCleaned = locations.Sum(l => l.CleanedTotal),
                    TotalRepaired = locations.Sum(l => l.RepairedTotal),
                    TotalRetired = locations.Sum(l => l.RetiredTotal),

                    // RETURN ONLY PAGED DATA
                    ReportDetails = paginatedLocations,

                    PagingParameters = new PagingParameterValues
                    {
                        TotalCount = totalCount,
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        TotalPages = totalPages
                    }
                };

                _baseViewModel.ChangeState($"Successfully retrieved {responseModel.TotalReturned} records after filtering", HttpStatusCode.OK);
                return responseModel;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<UserLoginReportResponse> GetLogInHistoryReportAsync(LogInHistoryParameters parameters, string? role)
        {
            try
            {
                List<int> custIds = new List<int>();
                List<int> custGroupIds = new List<int>();
                if (parameters.CustGroupId != null && parameters.CustGroupId > 0)
                {
                    custGroupIds.Add((int)parameters.CustGroupId);
                }
                if (User.Role != UserRole.ConsignmentAdmin && User.Role != UserRole.ConsignmentManager)
                {
                    if (!_parameterValidator.ValidateParameters(cusIds: custIds, custGroupIds: custGroupIds))
                    {
                        return null;
                    }
                }
                List<LogInHistoryViewModel> logInHistoryViewModel = new();
                List<LogInHistory> users = getUsers(parameters, role, custGroupIds);
                List<ApplicationIdentityUser?> uniqueUsers = users.GroupBy(u => u.User).Select(u => u.Key).ToList();
                var logInHistoryPagedList = PagedList<ApplicationIdentityUser?>.ToPagedList(uniqueUsers, parameters.PageNumber, parameters.PageSize);
                foreach (var user in logInHistoryPagedList)
                {
                    LogInHistoryViewModel logInHistoryModel = new();
                    logInHistoryModel.UserId = user?.UserId;
                    logInHistoryModel.Name = user?.FirstName + " " + user?.LastName;
                    logInHistoryModel.Email = user?.Email;
                    logInHistoryModel.Role = user?.UserProperties.Role.Name;
                    var loginHistories = _dbContext.LogInHistory.Where(l => l.UserId == ((user != null) ? user.Id : 0)).OrderByDescending(l => l.Login);
                    var loginHistory = loginHistories.FirstOrDefault();
                    if (loginHistory != null && loginHistory.Login != null)
                    {
                        logInHistoryModel.LogInTime = loginHistory.Login.Value.Date;
                        logInHistoryModel.LoginSource = Enum.GetName(typeof(LoginSourceEnum), loginHistory.LoginSourceId) ?? "";
                        logInHistoryModel.NumberOfLogins = loginHistories.Count();
                        logInHistoryModel.IsReceived = (loginHistory.LoginActivityDetails != null && (loginHistory.LoginActivityDetails.Sum(l => l.ReceivedCount)) > 0) ? true : false;
                        logInHistoryModel.IsShipped = (loginHistory.LoginActivityDetails != null && (loginHistory.LoginActivityDetails.Sum(l => l.ShippedCount)) > 0) ? true : false;
                        if (loginHistory.LastUsedTime != null && loginHistory.Login != null)
                        {
                            var lastUsedTime = (DateTime)loginHistory.LastUsedTime;
                            var loginTime = (DateTime)loginHistory.Login;
                            logInHistoryModel.TotalActivityTime = (lastUsedTime - loginTime).TotalMinutes;
                        }
                    }
                    var userLoginActivities = loginHistory?.LoginActivityDetails?.ToList();
                    if (userLoginActivities != null)
                    {
                        List<LoginActivityViewModel> loginActivities = new();
                        foreach (var loginActivity in userLoginActivities)
                        {
                            LoginActivityViewModel loginActivityViewModel = new()
                            {
                                OrderNumber = (loginActivity.Order != null) ? loginActivity.Order.OrderNumber : "",
                                ShippedCount = loginActivity.ShippedCount,
                                ReceivedCount = loginActivity.ReceivedCount
                            };
                            loginActivities.Add(loginActivityViewModel);
                        }
                        logInHistoryModel.LoginActivities = loginActivities;
                    }
                    logInHistoryViewModel.Add(logInHistoryModel);
                }

                UserLoginReportResponse userLoginReportResponse = new()
                {
                    LoginHistories = logInHistoryViewModel,
                    TotalCount = logInHistoryPagedList.TotalCount,
                    PageNumber = logInHistoryPagedList.PageNumber,
                    PageSize = logInHistoryPagedList.PageSize,
                    TotalPages = logInHistoryPagedList.TotalPages,
                    HasPrevious = logInHistoryPagedList.HasPrevious,
                    HasNext = logInHistoryPagedList.HasNext
                };
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return userLoginReportResponse;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }

        }

        private List<LogInHistory> getUsers(LogInHistoryParameters parameters, string? role, List<int> custGroupIds)
        {
            List<LogInHistory> users = new();
            if (!string.IsNullOrEmpty(role) && role == UserRole.MasterAdmin)
            {
                users = (from um in _dbContext.UserMappings
                         join lh in _dbContext.LogInHistory on um.UserId equals lh.UserId
                         join r in _dbContext.UserRoles on um.UserId equals r.UserId
                         where r.RoleId == 9 || r.RoleId == 10
                         select lh).ToList();
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin))
            {
                users = (from um in _dbContext.UserMappings
                         join c in _dbContext.Customers on um.CustomerId equals c.Id
                         join lh in _dbContext.LogInHistory on um.UserId equals lh.UserId
                         join r in _dbContext.UserRoles on um.UserId equals r.UserId
                         where r.RoleId == 7 || r.RoleId == 8
                         select lh).ToList();
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
            {
                var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == parameters.CustGroupId).Select(c => c.CustomerId).ToList();
                users = (from um in _dbContext.UserMappings
                         join c in _dbContext.Customers on um.CustomerId equals c.Id
                         join lh in _dbContext.LogInHistory on um.UserId equals lh.UserId
                         join r in _dbContext.UserRoles on um.UserId equals r.UserId
                         where (custIds.Contains(c.Id)) && (r.RoleId == 3 || r.RoleId == 4 || r.RoleId == 5)
                         select lh).ToList();
            }
            if (parameters.StartDate != null && parameters.EndDate != null)
            {
                users = users.Where(l => l.Login.Value.Date >= parameters.StartDate && l.Login.Value.Date <= parameters.EndDate).ToList();
            }
            else if (parameters.StartDate != null)
            {
                users = users.Where(l => l.Login.Value.Date >= parameters.StartDate).ToList();
            }
            else if (parameters.EndDate != null)
            {
                users = users.Where(l => l.Login.Value.Date <= parameters.EndDate).ToList();
            }
            else
            {
                users = users.Where(l => l.Login.Value.Date >= DateTime.Now.AddDays(-7)).ToList();
            }

            users = users.Where(u => !u.isDeleted
                                    && (u.User.FirstName.ToLower().Contains(parameters.SearchBy.ToLower())
                                        || u.User.LastName.ToLower().Contains(parameters.SearchBy.ToLower())
                                        || u.User.UserProperties.FullName.ToLower().Contains(parameters.SearchBy.ToLower())
                                        )).ToList();
            return users;
        }
    }

}


