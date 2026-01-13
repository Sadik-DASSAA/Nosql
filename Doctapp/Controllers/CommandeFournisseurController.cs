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
    public class CommandeFournisseurController : ControllerBase
    {
        private readonly DoctAppDbContext _context;

        public CommandeFournisseurController(DoctAppDbContext context)
        {
            _context = context;
        }

        // 1. Créer une commande (Initialisation)
        [HttpPost]
        public async Task<IActionResult> Creer([FromBody] CommandeFournisseur commande)
        {
            commande.statut = "BROUILLON"; // État initial
            _context.CommandeFournisseurs.Add(commande);
            await _context.SaveChangesAsync();
            return Ok(commande);
        }

        // 2. Action: passerCommande()
        [HttpPut("{id}/PasserCommande")]
        public async Task<IActionResult> PasserCommande(string id)
        {
            var commande = await _context.CommandeFournisseurs.FindAsync(id);
            if (commande == null) return NotFound();

            // Appel de la méthode métier
            commande.passerCommande();

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Commande passée au fournisseur", Statut = commande.statut });
        }

        // 3. Action: recevoirLivraison()
        [HttpPost("{id}/Recevoir")]
        public async Task<IActionResult> Recevoir(string id, [FromBody] List<string> itemsRecus)
        {
            var commande = await _context.CommandeFournisseurs.FindAsync(id);
            if (commande == null) return NotFound();

            // Appel de la méthode métier
            commande.recevoirLivraison(itemsRecus);

            // Note architecturale : Ici, vous devriez idéalement appeler aussi InventaireController 
            // ou un Service pour augmenter le stock physique.

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Livraison réceptionnée", Statut = commande.statut });
        }

        // 4. Action: annulerCommande()
        [HttpPut("{id}/Annuler")]
        public async Task<IActionResult> Annuler(string id)
        {
            var commande = await _context.CommandeFournisseurs.FindAsync(id);
            if (commande == null) return NotFound();

            // Appel de la méthode métier
            commande.annulerCommande();

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Commande annulée", Statut = commande.statut });
        }
    }
}