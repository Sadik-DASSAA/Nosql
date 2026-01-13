using Doctapp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class Retour
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();
        public string? reference { get; set; }
        public string sourceId { get; set; } = string.Empty;
        public string pharmacieId { get; set; } = string.Empty;
        public string patientId { get; set; } = string.Empty;
        public DateTime dateRetour { get; set; } = DateTime.Now;
        public string motif { get; set; } = string.Empty;
        public decimal montantRemiseHT { get; set; }
        public decimal montantRemiseTTC { get; set; }
        public string sourceType { get; set; } = "VENTE"; // VENTE, COMMANDE_CLIENT, FOURNISSEUR
        public string statut { get; set; } = "CREE"; // CREE, VALIDE, REJETTE, TRAITE, REMBOURSE

        public List<RetourItem> lignes { get; set; } = new List<RetourItem>();

        // --- Méthodes du diagramme ---
        public void createRetour()
        {
            this.statut = "CREE";
            this.dateRetour = DateTime.Now;
        }

        public void validerRetour()
        {
            this.statut = "VALIDE";
        }

        public void annulerRetour()
        {
            this.statut = "REJETTE";
        }

        public void traiterRetour()
        {
            this.statut = "TRAITE";
        }

        public void genererNoteRetour()
        {
            // Logique de génération de document
        }
    }
}