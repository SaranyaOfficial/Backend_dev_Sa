namespace QuiltTracker.Shared.ViewModel.Feedback
{
    public class UserFeedbackModel
    {
        public string Customer { get; set; }
        public string Location { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
