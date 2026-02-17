using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Data;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    //[ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public UserController(IUserService userService, IMapper mapper, BaseViewModel baseViewModel)
        {
            this._userService = userService;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
        }

        [AuthorizeForExistingUser]
        [HttpGet("profile")]
        public async Task<IActionResult> GetUserProfile()
        {
            if (User.FindFirst(ClaimTypes.NameIdentifier)?.Value == null)
                return NotFound();

            var userId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var user = await _userService.GetUserProfile(userId);
            if (user != null)
            {
                var userModel = _mapper.Map<UserProfileViewModel>(user);
                var mappedUserModel = _userService.MapLocationForUser(userModel);
                _baseViewModel.Data = mappedUserModel;
                return Ok(_baseViewModel);
            }
            return BadRequest(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.CustomerUser, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("profile")]
        public async Task<IActionResult> EditUserProfile([FromBody] EditProfileViewModel model)
        {
            var userId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var user = await _userService.EditUserProfile(userId, model);
            if (user != null)
            {
                var userModel = _mapper.Map<UserProfileViewModel>(user);
                var mappedUserModel = _userService.MapLocationForUser(userModel);
                _baseViewModel.Data = mappedUserModel;
                return Ok(_baseViewModel);
            }
            return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        }

        [HttpPost("admin/edit-role-location")][AuthorizeForExistingUser(UserRole.MasterAdmin,UserRole.GlobalCompanyAdmin,UserRole.CustomerAdmin,UserRole.ConsignmentAdmin)]

        public async Task<IActionResult> EditUserRoleAndLocation([FromBody] EditUserRoleLocationViewModel model)

        {

            var loggedInUserId = Convert.ToInt32(

                User.FindFirst(ClaimTypes.NameIdentifier)?.Value

            );

            var user = await _userService.EditUserRoleAndLocation(

                loggedInUserId,

                model

            );

            if (user == null)

                return BadRequest(_baseViewModel);



            var userModel = _mapper.Map<UserViewModel>(user);

            var mappedUser = _userService.MapCompanyAndLocationForUser(userModel);



            _baseViewModel.Data = mappedUser;

            return Ok(_baseViewModel);

        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var roles = await _userService.GetRolesAsync(role);
            if (roles == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = roles.Select(r => new GenericViewModel
            {
                Id = r.Id,
                Name = r.Name
            });
            return Ok(_baseViewModel);
        }


        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet]
        public async Task<IActionResult> GetUsers(UserFilterParameters parameters)
        {
            var userParameter = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int userId = 0;
            if (userParameter != null)
            {
                userId = Int32.Parse(userParameter);
            }
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var response = await _userService.GetUsersAsync(role, parameters.SortByColumn, parameters.SortDescendingOrder,parameters.SearchBy.ToLower(), parameters.RoleId, parameters.LocationId, userId, false, parameters.PageNumber, parameters.PageSize);
            if (response.HasError)
            {
                return StatusCode((int)response.statusCode, response);
            }
            return Ok(response);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("all")]
        public async Task<IActionResult> GetUsers()
        {
            var userParameter = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int userId = 0;
            if (userParameter != null)
            {
                userId = Int32.Parse(userParameter);
            }
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var response = await _userService.GetUsersAsync(role, sortByColumn: null, SortDescendingOrder: false, searchBy: "", roleId: 0, locationId: 0, userId: userId, fetchAll: true, pageNumber: 1, pageSize: 10000);
            if (response.HasError)
            {
                return StatusCode((int)response.statusCode, response);
            }
            return Ok(response);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetUser(int userId)
        {
            var response = await _userService.GetUserByIdAsync(userId);
            if (response.HasError)
            {
                return StatusCode((int)response.statusCode, response);
            }
            return Ok(response);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] AddUserViewModel model)
        {
            var userModel = _mapper.Map<ApplicationIdentityUser>(model);
            var signedInUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (model.Id > 0)
            {
                var updatedUser = await _userService.AddUser(userModel, model.Password, model.RoleId, model.CompanyId, model.LocationId, model.CustomerIds, signedInUser, model.RegionId, model.CustGroupId);
                if (updatedUser == null)
                {
                    return BadRequest(_baseViewModel);
                }

                var updatedUserModel = _mapper.Map<UserViewModel>(updatedUser);
                var mappedCreatedUserModel = _userService.MapCompanyAndLocationForUser(updatedUserModel);
                _baseViewModel.Data = mappedCreatedUserModel;
                return Ok(_baseViewModel);
            }

            var newUser = await _userService.AddUser(userModel, model.Password, model.RoleId, model.CompanyId, model.LocationId, model.CustomerIds, signedInUser, model.RegionId, model.CustGroupId);
            if (newUser == null)
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);

            var createdUserModel = _mapper.Map<UserViewModel>(newUser);
            var mappedUserModel = _userService.MapCompanyAndLocationForUser(createdUserModel);
            _baseViewModel.Data = mappedUserModel;
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpDelete("{userId:int}")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            var deletedUser = await _userService.DeleteUserAsync(userId);
            if (deletedUser == null)
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<UserViewModel>(deletedUser);
            return Ok(_baseViewModel);
        }

        //[HttpPost("{userId:int}/role/{roleId:int}")]
        //public async Task<IActionResult> AddUserToRole(int userId, int roleId)
        //{
        //    var role = (await _userService.GetRoleByIdAsync(roleId)).Name;
        //    var result = await _userService.AddUserToRoleAsync(userId, role);
        //    if (result == null)
        //        return BadRequest(_baseViewModel);

        //    else if (result == false)
        //        return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);

        //    return Ok(_baseViewModel);
        //}

        /* ==========================================================

   ADMIN RESET USER PASSWORD

   ========================================================== */

        [HttpPost("admin/reset-password")]

        [AuthorizeForExistingUser(

            UserRole.MasterAdmin,

            UserRole.GlobalCompanyAdmin,

            UserRole.CustomerAdmin

        )]

        public async Task<IActionResult> ResetUserPassword(

            [FromBody] ResetUserPasswordViewModel model)

        {

            var success = await _userService.ResetUserPassword(model);



            if (success == null)

                return BadRequest(_baseViewModel);

            else if (success == true)

                return Ok(_baseViewModel);

            else

                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);

        }
    }
}
