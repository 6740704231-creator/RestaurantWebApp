using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantWebApp.Data;
using RestaurantWebApp.Models;

namespace RestaurantWebApp.Controllers
{
    public class StaffController : Controller
    {
        private readonly AppDbContext _context;

        public StaffController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Orders()
        {
            var orders = await (
                from o in _context.Orders
                join oi in _context.OrderItems on o.OrderID equals oi.OrderID
                join m in _context.MenuItems on oi.MenuID equals m.MenuID
                join s in _context.Stock on oi.StockID equals s.StockID into stockJoin
                from s in stockJoin.DefaultIfEmpty()
                orderby o.OrderTime descending
                select new StaffOrderViewModel
                {
                    OrderID = o.OrderID,
                    TableID = o.TableID,
                    OrderTime = o.OrderTime,
                    Status = o.Status,
                    TotalAmount = o.TotalAmount,
                    MenuName = m.MenuName,
                    Quantity = oi.Quantity,
                    Note = oi.Note,
                    IngredientName = s != null ? s.IngredientName : "-"
                }
            ).ToListAsync();

            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int orderId, string status)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.OrderID == orderId);

            if (order == null)
            {
                return NotFound();
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToAction("Orders");
        }

        public async Task<IActionResult> GetOrders()
        {
            var orders = await (
                from o in _context.Orders
                join oi in _context.OrderItems on o.OrderID equals oi.OrderID
                join m in _context.MenuItems on oi.MenuID equals m.MenuID
                join s in _context.Stock on oi.StockID equals s.StockID into stockJoin
                from s in stockJoin.DefaultIfEmpty()
                orderby o.OrderTime descending
                select new StaffOrderViewModel
                {
                    OrderID = o.OrderID,
                    TableID = o.TableID,
                    OrderTime = o.OrderTime,
                    Status = o.Status,
                    TotalAmount = o.TotalAmount,
                    MenuName = m.MenuName,
                    Quantity = oi.Quantity,
                    Note = oi.Note,
                    IngredientName = s != null ? s.IngredientName : "-"
                }
            ).ToListAsync();

            return Json(orders);
        }
    }
}