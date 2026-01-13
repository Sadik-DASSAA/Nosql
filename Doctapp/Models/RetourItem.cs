using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class RetourItem
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string retourId { get; set; } = string.Empty;
        public string medicamentId { get; set; } = string.Empty;

        public int quantite { get; set; }
        public decimal prixUnitaireHT { get; set; }
        public decimal sousTotalHT { get; set; }
        public string raisonDetail { get; set; } = string.Empty; // Ex: "Boîte écrasée"

        // Enum du diagramme : NEUF, OUVERT, PERIME
        public string etatProduit { get; set; } = "PERIME";

        // --- Méthodes métier du diagramme ---

        public decimal calculerSousTotal()
        {
            this.sousTotalHT = this.quantite * this.prixUnitaireHT;
            return this.sousTotalHT;
        }

        public void appliquerRestitutionStock()
        {
            // Logique : Ce produit quitte le stock "Vente" pour aller en zone "Litige/Retour"
            // Cette méthode sera appelée par le contrôleur
        }
    }
}