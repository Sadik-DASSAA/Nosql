using Doctapp.Data;   // Namespace unique corrigé
using Doctapp.Models; // Namespace unique corrigé
using Doctapp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Doctapp.Controllers // Namespace harmonisé
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicamentController : ControllerBase
    {
        private readonly DoctAppDbContext _context; // Utilisation du nom exact du DbContext
        private readonly IDistributedCache _cache;

        public MedicamentController(DoctAppDbContext context, IDistributedCache cache)
        {
            _context = context;
            _cache = cache;
        }

        // 1. GET: api/medicament (Optimisé avec Redis)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Medicament>>> GetMedicaments()
        {
            string cacheKey = "liste_medicaments";
            string medicamentsCache = await _cache.GetStringAsync(cacheKey);

            if (!string.IsNullOrEmpty(medicamentsCache))
            {
                return JsonSerializer.Deserialize<List<Medicament>>(medicamentsCache);
            }

            var medicaments = await _context.Medicaments.ToListAsync();

            var options = new DistributedCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

            await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(medicaments), options);

            return medicaments;
        }

        // 2. GET: api/medicament/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Medicament>> GetMedicament(string id)
        {
            var medicament = await _context.Medicaments.FindAsync(id);

            if (medicament == null) return NotFound();

            return medicament;
        }

        // 3. POST: api/medicament
        [HttpPost]
        public async Task<ActionResult<Medicament>> PostMedicament(Medicament medicament)
        {
            // Correction : Utilisation de "id" en minuscule
            if (string.IsNullOrEmpty(medicament.id))
            {
                medicament.id = Guid.NewGuid().ToString();
            }

            _context.Medicaments.Add(medicament);
            await _context.SaveChangesAsync();

            // Nettoyage du cache Redis
            await _cache.RemoveAsync("liste_medicaments");

            return CreatedAtAction(nameof(GetMedicaments), new { id = medicament.id }, medicament);
        }

        // 4. PUT: api/medicament/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMedicament(string id, Medicament medicament)
        {
            // Correction : "id" en minuscule
            if (id != medicament.id) return BadRequest();

            _context.Entry(medicament).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                await _cache.RemoveAsync("liste_medicaments");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MedicamentExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // 5. DELETE: api/medicament/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedicament(string id)
        {
            var medicament = await _context.Medicaments.FindAsync(id);
            if (medicament == null) return NotFound();

            _context.Medicaments.Remove(medicament);
            await _context.SaveChangesAsync();
            await _cache.RemoveAsync("liste_medicaments");

            return NoContent();
        }

        private bool MedicamentExists(string id)
        {
            // Correction : "id" en minuscule
            return _context.Medicaments.Any(e => e.id == id);
        }
    }
}