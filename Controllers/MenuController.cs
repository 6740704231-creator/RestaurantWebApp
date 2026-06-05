using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantWebApp.Data;

namespace RestaurantWebApp.Controllers
{
    public class MenuController : Controller
    {
        private readonly AppDbContext _context;

        public MenuController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int tableId = 1)
        {
            ViewBag.TableID = tableId;

            var menuItems = await _context.MenuItems.ToListAsync();

            return View(menuItems);
        }
    }
}