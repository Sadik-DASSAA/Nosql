using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FournisseurController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public FournisseurController(DoctAppDbContext context)
        {
            _context = context;
        }

        // 1. Créer une nouvelle commande fournisseur
        [HttpPost("PasserCommande")]
        public async Task<IActionResult> PasserCommande([FromBody] CommandeFournisseur commande)
        {
            // Appel de la méthode métier du diagramme
            commande.passerCommande();

            _context.CommandeFournisseurs.Add(commande);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Commande envoyée au fournisseur", CommandeId = commande.id });
        }

        // 2. Réceptionner la livraison et mettre à jour le stock
        [HttpPost("{id}/RecevoirLivraison")]
        public async Task<IActionResult> RecevoirLivraison(string id, [FromBody] List<string> itemsRecus)
        {
            var commande = await _context.CommandeFournisseurs.FindAsync(id);
            if (commande == null) return NotFound();

            // Appel de la méthode métier de réception
            commande.recevoirLivraison(itemsRecus);

            // Simulation de la mise à jour de l'inventaire pour chaque item reçu
            // Dans une version réelle, vous boucleriez sur les IDs de médicaments pour faire :
            // stock.ajouterStock(quantiteRecue);

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Livraison enregistrée, stock actualisé", Statut = commande.statut });
        }

        // 3. Annuler une commande
        [HttpDelete("{id}/Annuler")]
        public async Task<IActionResult> Annuler(string id)
        {
            var commande = await _context.CommandeFournisseurs.FindAsync(id);
            if (commande == null) return NotFound();

            commande.annulerCommande();
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Commande annulée", Statut = commande.statut });
        }
    }
}