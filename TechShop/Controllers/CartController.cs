using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechShop.Services;

namespace TechShop.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        public async Task<IActionResult> Index()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var cartItems = await _cartService.GetCartAsync(userId);
            return View(cartItems);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productVariantId, string returnUrl)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var success = await _cartService.AddToCartAsync(userId, productVariantId);

            if (!success)
            {
                TempData["Error"] = "Этого товара недостаточно на складе!";
            }

            return Redirect(returnUrl ?? "/");
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            await _cartService.RemoveFromCartAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var success = await _cartService.CheckoutAsync(userId);

            if (!success) return RedirectToAction(nameof(Index));

            var orders = await _cartService.GetCartAsync(userId);
            return RedirectToAction("History", "Orders");
        }
    }
}