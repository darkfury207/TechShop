using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TechShop.Models;
using TechShop.Data; 
using Microsoft.EntityFrameworkCore; 

namespace TechShop.Controllers
{
    public class HomeController : Controller
    {

        public async Task<IActionResult> Index()
        {
            var context = HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            var categories = await context.Categories.ToListAsync();
            ViewBag.Categories = categories;

            var latestProducts = await context.Products
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .OrderByDescending(p => p.Id)
                .Take(3)
                .ToListAsync();

            return View(latestProducts);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}