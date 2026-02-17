/*namespace QuiltTracker.Shared.ViewModel
{
    public class UserProfileViewModel
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public GenericViewModel Location { get; set; }
        public CountryViewModel Region { get; set; }
        public int? LocationId { get; set; }
        public int[] CustomerIds { get; set; }
        public int? CustGroupId { get; set; }

    }

    public class UserViewModel : UserProfileViewModel
    {
        public GenericViewModel Company { get; set; }
        public GenericViewModel CustomerGroup { get; set; }
        public int RoleId { get; set; }
        public string? Role { get; set; }
        public int? CompanyId { get; set; }
        public int? RegionId { get; set; }
    }
}
*/

namespace QuiltTracker.Shared.ViewModel
{
    public class UserBaseViewModel
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public int? CustGroupId { get; set; }
    }
    public class UserProfileViewModel : UserBaseViewModel
    {

        public string? PhoneNumber { get; set; }
        public GenericViewModel Location { get; set; }
        public CountryViewModel Region { get; set; }
        public int? LocationId { get; set; }
        public int[] CustomerIds { get; set; }


    }

    public class UserViewModel : UserProfileViewModel
    {
        public GenericViewModel Company { get; set; }
        public GenericViewModel CustomerGroup { get; set; }
        public int RoleId { get; set; }
        public string? Role { get; set; }
        public int? CompanyId { get; set; }
        public int? RegionId { get; set; }
    }
}

