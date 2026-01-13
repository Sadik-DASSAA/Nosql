using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class Remboursement
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string retourId { get; set; } = string.Empty; // Lien avec le retour stock
        public string paiementId { get; set; } = string.Empty; // Lien optionnel vers le paiement d'origine

        public decimal montant { get; set; }
        public DateTime dateRemboursement { get; set; } = DateTime.Now;

        // Enumérations du diagramme
        public string methode { get; set; } = "CASH"; // CASH, CARD, VIREMENT
        public string statut { get; set; } = "INITIE"; // INITIE, EFFECTUE, REFUSE

        // --- Méthodes métier du diagramme ---
        public void processer()
        {
            this.statut = "EFFECTUE";
            this.dateRemboursement = DateTime.Now;
        }

        public void annuler()
        {
            this.statut = "REFUSE";
        }
    }
}