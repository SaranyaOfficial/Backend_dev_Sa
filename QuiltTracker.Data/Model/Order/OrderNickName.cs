namespace QuiltTracker.Data.Model.Order
{
    public class OrderNickName : BaseEntity
    {
        public int CustomerId { get; set; }
        public virtual Customer.Customer Customer { get; set; }
        public string? NickName { get; set; }
    }
}
