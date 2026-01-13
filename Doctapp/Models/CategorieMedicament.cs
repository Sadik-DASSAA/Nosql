using System;
using System.ComponentModel.DataAnnotations;

namespace Doctapp.Models
{
    public class CategorieMedicament
    {
        [Key]
        public string id { get; set; } = Guid.NewGuid().ToString();

        public string nom { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;

        // --- Méthodes métier du diagramme ---
        public void ajouter()
        {
            // Logique d'initialisation si nécessaire
        }

        public void modifier(string nouveauNom, string nouvelleDesc)
        {
            this.nom = nouveauNom;
            this.description = nouvelleDesc;
        }
    }
}