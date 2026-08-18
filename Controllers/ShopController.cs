using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Models;
using System.Text.Json;

namespace PharmacyManagementSystem.Controllers
{
    public class ShopController : Controller
    {
        private readonly PharmacyContext _context;

        public ShopController(PharmacyContext context)
        {
            _context = context;
        }

        // 1. Browse Products
        public async Task<IActionResult> Index()
        {
            return View(await _context.Products.Where(p => p.StockQuantity > 0).ToListAsync());
        }

        // 2. Add to Cart
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity)
        {
            if (quantity <= 0) quantity = 1;

            var product = await _context.Products.FindAsync(productId);
            if (product == null || product.StockQuantity < quantity)
            {
                return RedirectToAction(nameof(Index));
            }

            var cart = GetCart();
            var cartItem = cart.FirstOrDefault(c => c.ProductId == productId);

            if (cartItem == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = quantity
                });
            }
            else
            {
                cartItem.Quantity += quantity;
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Cart));
        }

        // 3. View Cart
        public IActionResult Cart()
        {
            var cart = GetCart();
            return View(cart);
        }

        // 4. Checkout and Generate Bill
        [HttpPost]
        public async Task<IActionResult> Checkout(string customerName, string phoneNumber)
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            // Input validation check to prevent empty names
            if (string.IsNullOrWhiteSpace(customerName))
            {
                customerName = "Valued Customer";
            }
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                phoneNumber = "N/A";
            }

            var order = new Order
            {
                CustomerName = customerName.Trim(),
                PhoneNumber = phoneNumber.Trim(),
                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(item => item.TotalPrice),
                OrderDetails = cart.Select(item => new OrderDetail
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Price = item.Price,
                    Quantity = item.Quantity
                }).ToList()
            };

            // Update Stock quantities in database
            foreach (var item in cart)
            {
                var prod = await _context.Products.FindAsync(item.ProductId);
                if (prod != null)
                {
                    prod.StockQuantity -= item.Quantity;
                }
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Clear Cart session after successful order
            HttpContext.Session.Remove("Cart");

            // Redirect to Bill view with the newly created Order ID
            return RedirectToAction(nameof(Bill), new { id = order.Id });
        }

        // 5. Printable Bill Page
        public async Task<IActionResult> Bill(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // Session Helpers
        private List<CartItem> GetCart()
        {
            var sessionData = HttpContext.Session.GetString("Cart");
            return sessionData == null ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(sessionData) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
        }
    }
}