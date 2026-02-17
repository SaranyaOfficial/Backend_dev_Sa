using Microsoft.AspNetCore.Identity;
using QuiltTracker.Data;
using QuiltTracker.Shared.ViewModel;

namespace QuitTracker.Service.IServices
{
    public interface IUserService
    {
        Task<ApplicationIdentityUser> GetUserProfile(int userId);
        Task<ApplicationIdentityUser> EditUserProfile(int userId, EditProfileViewModel model);
        Task<IEnumerable<IdentityRole<int>>> GetRolesAsync(string userRole);
        Task<IdentityRole<int>> GetRoleByIdAsync(int roleId);
        Task<ResponseModel<List<UserViewModel>>> GetUsersAsync(string userRole, string? sortByColumn, bool SortDescendingOrder = false, string searchBy = "", int roleId = 0, int locationId = 0, int? userId = 0, bool fetchAll = false, int pageNumber = 1, int pageSize = 10);
        Task<ResponseModel<UserViewModel>> GetUserByIdAsync(int userId);
        Task<ApplicationIdentityUser> AddUser(ApplicationIdentityUser userModel, string password, int roleId, int? customerId, int? locationId, int[] customerIds, string? modifiedBy = null, int? regionId = 0, int? custGroupId = 0);
        Task<ApplicationIdentityUser> DeleteUserAsync(int userId);
        // Task<string> GetUserRole(int userId);
        Task<bool?> AddUserToRoleAsync(int userId, string role);
        UserViewModel MapCompanyAndLocationForUser(UserViewModel userModel);
        UserProfileViewModel MapLocationForUser(UserProfileViewModel userModel);
        //Add New 
        Task<bool?> ResetUserPassword(ResetUserPasswordViewModel model);
        Task<ApplicationIdentityUser> EditUserRoleAndLocation(int loggedInUserId,EditUserRoleLocationViewModel model);
    }
}
