using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FactureController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public FactureController(DoctAppDbContext context) { _context = context; }

        // 1. Créer une facture initiale
        [HttpPost]
        public async Task<IActionResult> CreerFacture([FromBody] Facture facture)
        {
            _context.Factures.Add(facture);
            await _context.SaveChangesAsync();
            return Ok(facture);
        }

        // 2. Émettre la facture (Générer PDF)
        [HttpPut("{id}/Generer")]
        public async Task<IActionResult> Emettre(string id)
        {
            var facture = await _context.Factures.FindAsync(id);
            if (facture == null) return NotFound();

            facture.genererPDF();
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Facture émise", Statut = facture.statut });
        }

        // 3. Annuler une facture
        [HttpDelete("{id}/Annuler")]
        public async Task<IActionResult> Annuler(string id)
        {
            var facture = await _context.Factures.FindAsync(id);
            if (facture == null) return NotFound();

            facture.annuler();
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Facture annulée", Statut = facture.statut });
        }
    }
}