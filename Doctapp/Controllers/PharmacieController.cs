using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PharmacieController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public PharmacieController(DoctAppDbContext context)
        {
            _context = context;
        }

        // 1. POST: api/Pharmacie (Créer l'officine)
        [HttpPost]
        public async Task<ActionResult<Pharmacie>> PostPharmacie(Pharmacie pharmacie)
        {
            // Initialisation conforme au diagramme
            if (string.IsNullOrEmpty(pharmacie.id))
            {
                pharmacie.id = Guid.NewGuid().ToString();
            }

            pharmacie.createdAt = DateTime.Now;

            _context.Pharmacies.Add(pharmacie);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPharmacie), new { id = pharmacie.id }, pharmacie);
        }

        // 2. GET: api/Pharmacie (Lister toutes les pharmacies)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pharmacie>>> GetPharmacies()
        {
            return await _context.Pharmacies.ToListAsync();
        }

        // 3. GET: api/Pharmacie/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Pharmacie>> GetPharmacie(string id)
        {
            var pharmacie = await _context.Pharmacies.FindAsync(id);

            if (pharmacie == null) return NotFound();

            return pharmacie;
        }
    }
}