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
    public class OrderItemController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public OrderItemController(DoctAppDbContext context) { _context = context; }

        // 1. Ajouter un item au panier
        [HttpPost]
        public async Task<IActionResult> Ajouter([FromBody] OrderItem item)
        {
            // Calcul automatique du sous-total avant sauvegarde
            item.calculerSousTotal(); // Appel méthode métier

            _context.OrderItems.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        // 2. Mettre à jour (ex: changer la quantité)
        [HttpPut("{id}")]
        public async Task<IActionResult> Modifier(string id, [FromBody] OrderItem input)
        {
            var item = await _context.OrderItems.FindAsync(id);
            if (item == null) return NotFound();

            item.quantite = input.quantite;
            item.prixUnitaireHT = input.prixUnitaireHT;

            // Recalculer le total car la quantité a changé
            item.calculerSousTotal();

            await _context.SaveChangesAsync();
            return Ok(item);
        }

        // 3. Supprimer un item
        [HttpDelete("{id}")]
        public async Task<IActionResult> Supprimer(string id)
        {
            var item = await _context.OrderItems.FindAsync(id);
            if (item == null) return NotFound();

            _context.OrderItems.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Item supprimé du panier" });
        }

        // 4. Lister les items d'une commande spécifique
        [HttpGet("Commande/{commandeId}")]
        public async Task<IActionResult> GetByCommande(string commandeId)
        {
            var items = await _context.OrderItems
                .Where(i => i.commandeId == commandeId)
                .ToListAsync();
            return Ok(items);
        }
    }
}