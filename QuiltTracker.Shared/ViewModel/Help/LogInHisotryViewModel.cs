namespace QuiltTracker.Shared.ViewModel.Help
{
    public class LogInHistoryViewModel
    {
        public int? UserId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public DateTime? LogInTime { get; set; }
        public string? Role { get; set; }
        public string LoginSource { get; set; }
        public double TotalActivityTime { get; set; }
        public int NumberOfLogins { get; set; }
        public bool IsShipped { get; set; }
        public bool IsReceived { get; set; }
        public List<LoginActivityViewModel> LoginActivities { get; set; }
    }

    public class LoginActivityViewModel
    {
        public string OrderNumber { get; set; }
        public int ShippedCount { get; set; }
        public int ReceivedCount { get; set; }

    }
}
