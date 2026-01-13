using Doctapp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Doctapp.Models
{
    public class CommandeClient
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();
        public string patientId { get; set; } = string.Empty;
        public string pharmacieId { get; set; } = string.Empty;
        public string? ordonnanceId { get; set; } // Optionnel

        public DateTime dateCommande { get; set; } = DateTime.Now;
        public decimal montantTotalHT { get; set; }
        public decimal montantTotalTTC { get; set; }

        // Enumérations du diagramme
        public string statut { get; set; } = "CREEE"; // CREEE, VALIDEE, EN_PREPARATION, LIVREE, ANNULEE
        public string modeLivraison { get; set; } = "RETRAIT"; // RETRAIT, LIVRAISON

        // Liste des produits demandés
        public List<OrderItem> items { get; set; } = new List<OrderItem>();

        // --- Méthodes métier du diagramme ---

        public void calculerMontants()
        {
            if (this.items != null && this.items.Any())
            {
                //  CORRECTION : Mettre les premières lettres en minuscule
                this.montantTotalHT = this.items.Sum(i => i.prixUnitaireHT * i.quantite);

                this.montantTotalTTC = this.montantTotalHT * 1.20m;
            }
        }

        public void validerCommande()
        {
            if (this.statut == "CREEE") this.statut = "VALIDEE";
        }

        public void annulerCommande()
        {
            if (this.statut != "LIVREE") this.statut = "ANNULEE";
        }

        public void marquerLivree()
        {
            this.statut = "LIVREE";
        }
    }
}