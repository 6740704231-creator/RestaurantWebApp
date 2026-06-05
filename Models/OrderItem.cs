using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantWebApp.Models
{
    [Table("OrderItems")]
    public class OrderItem
    {
        [Key]
        public int OrderItemID { get; set; }

        public int OrderID { get; set; }

        public int MenuID { get; set; }

        public int Quantity { get; set; }

        public int? StockID { get; set; }

        public string? Note { get; set; }
    }
}