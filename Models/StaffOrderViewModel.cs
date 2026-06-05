namespace RestaurantWebApp.Models
{
    public class StaffOrderViewModel
    {
        public int OrderID { get; set; }
        public int TableID { get; set; }
        public DateTime OrderTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }

        public string MenuName { get; set; } = string.Empty;
        public int Quantity { get; set; }

        public string? IngredientName { get; set; }
        public string? Note { get; set; }
    }
}