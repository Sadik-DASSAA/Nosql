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
    public class InventaireMouvementController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public InventaireMouvementController(DoctAppDbContext context) { _context = context; }

        // 1. Consulter l'historique d'un produit spécifique
        [HttpGet("Produit/{inventaireId}")]
        public async Task<IActionResult> GetHistoriqueProduit(string inventaireId)
        {
            var mouvements = await _context.InventaireMouvements
                .Where(m => m.inventaireId == inventaireId)
                .OrderByDescending(m => m.date)
                .ToListAsync();

            return Ok(mouvements);
        }

        // 2. Créer un mouvement manuel (ex: Inventaire annuel, Casse, Vol)
        // Note : Les mouvements automatiques (Vente, Livraison) sont généralement créés par les autres contrôleurs
        [HttpPost("Ajustement")]
        public async Task<IActionResult> CreerAjustement([FromBody] InventaireMouvement mouvement)
        {
            // Forcer le type si c'est une correction manuelle
            mouvement.type = "AJUSTEMENT";
            mouvement.date = DateTime.Now;

            _context.InventaireMouvements.Add(mouvement);

            // Mise à jour du stock réel (Inventaire)
            var stock = await _context.Inventaires.FirstOrDefaultAsync(i => i.id == mouvement.inventaireId);
            if (stock != null)
            {
                stock.quantiteActuelle += mouvement.quantite; // +10 ou -5
                stock.dateDernierMouvement = DateTime.Now; // On met à jour la date aussi
            }

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Ajustement de stock enregistré", NouveauStock = stock?.quantiteActuelle });
        }
    }
}