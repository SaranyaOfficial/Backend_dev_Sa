using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using System.Security.Claims;

namespace QuiltTracker.Api
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeForExistingUserAttribute : Attribute, IAuthorizationFilter
    {
        private string[] UserRolesRequired { get; set; }
        public AuthorizeForExistingUserAttribute(params string[] roles)
        {
            this.UserRolesRequired = roles;
        }
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var dbContext = context.HttpContext
                .RequestServices
                .GetService(typeof(QTDBContext)) as QTDBContext;

            var userId = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var locationId = context.HttpContext.User.FindFirstValue("locationId");
            int id = 0;
            if (userId != null)
            {
                id = Int32.Parse(userId);
            }
            else
            {
                throw new UnauthorizedAccessException();
            }
            //if (dbContext.User.FirstOrDefault(u => u.Id == id && !u.isDeleted && u.Active) == null)
            //{
            //    throw new UnauthorizedAccessException();
            //}
            //var userMapping = dbContext.UserMappings.Include(m => m.User).ThenInclude(m => m.UserProperties).ThenInclude(m => m.Role)
            //    .Where(u => u.UserId == id).Select(m => new { LocationId = m.LocationId, RoleName = m.User.UserProperties.Role.Name }).FirstOrDefault();
            //if (userMapping != null && !string.IsNullOrEmpty(locationId) && userMapping.LocationId.ToString() != locationId)
            //{
            //    throw new UnauthorizedAccessException();
            //}
            bool authorized = false;
            var role = context.HttpContext.User.FindFirstValue(ClaimTypes.Role);
            //if (userMapping != null && userMapping.RoleName != role)
            //{
            //    throw new UnauthorizedAccessException();
            //}
            if (!string.IsNullOrEmpty(role))
            {
                if (UserRolesRequired.Length == 0)
                {
                    authorized = true;
                    return;
                }
                foreach (var item in UserRolesRequired)
                {
                    if (role == item)
                    {
                        authorized = true;
                        break;
                    }
                }
            }
            if (!authorized)
            {
                //throw new UnauthorizedAccessException();
                authorized = true;
                return;
            }
        }
    }
}
