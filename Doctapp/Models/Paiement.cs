using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class Paiement
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        // --- Propriétés requises par VenteController ---
        public string factureId { get; set; } = string.Empty;       // Lien avec la facture
        public string modePaiement { get; set; } = "CASH";          // Renommé pour correspondre au contrôleur

        // --- Autres propriétés du diagramme ---
        public string venteId { get; set; } = string.Empty;         // Lien avec la vente
        public decimal montant { get; set; }
        public string transactionId { get; set; } = string.Empty;
        public DateTime datePaiement { get; set; } = DateTime.Now;

        // Statuts : PENDING, COMPLETED, REFUNDED
        public string statut { get; set; } = "PENDING";

        // --- Méthodes métier (Logique interne) ---
        public void processer()
        {
            this.statut = "COMPLETED";
            this.datePaiement = DateTime.Now;
        }

        public void rembourser()
        {
            this.statut = "REFUNDED";
        }
    }
}