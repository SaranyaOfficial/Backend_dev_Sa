namespace QuiltTracker.Data.Model.Customer
{
    public class CustomerGroup :BaseEntity
    {
        public int Id {  get; set; }
        public virtual Company? Company { get; set; }
        public string GroupCode {  get; set; }
        public string GroupDesc { get; set; }
        public Int64? SysRevID { get; set; }
    }
}
