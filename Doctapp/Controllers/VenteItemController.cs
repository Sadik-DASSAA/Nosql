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
    public class VenteItemController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public VenteItemController(DoctAppDbContext context) { _context = context; }

        // 1. Ajouter une ligne à la vente en cours
        [HttpPost]
        public async Task<IActionResult> Ajouter([FromBody] VenteItem item)
        {
            // Calcul du sous-total avant sauvegarde
            item.calculerSousTotal(); // Appel méthode métier

            _context.VenteItems.Add(item);

            // Optionnel : Mettre à jour le total de la vente parente ici si nécessaire

            await _context.SaveChangesAsync();
            return Ok(item);
        }

        // 2. Modifier une ligne (Erreur de saisie quantité)
        [HttpPut("{id}")]
        public async Task<IActionResult> Modifier(string id, [FromBody] VenteItem input)
        {
            var item = await _context.VenteItems.FindAsync(id);
            if (item == null) return NotFound();

            item.quantite = input.quantite;
            item.prixUnitaireHT = input.prixUnitaireHT;

            // Recalcul important après modification
            item.calculerSousTotal();

            await _context.SaveChangesAsync();
            return Ok(item);
        }

        // 3. Supprimer une ligne du ticket
        [HttpDelete("{id}")]
        public async Task<IActionResult> Supprimer(string id)
        {
            var item = await _context.VenteItems.FindAsync(id);
            if (item == null) return NotFound();

            _context.VenteItems.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Ligne supprimée de la vente" });
        }

        // 4. Lire le détail d'une vente
        [HttpGet("Vente/{venteId}")]
        public async Task<IActionResult> GetByVente(string venteId)
        {
            var items = await _context.VenteItems
                .Where(v => v.venteId == venteId)
                .ToListAsync();
            return Ok(items);
        }
    }
}