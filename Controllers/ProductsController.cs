using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyManagementSystem.Models;
using PharmacyManagementSystem.Data;

public class ProductsController : Controller
{
    private readonly PharmacyContext _context;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public ProductsController(PharmacyContext context, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _webHostEnvironment = webHostEnvironment;
    }

    private bool CheckAdmin()
    {
        return HttpContext.Session.GetString("IsAdminLoggedIn") == "true";
    }

    // GET: PRODUCTS
    public async Task<IActionResult> Index()
    {
        if (!CheckAdmin()) return RedirectToAction("Login", "Admin");
        return View(await _context.Products.ToListAsync());
    }

    // GET: PRODUCTS/Create
    public IActionResult Create()
    {
        if (!CheckAdmin()) return RedirectToAction("Login", "Admin");
        return View();
    }

    // POST: PRODUCTS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Category,CompanyName,Price,StockQuantity,ExpiryDate")] Product product, IFormFile? imageFile)
    {
        if (!CheckAdmin()) return RedirectToAction("Login", "Admin");

        if (imageFile != null && imageFile.Length > 0)
        {
            // Define uploads folder path: wwwroot/images
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generate unique file name to avoid duplicates
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Copy file to server storage
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            // Assign relative web path to product model
            product.ImageUrl = "/images/" + uniqueFileName;
        }

        if (ModelState.IsValid)
        {
            _context.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }

    // GET: PRODUCTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (!CheckAdmin()) return RedirectToAction("Login", "Admin");
        if (id == null) return NotFound();

        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();
        return View(product);
    }

    // POST: PRODUCTS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Category,CompanyName,Price,StockQuantity,ExpiryDate,ImageUrl")] Product product, IFormFile? imageFile)
    {
        if (!CheckAdmin()) return RedirectToAction("Login", "Admin");
        if (id != product.Id) return NotFound();

        if (imageFile != null && imageFile.Length > 0)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            product.ImageUrl = "/images/" + uniqueFileName;
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(product.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }

    // GET: PRODUCTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (!CheckAdmin()) return RedirectToAction("Login", "Admin");
        if (id == null) return NotFound();

        var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
        if (product == null) return NotFound();

        return View(product);
    }

    // POST: PRODUCTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (!CheckAdmin()) return RedirectToAction("Login", "Admin");

        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool ProductExists(int? id)
    {
        return _context.Products.Any(e => e.Id == id);
    }
}