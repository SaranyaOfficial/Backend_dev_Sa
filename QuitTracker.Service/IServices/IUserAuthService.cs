using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using QuiltTracker.Data.Model;
using QuiltTracker.Shared.ViewModel;

namespace QuitTracker.Service.IServices
{
    public interface IUserAuthService
    {
        Task<BaseViewModel> LoginUserAsync(LoginViewModel user);
        Task<bool> UserExists(string email);
        Task<bool?> ChangeUserPassword(int userId, string currentPassword, string newPassword);
        Task<bool?> ForgotPassword(string email);
        Task<bool?> ResetPassword(ResetPasswordViewModel model);
        Task<string> ReissueTokenAsync(List<Claim> claims);
        Task<bool?> TrackLoginTime(LogInHistory token, bool isTokenExpired);
        Task<bool?> UpdateTokenForLogin(string oldToken, string newToken);
        Task<BaseViewModel> LoginAsUser(string userId);
        Task<LogInHistory?> ValidateUserToken(string token);
        bool InValidateUserToken(string token);
        bool ValidateUser(string token,bool isExpired);
    }
}
