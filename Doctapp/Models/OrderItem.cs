using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class OrderItem
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string commandeId { get; set; } = string.Empty;
        public string medicamentId { get; set; } = string.Empty;

        public int quantite { get; set; }

        // Respect strict des noms du diagramme
        public decimal prixUnitaireHT { get; set; }
        public decimal sousTotalHT { get; set; }

        // --- Méthode métier du diagramme ---
        public decimal calculerSousTotal()
        {
            this.sousTotalHT = this.quantite * this.prixUnitaireHT;
            return this.sousTotalHT;
        }
    }
}