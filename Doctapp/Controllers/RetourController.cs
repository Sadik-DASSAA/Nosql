using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Doctapp.Data;
using Doctapp.Models;

namespace Doctapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetourController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public RetourController(DoctAppDbContext context)
        {
            _context = context;
        }

        [HttpPost("TraiterRetourComplet")]
        public async Task<IActionResult> TraiterRetourComplet([FromBody] Retour retour)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Initialisation du retour via la méthode métier
                retour.createRetour();
                _context.Retours.Add(retour);

                foreach (var item in retour.lignes)
                {
                    // Calcul du sous-total via la méthode métier
                    item.calculerSousTotal();

                    // 2. Gestion du Stock : Uniquement si le produit est NEUF
                    if (item.etatProduit == "NEUF")
                    {
                        var stock = await _context.Inventaires
                            .FirstOrDefaultAsync(i => i.medicamentId == item.medicamentId && i.pharmacieId == retour.pharmacieId);

                        if (stock != null)
                        {
                            stock.quantiteActuelle += item.quantite;

                            // Trace du mouvement positif
                            var mouvement = new InventaireMouvement
                            {
                                id = Guid.NewGuid().ToString(),
                                inventaireId = stock.id,
                                quantite = item.quantite,
                                type = "RETOUR",
                                date = DateTime.Now,
                                reference = retour.id
                            };
                            _context.InventaireMouvements.Add(mouvement);
                        }
                    }
                }

                // 3. Validation et Traitement via méthodes métier
                retour.validerRetour();
                retour.traiterRetour();

                // 4. Génération automatique du Remboursement
                var remboursement = new Remboursement
                {
                    id = Guid.NewGuid().ToString(),
                    retourId = retour.id,
                    montant = retour.montantRemiseTTC,
                    methode = "CASH" // Par défaut
                };
                remboursement.processer(); // Méthode métier
                _context.Remboursements.Add(remboursement);

                // 5. Mise à jour de la Vente originale
                var venteOriginale = await _context.Ventes.FindAsync(retour.sourceId);
                if (venteOriginale != null)
                {
                    venteOriginale.marquerPartiellementRetournee();
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    Message = "Retour et Remboursement effectués avec succès",
                    RetourId = retour.id,
                    RemboursementId = remboursement.id
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Erreur lors du traitement du retour : {ex.Message}");
            }
        }
    }
}