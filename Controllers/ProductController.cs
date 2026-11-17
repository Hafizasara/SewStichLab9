
using Microsoft.AspNetCore.Mvc;
using SewStitchLab9.Data;
using SewStitchLab9.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace SewStitchLab9.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductRepository _repository;
        private readonly IWebHostEnvironment _environment;

        public ProductController(
            ProductRepository repository,
            IWebHostEnvironment environment)
        {
            _repository = repository;
            _environment = environment;
        }

        // READ: /Product
        public async Task<IActionResult> Index()
        {
            var products = await _repository.GetAllAsync();
            return View(products);
        }

        // CREATE: Display form
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ProductModel());
        }

        // CREATE: Save product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    ProductModel product,
    IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
                return View(product);

            try
            {
                product.ImagePath = await SaveImageAsync(imageFile);

                await _repository.CreateAsync(product);

                TempData["Success"] = "Product created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("ImagePath", ex.Message);
                return View(product);
            }
        }
     
        // UPDATE: Display existing product
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // UPDATE: Save changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ProductModel product,
            IFormFile? imageFile)
        {
            if (id != product.ProductId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(product);

            var existing = await _repository.GetByIdAsync(id);

            if (existing == null)
                return NotFound();

            try
            {
                // Keep the existing image by default
                product.ImagePath = existing.ImagePath;

                // Replace image only if a new one is selected
                if (imageFile != null && imageFile.Length > 0)
                {
                    product.ImagePath = await SaveImageAsync(imageFile);
                }

                await _repository.UpdateAsync(product);

                TempData["Success"] = "Product updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("ImagePath", ex.Message);
                return View(product);
            }
        }
        private async Task<string?> SaveImageAsync(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return null;

            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

            string extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                throw new InvalidOperationException(
                    "Only JPG, JPEG, PNG and WEBP images are allowed.");

            if (imageFile.Length > 5 * 1024 * 1024)
                throw new InvalidOperationException(
                    "Image size must not exceed 5 MB.");

            string folder = Path.Combine(
                _environment.WebRootPath,
                "images",
                "products");

            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid().ToString() + extension;

            string filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return "images/products/" + fileName;
        }

        // DELETE: Confirmation page
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // DELETE: Remove record
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            await _repository.DeleteAsync(id);

            TempData["Success"] = "Product deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
