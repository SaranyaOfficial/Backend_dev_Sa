namespace QuiltTracker.Shared.ViewModel
{
    public class CityViewModel : GenericViewModel
    {
        public int StateId { get; set; }
        public StateViewModel? State { get; set; }        
    }
    
    public class StateViewModel : GenericViewModel
    {
        public int CountryId { get; set; }
        public GenericViewModel? Country { get; set; }
    }
}