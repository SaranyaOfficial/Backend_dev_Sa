using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace QuitTracker.Service.Helpers
{
    public static class User
    {
        private static HttpContext _httpContext => new HttpContextAccessor().HttpContext;


        public static int UserId
        {
            get
            {
                string? userId = _httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

                return int.TryParse(userId, out int parsedUserId) ?
                    parsedUserId :
                    throw new ApplicationException("User id is unavailable");
            }
        }
        public static string Role
        {
            get
            {
                return _httpContext.User.FindFirstValue(ClaimTypes.Role)?? throw new ApplicationException("User role is unavailable");
            }
        }

        public static int? LocationId
        {
            get
            {
                string? locationId = _httpContext.User.FindFirstValue("LocationId");

                return int.TryParse(locationId, out int parsedUserId) ?
                    parsedUserId :null;
            }
        }
        public static int? CustomerId
        {
            get
            {
                string? customerId = _httpContext.User.FindFirstValue("CompanyId");

                return int.TryParse(customerId, out int parsedUserId) ?
                    parsedUserId : null;
            }
        }
        public static int? RegionId
        {
            get
            {
                string? regionId = _httpContext.User.FindFirstValue("RegionId");

                return int.TryParse(regionId, out int parsedUserId) ?
                    parsedUserId : null;
            }
        }
        public static int? CustGroupId
        {
            get
            {
                string? custGroupId = _httpContext.User.FindFirstValue("CustGroupId");

                return int.TryParse(custGroupId, out int parsedUserId) ?
                    parsedUserId :
                    null;
            }
        }
    }
}
