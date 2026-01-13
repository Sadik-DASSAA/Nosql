using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetourItemController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public RetourItemController(DoctAppDbContext context) { _context = context; }

        // 1. Ajouter un item au retour
        [HttpPost]
        public async Task<IActionResult> Ajouter([FromBody] RetourItem item)
        {
            item.calculerSousTotal(); // Appel méthode métier

            _context.RetourItems.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        // 2. Modifier (quantité ou raison)
        [HttpPut("{id}")]
        public async Task<IActionResult> Modifier(string id, [FromBody] RetourItem input)
        {
            var item = await _context.RetourItems.FindAsync(id);
            if (item == null) return NotFound();

            item.quantite = input.quantite;
            item.raisonDetail = input.raisonDetail;
            item.etatProduit = input.etatProduit;

            // Recalculer le total
            item.calculerSousTotal();

            await _context.SaveChangesAsync();
            return Ok(item);
        }

        // 3. Supprimer un item du retour
        [HttpDelete("{id}")]
        public async Task<IActionResult> Supprimer(string id)
        {
            var item = await _context.RetourItems.FindAsync(id);
            if (item == null) return NotFound();

            _context.RetourItems.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Ligne supprimée du retour" });
        }

        // 4. Lister les items d'un retour spécifique
        [HttpGet("Retour/{retourId}")]
        public async Task<IActionResult> GetByRetour(string retourId)
        {
            var items = await _context.RetourItems
                .Where(r => r.retourId == retourId)
                .ToListAsync();
            return Ok(items);
        }
    }
}