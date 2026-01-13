using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Doctapp.Data;   // Namespace unique corrigé
using Doctapp.Models; // Namespace unique corrigé

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PharmacienController : ControllerBase
    {
        // Correction : Utilisation du nom exact défini dans votre fichier Data
        private readonly DoctAppDbContext _context;

        public PharmacienController(DoctAppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> PostPharmacien([FromBody] Pharmacien input)
        {
            // Initialisation propre selon le diagramme du Pharmacien
            var nouveauPharmacien = new Pharmacien
            {
                id = Guid.NewGuid().ToString(), // Hérité de Utilisateur
                nom = input.nom,
                prenom = input.prenom,
                email = input.email,
                telephone = input.telephone,
                licence = input.licence, // Attribut spécifique
                pharmacieId = input.pharmacieId, // Liaison vers l'établissement
                motDePasseHash = input.motDePasseHash,
                createdAt = DateTime.Now,
                updatedAt = DateTime.Now
            };

            try
            {
                _context.Pharmaciens.Add(nouveauPharmacien);
                await _context.SaveChangesAsync();
                return Ok(nouveauPharmacien);
            }
            catch (Exception ex)
            {
                // Capture de l'erreur de discriminator ou de contrainte SQL
                return BadRequest($"Erreur SQL : {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Pharmacien>> GetPharmacien(string id)
        {
            var pharmacien = await _context.Pharmaciens.FindAsync(id);
            if (pharmacien == null) return NotFound();
            return pharmacien;
        }
    }
}