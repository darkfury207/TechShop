using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using TechShop.Models;
using TechShop.Services;

namespace TechShop.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductsController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string sortOrder, decimal? minPrice, decimal? maxPrice)
        {
            var products = await _productService.GetCatalogAsync(sortOrder, minPrice, maxPrice);

            var model = new ProductFilterViewModel
            {
                Products = products,
                SortOrder = sortOrder,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };

            return View(model);
        }

        public async Task<IActionResult> Category(int? id)
        {
            if (id == null) return NotFound();

            var products = await _productService.GetCategoryProductsAsync(id.Value);

            var firstProduct = products.FirstOrDefault();
            ViewBag.CategoryName = firstProduct?.Category?.Name ?? "Неизвестная категория";

            return View(products);
        }

        public async Task<IActionResult> Details(int? id, int? categoryId)
        {
            if (id == null) return NotFound();

            var product = await _productService.GetProductDetailsAsync(id.Value);
            if (product == null) return NotFound();

            ViewBag.CategoryId = categoryId;
            return View(product);
        }

        public async Task<IActionResult> Search(string query)
        {
            ViewBag.SearchQuery = query;

            if (string.IsNullOrWhiteSpace(query))
            {
                return View(new List<Product>());
            }

            var allProducts = await _productService.GetCatalogAsync(null, null, null);
            var filtered = allProducts.Where(p => p.Name.ToLower().Contains(query.ToLower()) ||
                                                  p.Description.ToLower().Contains(query.ToLower())).ToList();

            return View(filtered);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.CategoryId = new SelectList(categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Name,Description,CategoryId")] Product product)
        {
            if (ModelState.IsValid)
            {
                var success = await _productService.CreateProductAsync(product);
                if (success) return RedirectToAction(nameof(Index));
            }

            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.CategoryId = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var product = await _productService.GetProductDetailsAsync(id.Value);
            if (product == null) return NotFound();

            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.CategoryId = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,CategoryId")] Product product)
        {
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid)
            {
                await _productService.UpdateProductAsync(product);
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var product = await _productService.GetProductDetailsAsync(id.Value);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productService.DeleteProductAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}