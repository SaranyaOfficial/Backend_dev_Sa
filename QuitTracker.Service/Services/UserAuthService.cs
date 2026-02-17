using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Model;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Data;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;

namespace QuitTracker.Service.Services
{
    public class UserAuthService : IUserAuthService
    {
        private readonly UserManager<ApplicationIdentityUser> _userManager;
        private readonly QTDBContext _dbContext;
        private readonly IMailService _mailService;
        private readonly IConfiguration _configuration;
        private readonly BaseViewModel _baseViewModel;

        public UserAuthService(UserManager<ApplicationIdentityUser> userManager, QTDBContext dbContext,
            IMailService mailService, IConfiguration configuration, BaseViewModel baseViewModel)
        {
            _userManager = userManager;
            _dbContext = dbContext;
            _mailService = mailService;
            _configuration = configuration;
            _baseViewModel = baseViewModel;
        }

        public async Task<BaseViewModel> LoginUserAsync(LoginViewModel model)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(model.EmailId);

                // if (user == null || user.isDeleted)
                // {
                //     return new BaseViewModel() { Message = "The email address or password you have entered is incorrect.", statusCode = HttpStatusCode.NotFound };
                // }
                // if (!user.Active)
                // {
                //     return new BaseViewModel() { Message = "Your account has been deactivated.", statusCode = HttpStatusCode.NotFound };
                // }

                bool validCredentials = false;
                var role = await _userManager.GetRolesAsync(user);
                if (role.Contains("Consignment Admin") || role.Contains("Consignment Manager") || role.Contains("Consignment User"))
                {
                    _baseViewModel.ChangeState("Sorry! You are not authorized to login.", HttpStatusCode.Unauthorized);
                    return _baseViewModel;
                }

                validCredentials = await _userManager.CheckPasswordAsync(user, model.Password);
                if (validCredentials)
                {
                    var result = await GetLoginResultAsync(user);
                    if (result != null)
                    {
                        var logInHistory = new LogInHistory()
                        {
                            UserId = user.Id,
                            Login = DateTime.Now,
                            Token = result.Token,
                            LoginSourceId = model.LoginSourceId
                        };
                        await _dbContext.LogInHistory.AddAsync(logInHistory);
                        await _dbContext.SaveChangesAsync();
                        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, System.Net.HttpStatusCode.OK, 1, result);
                        return _baseViewModel;
                    }
                    else
                    {
                        _baseViewModel.ChangeState("Sorry! Incorrect credentials. Please verify them and try again.", HttpStatusCode.Unauthorized);
                        return _baseViewModel;
                    }
                }
                else
                {
                    _baseViewModel.ChangeState("Sorry! Incorrect credentials. Please verify them and try again.", HttpStatusCode.Unauthorized);
                    return _baseViewModel;
                }
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState("Something went wrong. Please try again later.", HttpStatusCode.InternalServerError);
                return _baseViewModel;

            }
            //return new LoginResult();
        }

        public async Task<BaseViewModel> LoginAsUser(string userId)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(userId);

                bool validCredentials = false;
                var result = await GetLoginResultAsync(user);
                if (result != null)
                {
                    var logInHistory = new LogInHistory()
                    {
                        UserId = user.Id,
                        Login = DateTime.Now,
                        Token = result.Token,
                        LoginSourceId = 1
                    };
                    await _dbContext.LogInHistory.AddAsync(logInHistory);
                    await _dbContext.SaveChangesAsync();
                    _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, System.Net.HttpStatusCode.OK, 1, result);
                    return _baseViewModel;
                }
                else
                {
                    _baseViewModel.ChangeState("Sorry! Incorrect credentials. Please verify them and try again.", HttpStatusCode.Unauthorized);
                    return _baseViewModel;
                }
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState("Something went wrong. Please try again later.", HttpStatusCode.InternalServerError);
                return _baseViewModel;

            }
        }

        public async Task<bool> UserExists(string email)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    _baseViewModel.ChangeState("Sorry! Incorrect credentials. Please verify them and try again.", HttpStatusCode.NotFound);
                    return false;
                }
                else
                {
                    if (user.isDeleted)
                    {
                        _baseViewModel.ChangeState("Your admin has archived your account. Please contact them to fix this.", HttpStatusCode.NotFound);
                        return false;
                    }
                    else
                    {
                        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }

        private async Task<SignInResultViewModel> GetLoginResultAsync(ApplicationIdentityUser user)
        {
            DateTime dtExpire = DateTime.UtcNow.AddMinutes(Constants.JWT_EXPIRETIME);
            var rolesList = await _userManager.GetRolesAsync(user).ConfigureAwait(false);
            int? CompanyId = null; int? LocationId = null; string CompanyName = null; int? RegionId = null; int? CustomerTypeId = null; int? CustGroupId = null; bool IsFreightForwarder = false;
            if (!rolesList.Contains(UserRole.ConsignmentAdmin))
            {
                var userMapping = _dbContext.UserMappings.FirstOrDefault(m => m.User.Id == user.Id);
                if (userMapping != null)
                {
                    CompanyId = (userMapping.Customer != null) ? userMapping.CustomerId : 0;
                    //RegionId = (userMapping.Customer != null) ? userMapping.Customer.Company.Id : userMapping.RegionId;
                    CustGroupId = (userMapping.CustGroup != null) ? userMapping.CustGroupId : 0;
                    if (rolesList.Contains(UserRole.CustomerManager))
                    {
                        CustomerTypeId = (userMapping.Customer != null && userMapping.Customer.CustomerTypeId.HasValue) ? userMapping.Customer.CustomerTypeId : 2;
                    }
                    else if (rolesList.Contains(UserRole.GlobalCompanyAdmin))
                    {
                        CustomerTypeId = GetCustomerTypeForGlobalAdmin(CustGroupId ?? 0).Result;
                    }
                    else if (rolesList.Contains(UserRole.CustomerAdmin))
                    {
                        CustomerTypeId = (userMapping.CustGroup != null && userMapping.CustGroup.CustomerTypeId.HasValue) ? userMapping.CustGroup.CustomerTypeId : 2;
                    }
                    IsFreightForwarder = (userMapping.CustGroup != null) ? userMapping.CustGroup.IsFreightForwarder : (userMapping.Customer != null) ? userMapping.Customer.IsFreightForwarder : false;
                    LocationId = userMapping.Location?.Id;
                    CompanyName = (userMapping.Customer != null) ? userMapping.Customer.Name : "";
                }
                else
                {
                    return null;
                }
            }
            var signInResult = new SignInResultViewModel()
            {
                UserId = user.Id,
                ExpirationDate = dtExpire,
                Token = await TokenHelper.GenerateAccessToken(user, dtExpire, rolesList.FirstOrDefault(), CompanyId.ToString(), LocationId.ToString(), CustGroupId.ToString()),
                IsAuthenticated = true,
                Email = user.Email,
                UserFullName = user.FirstName + " " + user.LastName,
                Roles = rolesList.ToList(),
                CompanyId = CompanyId,
                LocationId = LocationId,
                RegionId = RegionId,
                CustomerTypeId = CustomerTypeId,
                CompanyName = CompanyName,
                CustGroupId = CustGroupId,
                IsFreightForwarder = IsFreightForwarder
            };

            if (user.RefreshTokens != null && user.RefreshTokens.Any(a => a.IsActive))
            {
                var activeRefreshToken = user.RefreshTokens.Where(a => a.IsActive == true).First();
                signInResult.RefreshToken = activeRefreshToken.Token;
                signInResult.RefreshTokenExpiration = activeRefreshToken.Expires;
            }
            else
            {
                user.RefreshTokens = new List<RefreshToken>();
                signInResult.RefreshToken = await TokenHelper.GenerateRefreshToken();
                signInResult.RefreshTokenExpiration = DateTime.UtcNow.AddDays(Constants.JWT_EXPIRETIME);
                user.RefreshTokens.Add(new RefreshToken()
                {
                    Token = signInResult.RefreshToken,
                    Expires = signInResult.RefreshTokenExpiration,
                    Created = DateTime.UtcNow
                });
                await _userManager.UpdateAsync(user);
            }

            return signInResult;
        }

        private async Task<int> GetCustomerTypeForGlobalAdmin(int custGroupId)
        {
            bool isLeased = false, isPurchased = false, isBoth = false;
            var customers = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.Customer).ToList();
            foreach (var customer in customers)
            {
                if (customer.CustomerTypeId == 1)
                {
                    isLeased = true;
                }
                else if (customer.CustomerTypeId == 2)
                {
                    isPurchased = true;
                }
                else if (customer.CustomerTypeId == 3)
                {
                    isBoth = true;
                }
                if (isBoth || (isLeased && isPurchased))
                {
                    return 3;
                }
            }
            if (isLeased)
            {
                return 1;
            }
            else
            {
                return 2;
            }
        }

        public async Task<bool?> ChangeUserPassword(int userId, string currentPassword, string newPassword)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user == null)
                {
                    _baseViewModel.ChangeState("User not found", HttpStatusCode.BadRequest, id: userId);
                    return null;
                }

                var isValid = await _userManager.CheckPasswordAsync(user, currentPassword);
                if (isValid)
                {
                    if (currentPassword != newPassword)
                    {
                        var task = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
                        if (task.Succeeded)
                        {
                            _baseViewModel.ChangeState("Your password has been changed successfully. Log in with your new password.", HttpStatusCode.OK, id: userId);
                            return true;
                        }

                        _baseViewModel.ChangeState(task.Errors?.FirstOrDefault().Description, HttpStatusCode.BadRequest, id: userId);
                        return null;
                    }

                    _baseViewModel.ChangeState("Please set a new password that isn't your old password.", HttpStatusCode.BadRequest, id: userId);
                    return null;
                }

                _baseViewModel.ChangeState("You entered your old password incorrectly. Please enter it again.", HttpStatusCode.BadRequest, id: userId);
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

        public async Task<bool?> ForgotPassword(string email)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    _baseViewModel.ChangeState("User not found.", HttpStatusCode.BadRequest);
                    return null;
                }
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var redirectUrl = _configuration["WebApplicationUri"] + "/auth/reset-password";
                var queryParams = new Dictionary<string, string>()
                {
                    {"token", HttpUtility.UrlEncode(token) },
                    {"email", email}
                };
                var emailLink = QueryHelpers.AddQueryString(redirectUrl, queryParams);

                var requestMail = new MailRequest()
                {
                    ToEmail = email,
                    Subject = "Reset your Password",
                    Body = emailLink
                };

                using var streamReader = new StreamReader("Templates/PasswordReset.html");
                var mailContent = await streamReader.ReadToEndAsync();
                mailContent = mailContent.Replace("@@Username@@", $"{user.FirstName} {user.LastName}");
                mailContent = mailContent.Replace("@@PasswordResetLink@@", requestMail.Body);

                //await _mailService.SendEmailAsync(requestMail, "Please find the link to reset your password\n" +
                //    $"{requestMail.Body}");
                await _mailService.SendEmailAsync(requestMail, mailContent);

                _baseViewModel.ChangeState("A reset password link has been sent to your email. Please click on that link to reset your password.", HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }

        public async Task<bool?> ResetPassword(ResetPasswordViewModel model)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    _baseViewModel.ChangeState("User not found.", HttpStatusCode.BadRequest);
                    return null;
                }
                var decodedToken = HttpUtility.UrlDecode(model.Token);
                //var decodedToken = model.Token;
                if (!await _userManager.VerifyUserTokenAsync(user, _userManager.Options.Tokens.PasswordResetTokenProvider, "ResetPassword", decodedToken))
                {
                    _baseViewModel.ChangeState("Sorry, the link you are trying to access is no longer available. You may submit a new request from the forgot password page.", HttpStatusCode.BadRequest);
                    return null;
                }

                var reset = await _userManager.ResetPasswordAsync(user, decodedToken, model.Password);
                if (reset.Succeeded)
                {
                    _baseViewModel.ChangeState("Your password has been changed successfully. Log in with your new password.", HttpStatusCode.OK, id: user.Id);
                    return true;
                }
                _baseViewModel.ChangeState(reset.Errors?.FirstOrDefault().Description, HttpStatusCode.BadRequest, id: user.Id);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return false;
            }
        }
        public async Task<string> ReissueTokenAsync(List<Claim> claims)
        {
            if (claims != null && claims.Find(e => e.Type == "nameid") != null
                && claims.Find(e => e.Type == "role") != null
                && claims.Find(e => e.Type == "CompanyId") != null
                && claims.Find(e => e.Type == "LocationId") != null
                )
            {
                var user = await _userManager.FindByIdAsync(claims.Find(e => e.Type == "nameid")?.Value);
                DateTime dtExpire = DateTime.UtcNow.AddMinutes(Constants.JWT_EXPIRETIME);
                return await TokenHelper.GenerateAccessToken(user, dtExpire, claims.Find(e => e.Type == "role")?.Value,
                                claims.Find(e => e.Type == "CompanyId")?.Value, claims.Find(e => e.Type == "LocationId")?.Value, claims.Find(e => e.Type == "CustGroupId")?.Value);
            }
            else
                return null;
        }

        public async Task<bool?> TrackLoginTime(LogInHistory loginHistory, bool isTokenExpired)
        {
            //var loginHistory = _dbContext.LogInHistory.FirstOrDefault(l => l.Token == token && l.isDeleted == false && l.Active);
            if (loginHistory != null)
            {
                if (isTokenExpired)
                {
                    var loginTime = (DateTime)loginHistory.Login;
                    var logOutTime = loginTime.AddHours(Constants.JWT_EXPIRETIME);
                    loginHistory.LastUsedTime = logOutTime;
                }
                else
                {
                    loginHistory.LastUsedTime = DateTime.Now;
                }
            }
            _dbContext.SaveChanges();
            _baseViewModel.ChangeState("Login Time Noted Successfully.", HttpStatusCode.OK);
            return true;
        }

        public bool InValidateUserToken(string token)
        {
            var loginHistory = _dbContext.LogInHistory.FirstOrDefault(l => l.Token == token && l.isDeleted == false && l.Active);
            if (loginHistory != null)
            {
                loginHistory.Active = false;
                _dbContext.SaveChanges();
                _baseViewModel.ChangeState("Logged Out Successfully.", HttpStatusCode.OK);
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool ValidateUser(string token, bool isExpired)
        {
            var retValue = new SqlParameter("@outValidUserToken", SqlDbType.Bit)
            {
                Direction = ParameterDirection.Output
            };
            SqlParameter[] parameters =
                                        {
                                           new SqlParameter("@Token", SqlDbType.VarChar) { Direction = ParameterDirection.Input, Value = token },
                                           new SqlParameter("@IsExpired", SqlDbType.Bit) { Direction = ParameterDirection.Input, Value = (isExpired?1:0) },
                                           new SqlParameter("@RoleName", SqlDbType.VarChar) { Direction = ParameterDirection.Input, Value = User.Role },
                                           new SqlParameter("@CustGroupId", SqlDbType.Int) { Direction = ParameterDirection.Input, Value = User.CustGroupId??0 },
                                           new SqlParameter("@LocationId", SqlDbType.Int) { Direction = ParameterDirection.Input, Value = User.LocationId??0 },
                                            retValue
                                        };
            _dbContext.Database.ExecuteSqlRaw("exec dbo.ValidateUserToken @Token,@IsExpired,@RoleName,@CustGroupId,@LocationId, @outValidUserToken OUTPUT", parameters);
            bool isUserValidated = false;
            bool.TryParse(retValue.Value.ToString(), out isUserValidated);
            return isUserValidated;

        }
        public async Task<LogInHistory?> ValidateUserToken(string token)
        {

            return await _dbContext.LogInHistory.Include(m => m.User).ThenInclude(m => m.UserProperties).ThenInclude(m => m.Role).Include(m => m.User).ThenInclude(m => m.UserMappings)
                .FirstOrDefaultAsync(l => l.Token == token && l.isDeleted == false && l.Active);
        }

        public async Task<bool?> UpdateTokenForLogin(string oldToken, string newToken)
        {
            var loginHistory = _dbContext.LogInHistory.FirstOrDefault(l => l.Token == oldToken && l.isDeleted == false && l.Active);
            if (loginHistory != null)
            {
                loginHistory.Token = newToken;
            }
            _dbContext.SaveChanges();
            _baseViewModel.ChangeState("Token Updated Successfully.", HttpStatusCode.OK);
            return true;

        }
    }
}
