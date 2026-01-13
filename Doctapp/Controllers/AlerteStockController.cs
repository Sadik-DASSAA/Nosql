using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlerteStockController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public AlerteStockController(DoctAppDbContext context) { _context = context; }

        // 1. Scanner le stock pour déclencher des alertes
        [HttpPost("VerifierEtDeclencher")]
        public async Task<IActionResult> VerifierStock()
        {
            var stocksBas = await _context.Inventaires
                .Where(i => i.quantiteActuelle <= i.seuilAlerte)
                .ToListAsync();

            foreach (var stock in stocksBas)
            {
                var alerte = new AlerteStock
                {
                    pharmacieId = stock.pharmacieId,
                    medicamentId = stock.medicamentId,
                    niveau = stock.quantiteActuelle == 0 ? "CRITIQUE" : "BAS",
                    message = $"Niveau {stock.quantiteActuelle} atteint pour {stock.medicamentId}"
                };

                alerte.trigger(); // Méthode métier
                _context.AlerteStocks.Add(alerte);
            }

            await _context.SaveChangesAsync();
            return Ok($"{stocksBas.Count} alertes générées.");
        }

        // 2. Marquer une alerte comme résolue
        [HttpPut("{id}/Resoudre")]
        public async Task<IActionResult> ResoudreAlerte(string id)
        {
            var alerte = await _context.AlerteStocks.FindAsync(id);
            if (alerte == null) return NotFound();

            alerte.resolve(); // Méthode métier
            await _context.SaveChangesAsync();

            return Ok("Alerte résolue.");
        }

        // Nouvelle méthode pour lister les alertes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlerteStock>>> GetAlertes()
        {
            return await _context.AlerteStocks
                .Where(a => a.dateResolution == null) // On ne veut que celles non résolues
                .ToListAsync();
        }
    }
}