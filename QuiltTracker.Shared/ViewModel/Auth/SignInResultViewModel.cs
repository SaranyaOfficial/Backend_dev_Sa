using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel
{
    public class SignInResultViewModel
    {
        public int UserId { get; set; }
        public string Token { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsAuthenticated { get; set; }
        public string Email { get; set; }
        public List<string> Roles { get; set; }
        public string RefreshToken { get; set; }
        public string UserFullName { get; set; }
        public DateTime RefreshTokenExpiration { get; set; }
        public int? CompanyId { get; set; }
        public int? LocationId { get; set; }
        public int? RegionId { get; set; }
        public int? CustomerTypeId { get; set; }
        public int? CustGroupId { get; set; }
        public string? CompanyName { get; set; }
        public bool IsFreightForwarder { get; set; }
    }
}
