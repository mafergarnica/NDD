using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NDD.Data;
using NDD.Models;
using System.Linq;
using System.Threading.Tasks;

namespace NDD.Controllers
{
    public class DocumentosController : Controller
    {
        private readonly AppDbContext _context;

        public DocumentosController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var temporarios = await _context.DocumentosTemporarios.ToListAsync();
            var definitivos = await _context.DocumentosDefinitivos.ToListAsync();

            return View((temporarios.AsEnumerable(), definitivos.AsEnumerable()));
        }

        public IActionResult CriarTemporario() => View();

        [HttpPost]
        public async Task<IActionResult> CriarTemporario(DocumentoTemporario doc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(doc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(doc);
        }

        public IActionResult CriarDefinitivo() => View();

        [HttpPost]
        public async Task<IActionResult> CriarDefinitivo(DocumentoDefinitivo doc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(doc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(doc);
        }

        public async Task<IActionResult> EditarTemporario(int id)
        {
            var doc = await _context.DocumentosTemporarios.FindAsync(id);
            if (doc == null) return NotFound();

            return View(doc);
        }

        [HttpPost]
        public async Task<IActionResult> EditarTemporario(int id, DocumentoTemporario doc)
        {
            if (id != doc.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(doc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(doc);
        }

        public async Task<IActionResult> EditarDefinitivo(int id)
        {
            var doc = await _context.DocumentosDefinitivos.FindAsync(id);
            if (doc == null) return NotFound();

            return View(doc);
        }

        [HttpPost]
        public async Task<IActionResult> EditarDefinitivo(int id, DocumentoDefinitivo doc)
        {
            if (id != doc.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(doc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(doc);
        }

        public async Task<IActionResult> ApagarTemporario(int id)
        {
            var doc = await _context.DocumentosTemporarios.FindAsync(id);

            if (doc != null)
            {
                _context.DocumentosTemporarios.Remove(doc);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ApagarDefinitivo(int id)
        {
            var doc = await _context.DocumentosDefinitivos.FindAsync(id);

            if (doc != null)
            {
                _context.DocumentosDefinitivos.Remove(doc);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}