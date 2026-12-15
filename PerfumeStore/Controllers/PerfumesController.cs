using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerfumeStore.Models;

namespace PerfumeStore.Controllers
{
    public class PerfumesController : Controller
    {
        private readonly PerfumeDbContext _context;
        private readonly IWebHostEnvironment _env;

        public static readonly string[] Categories = { "Men", "Women", "Unisex" };
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxImageSize = 2 * 1024 * 1024; // 2 MB

        public PerfumesController(PerfumeDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Perfumes (everyone can view, with search and category filter)
        public async Task<IActionResult> Index(string? search, string? category)
        {
            var perfumes = _context.Perfumes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                perfumes = perfumes.Where(p => p.Brand.Contains(search) || p.Name.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(category) && Categories.Contains(category))
            {
                perfumes = perfumes.Where(p => p.Category == category);
            }

            ViewData["Search"] = search;
            ViewData["Category"] = category;
            return View(await perfumes.OrderBy(p => p.Brand).ThenBy(p => p.Name).ToListAsync());
        }

        // GET: Perfumes/Details/5 (everyone can view)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var perfume = await _context.Perfumes.FirstOrDefaultAsync(m => m.PerfumeID == id);
            if (perfume == null) return NotFound();

            return View(perfume);
        }

        // GET: Perfumes/Create (admin only)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new Perfume());
        }

        // POST: Perfumes/Create (admin only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Brand,Name,Category,SizeMl,Price,Description")] Perfume perfume, IFormFile? imageFile)
        {
            ValidateImage(imageFile);

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    perfume.ImagePath = await SaveImageAsync(imageFile);
                }

                _context.Add(perfume);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(perfume);
        }

        // GET: Perfumes/Edit/5 (admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var perfume = await _context.Perfumes.FindAsync(id);
            if (perfume == null) return NotFound();

            return View(perfume);
        }

        // POST: Perfumes/Edit/5 (admin only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PerfumeID,Brand,Name,Category,SizeMl,Price,Description")] Perfume perfume, IFormFile? imageFile)
        {
            if (id != perfume.PerfumeID) return NotFound();

            var existing = await _context.Perfumes.FindAsync(id);
            if (existing == null) return NotFound();

            ValidateImage(imageFile);

            if (ModelState.IsValid)
            {
                existing.Brand = perfume.Brand;
                existing.Name = perfume.Name;
                existing.Category = perfume.Category;
                existing.SizeMl = perfume.SizeMl;
                existing.Price = perfume.Price;
                existing.Description = perfume.Description;

                if (imageFile != null && imageFile.Length > 0)
                {
                    DeleteImageFile(existing.ImagePath);
                    existing.ImagePath = await SaveImageAsync(imageFile);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            perfume.ImagePath = existing.ImagePath;
            return View(perfume);
        }

        // GET: Perfumes/Delete/5 (admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var perfume = await _context.Perfumes.FirstOrDefaultAsync(m => m.PerfumeID == id);
            if (perfume == null) return NotFound();

            return View(perfume);
        }

        // POST: Perfumes/Delete (admin only)
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int PerfumeID)
        {
            var perfume = await _context.Perfumes.FindAsync(PerfumeID);
            if (perfume != null)
            {
                DeleteImageFile(perfume.ImagePath);
                _context.Perfumes.Remove(perfume);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ---------- Image helpers ----------

        private void ValidateImage(IFormFile? file)
        {
            if (file == null || file.Length == 0) return;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                ModelState.AddModelError("imageFile", "Only JPG, PNG or WEBP images are allowed.");
            }
            else if (file.Length > MaxImageSize)
            {
                ModelState.AddModelError("imageFile", "Image must be smaller than 2 MB.");
            }
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "images", "perfumes");
            Directory.CreateDirectory(folder);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = Guid.NewGuid().ToString("N") + ext;
            var fullPath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/images/perfumes/" + fileName;
        }

        private void DeleteImageFile(string? imagePath)
        {
            if (string.IsNullOrEmpty(imagePath)) return;

            var relative = imagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_env.WebRootPath, relative);
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
    }
}
