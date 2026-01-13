using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;
using System;
using System.Threading.Tasks;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VenteController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public VenteController(DoctAppDbContext context)
        {
            _context = context;
        }

        [HttpPost("TransactionComplete")]
        public async Task<IActionResult> EffectuerVenteComplete([FromBody] Vente vente)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Enregistrer l'en-tête de la Vente
                vente.id = Guid.NewGuid().ToString();
                vente.dateVente = DateTime.Now;
                _context.Ventes.Add(vente);

                // 2. Traiter chaque VenteItem et mettre à jour l'Inventaire
                foreach (var item in vente.lignes)
                {
                    var stock = await _context.Inventaires
                        .FirstOrDefaultAsync(i => i.pharmacieId == vente.pharmacieId && i.medicamentId == item.medicamentId);

                    if (stock == null || stock.quantiteActuelle < item.quantite)
                        return BadRequest($"Stock insuffisant pour le médicament ID: {item.medicamentId}");

                    // Mise à jour du stock physique
                    stock.retirerStock(item.quantite, "Vente Directe");

                    // Ajout d'un mouvement d'inventaire corrigé
                    var mouvement = new InventaireMouvement
                    {
                        id = Guid.NewGuid().ToString(),
                        inventaireId = stock.id,
                        quantite = -item.quantite,
                        type = "VENTE",
                        date = DateTime.Now,
                        reference = vente.id // Utilisation de 'reference' du diagramme
                    };
                    _context.InventaireMouvements.Add(mouvement);
                }

                // 3. Générer la Facture corrigée
                var facture = new Facture
                {
                    id = Guid.NewGuid().ToString(),
                    venteId = vente.id,
                    patientId = vente.patientId, // Propriété du diagramme
                    montantHT = vente.montantHT, // Nom corrigé
                    montantTTC = vente.montantTTC, // Nom corrigé
                    dateEmission = DateTime.Now, // Nom corrigé
                    statut = "PAID" // Statut du diagramme
                };
                _context.Factures.Add(facture);

                // 4. Enregistrer le Règlement corrigé
                var paiement = new Paiement
                {
                    id = Guid.NewGuid().ToString(),
                    venteId = vente.id, // Propriété du diagramme
                    factureId = facture.id,
                    montant = vente.montantTTC,
                    modePaiement = vente.modePaiement,
                    datePaiement = DateTime.Now,
                    statut = "COMPLETED" // Statut du diagramme
                };
                _context.Paiements.Add(paiement);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { Message = "Vente, Facture et Paiement enregistrés", VenteId = vente.id, FactureId = facture.id });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Erreur transactionnelle : {ex.Message}");
            }
        }
    }
}