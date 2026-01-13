using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public InvoiceController(DoctAppDbContext context) { _context = context; }

        // 1. Créer une facture (souvent automatique après une vente)
        [HttpPost]
        public async Task<IActionResult> Creer([FromBody] Invoice invoice)
        {
            // On peut ajouter une logique pour récupérer les montants depuis la Vente ici
            // si ils ne sont pas envoyés dans le corps de la requête.

            invoice.dateEmission = DateTime.Now;
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Facture créée", Id = invoice.id });
        }

        // 2. Action: genererPDF()
        [HttpPost("{id}/GenererPDF")]
        public async Task<IActionResult> GenererPDF(string id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null) return NotFound();

            invoice.genererPDF(); // Appel méthode métier

            // Dans une vraie API, on retournerait souvent le fichier ici (FileContentResult)
            return Ok(new { Message = "PDF généré sur le serveur" });
        }

        // 3. Action: envoyerParEmail()
        [HttpPost("{id}/EnvoyerEmail")]
        public async Task<IActionResult> EnvoyerEmail(string id, [FromQuery] string email)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null) return NotFound();

            if (string.IsNullOrEmpty(email)) return BadRequest("Email requis");

            invoice.envoyerParEmail(email); // Appel méthode métier

            return Ok(new { Message = $"Facture envoyée à {email}" });
        }

        // 4. Obtenir une facture par son ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null) return NotFound();
            return Ok(invoice);
        }

        // 5. Lister les factures d'un patient
        [HttpGet("Patient/{patientId}")]
        public async Task<IActionResult> GetByPatient(string patientId)
        {
            var invoices = await _context.Invoices
                .Where(i => i.patientId == patientId)
                .OrderByDescending(i => i.dateEmission)
                .ToListAsync();
            return Ok(invoices);
        }
    }
}