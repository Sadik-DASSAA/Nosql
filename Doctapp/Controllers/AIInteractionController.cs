using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIInteractionController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public AIInteractionController(DoctAppDbContext context) { _context = context; }

        // 1. Enregistrer une nouvelle interaction (Action: logInteraction)
        [HttpPost]
        public async Task<IActionResult> LogInteraction([FromBody] AIInteraction interaction)
        {
            interaction.logInteraction(); // Appel méthode métier

            _context.AIInteractions.Add(interaction);
            await _context.SaveChangesAsync();
            return Ok(interaction);
        }

        // 2. Récupérer l'historique IA d'une téléconsultation
        [HttpGet("Teleconsultation/{teleconsultationId}")]
        public async Task<IActionResult> GetByTeleconsultation(string teleconsultationId)
        {
            var interactions = await _context.AIInteractions
                .Where(i => i.teleconsultationId == teleconsultationId)
                .OrderBy(i => i.timestamp)
                .ToListAsync();

            return Ok(interactions);
        }

        // 3. Supprimer un historique (Optionnel, pour le nettoyage)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var interaction = await _context.AIInteractions.FindAsync(id);
            if (interaction == null) return NotFound();

            _context.AIInteractions.Remove(interaction);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Interaction supprimée" });
        }
    }
}