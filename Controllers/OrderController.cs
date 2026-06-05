using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantWebApp.Data;
using RestaurantWebApp.Models;

namespace RestaurantWebApp.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Create(int menuId, int tableId = 1)
        {
            var menu = await _context.MenuItems
                .FirstOrDefaultAsync(m => m.MenuID == menuId);

            if (menu == null)
            {
                return NotFound();
            }

            var ingredients = await (
                from mi in _context.MenuIngredients
                join s in _context.Stock on mi.StockID equals s.StockID
                where mi.MenuID == menuId
                select s
            ).ToListAsync();

            ViewBag.Ingredients = ingredients;
            ViewBag.TableID = tableId;

            return View(menu);
        }

        [HttpPost]
        public async Task<IActionResult> Create(int MenuID, int Quantity, int? StockID, int TableID, string? Note)
        {
            var menu = await _context.MenuItems
                .FirstOrDefaultAsync(m => m.MenuID == MenuID);

            if (menu == null)
            {
                return NotFound();
            }

            var order = new Order
            {
                TableID = TableID,
                OrderTime = DateTime.Now,
                Status = "Pending",
                TotalAmount = menu.Price * Quantity
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            var orderItem = new OrderItem
            {
                OrderID = order.OrderID,
                MenuID = menu.MenuID,
                Quantity = Quantity,
                StockID = StockID,
                Note = Note
            };

            _context.OrderItems.Add(orderItem);
            await _context.SaveChangesAsync();

            return Content($"สั่งอาหารสำเร็จ 🎉 โต๊ะ {TableID}");
        }
    }
}