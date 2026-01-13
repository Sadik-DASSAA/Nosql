using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdonnanceController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public OrdonnanceController(DoctAppDbContext context) { _context = context; }

        // 1. Créer une ordonnance (Appelle creer())
        [HttpPost]
        public async Task<IActionResult> PostOrdonnance([FromBody] Ordonnance ordonnance)
        {
            ordonnance.creer();
            _context.Ordonnances.Add(ordonnance);
            await _context.SaveChangesAsync();
            return Ok(ordonnance);
        }

        // 2. Valider une ordonnance
        [HttpPut("{id}/Valider")]
        public async Task<IActionResult> Valider(string id)
        {
            var ordonnance = await _context.Ordonnances.FindAsync(id);
            if (ordonnance == null) return NotFound();

            ordonnance.valider();
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Ordonnance validée", Statut = ordonnance.statut });
        }

        // 3. Simuler le téléchargement PDF
        [HttpGet("{id}/Telecharger")]
        public async Task<IActionResult> GetPDF(string id)
        {
            var ordonnance = await _context.Ordonnances.FindAsync(id);
            if (ordonnance == null) return NotFound();

            ordonnance.telechargerPDF();
            return Ok(new { Url = ordonnance.fichierPDFUrl });
        }
    }
}