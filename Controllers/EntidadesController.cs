using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NDD.Data;
using NDD.Models;
using System.Linq;
using System.Threading.Tasks;

namespace NDD.Controllers
{
    public class EntidadesController : Controller
    {
        private readonly AppDbContext _context;

        public EntidadesController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var empresas = await _context.Empresas.ToListAsync();
            var terceiros = await _context.TerceirosSetores.ToListAsync();

            return View((empresas.AsEnumerable(), terceiros.AsEnumerable()));
        }

        public IActionResult CriarEmpresa()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CriarEmpresa(Empresa empresa)
        {
            if (ModelState.IsValid)
            {
                _context.Add(empresa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(empresa);
        }
        public IActionResult CriarTerceiroSetor()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CriarTerceiroSetor(TerceiroSetor terceiro)
        {
            if (ModelState.IsValid)
            {
                _context.Add(terceiro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(terceiro);
        }

        public async Task<IActionResult> ApagarEmpresa(int id)
        {
            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa != null)
            {
                _context.Empresas.Remove(empresa);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ApagarTerceiroSetor(int id)
        {
            var terceiro = await _context.TerceirosSetores.FindAsync(id);

            if (terceiro != null)
            {
                _context.TerceirosSetores.Remove(terceiro);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> EditarEmpresa(int id)
        {
            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa == null) return NotFound();

            return View(empresa);
        }

        [HttpPost]
        public async Task<IActionResult> EditarEmpresa(int id, Empresa empresa)
        {
            if (id != empresa.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(empresa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(empresa);
        }

        public async Task<IActionResult> EditarTerceiroSetor(int id)
        {
            var terceiro = await _context.TerceirosSetores.FindAsync(id);
            if (terceiro == null) return NotFound();

            return View(terceiro);
        }

        [HttpPost]
        public async Task<IActionResult> EditarTerceiroSetor(int id, TerceiroSetor terceiro)
        {
            if (id != terceiro.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(terceiro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(terceiro);
        }
    }
}