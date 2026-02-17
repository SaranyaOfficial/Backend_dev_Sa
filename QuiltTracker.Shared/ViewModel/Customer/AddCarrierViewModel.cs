using System.ComponentModel.DataAnnotations;

namespace QuiltTracker.Shared.ViewModel.Customer
{
    public class AddCarrierViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        public string? AdditionalNotes { get; set; }
        public bool IsPreferred { get; set; }
        [Required]
        public int CustomerGroupId { get; set; }
    }
}
