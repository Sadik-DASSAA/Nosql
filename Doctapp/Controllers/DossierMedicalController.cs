using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Doctapp.Models; // Namespace unique corrigé

namespace Doctapp.Controllers // Namespace harmonisé
{
    [Route("api/[controller]")]
    [ApiController]
    public class DossierMedicalController : ControllerBase
    {
        private readonly IMongoCollection<DossierMedical> _dossiers;

        public DossierMedicalController(IMongoDatabase database)
        {
            // Initialisation de la collection MongoDB conforme au modèle
            _dossiers = database.GetCollection<DossierMedical>("DossiersMedicaux");
        }

        // 1. GET: api/dossiermedical
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DossierMedical>>> Get()
        {
            return await _dossiers.Find(d => true).ToListAsync();
        }

        // 2. GET: api/dossiermedical/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<DossierMedical>> Get(string id)
        {
            // Utilisation de "id" en minuscule pour correspondre au modèle
            var dossier = await _dossiers.Find(d => d.id == id).FirstOrDefaultAsync();

            if (dossier == null) return NotFound();
            return dossier;
        }

        // 3. POST: api/dossiermedical
        [HttpPost]
        public async Task<ActionResult<DossierMedical>> Post(DossierMedical dossier)
        {
            // Correction : Utilisation de "id" en minuscule
            if (string.IsNullOrEmpty(dossier.id))
            {
                dossier.id = Guid.NewGuid().ToString();
            }

            // Initialisation des listes conformes au diagramme
            dossier.documents ??= new List<string>();
            dossier.ordonnancesIds ??= new List<string>();

            await _dossiers.InsertOneAsync(dossier);
            return CreatedAtAction(nameof(Get), new { id = dossier.id }, dossier);
        }

        // 4. PUT: api/dossiermedical/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, DossierMedical dossierIn)
        {
            // Recherche par "id" minuscule
            var dossier = await _dossiers.Find(d => d.id == id).FirstOrDefaultAsync();
            if (dossier == null) return NotFound();

            // Garantir que l'ID de l'objet mis à jour correspond à l'URL
            dossierIn.id = id;

            // Correction : "documents" en minuscule
            dossierIn.documents ??= new List<string>();
            dossierIn.ordonnancesIds ??= new List<string>();

            await _dossiers.ReplaceOneAsync(d => d.id == id, dossierIn);
            return NoContent();
        }

        // 5. DELETE: api/dossiermedical/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _dossiers.DeleteOneAsync(d => d.id == id);
            if (result.DeletedCount == 0) return NotFound();
            return NoContent();
        }
    }
}