namespace BackendASP.Model
{
    public class Order
    {
        public int Id { get; set; }

        //public User User { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public int UserId { get; set; }
        public virtual User User { get; set; }
        //public string UserName => User != null ? User.Name : string.Empty;
        public List<OrderDetail> OrderDetails { get; set; }
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public int UserId { get; set; }
    }
}
