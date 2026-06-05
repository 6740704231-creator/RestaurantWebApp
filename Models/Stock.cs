using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantWebApp.Models
{
    [Table("Stock")]
    public class Stock
    {
        [Key]
        public int StockID { get; set; }

        public string IngredientName { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public string Unit { get; set; } = string.Empty;

        public DateTime LastUpdated { get; set; }

        public decimal? MinimumQuantity { get; set; }
    }
}