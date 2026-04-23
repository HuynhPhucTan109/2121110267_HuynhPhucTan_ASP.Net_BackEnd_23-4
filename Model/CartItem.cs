namespace BackendASP.Model
{
    using System.Text.Json.Serialization;

    public class CartItem
    {
        public int Id { get; set; }

        public int CartId { get; set; }

        [JsonIgnore]   // ✅ QUAN TRỌNG
        public Cart Cart { get; set; }

        public int ProductId { get; set; }

        [JsonIgnore]   // (nên thêm luôn)
        public Product Product { get; set; }

        public int Quantity { get; set; }
    }
}
