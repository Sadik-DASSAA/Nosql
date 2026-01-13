using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassementMedicamentController : ControllerBase
    {
        private readonly DoctAppDbContext _context;
        public ClassementMedicamentController(DoctAppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _context.ClassementMedicaments.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Ajouter([FromBody] ClassementMedicament classement)
        {
            classement.ajouter();
            _context.ClassementMedicaments.Add(classement);
            await _context.SaveChangesAsync();
            return Ok(classement);
        }
    }
}