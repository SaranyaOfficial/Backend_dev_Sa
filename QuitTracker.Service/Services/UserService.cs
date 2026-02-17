using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.User;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationIdentityUser> _userManager;
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;
        private readonly IParameterValidatorService _parameterValidator;
        private readonly IMapper _mapper;
        public UserService(UserManager<ApplicationIdentityUser> userManager, IMapper mapper, QTDBContext dbContext, BaseViewModel baseViewModel, IParameterValidatorService parameterValidator)
        {
            _userManager = userManager;
            _dbContext = dbContext;
            _baseViewModel = baseViewModel;
            _parameterValidator = parameterValidator;
            _mapper = mapper;
        }

        public async Task<ApplicationIdentityUser> GetUserProfile(int userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user == null)
                {
                    _baseViewModel.ChangeState("User not found,", HttpStatusCode.BadRequest, id: Convert.ToInt32(userId));
                    return null;
                }

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: Convert.ToInt32(userId));
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        /*public async Task<ApplicationIdentityUser> EditUserProfile(int userId, EditProfileViewModel model)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                var currentUserMapping = _dbContext.UserMappings.FirstOrDefault(u => u.UserId == User.UserId);
                var currentUserLocationId = currentUserMapping?.LocationId;
                if (user == null)
                {
                    _baseViewModel.ChangeState("User not found,", HttpStatusCode.BadRequest, id: Convert.ToInt32(userId));
                    return null;
                }
                if (model.Id > 0 && user.Id != model.Id)
                {
                    _baseViewModel.ChangeState("You are not allowed to perform user operations for this user.", HttpStatusCode.BadRequest, id: Convert.ToInt32(userId));
                    return null;
                }
                if (currentUserLocationId > 0 && model.LocationId > 0 && model.LocationId != currentUserLocationId)
                {
                    _baseViewModel.ChangeState("You are not allowed to perform user operations for this location.", HttpStatusCode.BadRequest, id: Convert.ToInt32(userId));
                    return null;
                }
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.PhoneNumber = model.PhoneNumber;

                var saved = await _dbContext.SaveChangesAsync();
                if (saved > 0)
                    _baseViewModel.ChangeState("User profile updated successfully.", HttpStatusCode.OK, id: Convert.ToInt32(userId));
                else
                    _baseViewModel.ChangeState("No changes made to user profile", HttpStatusCode.NotModified, id: Convert.ToInt32(userId));

                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }*/


        public async Task<ApplicationIdentityUser> EditUserProfile(int userId, EditProfileViewModel model)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                var currentUserMapping = _dbContext.UserMappings.FirstOrDefault(u => u.UserId == User.UserId);
                var currentUserLocationId = currentUserMapping?.LocationId;
                if (user == null)
                {
                    _baseViewModel.ChangeState("User not found,", HttpStatusCode.BadRequest, id: Convert.ToInt32(userId));
                    return null;
                }
                if (model.Id > 0 && user.Id != model.Id)
                {
                    _baseViewModel.ChangeState("You are not allowed to perform user operations for this user.", HttpStatusCode.BadRequest, id: Convert.ToInt32(userId));
                    return null;
                }
                if (currentUserLocationId > 0 && model.LocationId > 0 && model.LocationId != currentUserLocationId)
                {
                    _baseViewModel.ChangeState("You are not allowed to perform user operations for this location.", HttpStatusCode.BadRequest, id: Convert.ToInt32(userId));
                    return null;
                }
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.PhoneNumber = model.PhoneNumber;

                var saved = await _dbContext.SaveChangesAsync();
                if (saved > 0)
                    _baseViewModel.ChangeState("User profile updated successfully.", HttpStatusCode.OK, id: Convert.ToInt32(userId));
                else
                    _baseViewModel.ChangeState("No changes made to user profile", HttpStatusCode.NotModified, id: Convert.ToInt32(userId));

                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }





        /*
        public async Task<ApplicationIdentityUser> EditUserProfile(int loggedInUserId, EditProfileViewModel model)

        {

            try

            {

                var user = await _userManager.FindByIdAsync(model.Id.ToString());

                if (user == null)

                {

                    _baseViewModel.ChangeState("User not found.", HttpStatusCode.BadRequest, model.Id);

                    return null;

                }



                // ----------------------------------------------------

                // Permission & location restriction (existing logic)

                // ----------------------------------------------------

                var loggedInMapping = await _dbContext.UserMappings

                    .FirstOrDefaultAsync(x => x.UserId == loggedInUserId);



                if (loggedInMapping?.LocationId > 0 &&

                    model.LocationId > 0 &&

                    loggedInMapping.LocationId != model.LocationId)

                {

                    _baseViewModel.ChangeState(

                        "You are not allowed to update users for this location.",

                        HttpStatusCode.Forbidden,

                        model.Id);

                    return null;

                }



                // ----------------------------------------------------

                // Update basic profile (always allowed)

                // ----------------------------------------------------

                user.FirstName = model.FirstName;

                user.LastName = model.LastName;

                user.PhoneNumber = model.PhoneNumber;

                user.UpdatedDate = DateTime.UtcNow;



                // ----------------------------------------------------

                // Role change logic (ONLY if role info is sent)

                // ----------------------------------------------------

                if (model is AddUserViewModel roleModel && roleModel.RoleId > 0)

                {

                    if (!_parameterValidator.ValidateRolePermissions(roleModel.RoleId))

                        return null;



                    var newRole = await _dbContext.Roles

                        .FirstOrDefaultAsync(r => r.Id == roleModel.RoleId);



                    if (newRole == null)

                    {

                        _baseViewModel.ChangeState("Invalid role.", HttpStatusCode.BadRequest, model.Id);

                        return null;

                    }



                    var company = roleModel.CustomerIds?.Length > 0

                        ? await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == roleModel.CustomerIds[0])

                        : null;



                    var location = roleModel.LocationId > 0

                        ? await _dbContext.Locations.FirstOrDefaultAsync(l => l.Id == roleModel.LocationId)

                        : null;



                    // ----------------------------------------------------

                    // Role-based validation (same as AddUser)

                    // ----------------------------------------------------

                    if ((newRole.Name == UserRole.CustomerManager ||

                         newRole.Name == UserRole.CustomerUser) &&

                        (company == null || location == null))

                    {

                        _baseViewModel.ChangeState(

                            "Company and Location are required for this role.",

                            HttpStatusCode.BadRequest,

                            model.Id);

                        return null;

                    }



                    if ((newRole.Name == UserRole.MasterAdmin ||

                         newRole.Name == UserRole.ServiceCenterManager ||

                         newRole.Name == UserRole.ServiceCenterUser) &&

                        location == null)

                    {

                        _baseViewModel.ChangeState(

                            "Location is required for this role.",

                           HttpStatusCode.BadRequest,

                            model.Id);

                        return null;

                    }



                    if ((newRole.Name == UserRole.GlobalCompanyAdmin ||

                         newRole.Name == UserRole.CustomerAdmin) &&

                        (!roleModel.CustGroupId.HasValue || roleModel.CustGroupId == 0))

                    {

                        _baseViewModel.ChangeState(

                            "Customer Group is required for this role.",

                            HttpStatusCode.BadRequest,

                            model.Id);

                        return null;

                    }



                    // ----------------------------------------------------

                    // Apply role change

                    // ----------------------------------------------------

                    var currentRole = user.UserProperties.Role.Name;

                    if (currentRole != newRole.Name)

                    {

                        await _userManager.RemoveFromRoleAsync(user, currentRole);

                        await _userManager.AddToRoleAsync(user, newRole.Name);

                        user.UserProperties.RoleId = newRole.Id;

                    }



                    // ----------------------------------------------------

                    // Update UserMappings (RESET + REASSIGN)

                    // ----------------------------------------------------

                    var mapping = await _dbContext.UserMappings

                        .FirstOrDefaultAsync(x => x.UserId == user.Id)

                        ?? new UserMappings { UserId = user.Id };



                    mapping.CustomerId = null;

                    mapping.LocationId = null;

                    mapping.CustGroupId = null;



                    if (newRole.Name == UserRole.GlobalCompanyAdmin ||

                        newRole.Name == UserRole.CustomerAdmin)

                    {

                        mapping.CustGroupId = roleModel.CustGroupId;

                    }

                    else if (newRole.Name != UserRole.WarehouseUser &&

                             newRole.Name != UserRole.ConsignmentAdmin)

                    {

                        mapping.CustomerId = company?.Id;

                        mapping.LocationId = roleModel.LocationId;

                    }



                    if (mapping.Id == 0)

                        await _dbContext.UserMappings.AddAsync(mapping);



                    if (newRole.Name == UserRole.ConsignmentAdmin)

                    {

                        await ManageConsignedCustomers(roleModel.CustomerIds ?? Array.Empty<int>());

                    }

                }



                // ----------------------------------------------------

                // Save

                // ----------------------------------------------------

                var saved = await _dbContext.SaveChangesAsync();

                if (saved > 0)

                    _baseViewModel.ChangeState("User profile updated successfully.", HttpStatusCode.OK, model.Id);

                else

                    _baseViewModel.ChangeState("No changes made.", HttpStatusCode.NotModified, model.Id);



                return user;

            }

            catch (Exception ex)

            {

                Console.WriteLine(ex);

                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);

                _baseViewModel.Exception = BaseViewModel.MapException(ex);

                return null;

            }

        }
        */
        public async Task<IEnumerable<IdentityRole<int>>> GetRolesAsync(string userRole)
        {
            try
            {
                var roles = await _dbContext.Roles.OrderBy(m => m.Name).ToListAsync();
                switch (userRole)
                {
                    case UserRole.CustomerAdmin:
                        roles = roles.Where(u => (u.Name == UserRole.CustomerManager || u.Name == UserRole.CustomerUser)).ToList();
                        break;
                    case UserRole.CustomerManager:
                        roles = roles.Where(u => u.Name == UserRole.CustomerUser).ToList();
                        break;
                    case UserRole.ConsignmentAdmin:
                        roles = roles.Where(u => u.Name == UserRole.ConsignmentManager || u.Name == UserRole.ConsignmentUser).ToList();
                        break;
                    case UserRole.ConsignmentManager:
                        roles = roles.Where(u => u.Name == UserRole.ConsignmentUser).ToList();
                        break;
                    case UserRole.MasterAdmin:
                        roles = roles.Where(u => u.Name != UserRole.WarehouseUser).ToList();
                        break;
                    case UserRole.GlobalCompanyAdmin:
                        roles = roles.Where(u => u.Name == UserRole.CustomerAdmin || u.Name == UserRole.CustomerManager || u.Name == UserRole.CustomerUser).ToList();
                        break;
                    case UserRole.ServiceCenterManager:
                        roles = roles.Where(u => u.Name == UserRole.ServiceCenterUser).ToList();
                        break;
                    default:
                        roles = null;
                        break;
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return roles;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IdentityRole<int>> GetRoleByIdAsync(int roleId)
        {
            try
            {
                var role = await _dbContext.Roles.SingleOrDefaultAsync(x => x.Id == roleId);
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return role;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        /* public async Task<ResponseModel<List<UserViewModel>>> GetUsersAsync(string userRole, string searchBy = "", int roleId = 0, int locationId = 0, int? userId = 0, bool fetchAll = false, int pageNumber = 1, int pageSize = 10)
         {
             var response = new ResponseModel<List<UserViewModel>>();
             if (roleId > 0 && !_parameterValidator.ValidateRolePermissions(roleId))
             {
                 return response.SetUnauthroizeAccessError(response);
             }
             if (locationId > 0 && !_parameterValidator.ValidateParameters(locatIds: new() { locationId }))
             {
                 return response.SetUnauthroizeAccessError(response);
             }
             IQueryable<ApplicationIdentityUser> users;
             if (string.IsNullOrEmpty(userRole))
             {
                 return response.SetUnhandledError(response);
             }

             users = _dbContext.Users.AsQueryable();

             if (!string.IsNullOrEmpty(searchBy) && searchBy != "")
             {
                 users = users.Where(u => !u.isDeleted && (u.FirstName.ToLower().Contains(searchBy)
                                                             || u.LastName.ToLower().Contains(searchBy)
                                                             || u.UserProperties.FullName.ToLower().Contains(searchBy)
                                                             || u.Email.ToLower().Contains(searchBy)
                                                             || ((u.UserMappings != null && u.UserMappings.Location != null) && u.UserMappings.Location.Name.ToLower().Contains(searchBy)))).AsQueryable();
             }
             var userMapping = await _dbContext.UserMappings.FirstOrDefaultAsync(u => u.UserId == userId);
             var custGroupId = userMapping != null ? userMapping.CustGroupId : 0;
             switch (userRole)
             {
                 case UserRole.GlobalCompanyAdmin:
                     var customerIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                     users = users.Where(u => (roleId > 0) ? (u.UserProperties.RoleId == roleId && (customerIds.Contains(u.UserMappings.CustomerId ?? 0))) : (u.UserProperties.Role.Name == UserRole.CustomerAdmin || u.UserProperties.Role.Name == UserRole.CustomerManager || u.UserProperties.Role.Name == UserRole.CustomerUser) && (customerIds.Contains(u.UserMappings.CustomerId ?? 0))).AsQueryable();
                     break;
                 case UserRole.CustomerAdmin:
                     users = users.Where(u => (roleId > 0 ? u.UserProperties.RoleId == roleId && u.UserMappings.CustGroupId == custGroupId : (u.UserMappings.CustGroupId == custGroupId))).AsQueryable();
                     break;
                 case UserRole.CustomerManager:
                     users = users.Where(u => (u.UserProperties.Role.Name == UserRole.CustomerUser) && u.UserMappings != null && u.UserMappings.LocationId == locationId).AsQueryable();
                     break;
                 case UserRole.ConsignmentAdmin:
                     users = users.Where(u => (roleId > 0) ? u.UserProperties.RoleId == roleId : (u.UserProperties.Role.Name == UserRole.ConsignmentManager || u.UserProperties.Role.Name == UserRole.ConsignmentUser)).AsQueryable();
                     break;
                 case UserRole.ConsignmentManager:
                     users = users.Where(u => (u.UserProperties.Role.Name == UserRole.ConsignmentUser) && ((u.UserMappings != null) && u.UserMappings.LocationId == locationId)).AsQueryable();
                     break;
                 case UserRole.ServiceCenterManager:
                     users = users.Where(u => (u.UserProperties.Role.Name == UserRole.ServiceCenterUser) && ((u.UserMappings != null) && u.UserMappings.LocationId == locationId)).AsQueryable();
                     break;
                 case UserRole.MasterAdmin:
                     users = users.Where(u => !(roleId > 0 && u.UserProperties.RoleId != roleId)).AsQueryable();
                     break;
                 default:
                     break;
             }
             if (!fetchAll)
             {
                 var pagedList = PagedList<ApplicationIdentityUser>.ToPagedList(users.ToList(), pageNumber, pageSize);
                 var responseModel = new PagedResponseModel<List<UserViewModel>>()
                 {
                     HasError = false,
                     Id = 0,
                     Message = "Success",
                     statusCode = HttpStatusCode.OK,
                     HasNext = pagedList.HasNext,
                     HasPrevious = pagedList.HasPrevious,
                     PageNumber = pagedList.PageNumber,
                     PageSize = pagedList.PageSize,
                     TotalCount = pagedList.TotalCount,
                     TotalPages = pagedList.TotalPages,
                     Data = _mapper.Map<List<UserViewModel>>(pagedList)
                 };
                 return responseModel;
             }
             else
             {
                 return response.SetSuccessResponse(response, ResponseModelBase.SuccessMessage, _mapper.Map<List<UserViewModel>>(users.ToList()));
             }
         }
         */

        public async Task<ResponseModel<List<UserViewModel>>> GetUsersAsync(
            string userRole,
            string? sortByColumn,
            bool SortDescendingOrder = false,
            string searchBy = "",
            int roleId = 0,
            int locationId = 0,
            int? userId = 0,
            bool fetchAll = false,
            int pageNumber = 1,
            int pageSize = 10)
        {
            var response = new ResponseModel<List<UserViewModel>>();

            if (roleId > 0 && !_parameterValidator.ValidateRolePermissions(roleId))
                return response.SetUnauthroizeAccessError(response);

            if (locationId > 0 && !_parameterValidator.ValidateParameters(locatIds: new() { locationId }))
                return response.SetUnauthroizeAccessError(response);

            if (string.IsNullOrEmpty(userRole))
                return response.SetUnhandledError(response);

            var users = _dbContext.Users
                .Include(u => u.UserProperties)
                .ThenInclude(p => p.Role)
                .Include(u => u.UserMappings)
                .ThenInclude(m => m.Location)
                .Include(u => u.UserMappings)
                .ThenInclude(m => m.CustGroup)

                .Where(u => !u.isDeleted)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchBy))
            {
                var lowered = searchBy.ToLower();
                users = users.Where(u =>
                    u.FirstName.ToLower().Contains(lowered) ||
                    u.LastName.ToLower().Contains(lowered) ||
                    u.UserProperties.FullName.ToLower().Contains(lowered) ||
                    u.Email.ToLower().Contains(lowered) ||
                    (u.UserMappings.Location != null && u.UserMappings.Location.Name.ToLower().Contains(lowered))
                );
            }

            int? custGroupId = User.CustGroupId;

            switch (userRole)
            {
                case UserRole.GlobalCompanyAdmin:
                    var customerIds = await _dbContext.CustomerGroupMappings
                        .Where(c => c.CustGroupId == custGroupId)
                        .Select(c => c.CustomerId)
                        .ToListAsync();
                    var custGroupIds = await _dbContext.CustomerGroupMappings
                       .Where(c => customerIds.Contains(c.CustomerId))
                       .Select(c => c.CustGroupId)
                       .ToListAsync();
                    users = users.Where(u =>
                        (roleId > 0
                            ? u.UserProperties.RoleId == roleId
                            : u.UserProperties.Role.Name == UserRole.CustomerAdmin ||
                              u.UserProperties.Role.Name == UserRole.CustomerManager ||
                              u.UserProperties.Role.Name == UserRole.CustomerUser)
                        && (customerIds.Contains(u.UserMappings.CustomerId ?? 0) ||
                           custGroupIds.Contains(u.UserMappings.CustGroupId ?? 0)));
                    break;

                case UserRole.CustomerAdmin:
                    users = users.Where(u =>
                        roleId > 0
                            ? u.UserProperties.RoleId == roleId && u.UserMappings.CustGroupId == custGroupId
                            : u.UserMappings.CustGroupId == custGroupId);
                    break;

                case UserRole.CustomerManager:
                    users = users.Where(u =>
                        u.UserProperties.Role.Name == UserRole.CustomerUser &&
                        u.UserMappings.LocationId == locationId);
                    break;

                case UserRole.ConsignmentAdmin:
                    users = users.Where(u =>
                        roleId > 0
                            ? u.UserProperties.RoleId == roleId
                            : u.UserProperties.Role.Name == UserRole.ConsignmentManager ||
                              u.UserProperties.Role.Name == UserRole.ConsignmentUser);
                    break;

                case UserRole.ConsignmentManager:
                case UserRole.ServiceCenterManager:
                    var targetRole = userRole == UserRole.ConsignmentManager ? UserRole.ConsignmentUser : UserRole.ServiceCenterUser;
                    users = users.Where(u =>
                        u.UserProperties.Role.Name == targetRole &&
                        u.UserMappings.LocationId == locationId);
                    break;

                case UserRole.MasterAdmin:
                    if (roleId > 0)
                        users = users.Where(u => u.UserProperties.RoleId == roleId);
                    break;
            }
            //Sorting
            switch (sortByColumn?.ToLower())
            {
                case "name":
                    users = SortDescendingOrder
                        ? users.OrderByDescending(u => (u.FirstName + " " + u.LastName))
                        : users.OrderBy(u => (u.FirstName + " " + u.LastName));
                    break;
                case "customer":
                    users = SortDescendingOrder
                        ? users.OrderByDescending(u => u.UserMappings.CustGroup != null
                            ? u.UserMappings.CustGroup.Name
                            : "")
                        : users.OrderBy(u => u.UserMappings.CustGroup != null
                            ? u.UserMappings.CustGroup.Name
                            : "");
                    break;
                case "location":
                    users = SortDescendingOrder
                        ? users.OrderByDescending(u => u.UserMappings.Location != null ? u.UserMappings.Location.Name : "")
                        : users.OrderBy(u => u.UserMappings.Location != null ? u.UserMappings.Location.Name : "");
                    break;

                default:
                    users = users.OrderBy(u => (u.FirstName + " " + u.LastName));
                    break;
            }


            if (!fetchAll)
            {
                var totalCount = await users.CountAsync();
                var pagedUsers = await users
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var responseModel = new PagedResponseModel<List<UserViewModel>>
                {
                    HasError = false,
                    Id = 0,
                    Message = "Success",
                    statusCode = HttpStatusCode.OK,
                    HasNext = (pageNumber * pageSize) < totalCount,
                    HasPrevious = pageNumber > 1,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                    Data = _mapper.Map<List<UserViewModel>>(pagedUsers)
                };

                return responseModel;
            }
            else
            {
                var allUsers = await users.Select(m => new UserViewModel()
                {
                    Id = m.Id,
                    Email = m.Email,
                    FirstName = m.FirstName,
                    LastName = m.LastName
                }).ToListAsync();
                return response.SetSuccessResponse(response, ResponseModelBase.SuccessMessage, allUsers);
            }
        }
        public async Task<ResponseModel<UserViewModel>> GetUserByIdAsync(int userId)
        {
            var response = new ResponseModel<UserViewModel>();
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId && !u.isDeleted);
            if (user == null)
            {
                return response.SetBadRequestError(response, "User not found.");
            }
            var roleId = user.UserProperties.RoleId;
            if (userId > 0 && !_parameterValidator.ValidateUsers(userId))
            {
                return response.SetUnauthroizeAccessError(response);
            }
            if (!_parameterValidator.ValidateRolePermissions(roleId))
            {
                return response.SetUnauthroizeAccessError(response);
            }
            UserViewModel userViewModel = _mapper.Map<UserViewModel>(user);
            if (user.UserProperties.RoleId == 6)
            {
                userViewModel.CustomerIds = _dbContext.ConsignedCustomer.Where(c => c.Active).Select(x => x.CustomerId).ToArray();
            }
            response.Data = userViewModel;
            return response.SetSuccessResponse(response, ResponseModelBase.SuccessMessage, userViewModel);

        }

        public async Task<ApplicationIdentityUser> AddUser(ApplicationIdentityUser userModel, string password, int roleId, int? customerId, int? locationId, int[] customerIds, string? modifiedBy, int? regionId = 0, int? custGroupId = 0)
        {
            try
            {
                UserMappings userMapping = new();
                //if(roleId == 3 && await _dbContext.Customers.FirstOrDefaultAsync(l => l.Id == customerId) == null)
                //{
                //    _baseViewModel.ChangeState("Incorrect Company passed for a Company Admin", HttpStatusCode.BadRequest, id: userModel.Id);
                //    return null;
                //}
                if (userModel.Id > 0 && !_parameterValidator.ValidateUsers(userModel.Id))
                {
                    return null;
                }
                if (!_parameterValidator.ValidateRolePermissions(roleId))
                {
                    return null;
                }
                List<int> custIds = new();
                List<int> locIds = new();
                List<int> custGpIds = new();
                if (customerId != null && customerId > 0)
                {
                    custIds.Add(customerId ?? 0);
                }
                if (locationId != null && locationId > 0)
                {
                    locIds.Add(locationId ?? 0);
                }
                if (custGroupId != null && custGroupId > 0)
                {
                    custGpIds.Add(custGroupId ?? 0);
                }
                //if(regionId != null && regionId > 0) 
                //{
                //    regIds.Add(regionId ?? 0);
                //}
                if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locIds, custGroupIds: custGpIds))
                {
                    return null;
                }
                var company = await _dbContext.Customers.FirstOrDefaultAsync(l => l.Id == customerId);
                var location = await _dbContext.Locations.FirstOrDefaultAsync(l => l.Id == locationId);
                var countryId = await _dbContext.Locations
                                .Where(l => l.Id == locationId)
                                .Select(l => l.State.CountryId)
                                .FirstOrDefaultAsync();
                if (company == null && location != null)
                {
                    company = location.Customer;
                }
                var userRole = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Id == roleId);
                if (userRole == null)
                {
                    _baseViewModel.ChangeState("Role not exists.", HttpStatusCode.BadRequest, id: userModel.Id);
                    return null;
                }
                if (userRole != null && (userRole.Name == UserRole.CustomerManager
                    || userRole.Name == UserRole.CustomerUser) && ((company == null) || (location == null)))
                {
                    _baseViewModel.ChangeState("Incorrect Company or Location passed for User", HttpStatusCode.BadRequest, id: userModel.Id);
                    return null;
                }
                if ((userRole.Name == UserRole.MasterAdmin || userRole.Name == UserRole.ServiceCenterManager
                    || userRole.Name == UserRole.ServiceCenterUser) && (location == null))
                {
                    _baseViewModel.ChangeState("Please provide Location for User", HttpStatusCode.BadRequest, id: userModel.Id);
                    return null;
                }
                if ((userRole.Name == UserRole.GlobalCompanyAdmin || userRole.Name == UserRole.CustomerAdmin) && (custGroupId == null || custGroupId == 0))
                {
                    _baseViewModel.ChangeState("Please provide Customer Group for User", HttpStatusCode.BadRequest, id: userModel.Id);
                    return null;
                }
                var role = (await GetRoleByIdAsync(userModel.UserProperties.RoleId)).Name;
                if (role == null)
                {
                    _baseViewModel.ChangeState("Incorrect Role passed for User", HttpStatusCode.BadRequest, id: userModel.Id);
                    return null;
                }

                // Validate phone number
                //if (countryId.HasValue && !PhoneNumberUtils.IsValidPhoneNumber(userModel.PhoneNumber, countryId.Value))
                //{
                //    _baseViewModel.ChangeState("Invalid phone number format for Country selected.", HttpStatusCode.BadRequest, id: userModel.Id);
                //    return null;
                //}

                if (userModel.Id <= 0)
                {
                    var task = await _userManager.CreateAsync(userModel, password);
                    if (task.Succeeded)
                    {
                        var newUser = await _userManager.FindByEmailAsync(userModel.Email);
                        await _userManager.AddToRoleAsync(newUser, role);
                        newUser.CreatedBy = modifiedBy;
                        newUser.CreatedDate = DateTime.UtcNow;

                        if (userRole.Name == UserRole.GlobalCompanyAdmin || userRole.Name == UserRole.CustomerAdmin)
                        {
                            userMapping.User = newUser;
                            userMapping.CustGroupId = custGroupId;
                            var custGroup = _dbContext.CustGroups.FirstOrDefault(c => c.Id == custGroupId);
                            userMapping.CustGroup = custGroup;
                            await _dbContext.UserMappings.AddAsync(userMapping);
                        }
                        else if (userRole.Name != UserRole.WarehouseUser && userRole.Name != UserRole.ConsignmentAdmin)
                        {
                            userMapping.User = newUser;
                            userMapping.CustGroupId = custGroupId;
                            userMapping.Customer = company;
                            userMapping.Location = location;
                            //userMapping.RegionId = regionId == null || regionId == 0 ? null : regionId;
                            await _dbContext.UserMappings.AddAsync(userMapping);
                        }

                        if (userRole.Name == UserRole.ConsignmentAdmin)
                        {
                            await ManageConsignedCustomers(customerIds);
                        }
                        await _dbContext.SaveChangesAsync();

                        _baseViewModel.ChangeState("User added successfully.", HttpStatusCode.Created, id: newUser.Id);
                        return newUser;
                    }
                    _baseViewModel.ChangeState(task.Errors?.FirstOrDefault().Description, HttpStatusCode.BadRequest);
                    return null;
                }
                var existingUser = await GetUserProfile(userModel.Id);
                if (existingUser != null)
                {
                    //if (countryId.HasValue && !PhoneNumberUtils.IsValidPhoneNumber(userModel.PhoneNumber, countryId.Value))
                    //{
                    //    _baseViewModel.ChangeState("Invalid phone number format for Country selected.", HttpStatusCode.BadRequest, id: userModel.Id);
                    //    return null;
                    //}
                    existingUser.FirstName = userModel.FirstName;
                    existingUser.LastName = userModel.LastName;
                    //existingUser.Email = userModel.Email;
                    existingUser.PhoneNumber = userModel.PhoneNumber;
                    // existingUser.UserProperties.RegionId = existingUser.UserProperties.Role.Name == UserRole.MasterAdmin ? regionId : 0;
                    // existingUser.PasswordHash = userModel.PasswordHash;
                    var token = await _userManager.GeneratePasswordResetTokenAsync(existingUser);
                    var passwordUpdated = await _userManager.ResetPasswordAsync(existingUser, token, password);
                    //var currentRoles = await _userManager.GetRolesAsync(existingUser);
                    var existingUserMapping = await _dbContext.UserMappings.FirstOrDefaultAsync(u => u.UserId == existingUser.Id);
                    string currentRole = existingUser.UserProperties.Role.Name;
                    if (existingUserMapping != null)
                    {

                        //if (currentRoles != null && currentRoles.Count > 0)
                        //{
                        //    currentRole = currentRoles.First();
                        //}
                        if (userRole.Name != currentRole && (User.Role == UserRole.MasterAdmin || User.Role == UserRole.ConsignmentAdmin || User.Role == UserRole.CustomerAdmin || User.Role == UserRole.GlobalCompanyAdmin))
                        {
                            await _userManager.RemoveFromRoleAsync(existingUser, currentRole);
                            await _userManager.AddToRoleAsync(existingUser, userRole.Name);
                            existingUser.UserProperties.RoleId = userRole.Id;
                            existingUserMapping.CustGroupId = null;
                            existingUserMapping.CustomerId = null;
                            //existingUserMapping.RegionId = null;
                            existingUserMapping.LocationId = null;
                        }
                    }
                    else
                    {
                        existingUserMapping = new UserMappings();
                        existingUserMapping.UserId = existingUser.Id;
                    }
                    if (userRole.Name == UserRole.GlobalCompanyAdmin || userRole.Name == UserRole.CustomerAdmin)
                    {
                        existingUserMapping.CustGroupId = custGroupId;
                        var custGroup = _dbContext.CustGroups.FirstOrDefault(c => c.Id == custGroupId);
                        existingUserMapping.CustGroup = custGroup;
                    }
                    else if (userRole.Name == UserRole.CustomerManager || userRole.Name == UserRole.CustomerUser || userRole.Name == UserRole.MasterAdmin || userRole.Name == UserRole.ServiceCenterManager || userRole.Name == UserRole.ServiceCenterUser || userRole.Name == UserRole.ConsignmentManager || userRole.Name == UserRole.ConsignmentUser)
                    {
                        if (User.Role == UserRole.MasterAdmin || User.Role == UserRole.ConsignmentAdmin || User.Role == UserRole.CustomerAdmin)
                        {
                            existingUserMapping.Customer = company;
                            existingUserMapping.Location = location;
                            //existingUserMapping.RegionId = regionId == null || regionId == 0 ? null : regionId;

                            if (custGroupId != null && custGroupId > 0)
                            {
                                existingUserMapping.CustGroupId = custGroupId;
                            }
                        }
                    }
                    if (userRole.Name == UserRole.ConsignmentAdmin)
                    {
                        await ManageConsignedCustomers(customerIds);
                    }
                    if (existingUserMapping.Id == 0 && userRole.Name != UserRole.ConsignmentAdmin)
                    {
                        await _dbContext.UserMappings.AddAsync(existingUserMapping);
                    }
                    if (userRole.Name != currentRole || existingUserMapping.CustGroupId != custGroupId || existingUserMapping.LocationId != locationId)
                    {
                        //await _dbContext.LogInHistory.Where(m => m.UserId == existingUser.Id && m.isDeleted == false && m.Active).ForEachAsync(m =>
                        // {
                        //     m.Active = false;
                        // });
                    }
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0 || passwordUpdated.Succeeded)
                        _baseViewModel.ChangeState("User details updated successfully", HttpStatusCode.OK, id: userModel.Id);

                    else
                        _baseViewModel.ChangeState("No changes made to user details.", HttpStatusCode.NotModified, id: userModel.Id);

                    existingUser.UpdatedBy = modifiedBy;
                    existingUser.UpdatedDate = DateTime.UtcNow;
                    await _dbContext.SaveChangesAsync();
                    return existingUser;
                }
                _baseViewModel.ChangeState("User not found.", HttpStatusCode.BadRequest, id: userModel.Id);
                return existingUser;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }



        /*
        public async Task<ApplicationIdentityUser> AddUser(ApplicationIdentityUser userModel, string password, int roleId, int? customerId, int? locationId, int[] customerIds, string? modifiedBy, int? regionId = 0, int? custGroupId = 0)
        {
            try
            {
                UserMappings userMapping = new();
                //if(roleId == 3 && await _dbContext.Customers.FirstOrDefaultAsync(l => l.Id == customerId) == null)
                //{
                //    _baseViewModel.ChangeState("Incorrect Company passed for a Company Admin", HttpStatusCode.BadRequest, id: userModel.Id);
                //    return null;
                //}
                if (userModel.Id > 0 && !_parameterValidator.ValidateUsers(userModel.Id))
                {
                    return null;
                }
                if (!_parameterValidator.ValidateRolePermissions(roleId))
                {
                    return null;
                }
                List<int> custIds = new();
                List<int> locIds = new();
                List<int> custGpIds = new();
                if (customerId != null && customerId > 0)
                {
                    custIds.Add(customerId ?? 0);
                }
                if (locationId != null && locationId > 0)
                {
                    locIds.Add(locationId ?? 0);
                }
                if (custGroupId != null && custGroupId > 0)
                {
                    custGpIds.Add(custGroupId ?? 0);
                }
                //if(regionId != null && regionId > 0) 
                //{
                //    regIds.Add(regionId ?? 0);
                //}
                if (!_parameterValidator.ValidateParameters(cusIds: custIds, locatIds: locIds, custGroupIds: custGpIds))
                {
                    return null;
                }
                var company = await _dbContext.Customers.FirstOrDefaultAsync(l => l.Id == customerId);
                var location = await _dbContext.Locations.FirstOrDefaultAsync(l => l.Id == locationId);
                var countryId = await _dbContext.Locations
                                .Where(l => l.Id == locationId)
                                .Select(l => l.State.CountryId)
                                .FirstOrDefaultAsync();
                if (company == null && location != null)
                {
                    company = location.Customer;
                }
                var userRole = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Id == roleId);
                if (userRole == null)
                {
                    _baseViewModel.ChangeState("Role not exists.", HttpStatusCode.BadRequest, id: userModel.Id);
                    return null;
                }
                if (userRole != null && (userRole.Name == UserRole.CustomerManager
                    || userRole.Name == UserRole.CustomerUser) && ((company == null) || (location == null)))
                {
                    _baseViewModel.ChangeState("Incorrect Company or Location passed for User", HttpStatusCode.BadRequest, id: userModel.Id);
                    return null;
                }
                if ((userRole.Name == UserRole.MasterAdmin || userRole.Name == UserRole.ServiceCenterManager
                    || userRole.Name == UserRole.ServiceCenterUser) && (location == null))
                {
                    _baseViewModel.ChangeState("Please provide Location for User", HttpStatusCode.BadRequest, id: userModel.Id);
                    return null;
                }
                if ((userRole.Name == UserRole.GlobalCompanyAdmin || userRole.Name == UserRole.CustomerAdmin) && (custGroupId == null || custGroupId == 0))
                {
                    _baseViewModel.ChangeState("Please provide Customer Group for User", HttpStatusCode.BadRequest, id: userModel.Id);
                    return null;
                }
                var role = (await GetRoleByIdAsync(userModel.UserProperties.RoleId)).Name;
                if (role == null)
                {
                    _baseViewModel.ChangeState("Incorrect Role passed for User", HttpStatusCode.BadRequest, id: userModel.Id);
                    return null;
                }

                // Validate phone number
                //if (countryId.HasValue && !PhoneNumberUtils.IsValidPhoneNumber(userModel.PhoneNumber, countryId.Value))
                //{
                //    _baseViewModel.ChangeState("Invalid phone number format for Country selected.", HttpStatusCode.BadRequest, id: userModel.Id);
                //    return null;
                //}

                if (userModel.Id <= 0)
                {
                    var task = await _userManager.CreateAsync(userModel, password);
                    if (task.Succeeded)
                    {
                        var newUser = await _userManager.FindByEmailAsync(userModel.Email);
                        await _userManager.AddToRoleAsync(newUser, role);
                        newUser.CreatedBy = modifiedBy;
                        newUser.CreatedDate = DateTime.UtcNow;

                        if (userRole.Name == UserRole.GlobalCompanyAdmin || userRole.Name == UserRole.CustomerAdmin)
                        {
                            userMapping.User = newUser;
                            userMapping.CustGroupId = custGroupId;
                            var custGroup = _dbContext.CustGroups.FirstOrDefault(c => c.Id == custGroupId);
                            userMapping.CustGroup = custGroup;
                            await _dbContext.UserMappings.AddAsync(userMapping);
                        }
                        else if (userRole.Name != UserRole.WarehouseUser && userRole.Name != UserRole.ConsignmentAdmin)
                        {
                            userMapping.User = newUser;
                            userMapping.CustGroupId = custGroupId;
                            userMapping.Customer = company;
                            userMapping.Location = location;
                            //userMapping.RegionId = regionId == null || regionId == 0 ? null : regionId;
                            await _dbContext.UserMappings.AddAsync(userMapping);
                        }

                        if (userRole.Name == UserRole.ConsignmentAdmin)
                        {
                            await ManageConsignedCustomers(customerIds);
                        }
                        await _dbContext.SaveChangesAsync();

                        _baseViewModel.ChangeState("User added successfully.", HttpStatusCode.Created, id: newUser.Id);
                        return newUser;
                    }
                    _baseViewModel.ChangeState(task.Errors?.FirstOrDefault().Description, HttpStatusCode.BadRequest);
                    return null;
                }
                var existingUser = await GetUserProfile(userModel.Id);
                if (existingUser != null)
                {
                    //if (countryId.HasValue && !PhoneNumberUtils.IsValidPhoneNumber(userModel.PhoneNumber, countryId.Value))
                    //{
                    //    _baseViewModel.ChangeState("Invalid phone number format for Country selected.", HttpStatusCode.BadRequest, id: userModel.Id);
                    //    return null;
                    //}
                    existingUser.FirstName = userModel.FirstName;
                    existingUser.LastName = userModel.LastName;
                    //existingUser.Email = userModel.Email;
                    existingUser.PhoneNumber = userModel.PhoneNumber;
                    // existingUser.UserProperties.RegionId = existingUser.UserProperties.Role.Name == UserRole.MasterAdmin ? regionId : 0;
                    // existingUser.PasswordHash = userModel.PasswordHash;
                    var token = await _userManager.GeneratePasswordResetTokenAsync(existingUser);
                    var passwordUpdated = await _userManager.ResetPasswordAsync(existingUser, token, password);
                    //var currentRoles = await _userManager.GetRolesAsync(existingUser);
                    var existingUserMapping = await _dbContext.UserMappings.FirstOrDefaultAsync(u => u.UserId == existingUser.Id);
                    string currentRole = existingUser.UserProperties.Role.Name;
                    if (existingUserMapping != null)
                    {

                        //if (currentRoles != null && currentRoles.Count > 0)
                        //{
                        //    currentRole = currentRoles.First();
                        //}
                        if (userRole.Name != currentRole && (User.Role == UserRole.MasterAdmin || User.Role == UserRole.ConsignmentAdmin || User.Role == UserRole.CustomerAdmin || User.Role == UserRole.GlobalCompanyAdmin))
                        {
                            await _userManager.RemoveFromRoleAsync(existingUser, currentRole);
                            await _userManager.AddToRoleAsync(existingUser, userRole.Name);
                            existingUser.UserProperties.RoleId = userRole.Id;
                            existingUserMapping.CustGroupId = null;
                            existingUserMapping.CustomerId = null;
                            //existingUserMapping.RegionId = null;
                            existingUserMapping.LocationId = null;
                        }
                    }
                    else
                    {
                        existingUserMapping = new UserMappings();
                        existingUserMapping.UserId = existingUser.Id;
                    }
                    if (userRole.Name == UserRole.GlobalCompanyAdmin || userRole.Name == UserRole.CustomerAdmin)
                    {
                        existingUserMapping.CustGroupId = custGroupId;
                        var custGroup = _dbContext.CustGroups.FirstOrDefault(c => c.Id == custGroupId);
                        existingUserMapping.CustGroup = custGroup;
                    }
                    else if (userRole.Name == UserRole.CustomerManager || userRole.Name == UserRole.CustomerUser || userRole.Name == UserRole.MasterAdmin || userRole.Name == UserRole.ServiceCenterManager || userRole.Name == UserRole.ServiceCenterUser || userRole.Name == UserRole.ConsignmentManager || userRole.Name == UserRole.ConsignmentUser)
                    {
                        if (User.Role == UserRole.MasterAdmin || User.Role == UserRole.ConsignmentAdmin || User.Role == UserRole.CustomerAdmin)
                        {
                            existingUserMapping.Customer = company;
                            existingUserMapping.Location = location;
                            //existingUserMapping.RegionId = regionId == null || regionId == 0 ? null : regionId;
                        }
                    }
                    if (userRole.Name == UserRole.ConsignmentAdmin)
                    {
                        await ManageConsignedCustomers(customerIds);
                    }
                    if (existingUserMapping.Id == 0 && userRole.Name != UserRole.ConsignmentAdmin)
                    {
                        await _dbContext.UserMappings.AddAsync(existingUserMapping);
                    }
                    if (userRole.Name != currentRole || existingUserMapping.CustGroupId != custGroupId || existingUserMapping.LocationId != locationId)
                    {
                        //await _dbContext.LogInHistory.Where(m => m.UserId == existingUser.Id && m.isDeleted == false && m.Active).ForEachAsync(m =>
                        // {
                        //     m.Active = false;
                        // });
                    }
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0 || passwordUpdated.Succeeded)
                        _baseViewModel.ChangeState("User details updated successfully", HttpStatusCode.OK, id: userModel.Id);

                    else
                        _baseViewModel.ChangeState("No changes made to user details.", HttpStatusCode.NotModified, id: userModel.Id);

                    existingUser.UpdatedBy = modifiedBy;
                    existingUser.UpdatedDate = DateTime.UtcNow;
                    await _dbContext.SaveChangesAsync();
                    return existingUser;
                }
                _baseViewModel.ChangeState("User not found.", HttpStatusCode.BadRequest, id: userModel.Id);
                return existingUser;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        */
        private async Task<bool> ManageConsignedCustomers(int[] customerIds)
        {
            bool retValue = false;
            if (customerIds.Length > 0)
            {
                var customers = _dbContext.ConsignedCustomer.Where(c => c.Active);
                foreach (var item in customers)
                {
                    item.Active = false;
                }
                foreach (var item in customerIds)
                {
                    var customer = customers.FirstOrDefault(m => m.CustomerId == item);
                    if (customer != null)
                    {
                        customer.Active = true;
                    }
                    else
                    {
                        _dbContext.ConsignedCustomer.Add(new ConsignedCustomer { CustomerId = item, Active = true, isDeleted = false });
                    }
                }
                retValue = true;
            }

            return retValue;
        }
        public async Task<ApplicationIdentityUser> DeleteUserAsync(int userId)
        {
            try
            {
                var deletedUser = await GetUserProfile(userId);
                var roleId = deletedUser.UserProperties.RoleId;
                if (userId > 0 && !_parameterValidator.ValidateUsers(userId))
                {
                    return null;
                }
                if (!_parameterValidator.ValidateRolePermissions(roleId))
                {
                    return null;
                }
                if (deletedUser == null)
                {
                    _baseViewModel.ChangeState("User not found.", HttpStatusCode.BadRequest, id: userId);
                    return null;
                }
                //deletedUser.Active = false;
                //deletedUser.isDeleted = true;
                var distributionLists = _dbContext.DistributionList.Where(x => x.OwnerId == deletedUser.Id).ToList();
                foreach (var list in distributionLists)
                {
                    list.OwnerId = null;
                }
                var distributionListMembers = _dbContext.DistributionListMember.Where(x => x.GroupMemberId == deletedUser.Id);
                foreach (var listMember in distributionListMembers)
                {
                    _dbContext.Remove(listMember);
                }
                _dbContext.Remove(deletedUser);
                var saved = await _dbContext.SaveChangesAsync();
                if (saved > 0)
                {
                    _baseViewModel.ChangeState("User deleted successfully.", HttpStatusCode.OK, id: userId);
                    return deletedUser;
                }

                else
                {
                    _baseViewModel.ChangeState("Could not delete user.", HttpStatusCode.NotModified, id: userId);
                    return null;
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

        //public async Task<string> GetUserRole(int userId)
        //{
        //    var user = await GetUserByIdAsync(userId);
        //    if (user != null)
        //    {
        //        var roles = await _userManager.GetRolesAsync(user);
        //        return roles.FirstOrDefault();
        //    }
        //    return null;
        //}

        public async Task<bool?> AddUserToRoleAsync(int userId, string role)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user == null)
                {
                    _baseViewModel.ChangeState("User not found.", HttpStatusCode.BadRequest, id: userId);
                    return null;
                }
                var task = await _userManager.AddToRoleAsync(user, role);
                if (task.Succeeded)
                {
                    _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: userId);
                    return true;
                }
                _baseViewModel.ChangeState(task.Errors?.FirstOrDefault().Description, HttpStatusCode.OK, id: userId);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }

        public UserViewModel MapCompanyAndLocationForUser(UserViewModel userModel)
        {
            var userDetails = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userModel.Id);
            userModel.Company = new GenericViewModel();
            userModel.Location = new GenericViewModel();
            if (userDetails != null)
            {
                if (userDetails.Customer != null)
                {
                    userModel.Company.Id = userDetails.Customer.Id;
                    userModel.CompanyId = userDetails.Customer.Id;
                    userModel.Company.Name = userDetails.Customer.Name;
                }
                if (userDetails.RegionId != null)
                {
                    userModel.RegionId = userDetails.RegionId;
                    var region = _dbContext.Company.FirstOrDefault(c => c.Id == userDetails.RegionId);
                    userModel.Region = (region != null) ? new CountryViewModel()
                    {
                        Id = region.Id,
                        Name = region.Name,
                        Region = region.Region
                    } : new CountryViewModel();
                }
                userModel.Location.Id = (userDetails.Location != null) ? userDetails.Location.Id : 0;
                userModel.Location.Name = (userDetails.Location != null) ? userDetails.Location.Name : "";
                userModel.LocationId = userModel.Location.Id;
            }
            return userModel;
        }

        public UserProfileViewModel MapLocationForUser(UserProfileViewModel userModel)
        {
            var userDetails = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userModel.Id);
            userModel.Location = new GenericViewModel();
            if (userDetails != null)
            {
                userModel.Location.Id = (userDetails.Location != null) ? userDetails.Location.Id : 0;
                userModel.Location.Name = (userDetails.Location != null) ? userDetails.Location.Name : "";
                //var region = (userDetails.Location != null && userDetails.Location.Customer != null && userDetails.Location.Customer.Company!=null) ? _dbContext.Company.FirstOrDefault(c => c.Id == userDetails.Location.Customer.Company.Id) : null;
                var region = (userDetails.RegionId != null) ? _dbContext.Company.FirstOrDefault(c => c.Id == userDetails.RegionId) : null;
                userModel.Region = (region != null) ? new CountryViewModel()
                {
                    Id = region.Id,
                    Name = region.Name,
                    Region = region.Region
                } : new CountryViewModel();
            }
            return userModel;
        }
        //Edit Role-Location
        public async Task<ApplicationIdentityUser> EditUserRoleAndLocation(int loggedInUserId,EditUserRoleLocationViewModel model)

        {

            try

            {

                var user = await _userManager.FindByIdAsync(model.UserId.ToString());

                if (user == null)

                {

                    _baseViewModel.ChangeState("User not found.", HttpStatusCode.BadRequest, model.UserId);

                    return null;

                }



                // ----------------------------------------------------

                // Logged-in user location restriction

                // ----------------------------------------------------

                var loggedInMapping = await _dbContext.UserMappings

                    .FirstOrDefaultAsync(x => x.UserId == loggedInUserId);



                if (loggedInMapping?.LocationId > 0 &&

                    model.LocationId > 0 &&

                    loggedInMapping.LocationId != model.LocationId)

                {

                    _baseViewModel.ChangeState(

                        "You are not allowed to update users for this location.",

                        HttpStatusCode.Forbidden,

                        model.UserId);

                    return null;

                }



                // ----------------------------------------------------

                // Validate role permissions

                // ----------------------------------------------------

                if (!_parameterValidator.ValidateRolePermissions(model.RoleId))

                    return null;



                var newRole = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Id == model.RoleId);

                if (newRole == null)

                {

                    _baseViewModel.ChangeState("Invalid role.", HttpStatusCode.BadRequest, model.UserId);

                    return null;

                }



                var company = model.CustomerId > 0

                    ? await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == model.CustomerId)

                    : null;



                var location = model.LocationId > 0

                    ? await _dbContext.Locations.FirstOrDefaultAsync(l => l.Id == model.LocationId)

                    : null;



                // ----------------------------------------------------

                // Role-based validation (same as AddUser)

                // ----------------------------------------------------

                if ((newRole.Name == UserRole.CustomerManager ||

                     newRole.Name == UserRole.CustomerUser) &&

                    (company == null || location == null))

                {

                    _baseViewModel.ChangeState(

                        "Company and Location are required for this role.",

                        HttpStatusCode.BadRequest,

                        model.UserId);

                    return null;

                }



                if ((newRole.Name == UserRole.MasterAdmin ||

                     newRole.Name == UserRole.ServiceCenterManager ||

                     newRole.Name == UserRole.ServiceCenterUser) &&

                    location == null)

                {

                    _baseViewModel.ChangeState(

                        "Location is required for this role.",

                        HttpStatusCode.BadRequest,

                        model.UserId);

                    return null;

                }



                if ((newRole.Name == UserRole.GlobalCompanyAdmin ||

                     newRole.Name == UserRole.CustomerAdmin) &&

                    (!model.CustGroupId.HasValue || model.CustGroupId == 0))

                {

                    _baseViewModel.ChangeState(

                        "Customer Group is required for this role.",

                        HttpStatusCode.BadRequest,

                        model.UserId);

                    return null;

                }



                // ----------------------------------------------------

                // Handle role change

                // ----------------------------------------------------

                var currentRole = user.UserProperties.Role.Name;



                if (currentRole != newRole.Name)

                {

                    await _userManager.RemoveFromRoleAsync(user, currentRole);

                    await _userManager.AddToRoleAsync(user, newRole.Name);

                    user.UserProperties.RoleId = newRole.Id;

                }



                // ----------------------------------------------------

                // Update UserMappings

                // ----------------------------------------------------

                var mapping = await _dbContext.UserMappings

                    .FirstOrDefaultAsync(x => x.UserId == user.Id)

                    ?? new UserMappings { UserId = user.Id };



                mapping.CustomerId = null;

                mapping.LocationId = null;

                mapping.CustGroupId = null;



                if (newRole.Name == UserRole.GlobalCompanyAdmin ||

                    newRole.Name == UserRole.CustomerAdmin)

                {

                    mapping.CustGroupId = model.CustGroupId;

                }

                else if (newRole.Name != UserRole.WarehouseUser &&

                         newRole.Name != UserRole.ConsignmentAdmin)

                {

                    mapping.CustomerId = model.CustomerId;

                    mapping.LocationId = model.LocationId;

                }



                if (mapping.Id == 0)

                    await _dbContext.UserMappings.AddAsync(mapping);



                if (newRole.Name == UserRole.ConsignmentAdmin)

                {

                    await ManageConsignedCustomers(model.CustomerIds);

                }



                var saved = await _dbContext.SaveChangesAsync();

                if (saved > 0)

                    _baseViewModel.ChangeState("User role and mapping updated successfully.", HttpStatusCode.OK, model.UserId);

                else

                    _baseViewModel.ChangeState("No changes made.", HttpStatusCode.NotModified, model.UserId);



                return user;

            }

            catch (Exception ex)

            {

                Console.WriteLine(ex);

                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);

                _baseViewModel.Exception = BaseViewModel.MapException(ex);

                return null;

            }

        }

        //Reset User Password 
        public async Task<bool?> ResetUserPassword(ResetUserPasswordViewModel model)

        {

            try

            {
                var user = await _userManager.FindByIdAsync(model.UserId.ToString());

                if (user == null)

                {

                    _baseViewModel.ChangeState("User not found.", HttpStatusCode.BadRequest, id: model.UserId);

                    return null;

                }

                // Generate reset token

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                // Reset password

                var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

                if (result.Succeeded)

                {

                    // Force re-login everywhere

                    await _userManager.UpdateSecurityStampAsync(user);

                    _baseViewModel.ChangeState(

                        "Password has been reset successfully. User must log in using the new password.",

                        HttpStatusCode.OK,

                        id: model.UserId

                    );
                    return true;

                }

                _baseViewModel.ChangeState(

                    result.Errors?.FirstOrDefault()?.Description,

                    HttpStatusCode.BadRequest,

                    id: model.UserId

                );

                return null;

            }

            catch (Exception ex)

            {

                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");

                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);

                _baseViewModel.Exception = BaseViewModel.MapException(ex);

                return false;

            }

        }
    }
}
