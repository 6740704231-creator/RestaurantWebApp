using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantWebApp.Models
{
    [Table("MenuIngredients")]
    public class MenuIngredient
    {
        [Key]
        public int MenuIngredientID { get; set; }

        public int MenuID { get; set; }

        public int StockID { get; set; }
    }
}