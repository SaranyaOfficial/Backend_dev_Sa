using System.ComponentModel.DataAnnotations;

namespace QuiltTracker.Shared.ViewModel
{
    public class EditProfileViewModel
    {
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string PhoneNumber { get; set; }
        public int? LocationId { get; set; }
        public int[] CustomerIds { get; set; }
        public int? RegionId { get; set; }

    }

    public class AddUserViewModel : EditProfileViewModel
    {
        [Required]
        public string Password { get; set; }
        public int? CompanyId { get; set; }
        [Required]
        public int RoleId { get; set; }
        public int? CustGroupId { get; set; }
    }
}
