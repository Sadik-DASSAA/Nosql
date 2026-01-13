using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommandeClientController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public CommandeClientController(DoctAppDbContext context) { _context = context; }

        // 1. Client passe commande
        [HttpPost]
        public async Task<IActionResult> Creer([FromBody] CommandeClient commande)
        {
            commande.statut = "CREEE";
            commande.calculerMontants(); // Appel méthode métier

            _context.CommandeClients.Add(commande);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Commande reçue", Id = commande.id, Montant = commande.montantTotalTTC });
        }

        // 2. Pharmacien valide (Vérifie stock)
        [HttpPut("{id}/Valider")]
        public async Task<IActionResult> Valider(string id)
        {
            var cmd = await _context.CommandeClients.FindAsync(id);
            if (cmd == null) return NotFound();

            cmd.validerCommande(); // Appel méthode métier
                                   // Ici, on pourrait réserver le stock dans InventaireController

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Commande validée", Statut = cmd.statut });
        }

        // 3. Marquer comme livrée (Fin du cycle)
        [HttpPut("{id}/Livrer")]
        public async Task<IActionResult> Livrer(string id)
        {
            var cmd = await _context.CommandeClients.FindAsync(id);
            if (cmd == null) return NotFound();

            cmd.marquerLivree(); // Appel méthode métier

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Commande livrée", Statut = cmd.statut });
        }
    }
}