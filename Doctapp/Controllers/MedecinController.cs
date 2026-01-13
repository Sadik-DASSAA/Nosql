using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;   // Correction du namespace (minuscule)
using Doctapp.Models; // Correction du namespace (minuscule)
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace Doctapp.Controllers // Namespace harmonisé
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedecinController : ControllerBase
    {
        private readonly DoctAppDbContext _context; // Utilisation du nom exact du DbContext

        public MedecinController(DoctAppDbContext context)
        {
            _context = context;
        }

        // GET: api/Medecin
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Medecin>>> GetMedecins()
        {
            return await _context.Medecins.ToListAsync();
        }

        // GET: api/Medecin/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Medecin>> GetMedecin(string id)
        {
            var medecin = await _context.Medecins.FindAsync(id);
            if (medecin == null) return NotFound();
            return medecin;
        }

        // POST: api/Medecin
        [HttpPost]
        public async Task<ActionResult<Medecin>> PostMedecin(Medecin medecin)
        {
            // Correction : Utilisation de "id" en minuscule
            if (string.IsNullOrEmpty(medecin.id))
            {
                medecin.id = Guid.NewGuid().ToString();
            }

            _context.Medecins.Add(medecin);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMedecin), new { id = medecin.id }, medecin);
        }

        // PUT: api/Medecin/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMedecin(string id, Medecin medecin)
        {
            // Correction : Comparaison avec "id" en minuscule
            if (id != medecin.id) return BadRequest("L'ID ne correspond pas.");

            _context.Entry(medecin).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Correction : Vérification avec "id" en minuscule
                if (!_context.Medecins.Any(e => e.id == id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // DELETE: api/Medecin/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedecin(string id)
        {
            var medecin = await _context.Medecins.FindAsync(id);
            if (medecin == null) return NotFound();

            _context.Medecins.Remove(medecin);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}