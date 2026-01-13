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
    public class CmdRetourVentController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public CmdRetourVentController(DoctAppDbContext context) { _context = context; }

        // 1. Créer une commande de retour (Action: creer)
        [HttpPost]
        public async Task<IActionResult> Creer([FromBody] CmdRetourVent cmd)
        {
            cmd.creer(); // Appel méthode métier

            _context.CmdRetourVents.Add(cmd);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Commande de retour initialisée", Id = cmd.id, Statut = cmd.statut });
        }

        // 2. Annuler le processus (Action: annuler)
        [HttpPut("{id}/Annuler")]
        public async Task<IActionResult> Annuler(string id)
        {
            var cmd = await _context.CmdRetourVents.FindAsync(id);
            if (cmd == null) return NotFound();

            cmd.annuler(); // Appel méthode métier

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Commande de retour annulée/terminée", Statut = cmd.statut });
        }

        // 3. Passer en préparation (Pour suivre l'enum)
        [HttpPut("{id}/Preparation")]
        public async Task<IActionResult> PasserEnPreparation(string id)
        {
            var cmd = await _context.CmdRetourVents.FindAsync(id);
            if (cmd == null) return NotFound();

            cmd.statut = "PREPARATION";

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Commande en cours de préparation", Statut = cmd.statut });
        }

        // 4. Obtenir le détail
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var cmd = await _context.CmdRetourVents.FindAsync(id);
            if (cmd == null) return NotFound();
            return Ok(cmd);
        }
    }
}