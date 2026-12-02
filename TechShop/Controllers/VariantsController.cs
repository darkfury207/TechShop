using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechShop.Data;
using TechShop.Models;

namespace TechShop.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class VariantsController : Controller
    {
        private readonly AppDbContext _context;

        public VariantsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound();

            ViewBag.ProductName = product.Name;
            ViewBag.ProductId = productId;

            var variants = await _context.ProductVariants
                .Where(v => v.ProductId == productId)
                .ToListAsync();

            return View(variants);
        }

        public IActionResult Create(int productId)
        {
            ViewBag.ProductId = productId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Color,Memory,Price,ImageUrl,StockQuantity,ProductId,ImageFile")] ProductVariant variant)
        {
            if (ModelState.IsValid)
            {
                if (variant.ImageFile != null && variant.ImageFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(variant.ImageFile.FileName);
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products");

                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await variant.ImageFile.CopyToAsync(stream);
                    }

                    variant.ImageUrl = "/images/products/" + fileName;
                }

                _context.Add(variant);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { productId = variant.ProductId });
            }
            return View(variant);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var variant = await _context.ProductVariants.FindAsync(id);
            if (variant == null) return NotFound();
            return View(variant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Color,Memory,Price,ImageUrl,StockQuantity,ProductId,ImageFile")] ProductVariant variant)
        {
            if (id != variant.Id) return NotFound();

            if (ModelState.IsValid)
            {
                if (variant.ImageFile != null && variant.ImageFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(variant.ImageFile.FileName);
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products");
                    var filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await variant.ImageFile.CopyToAsync(stream);
                    }

                    variant.ImageUrl = "/images/products/" + fileName;
                }


                _context.Update(variant);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { productId = variant.ProductId });
            }
            return View(variant);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var variant = await _context.ProductVariants.FindAsync(id);
            if (variant == null) return NotFound();
            return View(variant);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var variant = await _context.ProductVariants.FindAsync(id);
            if (variant != null)
            {
                _context.ProductVariants.Remove(variant);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index), new { productId = variant.ProductId });
        }

    }
}
