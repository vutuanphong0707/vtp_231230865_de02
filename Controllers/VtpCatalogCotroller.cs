using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vtp_231230865_de02.Data;
using vtp_231230865_de02.Models;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace vtp_231230865_de02.Controllers
{
    public class VtpCatalogController : Controller
    {
        private readonly VtpContext _context;

        public VtpCatalogController(VtpContext context)
        {
            _context = context;
        }

        // GET: Index
        public async Task<IActionResult> Index()
        {
            var catalogs = await _context.VtpCatalog.ToListAsync();
            return View(catalogs);
        }

        // GET: Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var catalog = await _context.VtpCatalog.FirstOrDefaultAsync(m => m.VtpId == id);
            if (catalog == null) return NotFound();

            return View(catalog);
        }

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VtpCatalog catalog, IFormFile VtpPictureFile)
        {
            if (VtpPictureFile != null)
            {
                var fileName = Path.GetFileName(VtpPictureFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await VtpPictureFile.CopyToAsync(stream);
                }
                catalog.VtpPicture = fileName;
            }

            if (ModelState.IsValid)
            {
                _context.Add(catalog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(catalog);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var catalog = await _context.VtpCatalog.FindAsync(id);
            if (catalog == null) return NotFound();

            return View(catalog);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VtpCatalog catalog, IFormFile VtpPictureFile)
        {
            if (id != catalog.VtpId) return NotFound();

            if (VtpPictureFile != null)
            {
                var fileName = Path.GetFileName(VtpPictureFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await VtpPictureFile.CopyToAsync(stream);
                }
                catalog.VtpPicture = fileName;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(catalog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VtpCatalogExists(catalog.VtpId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(catalog);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var catalog = await _context.VtpCatalog.FirstOrDefaultAsync(m => m.VtpId == id);
            if (catalog == null) return NotFound();

            return View(catalog);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var catalog = await _context.VtpCatalog.FindAsync(id);
            if (catalog != null)
            {
                _context.VtpCatalog.Remove(catalog);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool VtpCatalogExists(int id)
        {
            return _context.VtpCatalog.Any(e => e.VtpId == id);
        }
    }
}
