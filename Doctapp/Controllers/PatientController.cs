using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;   // Namespace unique corrigé
using Doctapp.Models; // Namespace unique corrigé
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace Doctapp.Controllers // Namespace harmonisé
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly DoctAppDbContext _context; // Nom exact de votre classe DbContext

        public PatientController(DoctAppDbContext context)
        {
            _context = context;
        }

        // GET: api/Patient
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Patient>>> GetPatients()
        {
            return await _context.Patients.ToListAsync();
        }

        // GET: api/Patient/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Patient>> GetPatient(string id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();
            return patient;
        }

        // POST: api/Patient
        [HttpPost]
        public async Task<ActionResult<Patient>> PostPatient(Patient patient)
        {
            // Correction : Utilisation de "id" en minuscule
            if (string.IsNullOrEmpty(patient.id))
            {
                patient.id = Guid.NewGuid().ToString();
            }

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            // Correction : nameof(GetPatient) utilise l'id en minuscule pour la réponse
            return CreatedAtAction(nameof(GetPatient), new { id = patient.id }, patient);
        }

        // PUT: api/Patient/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPatient(string id, Patient patient)
        {
            // Correction : Comparaison avec "id" en minuscule
            if (id != patient.id) return BadRequest("L'ID dans l'URL ne correspond pas à l'ID de l'objet.");

            _context.Entry(patient).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Correction : Vérification avec "id" en minuscule
                if (!_context.Patients.Any(e => e.id == id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // DELETE: api/Patient/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(string id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}