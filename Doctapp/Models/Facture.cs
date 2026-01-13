using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class Facture
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        // Ajout indispensable pour corriger l'erreur CS0117
        public string venteId { get; set; } = string.Empty;

        public string patientId { get; set; } = string.Empty;
        public decimal montantHT { get; set; }
        public decimal montantTTC { get; set; }
        public DateTime dateEmission { get; set; } = DateTime.Now;

        // Statuts : DRAFT, ISSUED, PAID, CANCELLED
        public string statut { get; set; } = "DRAFT";

        // --- Méthodes métier du diagramme ---
        public void genererPDF() => this.statut = "ISSUED";
        public void annuler() => this.statut = "CANCELLED";
    }
}