using System.ComponentModel.DataAnnotations;
namespace QuiltTracker.Shared.ViewModel.Customer
{
    public class AddCustGroupViewModel
    {
        public int Id { get; set; }
        
        [Required]
        public string CustGroupName { get; set; }
        
        [Required]
        public int[] CustGroupIds { get; set; }
    }
}
