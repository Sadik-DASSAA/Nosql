using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class Vente
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();
        public string? venteRef { get; set; }
        public string? patientId { get; set; }
        public string? pharmacieId { get; set; }
        public DateTime dateVente { get; set; } = DateTime.Now;
        public decimal montantHT { get; set; }
        public decimal montantTTC { get; set; }
        public string? modePaiement { get; set; }
        public string? caissierId { get; set; }

        // Statuts du diagramme
        public string statutVente { get; set; } = "COMPLETED";

        // --- Méthodes Métier du Diagramme ---

        public void enregistrerVente()
        {
            this.statutVente = "COMPLETED";
        }

        public void annulerVente()
        {
            this.statutVente = "RETURNED";
        }

        public List<VenteItem> lignes { get; set; } = new List<VenteItem>();

        // Méthode métier du diagramme
        public void marquerPartiellementRetournee() => this.statutVente = "PARTIALLY_RETURNED";
    }
}