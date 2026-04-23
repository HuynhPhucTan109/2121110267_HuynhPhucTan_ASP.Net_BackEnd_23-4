using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendASP.Model
{
    [Table("Product")]
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc.")]
        public string Name { get; set; }

        public string Description { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn hoặc bằng 0.")]
        public decimal Price { get; set; }

        public string Image { get; set; }

        public DateTime Created { get; set; }

        public DateTime Updated { get; set; }

        [Required(ErrorMessage = "CategoryId là bắt buộc.")]
        public int CategoryId { get; set; }

        public virtual Category Category { get; set; } // Navigation property

        // [NotMapped]
        //public string CategoryName => Category != null ? Category.Name : string.Empty;
        //  public ICollection<OrderDetail> OrderDetails { get; set; }
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
        public int CategoryId { get; set; }
        // public string CategoryName { get; set; }


    }


}
