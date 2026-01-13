using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventaireController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public InventaireController(DoctAppDbContext context)
        {
            _context = context;
        }

        // GET: api/Inventaire/Pharmacie/{pharmacieId}
        [HttpGet("Pharmacie/{pharmacieId}")]
        public async Task<ActionResult<IEnumerable<Inventaire>>> GetStockParPharmacie(string pharmacieId)
        {
            return await _context.Inventaires
                .Where(i => i.pharmacieId == pharmacieId)
                .ToListAsync();
        }

        // POST: api/Inventaire
        [HttpPost]
        public async Task<ActionResult<Inventaire>> PostStock(Inventaire item)
        {
            // L'id est généré automatiquement par le modèle s'il est absent du JSON
            _context.Inventaires.Add(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStockParPharmacie), new { pharmacieId = item.pharmacieId }, item);
        }

        // PATCH: api/Inventaire/{id}/Ajuster
        [HttpPatch("{id}/Ajuster")]
        public async Task<IActionResult> AjusterQuantite(string id, [FromBody] int mouvement)
        {
            var stock = await _context.Inventaires.FindAsync(id);
            if (stock == null) return NotFound();

            // Utilisation de la logique métier du modèle
            if (mouvement > 0) stock.ajouterStock(mouvement, "Ajustement manuel");
            else stock.retirerStock(Math.Abs(mouvement), "Ajustement manuel");

            await _context.SaveChangesAsync();
            return Ok(stock);
        }
    }
}