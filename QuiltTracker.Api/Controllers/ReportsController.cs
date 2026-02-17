using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuiltTracker.Shared.ViewModel.Order;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IReportsService _reportsService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public ReportsController(IReportsService reportsService, IMapper mapper, BaseViewModel baseViewModel)
        {
            _reportsService = reportsService;
            _mapper = mapper;
            _baseViewModel = baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager)]
        [HttpGet]
        public async Task<IActionResult> GetArchivedCustomrerDetailsReport([FromQuery] PagingParameters parameters, DateTime? startDate, DateTime? endDate)
        {

            var archivedCustomers = await _reportsService.GetArchivedCustomerReportsAsync(startDate, endDate, parameters.SearchBy.ToLower());
            if (archivedCustomers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            var pagedList = PagedList<Customer>.ToPagedList(archivedCustomers, parameters.PageNumber, parameters.PageSize);
            _baseViewModel.Data = new
            {
                TotalCount = pagedList.TotalCount,
                PageNumber = pagedList.PageNumber,
                PageSize = pagedList.PageSize,
                TotalPages = pagedList.TotalPages,
                HasPrevious = pagedList.HasPrevious,
                HasNext = pagedList.HasNext,
                Customers = _mapper.Map<List<ArchivedCustomerReports>>(pagedList)
            };
            return Ok(_baseViewModel);

        }


        //Repair Summary Report 
        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("ServiceCenterSummary")]
        public async Task<IActionResult> GetServiceCenterSummary(ServiceCenterSummaryParameters parameters)
        {
            var result = await _reportsService.GetServiceCenterSummaryAsync(parameters);

            if (result == null)
                return StatusCode(500, "Unable to fetch report");

            return Ok(result);
        }
        //        [HttpPost("RepairSummaryWithQuilts")]
        //        public async Task<IActionResult> GetRepairSummaryWithQuilts(
        //RepairSummaryWithQuiltsParameters parameters)
        //        {
        //            var result =
        //                await _reportsService.GetRepairSummaryWithQuiltsAsync(parameters);

        //            if (result == null)
        //                return StatusCode(500, "Unable to fetch report");

        //            return Ok(result);
        //        }
        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager)]
        [HttpPost("restoreCustomer")]
        public async Task<IActionResult> RestoresCutomer([FromBody] RestoreCustomer model)
        {
            try
            {
                bool updateCustomer = await _reportsService.RestoreCustomerAsync(model.CustomerGroupIds);
                if (updateCustomer)
                    return Ok(_baseViewModel);
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
                }

            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            }
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.GlobalCompanyAdmin)]
        [HttpPost("customerHistory")]
        public async Task<IActionResult> GetCustomrerHistoryReport(ReportDetailsFilterParameters parameters)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && role == UserRole.CustomerAdmin)
            {
                var custGroupId = User.FindFirstValue("CustGroupId");
                if (custGroupId != null)
                {
                    parameters.CustomerGroupIds = new List<int>(){
                        Int32.Parse(custGroupId)
                    };
                }
            }
            PagedList<CustomerHistoryViewModel> customers = await _reportsService.GetCustomerHistoryReportsAsync(parameters);
            if (customers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = new
            {
                customers.TotalCount,
                customers.PageNumber,
                customers.PageSize,
                customers.TotalPages,
                customers.HasPrevious,
                customers.HasNext,
                CustomerDetails = customers.AsEnumerable()
            };
            return Ok(_baseViewModel);

        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.GlobalCompanyAdmin)]
        [HttpPost("PfizerReport")]
        public async Task<IActionResult> GetPfizerReport(PfizerReportParameters parameters)
        {
            // Apply role-based filtering for CustomerAdmin/GlobalCompanyAdmin
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin || role == UserRole.GlobalCompanyAdmin))
            {
                var custGroupId = User.FindFirstValue("CustGroupId");
                if (custGroupId != null)
                {
                    int userCustGroupId = Int32.Parse(custGroupId);

                    // Restrict filter to the user's primary group if needed for security/data scope
                    if (!parameters.CustomerGroupIds.Any() || !parameters.CustomerGroupIds.Contains(userCustGroupId))
                    {
                        parameters.CustomerGroupIds = new List<int>() { userCustGroupId };
                    }
                }
            }

            // Fetch the aggregated report data
            var reportData = await _reportsService.GetPfizerReportAsync(parameters);

            if (reportData == null)
            {
                // Status code and error details are set in the service layer if an error occurred
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            }

            // Structure the response to match the existing API standard (including paging metadata)
            _baseViewModel.Data = new
            {
                reportData.PagingParameters.TotalCount,
                reportData.PagingParameters.PageNumber,
                reportData.PagingParameters.PageSize,
                reportData.PagingParameters.TotalPages,
                reportData.PagingParameters.HasPrevious,
                reportData.PagingParameters.HasNext,
                Results = new
                {
                    // Top-level summary counts (for the grand total row)
                    GrandTotalReturned = reportData.TotalReturned,
                    GrandTotalCleaned = reportData.TotalCleaned,
                    GrandTotalRepaired = reportData.TotalRepaired,
                    GrandTotalRetired = reportData.TotalRetired,

                    // The hierarchical report details (Location -> Part Number)
                    ReportDetails = reportData.ReportDetails
                }
            };

            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.CustomerManager, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin)]
        [HttpPost("QuiltHistory")]
        public async Task<IActionResult> GetQuiltHistoryReport(ReportDetailsFilterParameters parameters)
        {
            var custGroupId = User.FindFirstValue("CustGroupId");
            if (custGroupId != null)
            {
                parameters.CustomerGroupIds.Add(Int32.Parse(custGroupId));
            }
            PagedList<QuiltHistoryViewModel> quilts = await _reportsService.GetQuiltsHistoryAsync(parameters);
            if (quilts == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = new
            {
                quilts.TotalCount,
                quilts.PageNumber,
                quilts.PageSize,
                quilts.TotalPages,
                quilts.HasPrevious,
                quilts.HasNext,
                QuiltHistoryReports = quilts.AsEnumerable()
            };
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.CustomerManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("lastloctaionquiltsdetails")]
        public async Task<IActionResult> GetLastLocationQuiltsDetails(ReportDetailsFilterParameters parameters)
        {
            var custGroupId = User.FindFirstValue("CustGroupId");
            if (custGroupId != null)
            {
                parameters.CustomerGroupIds.Add(Int32.Parse(custGroupId));
            }
            PagedList<LastLocationQuiltsDetialsViewModel> quilts = await _reportsService.GetLastLocationQuiltDetailsAsync(parameters);
            if (quilts == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = new
            {
                quilts.TotalCount,
                quilts.PageNumber,
                quilts.PageSize,
                quilts.TotalPages,
                quilts.HasPrevious,
                quilts.HasNext,
                locations = quilts.AsEnumerable()
            };
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.CustomerManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("quiltutilisation")]
        public async Task<IActionResult> GetQuiltsUtilization(ReportDetailsFilterParameters parameters)
        {
            int locationId = 0;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && role == UserRole.CustomerManager)
            {
                int.TryParse(User.Claims.Where(c => c.Type == "LocationId").Select(x => x.Value).FirstOrDefault(), out locationId);
                if (locationId == 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, _baseViewModel);
                }
            }
            PagedList<QuiltsUtilizationViewModel> quilts = await _reportsService.GetQuiltUtilizationAsync(parameters, locationId);
            if (quilts == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = new
            {
                quilts.TotalCount,
                quilts.PageNumber,
                quilts.PageSize,
                quilts.TotalPages,
                quilts.HasPrevious,
                quilts.HasNext,
                Customers = quilts.AsEnumerable()
            };
            return Ok(_baseViewModel);
        }

        //[AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        //[HttpGet("QuiltDetailsByCustomer")]
        //public async Task<IActionResult> GetQuiltDetailsByCustomer(int customerId, string orderNumber, [FromQuery] PagingParameters parameters)
        //{
        //    var quilts = await _reportsService.GetQuiltDetailsByCustomerAsync(customerId, orderNumber, parameters);
        //    if (quilts.quiltDetails == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

        //    _baseViewModel.Data = new
        //    {
        //        quilts.quiltDetails.TotalCount,
        //        quilts.quiltDetails.PageNumber,
        //        quilts.quiltDetails.PageSize,
        //        quilts.quiltDetails.TotalPages,
        //        quilts.quiltDetails.HasPrevious,
        //        quilts.quiltDetails.HasNext,
        //        CustomerName = quilts.customerName,
        //        OrderNumber = quilts.orderNumber,
        //        QuiltOrdered = quilts.quiltOrdered,
        //        Quilts = quilts.quiltDetails.AsEnumerable()
        //    };
        //    return Ok(_baseViewModel);

        //}

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("QuiltDetailsByCustomerGroup")]
        public async Task<IActionResult> QuiltDetailsByCustomerGroup(int customerGroupId, string orderNumber, [FromQuery] PagingParameters parameters)
        {
            var quilts = await _reportsService.GetQuiltDetailsByCustomerGroupAsync(customerGroupId, orderNumber, parameters);
            if (quilts.quiltDetails == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = new
            {
                quilts.quiltDetails.TotalCount,
                quilts.quiltDetails.PageNumber,
                quilts.quiltDetails.PageSize,
                quilts.quiltDetails.TotalPages,
                quilts.quiltDetails.HasPrevious,
                quilts.quiltDetails.HasNext,
                CustomerName = quilts.customerName,
                OrderNumber = quilts.orderNumber,
                QuiltOrdered = quilts.quiltOrdered,
                Quilts = quilts.quiltDetails.AsEnumerable()
            };
            return Ok(_baseViewModel);

        }
        // <summary>
        // Return the quilt utilization protected shipment count for a customer location and ship date wise
        // </summary>
        // <param name = "customerId" ></ param >
        // < param name="startDate"></param>
        // <param name = "endDate" ></ param >
        // < param name="parameters"></param>
        // <returns></returns>
        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("quiltutilisationbycustomerGroup")]
        [ProducesResponseType(typeof(BaseViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetQuiltsUtilizationByCustomerGroup(int customerGroupId, DateTime? startDate, DateTime? endDate, [FromQuery] PagingParameters parameters)
        {
            int locationId = 0;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && role == UserRole.CustomerManager)
            {
                int.TryParse(User.Claims.Where(c => c.Type == "LocationId").Select(x => x.Value).FirstOrDefault(), out locationId);
                if (locationId == 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, _baseViewModel);
                }
            }
            (string CustomerGroupName, int totalCount, PagedList<QuiltsUtilizationByCustomerViewModel> quilts) = await _reportsService.GetQuiltUtilizationByCustomerGroupAsync(customerGroupId, startDate, endDate, parameters, locationId);
            if (quilts == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = new
            {
                quilts.TotalCount,
                quilts.PageNumber,
                quilts.PageSize,
                quilts.TotalPages,
                quilts.HasPrevious,
                quilts.HasNext,
                CustomerGroupName = CustomerGroupName,
                TotalShipmentCount = totalCount,
                quiltUtilisations = quilts.AsEnumerable()
            };
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ServiceCenterManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("QuiltReport")]
        public async Task<IActionResult> GetQuiltReport(QuiltParameters parameters)
        {
            bool isConsignedUser = false;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager))
            {
                isConsignedUser = true;
            }
            var response = _reportsService.GetQuiltReportAsync(parameters, isConsignedUser);
            if (response.HasError)
            {
                return StatusCode((int)response.statusCode, response);
            }
            return Ok(response);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin)]
        [HttpPost("QuiltUsage")]
        public async Task<IActionResult> GetQuiltUsage(QuiltUsageParameters parameters)
        {

            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int custGroupId = 0;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                parameters.CustGroupId = custGroupId;
            }
            var quiltsUsage = await _reportsService.GetQuiltUsageReportAsync(parameters);
            if (quiltsUsage == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = new
            {
                quiltsUsage.PagingParameters.TotalCount,
                quiltsUsage.PagingParameters.PageNumber,
                quiltsUsage.PagingParameters.PageSize,
                quiltsUsage.PagingParameters.TotalPages,
                quiltsUsage.PagingParameters.HasPrevious,
                quiltsUsage.PagingParameters.HasNext,
                Results = quiltsUsage
            };
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.CustomerAdmin, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.CustomerManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("OrdersReport")]
        public async Task<IActionResult> GetOrdersReport(OrdersParameters parameters)
        {

            PagedList<QuiltShippingModel> orders = await _reportsService.GetOrdersReportAsync(parameters);
            if (orders == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = new
            {
                orders.TotalCount,
                orders.PageNumber,
                orders.PageSize,
                orders.TotalPages,
                orders.HasPrevious,
                orders.HasNext,
                Orders = orders.AsEnumerable()
            };
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.GlobalCompanyAdmin)]
        [HttpPost("RepairSummaryReport")]
        public async Task<IActionResult> GetRepairSummaryReport(RepairSummaryReportParameters parameters)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin || role == UserRole.GlobalCompanyAdmin))
            {
                var custGroupId = User.FindFirstValue("CustGroupId");
                if (custGroupId != null)
                {
                    int userCustGroupId = Int32.Parse(custGroupId);
                    if (!parameters.CustomerGroupIds.Any() || !parameters.CustomerGroupIds.Contains(userCustGroupId))
                    {
                        parameters.CustomerGroupIds = new List<int>() { userCustGroupId };
                    }
                }
            }

            var reportData = await _reportsService.GetRepairSummaryReportAsync(parameters);
            if (reportData == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = new
            {
                reportData.PagingParameters.TotalCount,
                reportData.PagingParameters.PageNumber,
                reportData.PagingParameters.PageSize,
                reportData.PagingParameters.TotalPages,
                reportData.PagingParameters.HasPrevious,
                reportData.PagingParameters.HasNext,
                Results = new
                {
                    GrandTotalReturned = reportData.TotalReturned,
                    GrandTotalCleaned = reportData.TotalCleaned,
                    GrandTotalRepaired = reportData.TotalRepaired,
                    GrandTotalRetired = reportData.TotalRetired,
                    ReportDetails = reportData.ReportDetails
                }
            };

            return Ok(_baseViewModel);
        }


        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.CustomerAdmin, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.CustomerManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("LogInHistoryReport")]
        public async Task<IActionResult> GetLogInHistoryReport(LogInHistoryParameters parameters)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int custGroupId = 0;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                parameters.CustGroupId = custGroupId;
            }
            //if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin))
            //{
            //    _ = int.TryParse(User.Claims.Where(c => c.Type == "CompanyId").Select(x => x.Value).FirstOrDefault(), out int companyId);
            //    parameters.CompanyId = companyId;
            //}
            var logInHistoryReports = await _reportsService.GetLogInHistoryReportAsync(parameters, role);
            if (logInHistoryReports == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = new
            {
                logInHistoryReports.TotalCount,
                logInHistoryReports.PageNumber,
                logInHistoryReports.PageSize,
                logInHistoryReports.TotalPages,
                logInHistoryReports.HasPrevious,
                logInHistoryReports.HasNext,
                LogInHistory = logInHistoryReports.LoginHistories
            };
            return Ok(_baseViewModel);
        }
    }
}
