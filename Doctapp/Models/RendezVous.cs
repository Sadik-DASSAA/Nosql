using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class RendezVous
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string patientId { get; set; } = string.Empty;

        [Required]
        public string medecinId { get; set; } = string.Empty;

        [Required]
        public DateTime dateHeure { get; set; }

        public string motif { get; set; } = string.Empty;

        public int dureeMinutes { get; set; } = 30;

        // Statuts du diagramme
        public string statut { get; set; } = "PENDING"; // PENDING, CONFIRMED, CANCELLED, COMPLETED

        // Types du diagramme
        public string type { get; set; } = "PHYSIQUE"; // PHYSIQUE, TELECONSULTATION

        // --- Méthodes métier ---
        public void creer() { this.statut = "PENDING"; }

        public void modifier(DateTime nouvelleDate)
        {
            this.dateHeure = nouvelleDate;
            this.statut = "CONFIRMED";
        }

        public void annuler() { this.statut = "CANCELLED"; }

        public void completer() { this.statut = "COMPLETED"; }
    }
}