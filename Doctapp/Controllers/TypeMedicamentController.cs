using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypeMedicamentController : ControllerBase
    {
        private readonly DoctAppDbContext _context;
        public TypeMedicamentController(DoctAppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _context.TypeMedicaments.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Ajouter([FromBody] TypeMedicament type)
        {
            type.ajouter();
            _context.TypeMedicaments.Add(type);
            await _context.SaveChangesAsync();
            return Ok(type);
        }
    }
}