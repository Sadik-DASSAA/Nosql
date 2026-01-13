using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategorieMedicamentController : ControllerBase
    {
        private readonly DoctAppDbContext _context;
        public CategorieMedicamentController(DoctAppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _context.CategorieMedicaments.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Ajouter([FromBody] CategorieMedicament categorie)
        {
            categorie.ajouter(); // Respect du diagramme
            _context.CategorieMedicaments.Add(categorie);
            await _context.SaveChangesAsync();
            return Ok(categorie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Modifier(string id, [FromBody] CategorieMedicament input)
        {
            var cat = await _context.CategorieMedicaments.FindAsync(id);
            if (cat == null) return NotFound();

            cat.modifier(input.nom, input.description); // Respect du diagramme
            await _context.SaveChangesAsync();
            return Ok(cat);
        }
    }
}