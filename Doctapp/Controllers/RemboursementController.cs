using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System.Threading.Tasks;
using System.Linq;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RemboursementController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public RemboursementController(DoctAppDbContext context)
        {
            _context = context;
        }

        // 1. Créer une demande de remboursement (souvent après un retour validé)
        [HttpPost]
        public async Task<IActionResult> CreerDemande([FromBody] Remboursement remboursement)
        {
            // Vérification de cohérence (Optionnel : vérifier si le retour existe)
            // var retourExiste = await _context.Retours.AnyAsync(r => r.id == remboursement.retourId);

            remboursement.statut = "INITIE"; // Statut initial
            _context.Remboursements.Add(remboursement);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Demande de remboursement initiée", Id = remboursement.id });
        }

        // 2. Valider et effectuer le remboursement
        [HttpPut("{id}/Processer")]
        public async Task<IActionResult> Processer(string id)
        {
            var remboursement = await _context.Remboursements.FindAsync(id);
            if (remboursement == null) return NotFound();

            if (remboursement.statut == "EFFECTUE")
                return BadRequest("Ce remboursement a déjà été effectué.");

            // Appel méthode métier
            remboursement.processer();

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Remboursement effectué", Statut = remboursement.statut });
        }

        // 3. Annuler/Refuser le remboursement
        [HttpPut("{id}/Annuler")]
        public async Task<IActionResult> Annuler(string id)
        {
            var remboursement = await _context.Remboursements.FindAsync(id);
            if (remboursement == null) return NotFound();

            // Appel méthode métier
            remboursement.annuler();

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Remboursement refusé/annulé", Statut = remboursement.statut });
        }
    }
}