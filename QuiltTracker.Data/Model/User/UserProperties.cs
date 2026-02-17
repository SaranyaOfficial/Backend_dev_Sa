using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.User
{
    public class UserProperties
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int RoleId { get; set; }
        [ForeignKey("RoleId")]
        public virtual IdentityRole<int> Role { get; set; }
    }
}
