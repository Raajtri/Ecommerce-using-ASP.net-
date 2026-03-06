using EcommerceStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["TotalProducts"] = await _context.Products.CountAsync();
            ViewData["TotalOrders"] = await _context.Orders.CountAsync();
            ViewData["TotalRevenue"] = await _context.Orders.SumAsync(o => o.TotalAmount);
            ViewData["PendingOrders"] = await _context.Orders.CountAsync(o => o.Status == "Pending");
            ViewData["RecentOrders"] = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();
            return View();
        }
    }
}
