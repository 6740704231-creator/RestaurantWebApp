using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantWebApp.Models
{
    [Table("Orders")]
    public class Order
    {
        [Key]
        public int OrderID { get; set; }

        public int TableID { get; set; } = 1;

        public DateTime OrderTime { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pending";

        public decimal TotalAmount { get; set; }
    }
}