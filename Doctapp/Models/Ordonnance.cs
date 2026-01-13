using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class Ordonnance
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();
        public string patientId { get; set; } = string.Empty;
        public string medecinId { get; set; } = string.Empty;
        public DateTime dateEmission { get; set; } = DateTime.Now;
        public DateTime dateExpiration { get; set; }
        public string? fichierPDFUrl { get; set; }
        public string? notes { get; set; }

        // Statuts : EMISE, VALIDEE, DISPENSEE, EXPIREE
        public string statut { get; set; } = "EMISE";

        // --- Méthodes métier du diagramme ---

        public void creer() => this.statut = "EMISE";

        public void valider() => this.statut = "VALIDEE";

        public void telechargerPDF()
        {
            // Logique simulée de génération de lien
            this.fichierPDFUrl = $"/downloads/ordonnance_{this.id}.pdf";
        }

        public void partager(string cible)
        {
            // Logique de partage par email ou système tiers
        }
    }
}