using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaiementController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public PaiementController(DoctAppDbContext context) { _context = context; }

        // Encaisser et marquer la facture comme payée
        [HttpPost("Processer")]
        public async Task<IActionResult> ProcesserPaiement([FromBody] Paiement paiement)
        {
            paiement.processer(); // Appel méthode métier
            _context.Paiements.Add(paiement);

            // Mise à jour automatique de la facture liée à la vente
            var facture = await _context.Factures
                .FirstOrDefaultAsync(f => f.venteId == paiement.venteId);

            if (facture != null) facture.statut = "PAID";

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Paiement validé", Statut = paiement.statut });
        }
    }
}