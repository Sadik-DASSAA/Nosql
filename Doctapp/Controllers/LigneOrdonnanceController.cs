using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LigneOrdonnanceController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public LigneOrdonnanceController(DoctAppDbContext context)
        {
            _context = context;
        }

        // 1. Ajouter une ligne à une ordonnance existante
        // POST: api/LigneOrdonnance
        [HttpPost]
        public async Task<IActionResult> Ajouter([FromBody] LigneOrdonnance ligne)
        {
            // Vérifier que l'ordonnance parente existe
            var ordonnanceExiste = await _context.Ordonnances.AnyAsync(o => o.id == ligne.ordonnanceId);
            if (!ordonnanceExiste)
            {
                return BadRequest("L'ordonnance spécifiée n'existe pas.");
            }

            _context.LigneOrdonnances.Add(ligne);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Ligne ajoutée à l'ordonnance", Id = ligne.id });
        }

        // 2. Modifier une ligne (ex: changer la posologie ou la quantité)
        // PUT: api/LigneOrdonnance/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Modifier(string id, [FromBody] LigneOrdonnance input)
        {
            var ligne = await _context.LigneOrdonnances.FindAsync(id);
            if (ligne == null) return NotFound("Ligne introuvable.");

            // Mise à jour des champs modifiables selon le diagramme
            ligne.posologie = input.posologie;
            ligne.quantite = input.quantite;
            ligne.dureeJours = input.dureeJours;
            ligne.instructions = input.instructions;
            ligne.estSubstituable = input.estSubstituable;

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Ligne modifiée avec succès", Ligne = ligne });
        }

        // 3. Supprimer une ligne (ex: erreur de saisie)
        // DELETE: api/LigneOrdonnance/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Supprimer(string id)
        {
            var ligne = await _context.LigneOrdonnances.FindAsync(id);
            if (ligne == null) return NotFound();

            _context.LigneOrdonnances.Remove(ligne);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Ligne supprimée de l'ordonnance" });
        }

        // 4. Obtenir toutes les lignes d'une ordonnance spécifique
        // GET: api/LigneOrdonnance/Ordonnance/{ordonnanceId}
        [HttpGet("Ordonnance/{ordonnanceId}")]
        public async Task<IActionResult> GetByOrdonnance(string ordonnanceId)
        {
            var lignes = await _context.LigneOrdonnances
                .Where(l => l.ordonnanceId == ordonnanceId)
                .ToListAsync();

            return Ok(lignes);
        }

        // 5. Vérifier si le médicament a été dispensé (Méthode métier)
        // GET: api/LigneOrdonnance/{id}/CheckDispense
        [HttpGet("{id}/CheckDispense")]
        public async Task<IActionResult> CheckDispense(string id)
        {
            var ligne = await _context.LigneOrdonnances.FindAsync(id);
            if (ligne == null) return NotFound();

            // Appel de la méthode définie dans le modèle
            bool estDispense = ligne.estDispense();

            return Ok(new { Id = id, EstDispense = estDispense });
        }
    }
}