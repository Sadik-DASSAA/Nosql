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
    public class PlanningController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public PlanningController(DoctAppDbContext context) { _context = context; }

        // 1. Initialiser un planning pour un médecin
        [HttpPost]
        public async Task<IActionResult> CreerPlanning([FromBody] Planning planning)
        {
            _context.Plannings.Add(planning);
            await _context.SaveChangesAsync();
            return Ok(planning);
        }

        // 2. Ajouter une plage horaire (Méthode métier)
        [HttpPost("{id}/AjouterPlage")]
        public async Task<IActionResult> AjouterPlage(string id, [FromBody] PlageHoraire plage)
        {
            var planning = await _context.Plannings
                .Include(p => p.disponibilites) // Important pour charger la liste
                .FirstOrDefaultAsync(p => p.id == id);

            if (planning == null) return NotFound();

            planning.ajouterPlage(plage.Debut, plage.Fin);

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Plage ajoutée", Disponibilites = planning.disponibilites });
        }

        // 3. Récupérer les disponibilités pour une date donnée
        [HttpGet("{id}/Disponibilites")]
        public async Task<IActionResult> GetDispo(string id, DateTime date)
        {
            var planning = await _context.Plannings
                .Include(p => p.disponibilites)
                .FirstOrDefaultAsync(p => p.id == id);

            if (planning == null) return NotFound();

            var dispos = planning.getDisponibilites(date);
            return Ok(dispos);
        }

        // 4. Supprimer une plage
        [HttpDelete("{id}/Plage/{plageId}")]
        public async Task<IActionResult> SupprimerPlage(string id, string plageId)
        {
            var planning = await _context.Plannings
                .Include(p => p.disponibilites)
                .FirstOrDefaultAsync(p => p.id == id);

            if (planning == null) return NotFound();

            planning.supprimerPlage(plageId);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Plage supprimée" });
        }
    }
}