using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RendezVousController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public RendezVousController(DoctAppDbContext context)
        {
            _context = context;
        }

        // POST: api/RendezVous
        [HttpPost]
        public async Task<ActionResult<RendezVous>> PostRendezVous(RendezVous rdv)
        {
            rdv.creer(); // Utilisation de la méthode métier
            _context.RendezVous.Add(rdv);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetRendezVous), new { id = rdv.id }, rdv);
        }

        // PUT: api/RendezVous/{id}/annuler
        [HttpPut("{id}/annuler")]
        public async Task<IActionResult> AnnulerRendezVous(string id)
        {
            var rdv = await _context.RendezVous.FindAsync(id);
            if (rdv == null) return NotFound();

            rdv.annuler(); //
            await _context.SaveChangesAsync();
            return Ok(rdv);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RendezVous>> GetRendezVous(string id)
        {
            var rdv = await _context.RendezVous.FindAsync(id);
            if (rdv == null) return NotFound();
            return rdv;
        }
    }
}