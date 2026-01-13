using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetourFournisseurController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public RetourFournisseurController(DoctAppDbContext context) { _context = context; }

        // 1. Action: creer()
        [HttpPost]
        public async Task<IActionResult> Creer([FromBody] RetourFournisseur retour)
        {
            retour.creer(); // Appel méthode métier

            _context.RetourFournisseurs.Add(retour);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Retour créé (Brouillon)", Id = retour.id });
        }

        // 2. Action: envoyer()
        [HttpPut("{id}/Envoyer")]
        public async Task<IActionResult> Envoyer(string id)
        {
            var retour = await _context.RetourFournisseurs.FindAsync(id);
            if (retour == null) return NotFound();

            if (retour.statut != "BROUILLON")
                return BadRequest("Seul un brouillon peut être envoyé.");

            retour.envoyer(); // Appel méthode métier

            // Note : Ici, on devrait déduire le stock physique via InventaireController

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Retour expédié", Statut = retour.statut });
        }

        // 3. Action: cloturerReception()
        [HttpPut("{id}/Cloturer")]
        public async Task<IActionResult> Cloturer(string id)
        {
            var retour = await _context.RetourFournisseurs.FindAsync(id);
            if (retour == null) return NotFound();

            retour.cloturerReception(); // Appel méthode métier

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Dossier retour clôturé (Avoir reçu)", Statut = retour.statut });
        }
    }
}